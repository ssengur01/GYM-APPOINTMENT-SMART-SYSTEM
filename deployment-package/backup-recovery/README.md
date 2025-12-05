# Backup and Recovery Scripts

This directory contains scripts for backing up and restoring the Spor Salonu Randevu Sistemi application.

## Overview

The backup and recovery system consists of three main scripts:

1. **backup-database.ps1** - Database backup with retention policy
2. **backup-application.ps1** - Application files backup with versioning
3. **rollback.ps1** - Complete rollback to previous version

## Scripts

### 1. Database Backup Script

**Location:** `database/scripts/backup-database.ps1`

**Purpose:** Creates SQL Server database backups with timestamp and automatic retention policy.

**Usage:**

```powershell
# Basic usage (Windows Authentication)
.\database\scripts\backup-database.ps1

# With custom parameters
.\database\scripts\backup-database.ps1 `
    -ServerInstance "45.13.190.241" `
    -DatabaseName "SporSalonuRandevuDB" `
    -BackupPath "C:\DatabaseBackups" `
    -RetentionDays 30

# With SQL Authentication
.\database\scripts\backup-database.ps1 `
    -ServerInstance "45.13.190.241" `
    -DatabaseName "SporSalonuRandevuDB" `
    -SqlUsername "sporsalonu_app" `
    -SqlPassword "YourPassword"
```

**Parameters:**
- `ServerInstance` - SQL Server instance (default: localhost)
- `DatabaseName` - Database name (default: SporSalonuRandevuDB)
- `BackupPath` - Backup directory (default: C:\DatabaseBackups)
- `RetentionDays` - Days to keep backups (default: 30)
- `SqlUsername` - SQL username (optional, uses Windows auth if not provided)
- `SqlPassword` - SQL password (optional)

**Features:**
- Automatic timestamp-based file naming
- Compression enabled for smaller backup files
- Retention policy automatically deletes old backups
- Connection testing before backup
- Detailed logging to backup-log.txt
- Backup verification and size reporting

**Backup File Format:**
```
SporSalonuRandevuDB_20251128_143022.bak
```

### 2. Application Files Backup Script

**Location:** `scripts/backup-application.ps1`

**Purpose:** Backs up application files (Backend API and Frontend) before deployment.

**Usage:**

```powershell
# Backup both backend and frontend
.\scripts\backup-application.ps1

# Backup only backend
.\scripts\backup-application.ps1 -BackupFrontend:$false

# Backup only frontend
.\scripts\backup-application.ps1 -BackupBackend:$false

# With custom paths
.\scripts\backup-application.ps1 `
    -BackendPath "C:\inetpub\api\sporsalonu-api" `
    -FrontendPath "C:\inetpub\wwwroot\sporsalonu-frontend" `
    -BackupRootPath "C:\ApplicationBackups" `
    -RetentionDays 30
```

**Parameters:**
- `BackendPath` - Backend deployment path (default: C:\inetpub\api\sporsalonu-api)
- `FrontendPath` - Frontend deployment path (default: C:\inetpub\wwwroot\sporsalonu-frontend)
- `BackupRootPath` - Backup root directory (default: C:\ApplicationBackups)
- `BackupBackend` - Backup backend (default: true)
- `BackupFrontend` - Backup frontend (default: true)
- `RetentionDays` - Days to keep backups (default: 30)

**Features:**
- Separate versioning for backend and frontend
- Timestamp-based folder naming
- Automatic retention policy
- Backup size calculation and reporting
- Detailed logging to backup-log.txt
- Handles missing source directories gracefully

**Backup Folder Format:**
```
C:\ApplicationBackups\
├── backend_20251128_143022\
│   └── [all backend files]
├── frontend_20251128_143022\
│   └── [all frontend files]
└── backup-log.txt
```

### 3. Rollback Script

**Location:** `scripts/rollback.ps1`

**Purpose:** Restores the application to a previous version by restoring database and/or application files.

**Usage:**

```powershell
# Interactive rollback (prompts for backup selection)
.\scripts\rollback.ps1

# Rollback only backend
.\scripts\rollback.ps1 -RollbackFrontend:$false -RollbackDatabase:$false

# Rollback only frontend
.\scripts\rollback.ps1 -RollbackBackend:$false -RollbackDatabase:$false

# Rollback with database (WARNING: overwrites data!)
.\scripts\rollback.ps1 -RollbackDatabase

# Rollback with specific backups
.\scripts\rollback.ps1 `
    -SpecificBackendBackup "C:\ApplicationBackups\backend_20251128_143022" `
    -SpecificFrontendBackup "C:\ApplicationBackups\frontend_20251128_143022"

# Force rollback without confirmation
.\scripts\rollback.ps1 -Force
```

**Parameters:**
- `BackendPath` - Backend deployment path
- `FrontendPath` - Frontend deployment path
- `ApplicationBackupPath` - Application backups location
- `DatabaseBackupPath` - Database backups location
- `ServerInstance` - SQL Server instance
- `DatabaseName` - Database name
- `SqlUsername` - SQL username (optional)
- `SqlPassword` - SQL password (optional)
- `RollbackBackend` - Rollback backend (default: true)
- `RollbackFrontend` - Rollback frontend (default: true)
- `RollbackDatabase` - Rollback database (default: false)
- `SpecificBackendBackup` - Specific backend backup path
- `SpecificFrontendBackup` - Specific frontend backup path
- `SpecificDatabaseBackup` - Specific database backup file
- `Force` - Skip confirmation prompt

**Features:**
- Interactive backup selection
- Automatic IIS application pool management
- Database single-user mode handling
- Confirmation prompts for safety
- Detailed logging to rollback-log.txt
- Graceful error handling and recovery

**Rollback Process:**
1. Displays available backups
2. Prompts for backup selection (or uses latest)
3. Stops IIS application pools
4. Restores files/database
5. Starts IIS application pools
6. Displays summary

## Best Practices

### Backup Strategy

1. **Pre-Deployment Backup**
   ```powershell
   # Always backup before deployment
   .\scripts\backup-application.ps1
   .\database\scripts\backup-database.ps1
   ```

2. **Scheduled Backups**
   - Set up Windows Task Scheduler for daily database backups
   - Keep application backups before each deployment
   - Monitor backup disk space

3. **Retention Policy**
   - Default: 30 days
   - Adjust based on compliance requirements
   - Consider archiving important backups

### Rollback Strategy

1. **Test Rollback Process**
   - Test rollback in staging environment first
   - Verify application functionality after rollback
   - Document rollback procedures

2. **Database Rollback Considerations**
   - Database rollback overwrites ALL current data
   - Only use database rollback for critical issues
   - Consider data loss implications
   - Notify users before database rollback

3. **Partial Rollback**
   - You can rollback only backend or frontend
   - Database rollback is optional and separate
   - Test each component after rollback

## Automation

### Windows Task Scheduler

**Daily Database Backup:**

```powershell
# Create scheduled task for daily backup at 2 AM
$action = New-ScheduledTaskAction -Execute "PowerShell.exe" `
    -Argument "-File C:\deployment-package\database\scripts\backup-database.ps1"

$trigger = New-ScheduledTaskTrigger -Daily -At 2am

Register-ScheduledTask -TaskName "SporSalonu-DatabaseBackup" `
    -Action $action -Trigger $trigger -RunLevel Highest
```

### Pre-Deployment Script

Add to deployment script:

```powershell
# Backup before deployment
Write-Host "Creating pre-deployment backup..."
.\scripts\backup-application.ps1
.\database\scripts\backup-database.ps1

# Continue with deployment...
```

## Troubleshooting

### Database Backup Issues

**Problem:** "Cannot open backup device"
- **Solution:** Check backup path exists and has write permissions

**Problem:** "Database backup failed"
- **Solution:** Verify SQL Server service is running and connection string is correct

### Application Backup Issues

**Problem:** "Access denied" errors
- **Solution:** Run PowerShell as Administrator

**Problem:** "Source path does not exist"
- **Solution:** Verify application paths are correct

### Rollback Issues

**Problem:** "Cannot set database to single user mode"
- **Solution:** Close all database connections, stop application pools

**Problem:** "Application pool won't start"
- **Solution:** Check IIS logs, verify file permissions

**Problem:** "Files locked during restore"
- **Solution:** Ensure application pools are stopped

## Monitoring

### Backup Verification

```powershell
# Check latest backups
Get-ChildItem C:\DatabaseBackups\*.bak | Sort-Object LastWriteTime -Descending | Select-Object -First 5
Get-ChildItem C:\ApplicationBackups\ -Directory | Sort-Object LastWriteTime -Descending | Select-Object -First 5

# Check backup sizes
Get-ChildItem C:\DatabaseBackups\*.bak | Measure-Object -Property Length -Sum
```

### Log Files

- Database backup log: `C:\DatabaseBackups\backup-log.txt`
- Application backup log: `C:\ApplicationBackups\backup-log.txt`
- Rollback log: `C:\rollback-log.txt`

## Recovery Time Objectives

- **Application Files Restore:** 2-5 minutes
- **Database Restore:** 5-15 minutes (depends on database size)
- **Complete Rollback:** 10-20 minutes

## Support

For issues or questions:
1. Check log files for detailed error messages
2. Verify all prerequisites are installed
3. Ensure proper permissions
4. Review troubleshooting section
5. Contact system administrator

## Related Documentation

- [Deployment Guide](../README.md)
- [Database Scripts](../database/README.md)
- [Troubleshooting Guide](../docs/TROUBLESHOOTING.md)
