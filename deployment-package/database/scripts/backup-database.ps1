# Database Backup Script
# This script creates a backup of the SQL Server database with timestamp and retention policy

param(
    [Parameter(Mandatory=$false)]
    [string]$ServerInstance = "localhost",
    
    [Parameter(Mandatory=$false)]
    [string]$DatabaseName = "SporSalonuRandevuDB",
    
    [Parameter(Mandatory=$false)]
    [string]$BackupPath = "C:\DatabaseBackups",
    
    [Parameter(Mandatory=$false)]
    [int]$RetentionDays = 30,
    
    [Parameter(Mandatory=$false)]
    [string]$SqlUsername = "",
    
    [Parameter(Mandatory=$false)]
    [string]$SqlPassword = ""
)

# Function to write colored output
function Write-ColorOutput {
    param(
        [string]$Message,
        [string]$Color = "White"
    )
    Write-Host $Message -ForegroundColor $Color
}

# Function to log messages
function Write-Log {
    param([string]$Message)
    $timestamp = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
    $logMessage = "[$timestamp] $Message"
    Write-ColorOutput $logMessage "Gray"
    
    # Also write to log file
    $logFile = Join-Path $BackupPath "backup-log.txt"
    if (Test-Path $BackupPath) {
        Add-Content -Path $logFile -Value $logMessage
    }
}

Write-ColorOutput "`n=== Database Backup Script ===" "Cyan"
Write-ColorOutput "Starting database backup process...`n" "Cyan"

try {
    # Create backup directory if it doesn't exist
    if (-not (Test-Path $BackupPath)) {
        Write-Log "Creating backup directory: $BackupPath"
        New-Item -ItemType Directory -Path $BackupPath -Force | Out-Null
        Write-ColorOutput "✓ Backup directory created" "Green"
    } else {
        Write-Log "Backup directory already exists: $BackupPath"
    }

    # Generate backup filename with timestamp
    $timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
    $backupFileName = "${DatabaseName}_${timestamp}.bak"
    $backupFilePath = Join-Path $BackupPath $backupFileName
    
    Write-Log "Backup file will be created: $backupFilePath"
    Write-ColorOutput "Backup file: $backupFileName" "Yellow"

    # Build SQL connection string
    if ($SqlUsername -and $SqlPassword) {
        $connectionString = "Server=$ServerInstance;Database=master;User Id=$SqlUsername;Password=$SqlPassword;TrustServerCertificate=True;"
        Write-Log "Using SQL authentication"
    } else {
        $connectionString = "Server=$ServerInstance;Database=master;Integrated Security=True;TrustServerCertificate=True;"
        Write-Log "Using Windows authentication"
    }

    # Test database connection
    Write-ColorOutput "`nTesting database connection..." "Yellow"
    try {
        $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
        $connection.Open()
        $connection.Close()
        Write-ColorOutput "✓ Database connection successful" "Green"
        Write-Log "Database connection test successful"
    } catch {
        Write-ColorOutput "✗ Database connection failed: $_" "Red"
        Write-Log "ERROR: Database connection failed: $_"
        exit 1
    }

    # Create backup using SQL command
    Write-ColorOutput "`nCreating database backup..." "Yellow"
    
    $backupQuery = @"
BACKUP DATABASE [$DatabaseName]
TO DISK = N'$backupFilePath'
WITH FORMAT,
     INIT,
     NAME = N'$DatabaseName-Full Database Backup',
     SKIP,
     NOREWIND,
     NOUNLOAD,
     COMPRESSION,
     STATS = 10
"@

    Write-Log "Executing backup command"
    
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $command = New-Object System.Data.SqlClient.SqlCommand($backupQuery, $connection)
    $command.CommandTimeout = 600 # 10 minutes timeout
    
    try {
        $connection.Open()
        $command.ExecuteNonQuery() | Out-Null
        $connection.Close()
        
        Write-ColorOutput "✓ Database backup completed successfully" "Green"
        Write-Log "Backup completed successfully: $backupFilePath"
        
        # Verify backup file exists and get size
        if (Test-Path $backupFilePath) {
            $fileInfo = Get-Item $backupFilePath
            $fileSizeMB = [math]::Round($fileInfo.Length / 1MB, 2)
            Write-ColorOutput "  Backup file size: $fileSizeMB MB" "Green"
            Write-Log "Backup file size: $fileSizeMB MB"
        }
    } catch {
        Write-ColorOutput "✗ Backup failed: $_" "Red"
        Write-Log "ERROR: Backup failed: $_"
        exit 1
    }

    # Apply retention policy - delete backups older than retention days
    Write-ColorOutput "`nApplying retention policy (keeping last $RetentionDays days)..." "Yellow"
    Write-Log "Applying retention policy: $RetentionDays days"
    
    $cutoffDate = (Get-Date).AddDays(-$RetentionDays)
    $oldBackups = Get-ChildItem -Path $BackupPath -Filter "*.bak" | Where-Object { $_.LastWriteTime -lt $cutoffDate }
    
    if ($oldBackups.Count -gt 0) {
        Write-ColorOutput "Found $($oldBackups.Count) old backup(s) to delete:" "Yellow"
        foreach ($oldBackup in $oldBackups) {
            try {
                Write-ColorOutput "  Deleting: $($oldBackup.Name) ($(Get-Date $oldBackup.LastWriteTime -Format 'yyyy-MM-dd'))" "Gray"
                Write-Log "Deleting old backup: $($oldBackup.Name)"
                Remove-Item $oldBackup.FullName -Force
            } catch {
                Write-ColorOutput "  Warning: Could not delete $($oldBackup.Name): $_" "Yellow"
                Write-Log "WARNING: Could not delete $($oldBackup.Name): $_"
            }
        }
        Write-ColorOutput "✓ Old backups cleaned up" "Green"
    } else {
        Write-ColorOutput "No old backups to delete" "Gray"
        Write-Log "No old backups found for cleanup"
    }

    # Display backup summary
    Write-ColorOutput "`n=== Backup Summary ===" "Cyan"
    $allBackups = Get-ChildItem -Path $BackupPath -Filter "*.bak" | Sort-Object LastWriteTime -Descending
    Write-ColorOutput "Total backups: $($allBackups.Count)" "White"
    Write-ColorOutput "Latest backup: $backupFileName" "White"
    Write-ColorOutput "Backup location: $BackupPath" "White"
    
    Write-Log "Backup process completed successfully"
    Write-ColorOutput "`n✓ Backup process completed successfully!" "Green"
    
    exit 0

} catch {
    Write-ColorOutput "`n✗ Unexpected error occurred: $_" "Red"
    Write-Log "ERROR: Unexpected error: $_"
    exit 1
}
