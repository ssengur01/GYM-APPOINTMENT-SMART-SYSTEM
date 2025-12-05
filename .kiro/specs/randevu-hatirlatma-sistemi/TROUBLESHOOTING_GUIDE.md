# Email Reminder System - Troubleshooting Guide

## Overview

This guide helps you diagnose and resolve common issues with the Email Reminder System. Follow the troubleshooting steps for your specific problem.

## Table of Contents

1. [Email Connection Issues](#email-connection-issues)
2. [Email Not Being Sent](#email-not-being-sent)
3. [Email Delivery Issues](#email-delivery-issues)
4. [Template Issues](#template-issues)
5. [Background Service Issues](#background-service-issues)
6. [Performance Issues](#performance-issues)
7. [Error Messages Reference](#error-messages-reference)

---

## Email Connection Issues

### Problem: "Test Connection Failed" Error

#### Symptoms
- Test email button shows an error
- Error message: "SMTP connection failed"
- Cannot verify email settings

#### Possible Causes & Solutions

**1. Incorrect SMTP Host or Port**

**Check:**
- Verify your SMTP host is correct for your email provider
- Confirm the port number matches your provider's requirements

**Common Settings:**
```
Gmail:
  Host: smtp.gmail.com
  Port: 587 (TLS) or 465 (SSL)

Outlook:
  Host: smtp-mail.outlook.com
  Port: 587

Office 365:
  Host: smtp.office365.com
  Port: 587
```

**Solution:**
- Double-check your email provider's documentation
- Try alternative ports (587 vs 465)
- Ensure SSL setting matches the port (587 = TLS, 465 = SSL)

---

**2. Incorrect Username or Password**

**Check:**
- Verify your email address is correct
- Confirm your password is correct
- For Gmail, ensure you're using an app-specific password

**Solution:**
- Re-enter your credentials carefully
- For Gmail: Generate a new app-specific password
- For Outlook: Try logging into webmail to verify credentials
- Reset your email password if necessary

---

**3. Two-Factor Authentication (2FA) Enabled**

**Check:**
- Does your email account have 2FA enabled?
- Are you using your regular password instead of an app password?

**Solution for Gmail:**
1. Go to Google Account Security
2. Enable 2-Step Verification if not already enabled
3. Go to App Passwords
4. Generate a new app password for "Mail"
5. Use this 16-character password in the system

**Solution for Outlook:**
1. Go to Microsoft Account Security
2. Generate an app password
3. Use this password in the system

---

**4. "Less Secure Apps" Blocked (Gmail)**

**Check:**
- Are you using a regular Gmail password?
- Is "Less secure app access" disabled?

**Solution:**
- Use app-specific passwords (recommended)
- OR enable "Less secure app access" (not recommended)
- Note: Google is phasing out less secure app access

---

**5. Firewall or Network Issues**

**Check:**
- Is your server behind a firewall?
- Are SMTP ports (587, 465) blocked?
- Is there a proxy server?

**Solution:**
- Contact your network administrator
- Ensure outbound connections on ports 587 and 465 are allowed
- Check if your hosting provider blocks SMTP
- Try from a different network to isolate the issue

---

**6. Email Provider Blocking**

**Check:**
- Has your email provider flagged suspicious activity?
- Are you sending from a new IP address?
- Have you exceeded sending limits?

**Solution:**
- Check your email provider's security alerts
- Verify your account through your email provider
- Wait 24 hours and try again
- Contact your email provider's support

---

### Problem: "Authentication Failed" Error

#### Symptoms
- Error message specifically mentions authentication
- Credentials are rejected

#### Solutions

1. **Verify Credentials**
   - Log into your email account via webmail
   - Ensure the password works there
   - Copy-paste password to avoid typos

2. **Check Account Status**
   - Ensure account is not locked or suspended
   - Check for security alerts from your provider
   - Verify account is in good standing

3. **Use App-Specific Password**
   - Generate a new app-specific password
   - Use this instead of your main password
   - Delete old app passwords and create new ones

4. **Check Email Provider Settings**
   - Some providers require enabling SMTP access
   - Check if IMAP/SMTP is enabled in your account settings
   - Verify third-party app access is allowed

---

## Email Not Being Sent

### Problem: Emails Stuck in "Pending" Status

#### Symptoms
- Email history shows status as "Pending"
- Scheduled send time has passed
- No emails received by customers

#### Possible Causes & Solutions

**1. Background Service Not Running**

**Check:**
- Is the application running?
- Check application logs for background service errors

**Solution:**
- Restart the application
- Check server logs: `/var/log/application.log`
- Verify background service is registered in Program.cs
- Contact system administrator if service won't start

---

**2. Email Settings Not Configured**

**Check:**
- Go to Email Ayarları (Email Settings)
- Are all fields filled in?
- Has the connection been tested successfully?

**Solution:**
- Complete email settings configuration
- Test the connection
- Ensure "Last Tested" timestamp is recent

---

**3. Scheduled Time Not Yet Reached**

**Check:**
- Compare current time with ScheduledSendTime
- Remember: Emails are sent 24 hours before appointment

**Solution:**
- Wait for the scheduled time
- Background service checks every 5 minutes
- Email will be sent within 5 minutes of scheduled time

---

**4. System Time Incorrect**

**Check:**
- Is the server time correct?
- Is the timezone configured correctly?

**Solution:**
- Verify server time: `date` command on Linux
- Check timezone settings
- Synchronize server time with NTP
- Contact system administrator

---

### Problem: Emails Showing as "Failed"

#### Symptoms
- Email history shows status as "Failed"
- Error message displayed in history
- Retry count shows 3 attempts

#### Solutions

**1. Check Error Message**
- Look at the error message in email history
- See [Error Messages Reference](#error-messages-reference) below
- Follow specific solution for that error

**2. Verify Email Settings**
- Test connection again
- Update settings if needed
- Ensure password hasn't changed

**3. Check Customer Email Address**
- Verify customer email is valid
- Look for typos in email address
- Update customer record if needed

**4. Review Email Provider Limits**
- Check if you've hit sending limits
- Some providers limit emails per day/hour
- Wait and retry later if limit reached

---

### Problem: Emails Not Created for New Appointments

#### Symptoms
- Create appointment but no reminder appears in history
- No "Pending" email for new appointments

#### Solutions

**1. Check Appointment Creation**
- Verify appointment was created successfully
- Check if appointment is in the future
- Ensure appointment has a valid customer with email

**2. Check Application Logs**
- Look for errors during appointment creation
- Check if EmailReminderService is being called
- Review exception logs

**3. Verify Customer Has Email**
- Open customer record
- Ensure email field is not empty
- Update customer email if missing

**4. Check Database**
- Query EmailReminders table
- Verify record was created
- Check if TenantId is correct

---

## Email Delivery Issues

### Problem: Customers Not Receiving Emails

#### Symptoms
- Email history shows "Sent"
- Customers report not receiving emails
- No bounce-back messages

#### Solutions

**1. Check Spam/Junk Folders**
- Ask customers to check spam folder
- Add sender email to contacts
- Mark email as "Not Spam"

**2. Email Provider Filtering**
- Some providers aggressively filter emails
- Check if emails are being blocked
- Verify sender reputation

**3. Improve Email Deliverability**
- Use a professional email address
- Avoid spam trigger words in subject/body
- Include unsubscribe option
- Authenticate your domain (SPF, DKIM)

**4. Verify Customer Email Address**
- Check for typos in customer email
- Verify email domain exists
- Test sending to that address manually

**5. Check Email Content**
- Avoid excessive links
- Don't use all caps in subject
- Include plain text version
- Avoid spam trigger words

---

### Problem: Emails Going to Spam

#### Symptoms
- Emails consistently end up in spam
- Low delivery rate
- Customers report finding emails in junk

#### Solutions

**1. Improve Sender Reputation**
- Use consistent sender email
- Don't change sender email frequently
- Build sending history gradually

**2. Authenticate Your Domain**
- Set up SPF record
- Configure DKIM signing
- Add DMARC policy
- Contact your email provider for help

**3. Improve Email Content**
- Use professional template
- Include physical address
- Add unsubscribe link
- Avoid spam trigger words:
  - "Free", "Act now", "Limited time"
  - Excessive exclamation marks
  - All caps text

**4. Warm Up Your Email**
- Start with low volume
- Gradually increase sending
- Monitor bounce rates
- Maintain good sending practices

**5. Use Dedicated Email Service**
- Consider using SendGrid, Mailgun, or similar
- These services have better deliverability
- They handle authentication automatically
- Provide delivery analytics

---

## Template Issues

### Problem: Placeholders Not Being Replaced

#### Symptoms
- Email shows `{{CustomerName}}` instead of actual name
- Placeholders appear as literal text
- Template not rendering correctly

#### Solutions

**1. Check Placeholder Syntax**
- Ensure double curly braces: `{{PlaceholderName}}`
- Check for typos in placeholder names
- Verify exact spelling (case-sensitive)

**Valid Placeholders:**
```
{{CustomerName}}
{{AppointmentDate}}
{{TrainerName}}
{{RoomName}}
{{TenantName}}
{{TenantEmail}}
{{TenantPhone}}
```

**2. Verify Appointment Data**
- Check if appointment has all required data
- Ensure customer, trainer, room are assigned
- Verify tenant information is complete

**3. Test with Preview**
- Use the preview feature
- Select a complete appointment
- Verify all data is present

**4. Check for HTML Encoding**
- Ensure placeholders are not HTML-encoded
- Don't use `&lbrace;&lbrace;` - use `{{`
- Check template source code

---

### Problem: Email Formatting Issues

#### Symptoms
- Email looks broken or poorly formatted
- HTML not rendering correctly
- Layout issues on mobile

#### Solutions

**1. Validate HTML**
- Check for unclosed tags
- Ensure proper HTML structure
- Use an HTML validator

**2. Use Simple HTML**
- Avoid complex CSS
- Use inline styles
- Stick to basic HTML tags
- Test in multiple email clients

**3. Mobile-Friendly Design**
- Use responsive design
- Avoid fixed widths
- Use large, readable fonts
- Test on mobile devices

**4. Use Default Template as Base**
- Start with the default template
- Make incremental changes
- Test after each change
- Keep it simple

---

### Problem: Template Not Saving

#### Symptoms
- Save button doesn't work
- Changes not persisted
- Error when saving template

#### Solutions

**1. Check Required Fields**
- Subject must not be empty
- Body template must not be empty
- Both fields are required

**2. Check HTML Validity**
- Ensure HTML is well-formed
- Remove any invalid characters
- Check for script tags (may be blocked)

**3. Check Field Length**
- Subject has maximum length
- Body template has maximum length
- Reduce content if too long

**4. Check Permissions**
- Ensure you have StudioAdmin role
- Verify you're logged in
- Check session hasn't expired

---

## Background Service Issues

### Problem: Background Service Not Starting

#### Symptoms
- No emails being sent automatically
- Application logs show service errors
- Service not running

#### Solutions

**1. Check Application Logs**
```bash
# Linux
tail -f /var/log/application.log

# Windows
# Check Event Viewer or application log file
```

**2. Verify Service Registration**
- Check Program.cs
- Ensure EmailReminderBackgroundService is registered
- Verify it's added as hosted service

**3. Check for Startup Errors**
- Look for exceptions during startup
- Check dependency injection configuration
- Verify all required services are registered

**4. Restart Application**
```bash
# Linux with systemd
sudo systemctl restart your-app-name

# Windows IIS
iisreset

# Docker
docker restart container-name
```

---

### Problem: Background Service Stopping Unexpectedly

#### Symptoms
- Service runs for a while then stops
- Emails stop being sent
- No obvious errors

#### Solutions

**1. Check for Unhandled Exceptions**
- Review application logs
- Look for exception stack traces
- Fix any bugs in email sending logic

**2. Check Resource Limits**
- Monitor memory usage
- Check CPU usage
- Verify database connections aren't exhausted

**3. Implement Better Error Handling**
- Ensure exceptions are caught
- Log errors but continue processing
- Don't let one failure stop entire service

**4. Monitor Service Health**
- Set up health checks
- Configure automatic restart on failure
- Alert administrators of issues

---

## Performance Issues

### Problem: Slow Email Sending

#### Symptoms
- Emails take long time to send
- Background service is slow
- System performance degraded

#### Solutions

**1. Check Batch Size**
- Default batch size is 50
- Reduce if system is slow
- Increase if system can handle more

**2. Optimize Database Queries**
- Ensure indexes are in place
- Use AsNoTracking for read queries
- Check query execution plans

**3. Check Network Latency**
- Test connection to SMTP server
- Check network speed
- Consider using local SMTP relay

**4. Monitor System Resources**
- Check CPU usage
- Monitor memory usage
- Verify database performance
- Check disk I/O

---

### Problem: High Database Load

#### Symptoms
- Database queries are slow
- High CPU on database server
- Timeouts when querying email history

#### Solutions

**1. Verify Indexes**
```sql
-- Check if indexes exist
SELECT * FROM sys.indexes 
WHERE object_id = OBJECT_ID('EmailReminders');

-- Should have indexes on:
-- (ScheduledSendTime, Status)
-- (AppointmentId)
-- (TenantId)
```

**2. Optimize Queries**
- Use pagination for history queries
- Limit date ranges
- Use AsNoTracking for read-only queries

**3. Archive Old Data**
- Move old email records to archive table
- Keep only recent data in main table
- Implement data retention policy

**4. Database Maintenance**
- Update statistics
- Rebuild indexes
- Check for fragmentation

---

## Error Messages Reference

### SMTP Errors

| Error Message | Cause | Solution |
|--------------|-------|----------|
| "SMTP connection timeout" | Network issue or wrong host | Check SMTP host, verify network connectivity |
| "Authentication failed" | Wrong credentials | Verify email and password, use app-specific password |
| "Mailbox unavailable" | Invalid recipient email | Check customer email address |
| "Relay access denied" | SMTP server doesn't allow relay | Use authenticated SMTP, check server settings |
| "Connection refused" | Wrong port or firewall | Check port number, verify firewall rules |
| "SSL/TLS negotiation failed" | SSL setting mismatch | Match SSL setting with port (587=TLS, 465=SSL) |
| "Message too large" | Email exceeds size limit | Reduce email size, remove large images |
| "Sender address rejected" | Invalid sender email | Verify sender email is valid and authorized |
| "Too many recipients" | Exceeded recipient limit | Send to fewer recipients at once |
| "Service unavailable" | SMTP server down | Wait and retry, contact email provider |

### Application Errors

| Error Message | Cause | Solution |
|--------------|-------|----------|
| "Email settings not configured" | No SMTP settings | Configure email settings |
| "Template not found" | Missing template | Create template or use default |
| "Appointment not found" | Invalid appointment ID | Verify appointment exists |
| "Customer email is empty" | No email for customer | Add email to customer record |
| "Encryption key not found" | Missing config | Check appsettings.json for encryption key |
| "Database connection failed" | Database issue | Check database connectivity |
| "Tenant not found" | Invalid tenant context | Verify user is logged in correctly |
| "Unauthorized access" | Permission issue | Ensure user has StudioAdmin role |

---

## Diagnostic Checklist

Use this checklist to systematically diagnose issues:

### Email Not Sending Checklist

- [ ] Email settings are configured
- [ ] Test connection succeeds
- [ ] Background service is running
- [ ] Appointment has valid customer email
- [ ] Scheduled send time has passed
- [ ] No errors in application logs
- [ ] Database connection is working
- [ ] SMTP credentials are correct
- [ ] Firewall allows SMTP ports
- [ ] Email provider allows sending

### Email Delivery Checklist

- [ ] Email shows as "Sent" in history
- [ ] Customer email address is correct
- [ ] Checked spam/junk folder
- [ ] Sender email is professional
- [ ] Email content is appropriate
- [ ] No spam trigger words used
- [ ] Domain authentication configured
- [ ] Sender reputation is good

### Template Issues Checklist

- [ ] Placeholders use correct syntax
- [ ] All required data is present
- [ ] HTML is valid
- [ ] Template saves successfully
- [ ] Preview shows correct data
- [ ] Mobile-friendly design
- [ ] No script tags or invalid content

---

## Getting Additional Help

If you've tried all troubleshooting steps and still have issues:

### 1. Gather Information

Collect the following before contacting support:

- Error messages (exact text)
- Screenshots of the issue
- Application logs
- Email history showing the problem
- Steps to reproduce the issue
- When the problem started
- What changed before the problem started

### 2. Check Application Logs

```bash
# Linux
tail -n 100 /var/log/application.log

# Windows Event Viewer
# Look for application errors
```

### 3. Check Database

```sql
-- Check recent email reminders
SELECT TOP 10 * FROM EmailReminders 
ORDER BY CreatedAt DESC;

-- Check failed emails
SELECT * FROM EmailReminders 
WHERE Status = 3 -- Failed
ORDER BY CreatedAt DESC;

-- Check email settings
SELECT * FROM TenantEmailSettings 
WHERE TenantId = YOUR_TENANT_ID;
```

### 4. Contact Support

Provide support with:
- Description of the problem
- Error messages
- Log excerpts
- Database query results
- Steps you've already tried

---

## Prevention Best Practices

### Regular Maintenance

1. **Weekly Tasks**
   - Review email history for failures
   - Check delivery rates
   - Monitor background service logs

2. **Monthly Tasks**
   - Test email connection
   - Review and update templates
   - Check for system updates
   - Archive old email records

3. **Quarterly Tasks**
   - Review email provider settings
   - Update credentials if needed
   - Audit email deliverability
   - Review and optimize performance

### Monitoring

Set up monitoring for:
- Background service health
- Email delivery rate
- Failed email count
- System performance metrics
- Database query performance

### Documentation

Keep records of:
- Email provider settings
- Configuration changes
- Issues and resolutions
- Performance baselines
- Maintenance activities

---

## Version History

**Version 1.0** - November 28, 2024
- Initial troubleshooting guide
- Common issues and solutions
- Error message reference

---

For additional support, refer to:
- [User Guide](USER_GUIDE.md) - General usage instructions
- [API Documentation](API_DOCUMENTATION.md) - Technical API details
- System Administrator - For server and infrastructure issues
