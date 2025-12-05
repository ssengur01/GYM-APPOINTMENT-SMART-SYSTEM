# Email Reminder System - Documentation

## Overview

The Email Reminder System is an automated email notification feature integrated into the sports facility appointment management system. It automatically sends reminder emails to customers 24 hours before their scheduled appointments, helping reduce no-shows and improve customer satisfaction.

## Key Features

- **Automatic Reminder Creation**: Email reminders are automatically created when appointments are booked
- **Scheduled Sending**: Emails are sent exactly 24 hours before the appointment time
- **Customizable Templates**: Studio administrators can customize email templates with their branding
- **SMTP Configuration**: Each studio can configure their own email settings
- **Email History**: Track all sent emails with detailed status information
- **Retry Logic**: Failed emails are automatically retried up to 3 times
- **Secure Password Storage**: SMTP passwords are encrypted using AES-256
- **Background Service**: Emails are sent automatically by a background service

## Documentation

This documentation package includes the following guides:

### For Users

1. **[User Guide](USER_GUIDE.md)** - Complete guide for studio administrators
   - Getting started
   - Configuring email settings
   - Customizing email templates
   - Viewing email history
   - Best practices
   - FAQ

2. **[Troubleshooting Guide](TROUBLESHOOTING_GUIDE.md)** - Solutions for common issues
   - Email connection issues
   - Email not being sent
   - Email delivery problems
   - Template issues
   - Background service issues
   - Error messages reference

### For Developers

3. **[API Documentation](API_DOCUMENTATION.md)** - REST API reference
   - Email Settings endpoints
   - Email Template endpoints
   - Email Reminder History endpoints
   - Authentication and security
   - Error handling
   - Example usage

4. **[Design Document](design.md)** - Technical design and architecture
   - System architecture
   - Component interfaces
   - Data models
   - Correctness properties
   - Testing strategy
   - Implementation notes

5. **[Requirements Document](requirements.md)** - Feature requirements
   - User stories
   - Acceptance criteria
   - Glossary

### For Deployment

6. **[Deployment Checklist](DEPLOYMENT_CHECKLIST.md)** - Deployment guide
   - Pre-deployment checklist
   - Deployment steps
   - Post-deployment verification
   - Monitoring setup
   - Rollback plan

7. **[Implementation Tasks](tasks.md)** - Development task list
   - Completed implementation tasks
   - Task breakdown
   - Requirements mapping

## Quick Start

### For Studio Administrators

1. **Configure Email Settings**
   - Navigate to "Email Ayarları" in the menu
   - Enter your SMTP server details
   - Test the connection
   - See [User Guide](USER_GUIDE.md) for detailed instructions

2. **Customize Email Template (Optional)**
   - Navigate to "Email Şablonu"
   - Edit the subject and body
   - Use placeholders for dynamic content
   - Preview with real appointment data

3. **Monitor Email History**
   - Navigate to "Email Geçmişi"
   - View sent emails and their status
   - Filter by date range
   - Investigate any failed emails

### For Developers

1. **Review the Design**
   - Read [Design Document](design.md)
   - Understand the architecture
   - Review component interfaces

2. **Set Up Development Environment**
   ```bash
   # Clone repository
   git clone [repository-url]
   
   # Restore packages
   dotnet restore
   
   # Run migrations
   dotnet ef database update --project Infrastructure
   
   # Run application
   dotnet run --project API
   ```

3. **Configure Development Settings**
   ```json
   {
     "EmailReminder": {
       "CheckIntervalMinutes": 1,
       "HoursBeforeAppointment": 24,
       "MaxRetryCount": 3,
       "BatchSize": 50
     },
     "Encryption": {
       "KeyName": "EmailPasswordEncryptionKey"
     }
   }
   ```

4. **Run Tests**
   ```bash
   dotnet test
   ```

## System Requirements

### Server Requirements

- **.NET 10 Runtime** or later
- **SQL Server 2019** or later
- **Outbound SMTP access** (ports 587, 465)
- **Minimum 2GB RAM**
- **Minimum 10GB disk space**

### Email Provider Requirements

- SMTP server access
- Valid email account
- For Gmail: App-specific password
- For Outlook: SMTP enabled

### Browser Requirements (Frontend)

- Modern web browser (Chrome, Firefox, Safari, Edge)
- JavaScript enabled
- Cookies enabled

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────┐
│                     Frontend (React)                         │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │Email Settings│  │Email Template│  │Email History │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                    API Layer (ASP.NET Core)                  │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │Settings API  │  │Template API  │  │History API   │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                    Service Layer                             │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │Email Service │  │Template Svc  │  │Reminder Svc  │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
│                                                               │
│  ┌──────────────────────────────────────────────────┐       │
│  │     Background Service (Email Sender)            │       │
│  │     - Checks every 5 minutes                     │       │
│  │     - Sends pending emails                       │       │
│  │     - Handles retries                            │       │
│  └──────────────────────────────────────────────────┘       │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                    Data Layer                                │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │EmailReminders│  │EmailSettings │  │EmailTemplates│      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
                    ┌──────────────┐
                    │ SMTP Server  │
                    └──────────────┘
```

## Key Components

### Backend Components

1. **EmailReminderService**: Manages reminder creation and cancellation
2. **EmailService**: Handles email sending via SMTP
3. **EmailSettingsService**: Manages SMTP configuration
4. **EmailTemplateService**: Handles template rendering
5. **EncryptionService**: Encrypts/decrypts passwords
6. **EmailReminderBackgroundService**: Background worker for sending emails

### Frontend Components

1. **EmailSettingsForm**: SMTP configuration UI
2. **EmailTemplateEditor**: Template customization UI
3. **EmailHistoryTable**: Email history display

### Database Tables

1. **EmailReminders**: Stores reminder records
2. **TenantEmailSettings**: Stores SMTP configuration
3. **EmailTemplates**: Stores custom templates

## Security Features

- **Password Encryption**: AES-256 encryption for SMTP passwords
- **Tenant Isolation**: Each studio can only access their own data
- **Role-Based Access**: Only StudioAdmin users can configure settings
- **HTTPS Required**: All API calls use HTTPS in production
- **Secure Storage**: Encryption keys stored in secure configuration

## Monitoring and Logging

### Key Metrics

- Email delivery success rate
- Failed email count
- Background service uptime
- Average email sending time
- API response times

### Logging

- Application logs: `/var/log/application.log`
- Background service logs: Separate log level configuration
- Email sending attempts and results
- Error details for failed emails

## Support and Maintenance

### Regular Maintenance Tasks

**Weekly:**
- Review email history for failures
- Check delivery rates
- Monitor background service logs

**Monthly:**
- Test email connection
- Review and update templates
- Archive old email records

**Quarterly:**
- Review email provider settings
- Update credentials if needed
- Audit email deliverability

### Getting Help

1. **Check Documentation**
   - [User Guide](USER_GUIDE.md) for usage questions
   - [Troubleshooting Guide](TROUBLESHOOTING_GUIDE.md) for issues
   - [API Documentation](API_DOCUMENTATION.md) for technical details

2. **Check Logs**
   - Application logs for errors
   - Email history for delivery status
   - Background service logs for processing issues

3. **Contact Support**
   - Provide error messages
   - Include relevant log excerpts
   - Describe steps to reproduce issue

## Common Use Cases

### Use Case 1: Initial Setup

1. Studio admin logs in
2. Navigates to Email Settings
3. Enters SMTP configuration
4. Tests connection
5. System starts sending reminders automatically

### Use Case 2: Customize Branding

1. Studio admin navigates to Email Template
2. Views default template
3. Customizes with studio branding
4. Previews with sample appointment
5. Saves custom template

### Use Case 3: Monitor Delivery

1. Studio admin navigates to Email History
2. Filters by date range
3. Reviews sent emails
4. Investigates any failures
5. Takes corrective action if needed

### Use Case 4: Troubleshoot Failed Emails

1. Admin notices failed emails in history
2. Checks error message
3. Consults troubleshooting guide
4. Tests email connection
5. Updates settings if needed
6. Verifies emails start sending again

## Frequently Asked Questions

### General Questions

**Q: When are reminder emails sent?**
A: Exactly 24 hours before the appointment time.

**Q: Can I change the timing?**
A: Currently, the 24-hour timing is fixed. Contact your system administrator for custom timing.

**Q: What happens if an appointment is cancelled?**
A: The reminder email is automatically cancelled and won't be sent.

**Q: Can customers opt out of reminders?**
A: Currently, opt-out is not supported. This may be added in a future version.

### Technical Questions

**Q: Which email providers are supported?**
A: Any provider with SMTP access (Gmail, Outlook, Yahoo, custom domains, etc.)

**Q: Are passwords stored securely?**
A: Yes, passwords are encrypted using AES-256 before storage.

**Q: Can I use a custom domain email?**
A: Yes, as long as you have SMTP access and credentials.

**Q: What happens if the background service stops?**
A: Emails won't be sent until the service restarts. Pending emails will be sent once the service is running again.

## Version History

### Version 1.0 (November 28, 2024)

**Features:**
- Automatic reminder creation on appointment booking
- Scheduled email sending 24 hours before appointments
- SMTP configuration per tenant
- Customizable email templates
- Email history tracking
- Background service for automatic sending
- Retry logic for failed emails
- Password encryption
- Tenant isolation

**Documentation:**
- User Guide
- Troubleshooting Guide
- API Documentation
- Design Document
- Requirements Document
- Deployment Checklist

## Future Enhancements

Potential features for future versions:

- Multiple reminder timing options (48h, 12h, 1h before)
- SMS reminders
- Customer opt-out preferences
- Email open tracking
- Click-through tracking
- A/B testing for templates
- Multi-language support
- Appointment confirmation emails
- Post-appointment follow-up emails
- Bulk email sending for announcements

## Contributing

For developers contributing to this project:

1. Read the [Design Document](design.md)
2. Follow the coding standards
3. Write tests for new features
4. Update documentation
5. Submit pull requests for review

## License

[Your License Information]

## Contact

- **Technical Support**: [support email]
- **Development Team**: [dev team email]
- **Documentation**: [docs email]

---

**Last Updated**: November 28, 2024
**Version**: 1.0
**Status**: Production Ready
