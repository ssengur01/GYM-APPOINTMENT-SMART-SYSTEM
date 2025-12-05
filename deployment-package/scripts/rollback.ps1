# Rollback Script
# This script restores the application to a previous version by restoring database and application files

param(
    [Parameter(Mandatory=$false)]
    [string]$BackendPath = "C:\inetpub\api\sporsalonu-api",
    
    [Parameter(Mandatory=$false)]
    [string]$FrontendPath = "C:\inetpub\wwwroot\sporsalonu-frontend",
    
    [Parameter(Mandatory=$false)]
    [string]$ApplicationBackupPath = "C:\ApplicationBackups",
    
    [Parameter(Mandatory=$false)]
    [string]$DatabaseBackupPath = "C:\DatabaseBackups",
    
    [Parameter(Mandatory=$false)]
    [string]$ServerInstance = "localhost",
    
    [Parameter(Mandatory=$false)]
    [string]$DatabaseName = "SporSalonuRandevuDB",
    
    [Parameter(Mandatory=$false)]
    [string]$SqlUsername = "",
    
    [Parameter(Mandatory=$false)]
    [string]$SqlPassword = "",
    
    [Parameter(Mandatory=$false)]
    [switch]$RollbackBackend = $true,
    
    [Parameter(Mandatory=$false)]
    [switch]$RollbackFrontend = $true,
    
    [Parameter(Mandatory=$false)]
    [switch]$RollbackDatabase = $false,
    
    [Parameter(Mandatory=$false)]
    [string]$SpecificBackendBackup = "",
    
    [Parameter(Mandatory=$false)]
    [string]$SpecificFrontendBackup = "",
    
    [Parameter(Mandatory=$false)]
    [string]$SpecificDatabaseBackup = "",
    
    [Parameter(Mandatory=$false)]
    [switch]$Force = $false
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
    $logFile = "C:\rollback-log.txt"
    Add-Content -Path $logFile -Value $logMessage
}

# Function to stop IIS application pool
function Stop-AppPool {
    param([string]$PoolName)
    
    try {
        Import-Module WebAdministration -ErrorAction Stop
        $pool = Get-Item "IIS:\AppPools\$PoolName" -ErrorAction SilentlyContinue
        if ($pool) {
            if ($pool.State -ne "Stopped") {
                Write-ColorOutput "  Stopping application pool: $PoolName" "Yellow"
                Stop-WebAppPool -Name $PoolName
                Start-Sleep -Seconds 3
                Write-ColorOutput "  ✓ Application pool stopped" "Green"
                Write-Log "Application pool stopped: $PoolName"
                return $true
            } else {
                Write-ColorOutput "  Application pool already stopped: $PoolName" "Gray"
                return $true
            }
        } else {
            Write-ColorOutput "  Application pool not found: $PoolName" "Yellow"
            return $false
        }
    } catch {
        Write-ColorOutput "  Warning: Could not stop application pool: $_" "Yellow"
        Write-Log "WARNING: Could not stop application pool $PoolName: $_"
        return $false
    }
}

# Function to start IIS application pool
function Start-AppPool {
    param([string]$PoolName)
    
    try {
        Import-Module WebAdministration -ErrorAction Stop
        $pool = Get-Item "IIS:\AppPools\$PoolName" -ErrorAction SilentlyContinue
        if ($pool) {
            if ($pool.State -ne "Started") {
                Write-ColorOutput "  Starting application pool: $PoolName" "Yellow"
                Start-WebAppPool -Name $PoolName
                Start-Sleep -Seconds 3
                Write-ColorOutput "  ✓ Application pool started" "Green"
                Write-Log "Application pool started: $PoolName"
                return $true
            } else {
                Write-ColorOutput "  Application pool already running: $PoolName" "Gray"
                return $true
            }
        } else {
            Write-ColorOutput "  Application pool not found: $PoolName" "Yellow"
            return $false
        }
    } catch {
        Write-ColorOutput "  Warning: Could not start application pool: $_" "Yellow"
        Write-Log "WARNING: Could not start application pool $PoolName: $_"
        return $false
    }
}

# Function to restore application files
function Restore-ApplicationFiles {
    param(
        [string]$BackupPath,
        [string]$DestinationPath,
        [string]$ComponentName
    )
    
    if (-not (Test-Path $BackupPath)) {
        Write-ColorOutput "  ✗ Backup path does not exist: $BackupPath" "Red"
        Write-Log "ERROR: Backup path does not exist: $BackupPath"
        return $false
    }
    
    if (-not (Test-Path $DestinationPath)) {
        Write-ColorOutput "  Creating destination directory: $DestinationPath" "Yellow"
        New-Item -ItemType Directory -Path $DestinationPath -Force | Out-Null
    }
    
    Write-ColorOutput "  Restoring $ComponentName files..." "Yellow"
    Write-ColorOutput "  From: $BackupPath" "Gray"
    Write-ColorOutput "  To: $DestinationPath" "Gray"
    Write-Log "Restoring $ComponentName from $BackupPath to $DestinationPath"
    
    try {
        # Clear destination directory
        Write-ColorOutput "  Clearing destination directory..." "Yellow"
        Get-ChildItem -Path $DestinationPath -Recurse | Remove-Item -Force -Recurse
        
        # Copy backup files to destination
        $startTime = Get-Date
        Copy-Item -Path "$BackupPath\*" -Destination $DestinationPath -Recurse -Force
        $endTime = Get-Date
        $duration = ($endTime - $startTime).TotalSeconds
        
        Write-ColorOutput "  ✓ Files restored in $([math]::Round($duration, 2)) seconds" "Green"
        Write-Log "Files restored successfully for $ComponentName (Duration: $duration seconds)"
        return $true
    } catch {
        Write-ColorOutput "  ✗ Restore failed: $_" "Red"
        Write-Log "ERROR: Restore failed for $ComponentName: $_"
        return $false
    }
}

# Function to restore database
function Restore-Database {
    param(
        [string]$BackupFilePath,
        [string]$ServerInstance,
        [string]$DatabaseName,
        [string]$SqlUsername,
        [string]$SqlPassword
    )
    
    if (-not (Test-Path $BackupFilePath)) {
        Write-ColorOutput "  ✗ Backup file does not exist: $BackupFilePath" "Red"
        Write-Log "ERROR: Backup file does not exist: $BackupFilePath"
        return $false
    }
    
    Write-ColorOutput "  Restoring database from: $BackupFilePath" "Yellow"
    Write-Log "Starting database restore from $BackupFilePath"
    
    # Build connection string
    if ($SqlUsername -and $SqlPassword) {
        $connectionString = "Server=$ServerInstance;Database=master;User Id=$SqlUsername;Password=$SqlPassword;TrustServerCertificate=True;"
    } else {
        $connectionString = "Server=$ServerInstance;Database=master;Integrated Security=True;TrustServerCertificate=True;"
    }
    
    try {
        # Set database to single user mode and restore
        $restoreQuery = @"
USE master;
ALTER DATABASE [$DatabaseName] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;

RESTORE DATABASE [$DatabaseName]
FROM DISK = N'$BackupFilePath'
WITH FILE = 1,
     NOUNLOAD,
     REPLACE,
     STATS = 10;

ALTER DATABASE [$DatabaseName] SET MULTI_USER;
"@

        Write-ColorOutput "  Setting database to single user mode..." "Yellow"
        Write-ColorOutput "  Restoring database (this may take several minutes)..." "Yellow"
        Write-Log "Executing database restore"
        
        $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
        $command = New-Object System.Data.SqlClient.SqlCommand($restoreQuery, $connection)
        $command.CommandTimeout = 1800 # 30 minutes timeout
        
        $connection.Open()
        $command.ExecuteNonQuery() | Out-Null
        $connection.Close()
        
        Write-ColorOutput "  ✓ Database restored successfully" "Green"
        Write-Log "Database restored successfully"
        return $true
    } catch {
        Write-ColorOutput "  ✗ Database restore failed: $_" "Red"
        Write-Log "ERROR: Database restore failed: $_"
        
        # Try to set database back to multi-user mode
        try {
            $fixQuery = "ALTER DATABASE [$DatabaseName] SET MULTI_USER;"
            $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
            $command = New-Object System.Data.SqlClient.SqlCommand($fixQuery, $connection)
            $connection.Open()
            $command.ExecuteNonQuery() | Out-Null
            $connection.Close()
        } catch {
            Write-ColorOutput "  Warning: Could not reset database to multi-user mode" "Yellow"
        }
        
        return $false
    }
}

# Function to select backup from list
function Select-Backup {
    param(
        [string]$BackupPath,
        [string]$Pattern,
        [string]$ComponentName
    )
    
    $backups = Get-ChildItem -Path $BackupPath -Filter $Pattern | Sort-Object LastWriteTime -Descending
    
    if ($backups.Count -eq 0) {
        Write-ColorOutput "  No backups found for $ComponentName" "Red"
        return $null
    }
    
    Write-ColorOutput "`nAvailable $ComponentName backups:" "Cyan"
    for ($i = 0; $i -lt $backups.Count; $i++) {
        $backup = $backups[$i]
        $date = Get-Date $backup.LastWriteTime -Format "yyyy-MM-dd HH:mm:ss"
        Write-ColorOutput "  [$($i+1)] $($backup.Name) - $date" "White"
    }
    
    $selection = Read-Host "`nSelect backup number (1-$($backups.Count)) or press Enter for latest"
    
    if ([string]::IsNullOrWhiteSpace($selection)) {
        return $backups[0].FullName
    }
    
    $index = [int]$selection - 1
    if ($index -ge 0 -and $index -lt $backups.Count) {
        return $backups[$index].FullName
    } else {
        Write-ColorOutput "Invalid selection. Using latest backup." "Yellow"
        return $backups[0].FullName
    }
}

Write-ColorOutput "`n=== Rollback Script ===" "Red"
Write-ColorOutput "This script will restore the application to a previous version`n" "Red"

# Confirmation prompt
if (-not $Force) {
    Write-ColorOutput "WARNING: This operation will:" "Yellow"
    if ($RollbackBackend) { Write-ColorOutput "  - Restore Backend API files" "Yellow" }
    if ($RollbackFrontend) { Write-ColorOutput "  - Restore Frontend files" "Yellow" }
    if ($RollbackDatabase) { Write-ColorOutput "  - Restore Database (THIS WILL OVERWRITE CURRENT DATA!)" "Red" }
    Write-ColorOutput ""
    
    $confirmation = Read-Host "Are you sure you want to proceed? (yes/no)"
    if ($confirmation -ne "yes") {
        Write-ColorOutput "Rollback cancelled by user" "Yellow"
        exit 0
    }
}

Write-Log "=== Rollback process started ==="

try {
    $rollbackResults = @()
    
    # Rollback Backend
    if ($RollbackBackend) {
        Write-ColorOutput "`n=== Rolling back Backend API ===" "Cyan"
        
        # Select backup
        if ($SpecificBackendBackup) {
            $backendBackup = $SpecificBackendBackup
        } else {
            $backendBackup = Select-Backup -BackupPath $ApplicationBackupPath -Pattern "backend_*" -ComponentName "Backend"
        }
        
        if ($backendBackup) {
            Write-ColorOutput "Selected backup: $backendBackup`n" "White"
            
            # Stop app pool
            Stop-AppPool -PoolName "SporSalonuAPIPool"
            
            # Restore files
            $success = Restore-ApplicationFiles -BackupPath $backendBackup -DestinationPath $BackendPath -ComponentName "Backend API"
            
            # Start app pool
            Start-AppPool -PoolName "SporSalonuAPIPool"
            
            $rollbackResults += @{
                Component = "Backend API"
                Success = $success
            }
        } else {
            $rollbackResults += @{
                Component = "Backend API"
                Success = $false
            }
        }
    }
    
    # Rollback Frontend
    if ($RollbackFrontend) {
        Write-ColorOutput "`n=== Rolling back Frontend ===" "Cyan"
        
        # Select backup
        if ($SpecificFrontendBackup) {
            $frontendBackup = $SpecificFrontendBackup
        } else {
            $frontendBackup = Select-Backup -BackupPath $ApplicationBackupPath -Pattern "frontend_*" -ComponentName "Frontend"
        }
        
        if ($frontendBackup) {
            Write-ColorOutput "Selected backup: $frontendBackup`n" "White"
            
            # Stop app pool
            Stop-AppPool -PoolName "SporSalonuFrontendPool"
            
            # Restore files
            $success = Restore-ApplicationFiles -BackupPath $frontendBackup -DestinationPath $FrontendPath -ComponentName "Frontend"
            
            # Start app pool
            Start-AppPool -PoolName "SporSalonuFrontendPool"
            
            $rollbackResults += @{
                Component = "Frontend"
                Success = $success
            }
        } else {
            $rollbackResults += @{
                Component = "Frontend"
                Success = $false
            }
        }
    }
    
    # Rollback Database
    if ($RollbackDatabase) {
        Write-ColorOutput "`n=== Rolling back Database ===" "Red"
        Write-ColorOutput "WARNING: This will overwrite all current database data!`n" "Red"
        
        # Select backup
        if ($SpecificDatabaseBackup) {
            $databaseBackup = $SpecificDatabaseBackup
        } else {
            $databaseBackup = Select-Backup -BackupPath $DatabaseBackupPath -Pattern "*.bak" -ComponentName "Database"
        }
        
        if ($databaseBackup) {
            Write-ColorOutput "Selected backup: $databaseBackup`n" "White"
            
            # Stop app pools to close database connections
            Stop-AppPool -PoolName "SporSalonuAPIPool"
            Start-Sleep -Seconds 5
            
            # Restore database
            $success = Restore-Database -BackupFilePath $databaseBackup -ServerInstance $ServerInstance -DatabaseName $DatabaseName -SqlUsername $SqlUsername -SqlPassword $SqlPassword
            
            # Start app pool
            Start-AppPool -PoolName "SporSalonuAPIPool"
            
            $rollbackResults += @{
                Component = "Database"
                Success = $success
            }
        } else {
            $rollbackResults += @{
                Component = "Database"
                Success = $false
            }
        }
    }
    
    # Display rollback summary
    Write-ColorOutput "`n=== Rollback Summary ===" "Cyan"
    
    $successCount = ($rollbackResults | Where-Object { $_.Success }).Count
    $totalCount = $rollbackResults.Count
    
    foreach ($result in $rollbackResults) {
        if ($result.Success) {
            Write-ColorOutput "✓ $($result.Component): Rolled back successfully" "Green"
        } else {
            Write-ColorOutput "✗ $($result.Component): Rollback failed" "Red"
        }
    }
    
    Write-Log "Rollback process completed. Success: $successCount/$totalCount"
    
    if ($successCount -eq $totalCount) {
        Write-ColorOutput "`n✓ Rollback completed successfully!" "Green"
        Write-ColorOutput "Please verify the application is working correctly." "Yellow"
        exit 0
    } elseif ($successCount -gt 0) {
        Write-ColorOutput "`n⚠ Rollback completed with some failures" "Yellow"
        Write-ColorOutput "Please check the logs and verify the application status." "Yellow"
        exit 1
    } else {
        Write-ColorOutput "`n✗ Rollback failed!" "Red"
        Write-ColorOutput "Please check the logs and contact support if needed." "Red"
        exit 1
    }

} catch {
    Write-ColorOutput "`n✗ Unexpected error occurred: $_" "Red"
    Write-Log "ERROR: Unexpected error: $_"
    
    # Try to restart app pools
    Start-AppPool -PoolName "SporSalonuAPIPool"
    Start-AppPool -PoolName "SporSalonuFrontendPool"
    
    exit 1
}
