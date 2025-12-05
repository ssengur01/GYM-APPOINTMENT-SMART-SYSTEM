# Deployment Testing Guide

This guide provides comprehensive instructions for testing the deployment package in a staging or test environment before deploying to production.

## Table of Contents

1. [Overview](#overview)
2. [Prerequisites](#prerequisites)
3. [Test Environment Setup](#test-environment-setup)
4. [Running Tests](#running-tests)
5. [Test Scenarios](#test-scenarios)
6. [Troubleshooting](#troubleshooting)
7. [Test Checklist](#test-checklist)

## Overview

Testing the deployment in a staging environment is crucial to ensure:
- All deployment scripts work correctly
- The application deploys successfully
- All components are properly configured
- Rollback procedures work as expected
- No issues will occur in production

## Prerequisites

### Test Environment Requirements

Your test/staging environment should mirror production as closely as possible:

- **Operating System**: Windows Server 2016 or later
- **IIS**: Version 10.0 or later
- **.NET Runtime**: .NET 10.0 Runtime (ASP.NET Core Runtime)
- **SQL Server**: SQL Server 2016 or later
- **Hardware**: Minimum 4 GB RAM, 2 CPU cores, 20 GB disk space

### Required Permissions

- Administrator access to the test server
- SQL Server permissions to create databases and users
- IIS management permissions

### Before Testing

1. **Backup Current State**: If testing on an existing server, backup everything first
2. **Clean Environment**: Ideally, test on a clean server or VM
3. **Network Access**: Ensure the test server can access required resources
4. **DNS/Hosts**: Configure DNS or hosts file if needed for testing

## Test Environment Setup

### 1. Prepare Test Server

```powershell
# Run as Administrator
# Verify prerequisites
cd deployment-package
.\prerequisites\verify-prerequisites.ps1
```

If prerequisites are missing:

```powershell
# Install prerequisites
.\prerequisites\install-prerequisites.ps1
```

### 2. Configure Test Database

1. Create a test database:
   ```sql
   -- Run in SQL Server Management Studio
   CREATE DATABASE SporSalonuRandevuDB_Test
   COLLATE Turkish_CI_AS;
   ```

2. Create test user:
   ```sql
   CREATE LOGIN sporsalonu_test WITH PASSWORD = 'TestPassword123!';
   USE SporSalonuRandevuDB_Test;
   CREATE USER sporsalonu_test FOR LOGIN sporsalonu_test;
   ALTER ROLE db_datareader ADD MEMBER sporsalonu_test;
   ALTER ROLE db_datawriter ADD MEMBER sporsalonu_test;
   ALTER ROLE db_ddladmin ADD MEMBER sporsalonu_test;
   ```

3. Update connection string in `backend\config\appsettings.Production.json.template`

### 3. Configure Test URLs

Update configuration files with test URLs:

**Backend**: Port 5000 (or your test port)
**Frontend**: Port 80 (or your test port)

## Running Tests

### Automated Test Script

The automated test script validates all deployment components:

```powershell
# Run as Administrator
cd deployment-package\scripts
.\test-deployment.ps1 -TestEnvironment "staging" -ApiUrl "http://localhost:5000" -FrontendUrl "http://localhost"
```

#### Test Script Options

```powershell
# Run with verbose output
.\test-deployment.ps1 -Verbose

# Skip rollback test
.\test-deployment.ps1 -TestRollback:$false

# Skip cleanup after tests
.\test-deployment.ps1 -SkipCleanup
```

### What the Test Script Validates

1. **Script Existence**: Verifies all deployment scripts are present
2. **Script Syntax**: Checks PowerShell syntax for all scripts
3. **Configuration Files**: Validates all config files exist
4. **Pre-Deployment Validation**: Runs prerequisite checks
5. **Backup Scripts**: Tests backup functionality
6. **Full Deployment**: Optionally runs complete deployment
7. **Post-Deployment Validation**: Validates deployed application
8. **Smoke Tests**: Tests API and frontend accessibility
9. **Rollback**: Tests rollback functionality

## Test Scenarios

### Scenario 1: Fresh Installation

Test deploying to a clean server with no existing installation.

```powershell
# 1. Run pre-deployment validation
.\scripts\pre-deployment-validation.ps1

# 2. Run full deployment
.\deploy-all.ps1 -ApiUrl "http://localhost:5000"

# 3. Run post-deployment validation
.\scripts\post-deployment-validation.ps1 -ApiUrl "http://localhost:5000"

# 4. Verify application works
# - Open browser to http://localhost
# - Test login functionality
# - Create test appointment
```

**Expected Results**:
- ✓ All scripts execute without errors
- ✓ IIS sites and app pools created
- ✓ Database migrations applied
- ✓ Application accessible and functional

### Scenario 2: Update Deployment

Test deploying an update over an existing installation.

```powershell
# 1. Deploy initial version (if not already deployed)
.\deploy-all.ps1 -ApiUrl "http://localhost:5000"

# 2. Make a test change (e.g., update a config file)

# 3. Deploy update
.\deploy-all.ps1 -ApiUrl "http://localhost:5000"

# 4. Verify backup was created
Get-ChildItem C:\ApplicationBackups

# 5. Verify application still works
.\scripts\post-deployment-validation.ps1 -ApiUrl "http://localhost:5000"
```

**Expected Results**:
- ✓ Backup created before deployment
- ✓ Update deployed successfully
- ✓ No data loss
- ✓ Application functional after update

### Scenario 3: Rollback Test

Test rolling back to a previous version.

```powershell
# 1. Ensure application is deployed and working
.\scripts\post-deployment-validation.ps1 -ApiUrl "http://localhost:5000"

# 2. Note current version/state

# 3. Deploy an update
.\deploy-all.ps1 -ApiUrl "http://localhost:5000"

# 4. Perform rollback
.\scripts\rollback.ps1 -RollbackBackend -RollbackFrontend

# 5. Verify application restored
.\scripts\post-deployment-validation.ps1 -ApiUrl "http://localhost:5000"

# 6. Verify data integrity
# - Check that data from before update is still present
```

**Expected Results**:
- ✓ Rollback completes without errors
- ✓ Application restored to previous version
- ✓ Application functional after rollback
- ✓ No data corruption

### Scenario 4: Database Rollback Test

Test rolling back the database (use with extreme caution).

```powershell
# 1. Create database backup
.\database\scripts\backup-database.ps1

# 2. Make test changes to database (e.g., add test data)

# 3. Perform database rollback
.\scripts\rollback.ps1 -RollbackDatabase -ServerInstance "localhost" -DatabaseName "SporSalonuRandevuDB_Test"

# 4. Verify database restored
# - Check that test data is gone
# - Check that original data is present
```

**Expected Results**:
- ✓ Database backup created
- ✓ Database restored successfully
- ✓ Data matches backup state

### Scenario 5: Failure Recovery Test

Test how the system handles deployment failures.

```powershell
# 1. Intentionally cause a failure (e.g., stop SQL Server)
Stop-Service MSSQLSERVER

# 2. Attempt deployment
.\deploy-all.ps1 -ApiUrl "http://localhost:5000"
# This should fail gracefully

# 3. Fix the issue
Start-Service MSSQLSERVER

# 4. Retry deployment
.\deploy-all.ps1 -ApiUrl "http://localhost:5000"

# 5. Verify recovery
.\scripts\post-deployment-validation.ps1 -ApiUrl "http://localhost:5000"
```

**Expected Results**:
- ✓ Deployment fails with clear error message
- ✓ System remains in consistent state
- ✓ Retry succeeds after fixing issue
- ✓ No corruption or partial deployment

### Scenario 6: Performance Test

Test application performance after deployment.

```powershell
# 1. Deploy application
.\deploy-all.ps1 -ApiUrl "http://localhost:5000"

# 2. Run post-deployment validation (includes performance check)
.\scripts\post-deployment-validation.ps1 -ApiUrl "http://localhost:5000"

# 3. Manual performance tests
# - Measure page load times
# - Test API response times
# - Check database query performance
```

**Expected Results**:
- ✓ API response time < 500ms
- ✓ Page load time < 3 seconds
- ✓ No memory leaks
- ✓ CPU usage reasonable

## Smoke Tests

After deployment, perform these manual smoke tests:

### Frontend Tests

1. **Homepage Load**
   - Navigate to http://localhost
   - Verify page loads without errors
   - Check browser console for errors

2. **Login**
   - Attempt to login with test credentials
   - Verify successful authentication
   - Check JWT token is stored

3. **Navigation**
   - Test all menu items
   - Verify all pages load
   - Check for broken links

4. **Basic Operations**
   - Create a test appointment
   - View calendar
   - Edit customer information
   - Verify data persistence

### Backend Tests

1. **Health Check**
   ```powershell
   Invoke-WebRequest -Uri "http://localhost:5000/health"
   ```

2. **API Endpoints**
   ```powershell
   # Test authentication
   Invoke-WebRequest -Uri "http://localhost:5000/api/auth/login" -Method POST
   
   # Should return 400/401 (endpoint exists)
   ```

3. **Database Connectivity**
   - Health endpoint should confirm database connection
   - Check application logs for database errors

### Database Tests

1. **Connection Test**
   ```powershell
   .\database\scripts\test-connection.ps1
   ```

2. **Data Integrity**
   - Verify migrations applied correctly
   - Check table structure
   - Verify indexes exist

## Troubleshooting

### Common Issues

#### Issue: Scripts fail with "Execution Policy" error

**Solution**:
```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

#### Issue: IIS sites don't start

**Solution**:
1. Check application pool status
2. Review IIS logs: `C:\inetpub\logs\LogFiles`
3. Check application logs
4. Verify .NET Runtime installed

#### Issue: Database connection fails

**Solution**:
1. Verify SQL Server is running
2. Check connection string
3. Verify SQL user permissions
4. Test connection: `.\database\scripts\test-connection.ps1`

#### Issue: Frontend shows blank page

**Solution**:
1. Check browser console for errors
2. Verify API URL in frontend config
3. Check CORS settings in backend
4. Review IIS logs

#### Issue: API returns 500 errors

**Solution**:
1. Check application logs: `C:\inetpub\api\sporsalonu-api\logs`
2. Verify database connection
3. Check appsettings.json configuration
4. Review IIS application pool settings

### Log Locations

- **API Logs**: `C:\inetpub\api\sporsalonu-api\logs`
- **IIS Logs**: `C:\inetpub\logs\LogFiles`
- **Event Viewer**: Windows Logs → Application
- **SQL Server Logs**: SQL Server Management Studio → Management → SQL Server Logs

## Test Checklist

Use this checklist to ensure comprehensive testing:

### Pre-Deployment

- [ ] Test server meets all prerequisites
- [ ] Administrator access confirmed
- [ ] SQL Server accessible
- [ ] IIS installed and configured
- [ ] .NET Runtime installed
- [ ] Backup of current state created (if applicable)

### Deployment Scripts

- [ ] All scripts exist
- [ ] All scripts have valid syntax
- [ ] Pre-deployment validation passes
- [ ] Backup scripts work
- [ ] Build scripts work
- [ ] Deploy scripts work
- [ ] Migration scripts work

### Deployment Testing

- [ ] Fresh installation succeeds
- [ ] Update deployment succeeds
- [ ] Backups created automatically
- [ ] Post-deployment validation passes
- [ ] No errors in logs

### Application Testing

- [ ] Frontend accessible
- [ ] Backend API accessible
- [ ] Health check endpoint works
- [ ] Login functionality works
- [ ] Database operations work
- [ ] All pages load correctly
- [ ] No console errors

### Rollback Testing

- [ ] Application backup works
- [ ] Database backup works
- [ ] Rollback script works
- [ ] Application functional after rollback
- [ ] Data integrity maintained

### Performance Testing

- [ ] API response time acceptable
- [ ] Page load time acceptable
- [ ] No memory leaks
- [ ] CPU usage reasonable
- [ ] Database queries optimized

### Security Testing

- [ ] HTTPS configured (if applicable)
- [ ] CORS properly configured
- [ ] Authentication works
- [ ] Authorization works
- [ ] Sensitive data encrypted
- [ ] Environment variables used for secrets

### Documentation

- [ ] All documentation reviewed
- [ ] Configuration guide followed
- [ ] Troubleshooting guide helpful
- [ ] Test results documented
- [ ] Issues logged and tracked

## Test Results Documentation

After completing tests, document your results:

### Test Report Template

```markdown
# Deployment Test Report

**Date**: [Date]
**Tester**: [Name]
**Environment**: [Staging/Test]
**Server**: [Server details]

## Test Summary

- Total Tests: [Number]
- Passed: [Number]
- Failed: [Number]
- Skipped: [Number]

## Test Results

### Fresh Installation
- Status: [Pass/Fail]
- Notes: [Any observations]

### Update Deployment
- Status: [Pass/Fail]
- Notes: [Any observations]

### Rollback Test
- Status: [Pass/Fail]
- Notes: [Any observations]

### Smoke Tests
- Frontend: [Pass/Fail]
- Backend: [Pass/Fail]
- Database: [Pass/Fail]

## Issues Found

1. [Issue description]
   - Severity: [High/Medium/Low]
   - Status: [Open/Resolved]
   - Resolution: [How it was fixed]

## Recommendations

- [Any recommendations for production deployment]

## Sign-off

- [ ] All critical tests passed
- [ ] All issues resolved or documented
- [ ] Ready for production deployment

**Approved by**: [Name]
**Date**: [Date]
```

## Next Steps

After successful testing:

1. **Document Results**: Complete test report
2. **Review Issues**: Ensure all issues resolved
3. **Update Documentation**: Update any docs based on findings
4. **Plan Production**: Schedule production deployment
5. **Prepare Rollback**: Ensure rollback plan ready
6. **Notify Stakeholders**: Inform team of test results

## Additional Resources

- [Deployment Guide](DEPLOYMENT_GUIDE.md)
- [Configuration Guide](CONFIGURATION_GUIDE.md)
- [Troubleshooting Guide](docs/TROUBLESHOOTING.md)
- [Rollback Procedures](ROLLBACK_PROCEDURES.md)
- [Quick Start Guide](QUICK_START.md)
