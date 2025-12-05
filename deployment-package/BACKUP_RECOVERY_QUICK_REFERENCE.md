# Backup & Recovery - Quick Reference

## Quick Commands

### Backup

```powershell
# Database backup
.\database\scripts\backup-database.ps1

# Application files backup
.\scripts\backup-application.ps1

# Both (recommended before deployment)
.\database\scripts\backup-database.ps1
.\scripts\backup-application.ps1
```

### Rollback

```powershell
# Interactive rollback (safest)
.\scripts\rollback.ps1

# Backend only
.\scripts\rollback.ps1 -RollbackFrontend:$false -RollbackDatabase:$false

# Frontend only
.\scripts\rollback.ps1 -RollbackBackend:$false -RollbackDatabase:$false

# With database (⚠️ DATA LOSS!)
.\scripts\rollback.ps1 -RollbackDatabase
```

## Default Locations

- **Database Backups:** `C:\DatabaseBackups\`
- **Application Backups:** `C:\ApplicationBackups\`
- **Logs:** 
  - `C:\DatabaseBackups\backup-log.txt`
  - `C:\ApplicationBackups\backup-log.txt`
  - `C:\rollback-log.txt`

## Backup Naming

- **Database:** `SporSalonuRandevuDB_20251128_143022.bak`
- **Backend:** `backend_20251128_143022/`
- **Frontend:** `frontend_20251128_143022/`

## Retention

- **Default:** 30 days
- **Automatic:** Old backups deleted automatically
- **Configurable:** Use `-RetentionDays` parameter

## Emergency Rollback

```powershell
# Quick rollback without prompts
.\scripts\rollback.ps1 -Force

# Rollback to specific backup
.\scripts\rollback.ps1 `
    -SpecificBackendBackup "C:\ApplicationBackups\backend_20251128_143022" `
    -SpecificFrontendBackup "C:\ApplicationBackups\frontend_20251128_143022" `
    -Force
```

## Scheduled Backup (Task Scheduler)

```powershell
# Daily database backup at 2 AM
$action = New-ScheduledTaskAction -Execute "PowerShell.exe" `
    -Argument "-File C:\deployment-package\database\scripts\backup-database.ps1"
$trigger = New-ScheduledTaskTrigger -Daily -At 2am
Register-ScheduledTask -TaskName "SporSalonu-DatabaseBackup" `
    -Action $action -Trigger $trigger -RunLevel Highest
```

## Verification

```powershell
# Check latest backups
Get-ChildItem C:\DatabaseBackups\*.bak | Sort-Object LastWriteTime -Descending | Select-Object -First 5
Get-ChildItem C:\ApplicationBackups\ -Directory | Sort-Object LastWriteTime -Descending | Select-Object -First 5

# Check backup sizes
Get-ChildItem C:\DatabaseBackups\*.bak | Measure-Object -Property Length -Sum
Get-ChildItem C:\ApplicationBackups\ -Directory | Measure-Object -Property Length -Sum
```

## Troubleshooting

### "Cannot open backup device"
→ Check backup path exists and has write permissions

### "Access denied"
→ Run PowerShell as Administrator

### "Database in use"
→ Stop application pools before database rollback

### "Files locked"
→ Ensure application pools are stopped

## Recovery Time

- **Application Files:** 2-5 minutes
- **Database:** 5-15 minutes
- **Complete Rollback:** 10-20 minutes

## For More Details

See: `backup-recovery/README.md`
