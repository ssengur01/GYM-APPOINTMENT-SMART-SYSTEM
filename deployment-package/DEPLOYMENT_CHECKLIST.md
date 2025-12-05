# Deployment Checklist

Use this checklist to ensure a smooth deployment process.

## Pre-Deployment Preparation

### 1. Server Preparation
- [ ] Windows Server 2016+ installed and updated
- [ ] Server has minimum 4GB RAM, 2 CPU cores, 20GB disk space
- [ ] Remote Desktop access configured
- [ ] Administrator account credentials available
- [ ] Server firewall configured for ports 80, 443, 5000

### 2. Software Prerequisites
- [ ] IIS 10.0+ installed with required features
- [ ] .NET 10.0 Runtime + Hosting Bundle installed
- [ ] URL Rewrite Module 2.1 installed
- [ ] SQL Server 2016+ installed or accessible
- [ ] SQL Server Management Studio installed (optional)

### 3. Configuration Information Gathered
- [ ] SQL Server hostname/IP: _______________
- [ ] SQL Server port (default 1433): _______________
- [ ] Database name: _______________
- [ ] SQL Server admin credentials available
- [ ] Production domain/IP address: _______________
- [ ] JWT secret key generated (32+ characters)
- [ ] Encryption key generated (32+ characters)
- [ ] SMTP server details (if using email features)

### 4. Source Code Preparation
- [ ] Latest code pulled from repository
- [ ] Backend code builds successfully locally
- [ ] Frontend code builds successfully locally
- [ ] All tests passing
- [ ] Configuration files reviewed

### 5. Backup Preparation
- [ ] Backup strategy documented
- [ ] Backup storage location identified
- [ ] Backup retention policy defined (default: 30 days)
- [ ] Backup verification process established

## Deployment Execution

### Phase 1: Prerequisites Verification
- [ ] Extract deployment package on server
- [ ] Open PowerShell as Administrator
- [ ] Navigate to deployment package directory
- [ ] Run `.\prerequisites\verify-prerequisites.ps1`
- [ ] All prerequisites verified successfully
- [ ] Review verification report

### Phase 2: Database Setup
- [ ] Review `database\scripts\create-database.sql`
- [ ] Update database name if needed
- [ ] Run database creation script
- [ ] Review `database\scripts\create-user.sql`
- [ ] Update username and password
- [ ] Run user creation script
- [ ] Test database connection: `.\database\scripts\test-connection.ps1`
- [ ] Connection successful

### Phase 3: Backend Configuration
- [ ] Copy `backend\config\appsettings.Production.json.template`
- [ ] Rename to `appsettings.Production.json`
- [ ] Update connection string with actual values
- [ ] Update JWT settings with secure key
- [ ] Update encryption key
- [ ] Review CORS settings
- [ ] Save configuration file securely

### Phase 4: Backend Build & Deployment
- [ ] Navigate to project root directory
- [ ] Run `.\deployment-package\backend\scripts\build-api.ps1`
- [ ] Build completed successfully
- [ ] Review build output
- [ ] Run `.\deployment-package\backend\scripts\create-apppool.ps1`
- [ ] Application pool created
- [ ] Run `.\deployment-package\backend\scripts\deploy-api.ps1`
- [ ] API deployed successfully
- [ ] Application pool started

### Phase 5: Database Migrations
- [ ] Navigate to deployment package
- [ ] Run `.\database\scripts\run-migrations.ps1`
- [ ] All migrations applied successfully
- [ ] Verify database schema in SQL Server
- [ ] Check for any migration errors

### Phase 6: Frontend Configuration
- [ ] Copy `frontend\config\.env.production.template`
- [ ] Rename to `.env.production`
- [ ] Update `VITE_API_URL` with production API URL
- [ ] Save configuration file

### Phase 7: Frontend Build & Deployment
- [ ] Navigate to client directory
- [ ] Run `.\deployment-package\frontend\scripts\build-frontend.ps1`
- [ ] Build completed successfully
- [ ] Review build output
- [ ] Run `.\deployment-package\frontend\scripts\create-apppool.ps1`
- [ ] Application pool created
- [ ] Run `.\deployment-package\frontend\scripts\deploy-frontend.ps1`
- [ ] Frontend deployed successfully
- [ ] Application pool started

### Phase 8: Security Configuration
- [ ] Review `backend\config\SECURITY_CONFIGURATION.md`
- [ ] Run `.\backend\scripts\generate-secure-keys.ps1` (if not done)
- [ ] Run `.\backend\scripts\set-environment-variables.ps1`
- [ ] Environment variables set in IIS
- [ ] Verify CORS configuration
- [ ] Verify JWT configuration
- [ ] Remove any sensitive data from config files

### Phase 9: Logging Setup
- [ ] Run `.\backend\scripts\setup-logging.ps1`
- [ ] Log directory created
- [ ] Permissions set correctly
- [ ] Verify log file rotation settings
- [ ] Test logging by checking log files

## Post-Deployment Validation

### Phase 10: Automated Validation
- [ ] Run `.\scripts\post-deployment-validation.ps1`
- [ ] All validation checks passed
- [ ] Review validation report

### Phase 11: Manual Testing
- [ ] Open browser and navigate to frontend URL
- [ ] Frontend loads successfully
- [ ] No console errors in browser
- [ ] Navigate to API health check: `http://your-server:5000/health`
- [ ] Health check returns "healthy" status
- [ ] Test login functionality
- [ ] Test basic CRUD operations
- [ ] Test multi-tenant functionality
- [ ] Test appointment creation
- [ ] Test email functionality (if configured)

### Phase 12: Performance Verification
- [ ] Check API response times (< 500ms)
- [ ] Check page load times (< 3 seconds)
- [ ] Monitor CPU usage (< 70%)
- [ ] Monitor memory usage (< 80%)
- [ ] Check database connection pool
- [ ] Verify compression is working

### Phase 13: Security Verification
- [ ] Verify HTTPS is working (if configured)
- [ ] Test JWT authentication
- [ ] Test authorization rules
- [ ] Verify CORS policy
- [ ] Check for exposed sensitive data
- [ ] Review IIS security settings

## Post-Deployment Tasks

### Phase 14: Backup Configuration
- [ ] Run initial database backup: `.\database\scripts\backup-database.ps1`
- [ ] Verify backup file created
- [ ] Test backup restoration (in test environment)
- [ ] Schedule automated backups
- [ ] Document backup locations

### Phase 15: Monitoring Setup
- [ ] Configure Windows Event Log monitoring
- [ ] Set up IIS log monitoring
- [ ] Configure SQL Server monitoring
- [ ] Set up application log monitoring
- [ ] Configure health check monitoring
- [ ] Set up alerting (if applicable)

### Phase 16: Documentation
- [ ] Document actual configuration values (securely)
- [ ] Document server details
- [ ] Document deployment date and version
- [ ] Document any customizations made
- [ ] Update runbook with lessons learned
- [ ] Share documentation with team

### Phase 17: User Communication
- [ ] Notify users of deployment completion
- [ ] Provide access URLs
- [ ] Share user documentation
- [ ] Provide support contact information
- [ ] Schedule training sessions (if needed)

## Rollback Preparation

### Phase 18: Rollback Readiness
- [ ] Backup of previous version available
- [ ] Rollback script tested: `.\scripts\rollback.ps1`
- [ ] Rollback procedure documented
- [ ] Team trained on rollback process
- [ ] Rollback decision criteria defined

## Sign-Off

### Deployment Team Sign-Off
- [ ] System Administrator: _________________ Date: _______
- [ ] Database Administrator: _________________ Date: _______
- [ ] Developer: _________________ Date: _______
- [ ] QA/Tester: _________________ Date: _______
- [ ] Project Manager: _________________ Date: _______

### Deployment Details
- **Deployment Date:** _______________________
- **Deployment Time:** _______________________
- **Deployed Version:** _______________________
- **Server:** _______________________
- **Database:** _______________________
- **Deployed By:** _______________________

### Notes
_Use this space to document any issues, deviations, or important observations during deployment:_

_______________________________________________
_______________________________________________
_______________________________________________
_______________________________________________
_______________________________________________

## Troubleshooting Reference

If you encounter issues during deployment, refer to:
- `docs/TROUBLESHOOTING.md` - Comprehensive troubleshooting guide
- `ROLLBACK_PROCEDURES.md` - Rollback procedures
- `backend/config/SECURITY_CONFIGURATION.md` - Security configuration help
- `CONFIGURATION_GUIDE.md` - Configuration reference

## Support Contacts

- **Technical Support:** _______________________
- **Database Support:** _______________________
- **Infrastructure Support:** _______________________
- **Emergency Contact:** _______________________
