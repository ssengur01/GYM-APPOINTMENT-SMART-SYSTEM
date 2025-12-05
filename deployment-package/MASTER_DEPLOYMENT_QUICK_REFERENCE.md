# Master Deployment - Quick Reference Guide

## Quick Start

### Full Deployment (Recommended)
```powershell
# Run as Administrator
cd deployment-package
.\deploy-all.ps1 -ApiUrl "http://your-server-ip:5000"
```

### Validation Only

**Pre-Deployment Check:**
```powershell
cd deployment-package\scripts
.\pre-deployment-validation.ps1
```

**Post-Deployment Check:**
```powershell
cd deployment-package\scripts
.\post-deployment-validation.ps1 -ApiUrl "http://localhost:5000"
```

## Deployment Workflow

```
┌─────────────────────────────────────┐
│  Step 0: Pre-Deployment Validation  │
│  - Prerequisites check              │
│  - Port availability                │
│  - Permissions check                │
│  - Configuration validation         │
└──────────────┬──────────────────────┘
               ↓
┌─────────────────────────────────────┐
│  Step 1: Pre-Deployment Backup      │
│  - Database backup                  │
│  - Application files backup         │
└──────────────┬──────────────────────┘
               ↓
┌─────────────────────────────────────┐
│  Step 2: Database Migration         │
│  - Run EF Core migrations           │
└──────────────┬──────────────────────┘
               ↓
┌─────────────────────────────────────┐
│  Step 3: Backend Deployment         │
│  - Build API                        │
│  - Deploy to IIS                    │
└──────────────┬──────────────────────┘
               ↓
┌─────────────────────────────────────┐
│  Step 4: Frontend Deployment        │
│  - Build React app                  │
│  - Deploy to IIS                    │
└──────────────┬──────────────────────┘
               ↓
┌─────────────────────────────────────┐
│  Step 5: Post-Deployment Validation │
│  - Health check                     │
│  - API smoke tests                  │
│  - Frontend accessibility           │
│  - Performance check                │
└─────────────────────────────────────┘
```

## Command Options

### deploy-all.ps1 Parameters

| Parameter | Description | Default |
|-----------|-------------|---------|
| `-ApiUrl` | API URL for validation | `http://localhost:5000` |
| `-SkipBackup` | Skip pre-deployment backup | `false` |
| `-SkipDatabase` | Skip database migration | `false` |
| `-SkipBackend` | Skip backend deployment | `false` |
| `-SkipFrontend` | Skip frontend deployment | `false` |
| `-SkipPrerequisites` | Skip prerequisite check | `false` |

### Examples

**Deploy only backend:**
```powershell
.\deploy-all.ps1 -SkipFrontend -SkipDatabase
```

**Deploy without backup (not recommended):**
```powershell
.\deploy-all.ps1 -SkipBackup
```

**Deploy to specific API URL:**
```powershell
.\deploy-all.ps1 -ApiUrl "http://45.13.190.241:5000"
```

## Pre-Deployment Checklist

- [ ] Running PowerShell as Administrator
- [ ] IIS installed and running
- [ ] .NET 10.0 Runtime installed
- [ ] SQL Server accessible
- [ ] Configuration files updated (no placeholders)
- [ ] Ports 80 and 5000 available
- [ ] Sufficient disk space (5+ GB)
- [ ] Source code built successfully

## Post-Deployment Checklist

- [ ] Health endpoint responds: `http://localhost:5000/health`
- [ ] Frontend accessible: `http://localhost`
- [ ] Can login to application
- [ ] Database queries working
- [ ] No errors in logs
- [ ] Response time < 500ms

## Validation Scripts

### Pre-Deployment Validation
**Location:** `scripts/pre-deployment-validation.ps1`

**Checks:**
- IIS installation and status
- .NET Runtime and ASP.NET Core
- ASP.NET Core Module V2
- URL Rewrite Module
- Port availability (80, 5000)
- Administrator privileges
- Write permissions
- Configuration validation
- Disk space

**Exit Codes:**
- `0` = All checks passed
- `1` = One or more checks failed

### Post-Deployment Validation
**Location:** `scripts/post-deployment-validation.ps1`

**Checks:**
- Health check endpoint
- API smoke tests
- Frontend accessibility
- Database connectivity
- IIS application pools
- IIS sites status
- Log files
- Performance (response time)

**Exit Codes:**
- `0` = All checks passed
- `1` = One or more checks failed

## Troubleshooting

### Pre-Deployment Validation Failed

**IIS not installed:**
```powershell
cd prerequisites
.\install-prerequisites.ps1
```

**Configuration has placeholders:**
```powershell
cd backend\scripts
.\generate-secure-keys.ps1
# Update backend\config\appsettings.Production.json.template
```

**Port in use:**
```powershell
# Stop existing IIS sites
Stop-Website -Name "SporSalonuAPI"
Stop-Website -Name "SporSalonuFrontend"
```

### Post-Deployment Validation Failed

**Health check fails:**
```powershell
# Check API logs
Get-Content C:\inetpub\api\sporsalonu-api\logs\*.log -Tail 50

# Check IIS application pool
Get-WebAppPoolState -Name "SporSalonuAPIPool"

# Restart application pool
Restart-WebAppPool -Name "SporSalonuAPIPool"
```

**Frontend not accessible:**
```powershell
# Check IIS site
Get-Website -Name "SporSalonuFrontend"

# Check web.config exists
Test-Path C:\inetpub\wwwroot\sporsalonu-frontend\web.config

# Restart site
Stop-Website -Name "SporSalonuFrontend"
Start-Website -Name "SporSalonuFrontend"
```

**Database connectivity fails:**
```powershell
# Test connection
cd database\scripts
.\test-connection.ps1

# Check connection string in appsettings
Get-Content C:\inetpub\api\sporsalonu-api\appsettings.Production.json
```

### Rollback

**If deployment fails:**
```powershell
cd scripts
.\rollback.ps1
```

This will:
1. Restore previous application files
2. Restore database backup (if needed)
3. Restart IIS sites

## Common Issues

### Issue: "Access Denied"
**Solution:** Run PowerShell as Administrator

### Issue: "Port already in use"
**Solution:** Stop existing IIS sites or change port configuration

### Issue: "Configuration validation failed"
**Solution:** Update configuration files with actual values (not placeholders)

### Issue: "Health check timeout"
**Solution:** 
1. Check application logs
2. Verify database connection
3. Restart application pool
4. Check firewall settings

### Issue: "Frontend returns 404"
**Solution:**
1. Verify URL Rewrite Module installed
2. Check web.config exists
3. Verify files deployed to correct directory

## Performance Expectations

| Metric | Good | Acceptable | Poor |
|--------|------|------------|------|
| Health check response | < 200ms | < 500ms | > 500ms |
| API response time | < 300ms | < 1000ms | > 1000ms |
| Frontend load time | < 2s | < 5s | > 5s |

## Support

For detailed troubleshooting, see:
- `docs/TROUBLESHOOTING.md`
- `TASK_10_MASTER_DEPLOYMENT_SUMMARY.md`
- Individual component READMEs

## Security Notes

⚠️ **Important:**
- Always use strong, unique keys for JWT and Encryption
- Never commit production credentials to source control
- Use environment variables for sensitive data
- Regularly rotate security keys
- Keep backups in secure location

## Monitoring

After deployment, monitor:
- Application logs: `C:\inetpub\api\sporsalonu-api\logs\`
- IIS logs: `C:\inetpub\logs\LogFiles\`
- Windows Event Viewer
- SQL Server logs
- Performance counters

## Next Steps After Successful Deployment

1. ✓ Verify all validation checks pass
2. ✓ Test login functionality
3. ✓ Test critical user workflows
4. ✓ Configure SSL certificate (see `ssl/install-certificate.ps1`)
5. ✓ Set up monitoring and alerts
6. ✓ Configure automated backups
7. ✓ Document any environment-specific settings
8. ✓ Train users on new features (if applicable)

---

**Last Updated:** Task 10 Implementation
**Version:** 1.0
