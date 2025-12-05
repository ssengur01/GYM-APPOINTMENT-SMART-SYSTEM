# Application Files Backup Script
# This script backs up application files before deployment with timestamp versioning

param(
    [Parameter(Mandatory=$false)]
    [string]$BackendPath = "C:\inetpub\api\sporsalonu-api",
    
    [Parameter(Mandatory=$false)]
    [string]$FrontendPath = "C:\inetpub\wwwroot\sporsalonu-frontend",
    
    [Parameter(Mandatory=$false)]
    [string]$BackupRootPath = "C:\ApplicationBackups",
    
    [Parameter(Mandatory=$false)]
    [switch]$BackupBackend = $true,
    
    [Parameter(Mandatory=$false)]
    [switch]$BackupFrontend = $true,
    
    [Parameter(Mandatory=$false)]
    [int]$RetentionDays = 30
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
    $logFile = Join-Path $BackupRootPath "backup-log.txt"
    if (Test-Path $BackupRootPath) {
        Add-Content -Path $logFile -Value $logMessage
    }
}

# Function to backup a directory
function Backup-Directory {
    param(
        [string]$SourcePath,
        [string]$BackupBasePath,
        [string]$ComponentName
    )
    
    if (-not (Test-Path $SourcePath)) {
        Write-ColorOutput "  ⚠ Source path does not exist: $SourcePath" "Yellow"
        Write-Log "WARNING: Source path does not exist: $SourcePath"
        return $null
    }
    
    # Create timestamp for this backup
    $timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
    $backupFolderName = "${ComponentName}_${timestamp}"
    $backupPath = Join-Path $BackupBasePath $backupFolderName
    
    Write-ColorOutput "  Backing up: $SourcePath" "Yellow"
    Write-ColorOutput "  Destination: $backupPath" "Gray"
    Write-Log "Starting backup of $ComponentName from $SourcePath to $backupPath"
    
    try {
        # Create backup directory
        New-Item -ItemType Directory -Path $backupPath -Force | Out-Null
        
        # Copy all files and folders
        $startTime = Get-Date
        Copy-Item -Path "$SourcePath\*" -Destination $backupPath -Recurse -Force
        $endTime = Get-Date
        $duration = ($endTime - $startTime).TotalSeconds
        
        # Calculate backup size
        $backupSize = (Get-ChildItem -Path $backupPath -Recurse | Measure-Object -Property Length -Sum).Sum
        $backupSizeMB = [math]::Round($backupSize / 1MB, 2)
        
        Write-ColorOutput "  ✓ Backup completed in $([math]::Round($duration, 2)) seconds" "Green"
        Write-ColorOutput "  ✓ Backup size: $backupSizeMB MB" "Green"
        Write-Log "Backup completed successfully: $backupPath (Size: $backupSizeMB MB, Duration: $duration seconds)"
        
        return $backupPath
    } catch {
        Write-ColorOutput "  ✗ Backup failed: $_" "Red"
        Write-Log "ERROR: Backup failed for $ComponentName: $_"
        return $null
    }
}

# Function to clean old backups
function Remove-OldBackups {
    param(
        [string]$BackupPath,
        [string]$ComponentName,
        [int]$RetentionDays
    )
    
    if (-not (Test-Path $BackupPath)) {
        return
    }
    
    Write-ColorOutput "`n  Cleaning old $ComponentName backups (retention: $RetentionDays days)..." "Yellow"
    Write-Log "Cleaning old backups for $ComponentName (retention: $RetentionDays days)"
    
    $cutoffDate = (Get-Date).AddDays(-$RetentionDays)
    $oldBackups = Get-ChildItem -Path $BackupPath -Directory | Where-Object { 
        $_.Name -like "${ComponentName}_*" -and $_.LastWriteTime -lt $cutoffDate 
    }
    
    if ($oldBackups.Count -gt 0) {
        Write-ColorOutput "  Found $($oldBackups.Count) old backup(s) to delete:" "Yellow"
        foreach ($oldBackup in $oldBackups) {
            try {
                $backupDate = Get-Date $oldBackup.LastWriteTime -Format 'yyyy-MM-dd HH:mm'
                Write-ColorOutput "    Deleting: $($oldBackup.Name) ($backupDate)" "Gray"
                Write-Log "Deleting old backup: $($oldBackup.Name)"
                Remove-Item $oldBackup.FullName -Recurse -Force
            } catch {
                Write-ColorOutput "    Warning: Could not delete $($oldBackup.Name): $_" "Yellow"
                Write-Log "WARNING: Could not delete $($oldBackup.Name): $_"
            }
        }
        Write-ColorOutput "  ✓ Old backups cleaned up" "Green"
    } else {
        Write-ColorOutput "  No old backups to delete" "Gray"
        Write-Log "No old backups found for cleanup"
    }
}

Write-ColorOutput "`n=== Application Files Backup Script ===" "Cyan"
Write-ColorOutput "Starting application backup process...`n" "Cyan"

try {
    # Create main backup directory if it doesn't exist
    if (-not (Test-Path $BackupRootPath)) {
        Write-Log "Creating backup root directory: $BackupRootPath"
        New-Item -ItemType Directory -Path $BackupRootPath -Force | Out-Null
        Write-ColorOutput "✓ Backup root directory created: $BackupRootPath`n" "Green"
    } else {
        Write-Log "Backup root directory exists: $BackupRootPath"
    }

    $backupResults = @()
    $totalBackupSize = 0

    # Backup Backend API
    if ($BackupBackend) {
        Write-ColorOutput "=== Backing up Backend API ===" "Cyan"
        $backendBackupPath = Backup-Directory -SourcePath $BackendPath -BackupBasePath $BackupRootPath -ComponentName "backend"
        if ($backendBackupPath) {
            $backupResults += @{
                Component = "Backend API"
                Path = $backendBackupPath
                Success = $true
            }
            
            # Calculate size
            $size = (Get-ChildItem -Path $backendBackupPath -Recurse | Measure-Object -Property Length -Sum).Sum
            $totalBackupSize += $size
            
            # Clean old backups
            Remove-OldBackups -BackupPath $BackupRootPath -ComponentName "backend" -RetentionDays $RetentionDays
        } else {
            $backupResults += @{
                Component = "Backend API"
                Path = $null
                Success = $false
            }
        }
        Write-ColorOutput ""
    }

    # Backup Frontend
    if ($BackupFrontend) {
        Write-ColorOutput "=== Backing up Frontend ===" "Cyan"
        $frontendBackupPath = Backup-Directory -SourcePath $FrontendPath -BackupBasePath $BackupRootPath -ComponentName "frontend"
        if ($frontendBackupPath) {
            $backupResults += @{
                Component = "Frontend"
                Path = $frontendBackupPath
                Success = $true
            }
            
            # Calculate size
            $size = (Get-ChildItem -Path $frontendBackupPath -Recurse | Measure-Object -Property Length -Sum).Sum
            $totalBackupSize += $size
            
            # Clean old backups
            Remove-OldBackups -BackupPath $BackupRootPath -ComponentName "frontend" -RetentionDays $RetentionDays
        } else {
            $backupResults += @{
                Component = "Frontend"
                Path = $null
                Success = $false
            }
        }
        Write-ColorOutput ""
    }

    # Display backup summary
    Write-ColorOutput "=== Backup Summary ===" "Cyan"
    
    $successCount = ($backupResults | Where-Object { $_.Success }).Count
    $totalCount = $backupResults.Count
    
    foreach ($result in $backupResults) {
        if ($result.Success) {
            Write-ColorOutput "✓ $($result.Component): Backed up successfully" "Green"
            Write-ColorOutput "  Location: $($result.Path)" "Gray"
        } else {
            Write-ColorOutput "✗ $($result.Component): Backup failed or skipped" "Red"
        }
    }
    
    $totalSizeMB = [math]::Round($totalBackupSize / 1MB, 2)
    Write-ColorOutput "`nTotal backup size: $totalSizeMB MB" "White"
    Write-ColorOutput "Backup location: $BackupRootPath" "White"
    Write-ColorOutput "Retention policy: $RetentionDays days" "White"
    
    # List all current backups
    $allBackups = Get-ChildItem -Path $BackupRootPath -Directory | Sort-Object LastWriteTime -Descending
    Write-ColorOutput "`nTotal backup versions: $($allBackups.Count)" "White"
    
    Write-Log "Backup process completed. Success: $successCount/$totalCount"
    
    if ($successCount -eq $totalCount) {
        Write-ColorOutput "`n✓ All backups completed successfully!" "Green"
        exit 0
    } elseif ($successCount -gt 0) {
        Write-ColorOutput "`n⚠ Some backups completed with warnings" "Yellow"
        exit 0
    } else {
        Write-ColorOutput "`n✗ All backups failed!" "Red"
        exit 1
    }

} catch {
    Write-ColorOutput "`n✗ Unexpected error occurred: $_" "Red"
    Write-Log "ERROR: Unexpected error: $_"
    exit 1
}
