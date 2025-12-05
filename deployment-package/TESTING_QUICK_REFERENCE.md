# Deployment Testing Quick Reference

Quick commands and checklists for testing deployment in staging/test environment.

## Quick Start

```powershell
# Run as Administrator
cd deployment-package\scripts

# Run automated test suite
.\test-deployment.ps1 -TestEnvironment "staging"
```

## Essential Test Commands

### 1. Verify Prerequisites
```powershell
.\prerequisites\verify-prerequisites.ps1
```

### 2. Pre-Deployment Validation
```powershell
.\scripts\pre-deployment-validation.ps1 -ApiPort 5000 -FrontendPort 80
```

### 3. Full Deployment
```powershell
.\deploy-all.ps1 -ApiUrl "http://localhost:5000"
```

### 4. Post-Deployment Validation
```powershell
.\scripts\post-deployment-validation.ps1 -ApiUrl "http://localhost:5000" -FrontendUrl "http://localhost"
```

### 5. Test Rollback
```powershell
.\scripts\rollback.ps1 -RollbackBackend -RollbackFrontend -Force
```

## Quick Smoke Tests

### Test API Health
```powershell
Invoke-WebRequest -Uri "http://localhost:5000/health"
# Expected: 200 OK
```

### Test Frontend
```powershell
Invoke-WebRequest -Uri "http://localhost"
# Expected: 200 OK with HTML content
```

### Test Database Connection
```powershell
.\database\scripts\test-connection.ps1
# Expected: Connection successful
```

## Test Scenarios Checklist

### ☐ Scenario 1: Fresh Installation
```powershell
# 1. Verify prerequisites
.\prerequisites\verify-prerequisites.ps1

# 2. Deploy
.\deploy-all.ps1 -ApiUrl "http://localhost:5000"

# 3. Validate
.\scripts\post-deployment-validation.ps1 -ApiUrl "http://localhost:5000"
```

### ☐ Scenario 2: Update Deployment
```powershell
# 1. Deploy initial version
.\deploy-all.ps1 -ApiUrl "http://localhost:5000"

# 2. Verify backup created
Get-ChildItem C:\ApplicationBackups

# 3. Deploy update
.\deploy-all.ps1 -ApiUrl "http://localhost:5000"

# 4. Validate
.\scripts\post-deployment-validation.ps1 -ApiUrl "http://localhost:5000"
```

### ☐ Scenario 3: Rollback Test
```powershell
# 1. Deploy
.\deploy-all.ps1 -ApiUrl "http://localhost:5000"

# 2. Rollback
.\scripts\rollback.ps1 -RollbackBackend -RollbackFrontend -Force

# 3. Validate
.\scripts\post-deployment-validation.ps1 -ApiUrl "http://localhost:5000"
```

## Manual Test Checklist

### Frontend Tests
- [ ] Homepage loads (http://localhost)
- [ ] Login works
- [ ] Navigation works
- [ ] Create appointment works
- [ ] No console errors

### Backend Tests
- [ ] Health endpoint responds (http://localhost:5000/health)
- [ ] API endpoints accessible
- [ ] Authentication works
- [ ] Database operations work
- [ ] No errors in logs

### Infrastructure Tests
- [ ] IIS sites running
- [ ] Application pools running
- [ ] Database accessible
- [ ] Logs being written
- [ ] Backups created

## Common Issues & Quick Fixes

### Issue: Execution Policy Error
```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

### Issue: IIS Site Won't Start
```powershell
# Check app pool
Get-WebAppPoolState -Name "SporSalonuAPIPool"

# Restart app pool
Restart-WebAppPool -Name "SporSalonuAPIPool"

# Check logs
Get-Content "C:\inetpub\api\sporsalonu-api\logs\*.log" -Tail 50
```

### Issue: Database Connection Failed
```powershell
# Test connection
.\database\scripts\test-connection.ps1

# Check SQL Server service
Get-Service MSSQLSERVER

# Start SQL Server if stopped
Start-Service MSSQLSERVER
```

### Issue: Frontend Blank Page
```powershell
# Check IIS site
Get-Website -Name "SporSalonuFrontend"

# Restart site
Restart-WebAppPool -Name "SporSalonuFrontendPool"

# Check browser console for errors
```

## Log Locations

```powershell
# API Logs
Get-Content "C:\inetpub\api\sporsalonu-api\logs\*.log" -Tail 50

# IIS Logs
Get-Content "C:\inetpub\logs\LogFiles\W3SVC*\*.log" -Tail 50

# Event Viewer
Get-EventLog -LogName Application -Newest 50 | Where-Object {$_.Source -like "*IIS*"}
```

## Performance Quick Checks

### API Response Time
```powershell
Measure-Command { Invoke-WebRequest -Uri "http://localhost:5000/health" }
# Expected: < 500ms
```

### Frontend Load Time
```powershell
Measure-Command { Invoke-WebRequest -Uri "http://localhost" }
# Expected: < 3 seconds
```

### Database Query Performance
```sql
-- Run in SQL Server Management Studio
SET STATISTICS TIME ON;
SELECT TOP 100 * FROM Appointments;
-- Check execution time
```

## Test Results Export

```powershell
# Automated test results are saved to:
# test-deployment-results-[timestamp].json

# View latest results
Get-ChildItem "test-deployment-results-*.json" | Sort-Object LastWriteTime -Descending | Select-Object -First 1 | Get-Content | ConvertFrom-Json
```

## Emergency Rollback

If something goes wrong during testing:

```powershell
# Quick rollback (uses latest backup)
.\scripts\rollback.ps1 -RollbackBackend -RollbackFrontend -Force

# Verify application restored
.\scripts\post-deployment-validation.ps1 -ApiUrl "http://localhost:5000"
```

## Test Sign-off Checklist

Before approving for production:

- [ ] All automated tests passed
- [ ] All manual smoke tests passed
- [ ] Rollback tested and works
- [ ] Performance acceptable
- [ ] No errors in logs
- [ ] Documentation reviewed
- [ ] Issues documented
- [ ] Team notified

## Production Deployment Readiness

Once testing is complete:

```powershell
# 1. Document test results
# 2. Review all issues
# 3. Update production config
# 4. Schedule deployment window
# 5. Prepare rollback plan
# 6. Notify stakeholders
```

## Support Contacts

- **Technical Issues**: [Contact]
- **Database Issues**: [Contact]
- **Infrastructure Issues**: [Contact]
- **Emergency**: [Contact]

## Additional Resources

- Full Testing Guide: [TESTING_GUIDE.md](TESTING_GUIDE.md)
- Deployment Guide: [DEPLOYMENT_GUIDE.md](DEPLOYMENT_GUIDE.md)
- Troubleshooting: [docs/TROUBLESHOOTING.md](docs/TROUBLESHOOTING.md)
- Rollback Procedures: [ROLLBACK_PROCEDURES.md](ROLLBACK_PROCEDURES.md)
