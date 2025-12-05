# Spor Salonu Randevu Sistemi - Production Deployment Guide

## Table of Contents

1. [Overview](#overview)
2. [Server Requirements](#server-requirements)
3. [Pre-Deployment Checklist](#pre-deployment-checklist)
4. [Step-by-Step Deployment](#step-by-step-deployment)
5. [Configuration Guide](#configuration-guide)
6. [Verification and Testing](#verification-and-testing)
7. [Rollback Procedures](#rollback-procedures)
8. [Troubleshooting](#troubleshooting)
9. [Maintenance and Monitoring](#maintenance-and-monitoring)

---

## Overview

This guide provides complete instructions for deploying the Spor Salonu Randevu Sistemi to a Windows Server production environment. The system consists of:

- **Backend API**: ASP.NET Core 10.0 Web API (Port 5000)
- **Frontend**: React 19 SPA (Port 80)
- **Database**: Microsoft SQL Server 2016+

**Deployment Architecture:**
```
Windows Server
├── IIS 10.0+
│   ├── Frontend Site (Port 80) → React SPA
│   └── Backend API Site (Port 5000) → ASP.NET Core API
└── SQL Server 2016+
    └── SporSalonuRandevuDB Database
```

**Estimated Deployment Time:** 1-2 hours (first time), 30-45 minutes (subsequent deployments)

---

## Server Requirements

### Hardware Requirements (Minimum)

| Component | Minimum | Recommended |
|-----------|---------|-------------|
| CPU | 2 Cores | 4+ Cores |
| RAM | 4 GB | 8+ GB |
| Disk Space | 20 GB | 50+ GB |
| Network | 100 Mbps | 1 Gbps |

### Software Requirements

#### Operating System
- Windows Server 2016 or later
- Windows Server 2019 or 2022 recommended

#### Required Software

1. **IIS 10.0 or later**
   - Web Server role with required features
   - ASP.NET Core Hosting Bundle
   - URL Rewrite Module 2.1

2. **.NET 10.0 Runtime**
   - ASP.NET Core Runtime 10.0.x
   - .NET Runtime 10.0.x

3. **SQL Server 2016 or later**
   - SQL Server 2019 or 2022 recommended
   - SQL Server Express acceptable for small deployments

4. **PowerShell 5.1 or later**
   - Required for running deployment scripts

### Network Requirements

| Port | Protocol | Purpose | Required |
|------|----------|---------|----------|
| 80 | HTTP | Frontend access | Yes |
| 443 | HTTPS | Secure frontend access | Optional |
| 5000 | HTTP | Backend API | Yes |
| 1433 | TCP | SQL Server | Yes (if remote) |

### Permissions Required

- **Administrator access** for:
  - Installing software
  - Configuring IIS
  - Running PowerShell scripts
  
- **SQL Server permissions** for:
  - Creating databases
  - Creating logins and users
  - Running migrations

---

## Pre-Deployment Checklist

### Phase 1: Environment Preparation

- [ ] Windows Server 2016+ installed and updated
- [ ] Administrator access confirmed
- [ ] Network connectivity verified
- [ ] Firewall rules configured for required ports
- [ ] Disk space verified (minimum 20 GB free)

### Phase 2: Software Installation

- [ ] IIS installed with required features
- [ ] .NET 10.0 Runtime installed
- [ ] ASP.NET Core Hosting Bundle installed
- [ ] URL Rewrite Module installed
- [ ] SQL Server installed and running

### Phase 3: Configuration Preparation

- [ ] Database password chosen (strong, documented)
- [ ] JWT secret key generated (32+ characters)
- [ ] Encryption key generated (32+ characters)
- [ ] Server IP/domain name documented
- [ ] CORS origins list prepared
- [ ] Backup strategy planned

### Phase 4: Verification

Run the prerequisite verification script:

```powershell
cd deployment-package\prerequisites
.\verify-prerequisites.ps1
```

**All checks must pass before proceeding with deployment.**

For detailed checklist, see: `prerequisites/CHECKLIST.md`

---

## Step-by-Step Deployment

### Method 1: Automated Deployment (Recommended)

This method uses the master deployment script to automate the entire process.

#### Step 1: Configure the System

**1.1 Generate Secure Keys**

```powershell
cd deployment-package\backend\scripts
.\generate-secure-keys.ps1
```

Save the generated keys securely. You'll need them for configuration.

**1.2 Configure Database**

Edit `database\scripts\create-user.sql`:
```sql
DECLARE @Password NVARCHAR(128) = 'YOUR_STRONG_PASSWORD_HERE';
```

**1.3 Configure Backend**

Option A: Use Environment Variables (Recommended for Production)
```powershell
cd deployment-package\backend\scripts
.\set-environment-variables.ps1 -Interactive
```

Option B: Use Configuration File
```powershell
# Copy template
Copy-Item backend\config\appsettings.Production.json.template `
          backend\config\appsettings.Production.json

# Edit the file and update:
# - ConnectionStrings.DefaultConnection
# - Jwt.Key
# - Encryption.Key
# - Cors.AllowedOrigins
```

**1.4 Configure Frontend**

```powershell
# Copy template to client directory
Copy-Item frontend\config\.env.production.template `
          ..\client\.env.production

# Edit ..\client\.env.production and set:
# VITE_API_URL=http://YOUR_SERVER_IP:5000
```

#### Step 2: Run Automated Deployment

```powershell
cd deployment-package
.\deploy-all.ps1 -ApiUrl "http://YOUR_SERVER_IP:5000"
```

The script will:
1. ✓ Validate prerequisites
2. ✓ Create backups (database and application files)
3. ✓ Set up database (create, configure, migrate)
4. ✓ Build and deploy backend API
5. ✓ Build and deploy frontend
6. ✓ Configure IIS sites and application pools
7. ✓ Run post-deployment validation

**Deployment Options:**

```powershell
# Skip backup (not recommended for production)
.\deploy-all.ps1 -ApiUrl "http://localhost:5000" -SkipBackup

# Deploy only backend
.\deploy-all.ps1 -SkipFrontend -SkipDatabase

# Deploy only frontend
.\deploy-all.ps1 -SkipBackend -SkipDatabase

# Deploy only database
.\deploy-all.ps1 -SkipBackend -SkipFrontend
```

#### Step 3: Verify Deployment

The script automatically runs verification tests. Manually verify:

**Backend API:**
```powershell
Invoke-WebRequest -Uri "http://localhost:5000/health"
# Expected: Status 200, {"status":"healthy"}
```

**Frontend:**
- Open browser: `http://localhost` or `http://YOUR_SERVER_IP`
- Verify login page loads
- Test login functionality

**IIS:**
- Open IIS Manager
- Verify both sites are running:
  - SporSalonuFrontend (Port 80)
  - SporSalonuAPI (Port 5000)

---

### Method 2: Manual Step-by-Step Deployment

Use this method if you need more control or if automated deployment fails.

#### Step 1: Install Prerequisites

```powershell
cd deployment-package\prerequisites
.\install-prerequisites.ps1
```

Or follow manual installation: `prerequisites/MANUAL_INSTALLATION.md`

#### Step 2: Set Up Database

**2.1 Create Database**
```powershell
# Open SQL Server Management Studio
# Run: database\scripts\create-database.sql
```

**2.2 Create User**
```powershell
# Edit database\scripts\create-user.sql (set password)
# Run the script in SSMS
```

**2.3 Run Migrations**
```powershell
cd database\scripts
.\run-migrations.ps1
```

#### Step 3: Deploy Backend API

**3.1 Build Backend**
```powershell
cd backend\scripts
.\build-api.ps1
```

**3.2 Deploy Backend**
```powershell
.\deploy-api.ps1
```

This script will:
- Create IIS Application Pool (SporSalonuAPIPool)
- Create IIS Site (SporSalonuAPI on port 5000)
- Copy files to `C:\inetpub\api\sporsalonu-api`
- Configure web.config
- Start the application pool

#### Step 4: Deploy Frontend

**4.1 Build Frontend**
```powershell
cd frontend\scripts
.\build-frontend.ps1 -ApiUrl "http://YOUR_SERVER_IP:5000"
```

**4.2 Deploy Frontend**
```powershell
.\deploy-frontend.ps1
```

This script will:
- Create IIS Application Pool (SporSalonuFrontendPool)
- Create IIS Site (SporSalonuFrontend on port 80)
- Copy files to `C:\inetpub\wwwroot\sporsalonu-frontend`
- Configure web.config with URL rewrite rules
- Start the application pool

#### Step 5: Verify Deployment

Follow the verification steps from Method 1, Step 3.

---

## Configuration Guide

### Database Configuration

**Connection String Format:**
```
Server=YOUR_SERVER;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=YOUR_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true;Min Pool Size=5;Max Pool Size=100;Pooling=true;Connection Timeout=30
```

**Key Parameters:**
- `Server`: SQL Server address (localhost, IP, or hostname)
- `User Id`: Database user (created in create-user.sql)
- `Password`: Strong password (8+ characters, mixed case, numbers, symbols)
- `Min Pool Size`: Minimum connections (default: 5)
- `Max Pool Size`: Maximum connections (default: 100)

### Backend API Configuration

**appsettings.Production.json Structure:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_CONNECTION_STRING"
  },
  "Jwt": {
    "Key": "YOUR_JWT_KEY_32_CHARS_MINIMUM",
    "Issuer": "SporSalonuRandevuSistemi",
    "Audience": "SporSalonuRandevuSistemiUsers",
    "ExpirationHours": "24"
  },
  "Encryption": {
    "Key": "YOUR_ENCRYPTION_KEY_32_CHARS_MINIMUM"
  },
  "Cors": {
    "AllowedOrigins": [
      "http://YOUR_DOMAIN_OR_IP"
    ]
  }
}
```

**Security Best Practices:**

1. **Generate Strong Keys:**
   ```powershell
   # Use the key generation script
   .\backend\scripts\generate-secure-keys.ps1
   ```

2. **Use Environment Variables (Recommended):**
   - More secure than config files
   - Set in IIS Application Pool → Advanced Settings → Environment Variables
   - Format: `ConnectionStrings__DefaultConnection`, `Jwt__Key`, `Encryption__Key`

3. **Never Commit Secrets:**
   - Add `appsettings.Production.json` to `.gitignore`
   - Add `.env.production` to `.gitignore`
   - Store secrets in password manager

### Frontend Configuration

**.env.production:**
```
VITE_API_URL=http://YOUR_SERVER_IP:5000
```

**Important Notes:**
- Must rebuild frontend after changing `.env.production`
- Use full URL including protocol (http:// or https://)
- Match the backend API binding in IIS

### CORS Configuration

Update `Cors.AllowedOrigins` in backend configuration:

```json
"Cors": {
  "AllowedOrigins": [
    "http://localhost",
    "http://YOUR_SERVER_IP",
    "http://yourdomain.com"
  ]
}
```

**Common Scenarios:**
- Same server: `["http://localhost", "http://SERVER_IP"]`
- Different servers: `["http://frontend.domain.com"]`
- HTTPS: `["https://yourdomain.com"]`

For detailed configuration guide, see: `CONFIGURATION_GUIDE.md`

---

## Verification and Testing

### Automated Verification

The deployment script includes automated verification. Run manually:

```powershell
cd deployment-package\scripts
.\post-deployment-validation.ps1
```

This checks:
- ✓ IIS sites are running
- ✓ Application pools are started
- ✓ Backend API health endpoint responds
- ✓ Frontend is accessible
- ✓ Database connectivity

### Manual Testing Checklist

#### Backend API Tests

- [ ] Health endpoint: `http://localhost:5000/health`
- [ ] Swagger UI: `http://localhost:5000/swagger` (if enabled)
- [ ] Login endpoint: POST to `/api/auth/login`
- [ ] Database queries work (check logs)

#### Frontend Tests

- [ ] Homepage loads: `http://localhost`
- [ ] Login page displays correctly
- [ ] Can log in with test credentials
- [ ] Navigation works (no 404 on refresh)
- [ ] API calls succeed (check browser console)

#### IIS Tests

- [ ] IIS Manager shows both sites running
- [ ] Application pools are started
- [ ] No errors in IIS logs
- [ ] No errors in Windows Event Viewer

#### Database Tests

- [ ] Can connect to database
- [ ] All tables exist
- [ ] Migrations applied successfully
- [ ] Test data accessible (if seeded)

### Performance Testing

**Response Time Tests:**
```powershell
# Test API response time
Measure-Command { Invoke-WebRequest -Uri "http://localhost:5000/health" }

# Should be < 500ms
```

**Load Testing (Optional):**
- Use tools like Apache JMeter or k6
- Test with expected concurrent users
- Monitor CPU, memory, and database connections

### Security Testing

- [ ] HTTPS configured (if applicable)
- [ ] CORS policy enforced
- [ ] JWT authentication works
- [ ] Unauthorized requests blocked
- [ ] SQL injection protection active

---

## Rollback Procedures

### When to Rollback

Rollback if:
- Deployment fails during process
- Application doesn't start after deployment
- Critical bugs discovered in production
- Performance degradation observed
- Data integrity issues

### Quick Rollback

**Automated Rollback:**
```powershell
cd deployment-package\scripts
.\rollback.ps1
```

This will:
1. Display available backups
2. Prompt for backup selection (or use latest)
3. Stop IIS application pools
4. Restore application files
5. Optionally restore database
6. Start IIS application pools

**Rollback Options:**

```powershell
# Rollback only backend
.\rollback.ps1 -RollbackFrontend:$false -RollbackDatabase:$false

# Rollback only frontend
.\rollback.ps1 -RollbackBackend:$false -RollbackDatabase:$false

# Rollback with database (WARNING: Data loss!)
.\rollback.ps1 -RollbackDatabase

# Use specific backup
.\rollback.ps1 -SpecificBackendBackup "C:\ApplicationBackups\backend_20251128_143022"

# Force rollback without confirmation
.\rollback.ps1 -Force
```

### Manual Rollback Steps

If automated rollback fails:

**1. Stop Application Pools**
```powershell
Import-Module WebAdministration
Stop-WebAppPool -Name "SporSalonuAPIPool"
Stop-WebAppPool -Name "SporSalonuFrontendPool"
```

**2. Restore Backend Files**
```powershell
# Find latest backup
$latestBackup = Get-ChildItem C:\ApplicationBackups\backend_* | 
                Sort-Object LastWriteTime -Descending | 
                Select-Object -First 1

# Clear current deployment
Remove-Item C:\inetpub\api\sporsalonu-api\* -Recurse -Force

# Restore backup
Copy-Item "$($latestBackup.FullName)\*" `
          C:\inetpub\api\sporsalonu-api\ -Recurse -Force
```

**3. Restore Frontend Files**
```powershell
# Find latest backup
$latestBackup = Get-ChildItem C:\ApplicationBackups\frontend_* | 
                Sort-Object LastWriteTime -Descending | 
                Select-Object -First 1

# Clear current deployment
Remove-Item C:\inetpub\wwwroot\sporsalonu-frontend\* -Recurse -Force

# Restore backup
Copy-Item "$($latestBackup.FullName)\*" `
          C:\inetpub\wwwroot\sporsalonu-frontend\ -Recurse -Force
```

**4. Restore Database (if needed)**
```powershell
# Find latest backup
$latestBackup = Get-ChildItem C:\DatabaseBackups\*.bak | 
                Sort-Object LastWriteTime -Descending | 
                Select-Object -First 1

# Restore using SSMS or T-SQL
# WARNING: This overwrites all current data!
```

**5. Start Application Pools**
```powershell
Start-WebAppPool -Name "SporSalonuAPIPool"
Start-WebAppPool -Name "SporSalonuFrontendPool"
```

**6. Verify System**
```powershell
# Test API
Invoke-WebRequest -Uri "http://localhost:5000/health"

# Test Frontend
Start-Process "http://localhost"
```

### Database Rollback Considerations

⚠️ **WARNING:** Database rollback overwrites ALL current data!

**Before Database Rollback:**
- Confirm data loss is acceptable
- Notify all users
- Document the decision
- Consider data export first

**Database Rollback Process:**
1. Stop all application pools (closes DB connections)
2. Set database to single-user mode
3. Restore from backup file
4. Set database to multi-user mode
5. Restart application pools
6. Verify data integrity

For detailed rollback procedures, see: `backup-recovery/README.md`

---

## Troubleshooting

### Common Issues and Solutions

#### Issue: Backend API Returns 503 Service Unavailable

**Symptoms:**
- API endpoint returns 503 error
- Application pool stopped or won't start

**Solutions:**

1. **Check Application Pool Status:**
   ```powershell
   Get-IISAppPool -Name "SporSalonuAPIPool"
   Start-WebAppPool -Name "SporSalonuAPIPool"
   ```

2. **Check .NET Runtime:**
   ```powershell
   dotnet --list-runtimes
   # Verify 10.0.x is listed
   ```

3. **Check Logs:**
   ```powershell
   # Application logs
   Get-Content C:\inetpub\api\sporsalonu-api\logs\*.log -Tail 50
   
   # IIS logs
   Get-EventLog -LogName Application -Source "IIS*" -Newest 10
   ```

4. **Verify Configuration:**
   - Check `appsettings.Production.json` exists
   - Verify connection string is correct
   - Check environment variables (if used)

#### Issue: Frontend Can't Connect to API

**Symptoms:**
- Frontend loads but shows connection errors
- Browser console shows CORS errors or network errors

**Solutions:**

1. **Verify API URL:**
   - Check `.env.production` has correct API URL
   - Rebuild frontend after changing `.env.production`

2. **Check CORS Configuration:**
   ```json
   // In appsettings.Production.json
   "Cors": {
     "AllowedOrigins": ["http://YOUR_FRONTEND_URL"]
   }
   ```
   - Restart API application pool after changes

3. **Test API Directly:**
   ```powershell
   Invoke-WebRequest -Uri "http://localhost:5000/health"
   ```

4. **Check Firewall:**
   ```powershell
   Test-NetConnection -ComputerName localhost -Port 5000
   ```

#### Issue: Database Connection Failed

**Symptoms:**
- API logs show database connection errors
- Login failed for user errors

**Solutions:**

1. **Test Connection String:**
   ```powershell
   cd database\scripts
   .\test-connection.ps1
   ```

2. **Verify SQL Server:**
   ```powershell
   Get-Service MSSQLSERVER
   Start-Service MSSQLSERVER
   ```

3. **Check User Permissions:**
   ```sql
   USE SporSalonuRandevuDB;
   SELECT * FROM sys.database_principals WHERE name = 'sporsalonu_app';
   ```

4. **Verify TCP/IP Enabled:**
   - Open SQL Server Configuration Manager
   - Enable TCP/IP protocol
   - Restart SQL Server service

#### Issue: Frontend Routing Not Working (404 on Refresh)

**Symptoms:**
- Direct URLs return 404
- Page refresh causes 404 error
- Only homepage works

**Solutions:**

1. **Verify URL Rewrite Module:**
   ```powershell
   Get-WebGlobalModule -Name "RewriteModule"
   ```

2. **Check web.config:**
   - Verify `web.config` exists in frontend directory
   - Check rewrite rules are present

3. **Reinstall URL Rewrite Module:**
   - Download from Microsoft
   - Install and restart IIS

#### Issue: PowerShell Script Execution Blocked

**Symptoms:**
- Scripts won't run
- "Execution policy" error

**Solutions:**

```powershell
# Set execution policy
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser

# Or run specific script
PowerShell -ExecutionPolicy Bypass -File .\script.ps1
```

#### Issue: Slow Performance

**Symptoms:**
- API responses slow (> 1 second)
- High CPU or memory usage
- Database queries slow

**Solutions:**

1. **Check Connection Pool:**
   - Increase `Max Pool Size` in connection string
   - Monitor active connections

2. **Enable Response Compression:**
   - Verify compression is enabled in `Program.cs`
   - Check IIS compression settings

3. **Review Database Indexes:**
   - Check query execution plans
   - Add missing indexes

4. **Monitor Resources:**
   ```powershell
   # CPU usage
   Get-Counter '\Processor(_Total)\% Processor Time'
   
   # Memory usage
   Get-Counter '\Memory\Available MBytes'
   ```

For comprehensive troubleshooting, see: `docs/TROUBLESHOOTING.md`

---

## Maintenance and Monitoring

### Daily Maintenance Tasks

**1. Check Application Health**
```powershell
# API health check
Invoke-WebRequest -Uri "http://localhost:5000/health"

# IIS status
Get-IISSite | Select-Object Name, State
Get-IISAppPool | Select-Object Name, State
```

**2. Review Logs**
```powershell
# Application logs
Get-Content C:\inetpub\api\sporsalonu-api\logs\*.log -Tail 100

# Check for errors
Get-EventLog -LogName Application -EntryType Error -Newest 10
```

**3. Monitor Disk Space**
```powershell
Get-PSDrive C | Select-Object Used, Free
```

### Weekly Maintenance Tasks

**1. Database Backup**
```powershell
cd deployment-package\database\scripts
.\backup-database.ps1
```

**2. Review Performance Metrics**
- Average response times
- Error rates
- Resource utilization
- Database query performance

**3. Update Check**
- Windows Updates
- .NET Runtime updates
- SQL Server patches
- Application updates

### Monthly Maintenance Tasks

**1. Backup Verification**
```powershell
# Test database restore
# Verify backup files are valid
# Check backup retention policy
```

**2. Security Review**
- Review user access
- Check SSL certificate expiration
- Review firewall rules
- Audit logs for suspicious activity

**3. Capacity Planning**
- Review disk space trends
- Analyze user growth
- Plan for scaling needs

### Automated Monitoring Setup

**1. Windows Task Scheduler for Backups**

```powershell
# Daily database backup at 2 AM
$action = New-ScheduledTaskAction -Execute "PowerShell.exe" `
    -Argument "-File C:\deployment-package\database\scripts\backup-database.ps1"

$trigger = New-ScheduledTaskTrigger -Daily -At 2am

Register-ScheduledTask -TaskName "SporSalonu-DatabaseBackup" `
    -Action $action -Trigger $trigger -RunLevel Highest
```

**2. Health Check Monitoring**

Create a scheduled task to check health endpoint:

```powershell
# Health check script
$healthCheck = @'
$response = Invoke-WebRequest -Uri "http://localhost:5000/health" -UseBasicParsing
if ($response.StatusCode -ne 200) {
    # Send alert (email, SMS, etc.)
    Write-EventLog -LogName Application -Source "SporSalonu" `
        -EntryType Error -EventId 1001 -Message "Health check failed"
}
'@

$healthCheck | Out-File C:\Scripts\health-check.ps1

# Schedule every 5 minutes
$action = New-ScheduledTaskAction -Execute "PowerShell.exe" `
    -Argument "-File C:\Scripts\health-check.ps1"

$trigger = New-ScheduledTaskTrigger -Once -At (Get-Date) `
    -RepetitionInterval (New-TimeSpan -Minutes 5) `
    -RepetitionDuration ([TimeSpan]::MaxValue)

Register-ScheduledTask -TaskName "SporSalonu-HealthCheck" `
    -Action $action -Trigger $trigger
```

### Log Management

**1. Log Rotation**

Logs are automatically rotated daily. Configure retention:

```json
// In appsettings.Production.json
"Logging": {
  "File": {
    "Path": "logs/app-.log",
    "RollingInterval": "Day",
    "RetainedFileCountLimit": 30
  }
}
```

**2. Log Analysis**

```powershell
# Find errors in logs
Select-String -Path "C:\inetpub\api\sporsalonu-api\logs\*.log" `
    -Pattern "ERROR|FATAL" | Select-Object -Last 20

# Count errors by type
Get-Content "C:\inetpub\api\sporsalonu-api\logs\*.log" | 
    Select-String "ERROR" | 
    Group-Object | 
    Sort-Object Count -Descending
```

### Performance Monitoring

**Key Metrics to Monitor:**

| Metric | Target | Warning | Critical |
|--------|--------|---------|----------|
| API Response Time | < 500ms | > 1s | > 3s |
| CPU Usage | < 50% | > 70% | > 90% |
| Memory Usage | < 60% | > 80% | > 95% |
| Disk Space | > 30% free | < 20% free | < 10% free |
| Error Rate | < 0.1% | > 1% | > 5% |
| Database Connections | < 50 | > 80 | > 95 |

**Monitoring Commands:**

```powershell
# CPU usage
Get-Counter '\Processor(_Total)\% Processor Time' -SampleInterval 1 -MaxSamples 5

# Memory usage
Get-Counter '\Memory\Available MBytes' -SampleInterval 1 -MaxSamples 5

# IIS requests per second
Get-Counter '\Web Service(_Total)\Total Method Requests/sec'

# Database connections
# Run in SQL Server:
# SELECT COUNT(*) FROM sys.dm_exec_connections
```

### Backup Strategy

**Backup Schedule:**
- **Database**: Daily at 2 AM (automated)
- **Application Files**: Before each deployment
- **Configuration Files**: Weekly (manual)

**Retention Policy:**
- **Database Backups**: 30 days
- **Application Backups**: 30 days
- **Critical Backups**: Archive indefinitely

**Backup Locations:**
- Database: `C:\DatabaseBackups\`
- Application: `C:\ApplicationBackups\`
- Archive: External storage or cloud

**Backup Verification:**
```powershell
# Test database backup
cd deployment-package\database\scripts
.\test-backup-restore.ps1

# Verify backup files
Get-ChildItem C:\DatabaseBackups\*.bak | 
    Where-Object { $_.LastWriteTime -gt (Get-Date).AddDays(-1) }
```

---

## Security Best Practices

### 1. Secure Configuration

- ✓ Use environment variables for secrets
- ✓ Never commit `appsettings.Production.json` to source control
- ✓ Use strong passwords (12+ characters, mixed case, numbers, symbols)
- ✓ Rotate JWT and encryption keys periodically
- ✓ Limit CORS origins to specific domains

### 2. Network Security

- ✓ Configure firewall rules (allow only required ports)
- ✓ Use HTTPS in production (SSL/TLS certificates)
- ✓ Restrict SQL Server access (firewall, authentication)
- ✓ Use VPN for remote administration

### 3. Access Control

- ✓ Use least privilege principle
- ✓ Separate admin and application accounts
- ✓ Enable Windows Authentication where possible
- ✓ Regular access audits

### 4. Monitoring and Auditing

- ✓ Enable detailed logging
- ✓ Monitor failed login attempts
- ✓ Review security logs regularly
- ✓ Set up alerts for suspicious activity

### 5. Updates and Patches

- ✓ Keep Windows Server updated
- ✓ Update .NET Runtime regularly
- ✓ Apply SQL Server patches
- ✓ Update application dependencies

---

## Appendices

### Appendix A: Quick Reference Commands

**Deployment:**
```powershell
# Full automated deployment
cd deployment-package
.\deploy-all.ps1 -ApiUrl "http://YOUR_IP:5000"

# Verify prerequisites
cd prerequisites
.\verify-prerequisites.ps1

# Manual database setup
cd database\scripts
.\run-migrations.ps1

# Manual backend deployment
cd backend\scripts
.\build-api.ps1
.\deploy-api.ps1

# Manual frontend deployment
cd frontend\scripts
.\build-frontend.ps1 -ApiUrl "http://YOUR_IP:5000"
.\deploy-frontend.ps1
```

**Maintenance:**
```powershell
# Backup database
cd database\scripts
.\backup-database.ps1

# Backup application
cd scripts
.\backup-application.ps1

# Rollback
cd scripts
.\rollback.ps1

# Health check
Invoke-WebRequest -Uri "http://localhost:5000/health"

# Restart IIS
iisreset

# Restart application pool
Restart-WebAppPool -Name "SporSalonuAPIPool"
```

**Troubleshooting:**
```powershell
# Check IIS status
Get-IISSite
Get-IISAppPool

# View logs
Get-Content C:\inetpub\api\sporsalonu-api\logs\*.log -Tail 50

# Check Windows events
Get-EventLog -LogName Application -Newest 20

# Test database connection
cd database\scripts
.\test-connection.ps1

# Check .NET runtime
dotnet --list-runtimes
```

### Appendix B: File Locations

**Deployment Locations:**
- Backend API: `C:\inetpub\api\sporsalonu-api\`
- Frontend: `C:\inetpub\wwwroot\sporsalonu-frontend\`
- Database Backups: `C:\DatabaseBackups\`
- Application Backups: `C:\ApplicationBackups\`

**Configuration Files:**
- Backend Config: `C:\inetpub\api\sporsalonu-api\appsettings.Production.json`
- Backend Web Config: `C:\inetpub\api\sporsalonu-api\web.config`
- Frontend Web Config: `C:\inetpub\wwwroot\sporsalonu-frontend\web.config`

**Log Files:**
- Application Logs: `C:\inetpub\api\sporsalonu-api\logs\`
- IIS Logs: `C:\inetpub\logs\LogFiles\`
- Windows Event Logs: Event Viewer → Application

### Appendix C: Port Reference

| Port | Service | Protocol | Purpose |
|------|---------|----------|---------|
| 80 | Frontend | HTTP | Web application access |
| 443 | Frontend | HTTPS | Secure web access (optional) |
| 5000 | Backend API | HTTP | API endpoints |
| 1433 | SQL Server | TCP | Database connections |

### Appendix D: IIS Application Pool Settings

**SporSalonuAPIPool:**
- .NET CLR Version: No Managed Code
- Managed Pipeline Mode: Integrated
- Identity: ApplicationPoolIdentity
- Start Mode: AlwaysRunning
- Idle Timeout: 0 (disabled)
- Regular Time Interval: 1740 (29 hours)

**SporSalonuFrontendPool:**
- .NET CLR Version: No Managed Code
- Managed Pipeline Mode: Integrated
- Identity: ApplicationPoolIdentity
- Start Mode: OnDemand
- Idle Timeout: 20 minutes

### Appendix E: Environment Variables Reference

**IIS Application Pool Environment Variables:**

Set in IIS Manager → Application Pools → [Pool Name] → Advanced Settings → Environment Variables

**Backend API Variables:**
```
ConnectionStrings__DefaultConnection=Server=...;Database=...
Jwt__Key=YOUR_JWT_SECRET_KEY
Jwt__Issuer=SporSalonuRandevuSistemi
Jwt__Audience=SporSalonuRandevuSistemiUsers
Jwt__ExpirationHours=24
Encryption__Key=YOUR_ENCRYPTION_KEY
ASPNETCORE_ENVIRONMENT=Production
```

**Note:** Use double underscores (`__`) to represent nested configuration sections.

### Appendix F: Useful SQL Queries

**Check Database Size:**
```sql
SELECT 
    DB_NAME() AS DatabaseName,
    SUM(size * 8 / 1024) AS SizeMB
FROM sys.database_files;
```

**Check Active Connections:**
```sql
SELECT 
    DB_NAME(dbid) as DatabaseName,
    COUNT(dbid) as NumberOfConnections,
    loginame as LoginName
FROM sys.sysprocesses
WHERE dbid > 0
GROUP BY dbid, loginame;
```

**Check Table Sizes:**
```sql
SELECT 
    t.NAME AS TableName,
    p.rows AS RowCounts,
    SUM(a.total_pages) * 8 AS TotalSpaceKB
FROM sys.tables t
INNER JOIN sys.indexes i ON t.OBJECT_ID = i.object_id
INNER JOIN sys.partitions p ON i.object_id = p.OBJECT_ID AND i.index_id = p.index_id
INNER JOIN sys.allocation_units a ON p.partition_id = a.container_id
GROUP BY t.Name, p.Rows
ORDER BY TotalSpaceKB DESC;
```

**Check Recent Errors:**
```sql
SELECT TOP 10
    GETDATE() as CheckTime,
    text as QueryText,
    last_execution_time,
    execution_count
FROM sys.dm_exec_query_stats
CROSS APPLY sys.dm_exec_sql_text(sql_handle)
ORDER BY last_execution_time DESC;
```

---

## Support and Resources

### Documentation Files

- **README.md** - Quick start guide
- **CONFIGURATION_GUIDE.md** - Detailed configuration instructions
- **TROUBLESHOOTING.md** - Common issues and solutions
- **DEPLOYMENT_PACKAGE_STRUCTURE.md** - Package organization
- **backup-recovery/README.md** - Backup and recovery procedures
- **prerequisites/CHECKLIST.md** - Pre-deployment checklist
- **prerequisites/MANUAL_INSTALLATION.md** - Manual installation guide

### Quick Reference Guides

- **MASTER_DEPLOYMENT_QUICK_REFERENCE.md** - Deployment quick reference
- **BACKUP_RECOVERY_QUICK_REFERENCE.md** - Backup quick reference
- **PERFORMANCE_OPTIMIZATION_QUICK_REFERENCE.md** - Performance tips

### Getting Help

**Before Contacting Support:**
1. Check this deployment guide
2. Review troubleshooting documentation
3. Check log files for error messages
4. Verify configuration settings
5. Test with verification scripts

**Information to Provide:**
- Error messages (exact text)
- Log file excerpts
- Configuration details (sanitized)
- Steps to reproduce the issue
- Environment details (OS, versions)

### Contact Information

- **System Administrator:** [Your contact info]
- **Development Team:** [Team contact info]
- **Emergency Contact:** [Emergency contact]

---

## Changelog

### Version 1.0.0 (2025-11-28)
- Initial deployment guide
- Complete step-by-step instructions
- Troubleshooting section
- Maintenance procedures
- Security best practices

---

## License and Copyright

© 2025 Spor Salonu Randevu Sistemi
All rights reserved.

---

**Document Version:** 1.0.0  
**Last Updated:** 2025-11-28  
**Next Review:** 2026-02-28

