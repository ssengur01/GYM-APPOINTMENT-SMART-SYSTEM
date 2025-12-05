# Email Reminder System - Deployment Checklist

## Overview

This checklist ensures a smooth deployment of the Email Reminder System to production. Follow each step carefully and mark items as complete.

## Pre-Deployment Checklist

### Code Review

- [ ] All code changes have been reviewed
- [ ] No hardcoded credentials or sensitive data in code
- [ ] All TODO comments have been addressed
- [ ] Code follows project coding standards
- [ ] No debug code or console.log statements in production code

### Testing

- [ ] All unit tests pass
- [ ] Integration tests pass
- [ ] Manual testing completed for all features
- [ ] Email sending tested with real SMTP servers
- [ ] Background service tested for at least 24 hours
- [ ] Template rendering tested with various data
- [ ] Error handling tested with invalid inputs
- [ ] Performance testing completed

### Database

- [ ] All migrations are created and tested
- [ ] Migration scripts reviewed for correctness
- [ ] Indexes are properly configured
- [ ] Database backup created before deployment
- [ ] Rollback plan prepared

### Configuration

- [ ] appsettings.json reviewed and updated
- [ ] Encryption key configured securely
- [ ] SMTP settings documented (not in code)
- [ ] Background service intervals configured
- [ ] Logging levels set appropriately
- [ ] Connection strings updated for production

### Security

- [ ] Passwords are encrypted using AES-256
- [ ] Encryption keys stored securely (not in appsettings.json)
- [ ] API endpoints require authentication
- [ ] Tenant isolation verified
- [ ] Role-based access control tested
- [ ] HTTPS enforced for all endpoints
- [ ] SQL injection prevention verified
- [ ] XSS prevention in templates verified

### Documentation

- [ ] API documentation complete
- [ ] User guide created
- [ ] Troubleshooting guide available
- [ ] Deployment instructions documented
- [ ] Configuration guide prepared
- [ ] Known issues documented

---

## Deployment Steps

### 1. Backup Current System

- [ ] Create database backup
- [ ] Backup current application files
- [ ] Document current configuration
- [ ] Test backup restoration process
- [ ] Store backups in secure location

### 2. Prepare Production Environment

- [ ] Verify server requirements met
  - [ ] .NET 10 Runtime installed
  - [ ] SQL Server accessible
  - [ ] SMTP ports (587, 465) open
  - [ ] Sufficient disk space
  - [ ] Adequate memory and CPU

- [ ] Configure environment variables
  - [ ] Database connection string
  - [ ] Encryption key location
  - [ ] Logging configuration
  - [ ] Email service settings

### 3. Deploy Database Changes

```bash
# Run migrations
dotnet ef database update --project src/SporSalonuRandevuSistemi.Infrastructure
```

- [ ] Run database migrations
- [ ] Verify migrations applied successfully
- [ ] Check all tables created
- [ ] Verify indexes created
- [ ] Confirm default email template seeded
- [ ] Test database connectivity

### 4. Deploy Application Code

- [ ] Build application in Release mode
```bash
dotnet build --configuration Release
```

- [ ] Publish application
```bash
dotnet publish --configuration Release --output ./publish
```

- [ ] Copy files to production server
- [ ] Update configuration files
- [ ] Set file permissions correctly
- [ ] Verify all dependencies included

### 5. Configure Application

- [ ] Update appsettings.Production.json
```json
{
  "EmailReminder": {
    "CheckIntervalMinutes": 5,
    "HoursBeforeAppointment": 24,
    "MaxRetryCount": 3,
    "BatchSize": 50
  },
  "Encryption": {
    "KeyName": "EmailPasswordEncryptionKey"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "EmailReminderBackgroundService": "Information"
    }
  }
}
```

- [ ] Configure encryption key in secure storage
- [ ] Set up logging destination
- [ ] Configure CORS if needed
- [ ] Set up health check endpoints

### 6. Deploy Frontend Changes

- [ ] Build React application
```bash
cd client
npm run build
```

- [ ] Copy build files to web server
- [ ] Update API endpoint URLs
- [ ] Verify static assets load correctly
- [ ] Test routing works correctly

### 7. Start Application

- [ ] Start application service
```bash
# Linux with systemd
sudo systemctl start your-app-name

# Windows IIS
# Start application pool

# Docker
docker-compose up -d
```

- [ ] Verify application starts without errors
- [ ] Check application logs
- [ ] Verify background service starts
- [ ] Test health check endpoint

---

## Post-Deployment Verification

### Smoke Tests

- [ ] Application is accessible
- [ ] Login works correctly
- [ ] Navigation menu shows new items
- [ ] Email Settings page loads
- [ ] Email Template page loads
- [ ] Email History page loads

### Functional Tests

#### Email Settings
- [ ] Can view email settings page
- [ ] Can save email settings
- [ ] Password is encrypted in database
- [ ] Can test email connection
- [ ] Test email is received
- [ ] LastTestedAt timestamp updates
- [ ] Can delete email settings

#### Email Templates
- [ ] Can view template editor
- [ ] Can view default template
- [ ] Can save custom template
- [ ] Placeholders are listed
- [ ] Can preview template
- [ ] Preview shows actual data

#### Email Reminders
- [ ] Create new appointment
- [ ] Verify reminder created in database
- [ ] Check ScheduledSendTime is correct (24h before)
- [ ] Cancel appointment
- [ ] Verify reminder status changed to Cancelled

#### Background Service
- [ ] Verify service is running
- [ ] Check logs for service activity
- [ ] Wait for scheduled send time
- [ ] Verify email is sent
- [ ] Check email received
- [ ] Verify status updated to Sent

#### Email History
- [ ] Can view email history
- [ ] Can filter by date range
- [ ] Failed emails are highlighted
- [ ] All columns display correctly

### Performance Tests

- [ ] Page load times acceptable
- [ ] API response times < 500ms
- [ ] Background service processes emails within 5 minutes
- [ ] Database queries are optimized
- [ ] No memory leaks detected
- [ ] CPU usage is reasonable

### Security Tests

- [ ] Cannot access email settings without authentication
- [ ] Cannot access other tenant's data
- [ ] Passwords are encrypted in database
- [ ] API endpoints require proper roles
- [ ] HTTPS is enforced
- [ ] No sensitive data in logs

---

## Monitoring Setup

### Application Monitoring

- [ ] Set up application performance monitoring
- [ ] Configure error tracking
- [ ] Set up log aggregation
- [ ] Create dashboards for key metrics
- [ ] Configure alerts for errors

### Email Monitoring

- [ ] Monitor email delivery rate
- [ ] Track failed email count
- [ ] Alert on high failure rate
- [ ] Monitor background service health
- [ ] Track email sending volume

### Database Monitoring

- [ ] Monitor database performance
- [ ] Track query execution times
- [ ] Monitor table sizes
- [ ] Set up alerts for slow queries
- [ ] Monitor connection pool usage

### Key Metrics to Track

- [ ] Email delivery success rate
- [ ] Average email sending time
- [ ] Background service uptime
- [ ] Failed email count per day
- [ ] API response times
- [ ] Database query performance

---

## Rollback Plan

### If Deployment Fails

1. **Stop Application**
```bash
sudo systemctl stop your-app-name
```

2. **Restore Database**
```sql
-- Restore from backup
RESTORE DATABASE YourDatabase 
FROM DISK = 'path/to/backup.bak'
WITH REPLACE;
```

3. **Restore Application Files**
```bash
# Restore previous version
cp -r /backup/previous-version/* /app/current/
```

4. **Restart Application**
```bash
sudo systemctl start your-app-name
```

5. **Verify Rollback**
- [ ] Application starts successfully
- [ ] Database is accessible
- [ ] Previous functionality works
- [ ] No data loss occurred

### Rollback Checklist

- [ ] Database backup is available
- [ ] Previous application version is backed up
- [ ] Rollback procedure is documented
- [ ] Rollback has been tested
- [ ] Team knows how to execute rollback

---

## User Communication

### Before Deployment

- [ ] Notify users of upcoming deployment
- [ ] Communicate expected downtime
- [ ] Provide timeline for deployment
- [ ] Share new feature information

### After Deployment

- [ ] Announce new features available
- [ ] Share user guide link
- [ ] Provide support contact information
- [ ] Request feedback on new features

### Communication Template

```
Subject: New Feature: Automatic Email Reminders

Dear Studio Administrators,

We're excited to announce a new feature in the appointment system: 
Automatic Email Reminders!

What's New:
- Customers will automatically receive reminder emails 24 hours before 
  their appointments
- You can configure your own email settings
- Customize email templates to match your studio's brand
- View history of all sent emails

Getting Started:
1. Go to "Email Ayarları" to configure your email settings
2. Test the connection to ensure emails will send
3. (Optional) Customize your email template in "Email Şablonu"
4. View sent emails in "Email Geçmişi"

Documentation:
- User Guide: [link]
- Troubleshooting: [link]

Support:
If you have any questions or issues, please contact [support email].

Thank you!
```

---

## Training

### Administrator Training

- [ ] Schedule training session
- [ ] Prepare training materials
- [ ] Demonstrate email settings configuration
- [ ] Show template customization
- [ ] Explain email history
- [ ] Cover troubleshooting basics
- [ ] Answer questions

### Training Topics

1. **Email Settings Configuration**
   - How to enter SMTP settings
   - Testing email connection
   - Common email providers setup

2. **Template Customization**
   - Understanding placeholders
   - Editing templates
   - Previewing emails

3. **Monitoring and Troubleshooting**
   - Viewing email history
   - Understanding status types
   - Basic troubleshooting steps

---

## Post-Deployment Tasks

### Week 1

- [ ] Monitor application logs daily
- [ ] Check email delivery rates
- [ ] Review failed emails
- [ ] Address any issues immediately
- [ ] Collect user feedback
- [ ] Update documentation based on feedback

### Week 2-4

- [ ] Continue monitoring key metrics
- [ ] Analyze email delivery patterns
- [ ] Optimize performance if needed
- [ ] Address any reported issues
- [ ] Plan improvements based on feedback

### Month 1

- [ ] Review overall system performance
- [ ] Analyze email delivery statistics
- [ ] Gather user satisfaction feedback
- [ ] Document lessons learned
- [ ] Plan future enhancements

---

## Success Criteria

The deployment is considered successful when:

- [ ] All smoke tests pass
- [ ] All functional tests pass
- [ ] Email delivery rate > 95%
- [ ] No critical bugs reported
- [ ] Background service runs continuously
- [ ] Performance meets requirements
- [ ] Users can configure settings successfully
- [ ] Emails are received by customers
- [ ] No security issues identified
- [ ] Monitoring is in place and working

---

## Known Issues and Limitations

Document any known issues:

1. **Issue**: [Description]
   - **Impact**: [Low/Medium/High]
   - **Workaround**: [If available]
   - **Fix planned**: [Yes/No, Timeline]

2. **Limitation**: [Description]
   - **Impact**: [Description]
   - **Future enhancement**: [If planned]

---

## Emergency Contacts

- **System Administrator**: [Name, Phone, Email]
- **Database Administrator**: [Name, Phone, Email]
- **Development Team Lead**: [Name, Phone, Email]
- **On-Call Support**: [Phone, Email]

---

## Sign-Off

### Deployment Team

- [ ] Developer: _________________ Date: _______
- [ ] QA Lead: _________________ Date: _______
- [ ] System Admin: _________________ Date: _______
- [ ] Project Manager: _________________ Date: _______

### Approval

- [ ] Technical Lead: _________________ Date: _______
- [ ] Product Owner: _________________ Date: _______

---

## Appendix

### Configuration Files

#### appsettings.Production.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=prod-server;Database=AppointmentDB;..."
  },
  "EmailReminder": {
    "CheckIntervalMinutes": 5,
    "HoursBeforeAppointment": 24,
    "MaxRetryCount": 3,
    "BatchSize": 50
  },
  "Encryption": {
    "KeyName": "EmailPasswordEncryptionKey"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  }
}
```

### Database Migration Commands

```bash
# Create migration
dotnet ef migrations add MigrationName --project Infrastructure

# Update database
dotnet ef database update --project Infrastructure

# Rollback migration
dotnet ef database update PreviousMigrationName --project Infrastructure

# Generate SQL script
dotnet ef migrations script --project Infrastructure --output migration.sql
```

### Useful Commands

```bash
# Check application status
sudo systemctl status your-app-name

# View logs
sudo journalctl -u your-app-name -f

# Restart application
sudo systemctl restart your-app-name

# Check database connection
sqlcmd -S server -U user -P password -Q "SELECT 1"
```

---

**Last Updated**: November 28, 2024
**Version**: 1.0
