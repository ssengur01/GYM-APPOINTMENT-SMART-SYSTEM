# Design Document

## Overview

Randevu hatırlatma sistemi, spor salonu randevu yönetim sistemine entegre edilecek otomatik email bildirimi özelliğidir. Sistem, randevusu olan müşterilere randevu saatinden 24 saat önce otomatik hatırlatma maili gönderecektir. Bu özellik, müşterilerin randevularını unutmasını önleyerek iptal oranlarını azaltmayı ve müşteri memnuniyetini artırmayı hedefler.

Sistem, .NET 10 ve ASP.NET Core üzerinde çalışan mevcut uygulamaya entegre edilecektir. Email gönderimi için SMTP protokolü kullanılacak ve her tenant (stüdyo yöneticisi) kendi email hesabını yapılandırabilecektir.

## Architecture

### High-Level Architecture

```mermaid
graph TB
    A[Appointment Creation] --> B[Email Reminder Queue]
    C[Background Service] --> B
    C --> D[Email Service]
    D --> E[SMTP Server]
    E --> F[Customer Email]
    G[Tenant Email Settings] --> D
    H[Email Template Service] --> D
    I[Email History Repository] --> D
```

### Component Interaction Flow

1. **Randevu Oluşturma**: Yeni randevu oluşturulduğunda, sistem otomatik olarak email hatırlatma kaydı oluşturur
2. **Arka Plan Servisi**: Her 5 dakikada bir gönderilmesi gereken mailleri kontrol eder
3. **Email Gönderimi**: Randevu saatine 24 saat kaldığında mail gönderilir
4. **Durum Takibi**: Gönderim durumu kaydedilir ve gerekirse yeniden deneme yapılır

### Technology Stack

- **Backend Framework**: ASP.NET Core 10
- **Background Service**: IHostedService (BackgroundService)
- **Email**: MailKit / MimeKit (SMTP client)
- **Database**: Entity Framework Core with SQL Server
- **Scheduling**: Timer-based background service

## Components and Interfaces

### 1. Domain Entities

#### EmailReminder Entity
```csharp
public class EmailReminder : BaseEntity
{
    public int AppointmentId { get; set; }
    public int CustomerId { get; set; }
    public DateTime ScheduledSendTime { get; set; }
    public EmailReminderStatus Status { get; set; }
    public int RetryCount { get; set; }
    public DateTime? SentAt { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public Appointment Appointment { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
}

public enum EmailReminderStatus
{
    Pending,
    Sent,
    Failed,
    Cancelled
}
```

#### TenantEmailSettings Entity
```csharp
public class TenantEmailSettings
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; }
    public bool UseSsl { get; set; }
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string EncryptedPassword { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public DateTime? LastTestedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation property
    public Tenant Tenant { get; set; } = null!;
}
```

#### EmailTemplate Entity
```csharp
public class EmailTemplate
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string BodyTemplate { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation property
    public Tenant Tenant { get; set; } = null!;
}
```

### 2. Repositories

#### IEmailReminderRepository
```csharp
public interface IEmailReminderRepository : IRepository<EmailReminder>
{
    Task<IEnumerable<EmailReminder>> GetPendingRemindersAsync(DateTime currentTime);
    Task<IEnumerable<EmailReminder>> GetRemindersByAppointmentIdAsync(int appointmentId);
    Task<IEnumerable<EmailReminder>> GetReminderHistoryAsync(int tenantId, DateTime startDate, DateTime endDate);
    Task<EmailReminder?> GetByAppointmentIdAsync(int appointmentId);
}
```

#### IEmailSettingsRepository
```csharp
public interface IEmailSettingsRepository
{
    Task<TenantEmailSettings?> GetByTenantIdAsync(int tenantId);
    Task<TenantEmailSettings> CreateAsync(TenantEmailSettings settings);
    Task<TenantEmailSettings> UpdateAsync(TenantEmailSettings settings);
    Task<bool> DeleteAsync(int tenantId);
}
```

#### IEmailTemplateRepository
```csharp
public interface IEmailTemplateRepository
{
    Task<EmailTemplate?> GetByTenantIdAsync(int tenantId);
    Task<EmailTemplate> CreateAsync(EmailTemplate template);
    Task<EmailTemplate> UpdateAsync(EmailTemplate template);
    Task<EmailTemplate> GetDefaultTemplateAsync();
}
```

### 3. Services

#### IEmailReminderService
```csharp
public interface IEmailReminderService
{
    Task CreateReminderForAppointmentAsync(int appointmentId);
    Task CancelReminderForAppointmentAsync(int appointmentId);
    Task<IEnumerable<EmailReminderDto>> GetReminderHistoryAsync(DateTime startDate, DateTime endDate);
}
```

#### IEmailService
```csharp
public interface IEmailService
{
    Task<bool> SendReminderEmailAsync(EmailReminder reminder);
    Task<bool> SendTestEmailAsync(int tenantId, string recipientEmail);
    Task<string> RenderEmailBodyAsync(int appointmentId, int tenantId);
}
```

#### IEmailSettingsService
```csharp
public interface IEmailSettingsService
{
    Task<TenantEmailSettingsDto?> GetSettingsAsync();
    Task<TenantEmailSettingsDto> SaveSettingsAsync(SaveEmailSettingsDto dto);
    Task<bool> TestConnectionAsync();
    Task<bool> DeleteSettingsAsync();
}
```

#### IEmailTemplateService
```csharp
public interface IEmailTemplateService
{
    Task<EmailTemplateDto?> GetTemplateAsync();
    Task<EmailTemplateDto> SaveTemplateAsync(SaveEmailTemplateDto dto);
    Task<string> RenderTemplateAsync(int appointmentId);
}
```

#### EmailReminderBackgroundService
```csharp
public class EmailReminderBackgroundService : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Her 5 dakikada bir çalışır
        // Gönderilmesi gereken mailleri kontrol eder
        // Email gönderim işlemini tetikler
    }
}
```

## Data Models

### DTOs

#### EmailReminderDto
```csharp
public class EmailReminderDto
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public DateTime AppointmentDateTime { get; set; }
    public DateTime ScheduledSendTime { get; set; }
    public EmailReminderStatus Status { get; set; }
    public int RetryCount { get; set; }
    public DateTime? SentAt { get; set; }
    public string? ErrorMessage { get; set; }
}
```

#### TenantEmailSettingsDto
```csharp
public class TenantEmailSettingsDto
{
    public int Id { get; set; }
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; }
    public bool UseSsl { get; set; }
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public DateTime? LastTestedAt { get; set; }
}
```

#### SaveEmailSettingsDto
```csharp
public class SaveEmailSettingsDto
{
    [Required]
    public string SmtpHost { get; set; } = string.Empty;
    
    [Required]
    [Range(1, 65535)]
    public int SmtpPort { get; set; }
    
    public bool UseSsl { get; set; } = true;
    
    [Required]
    [EmailAddress]
    public string SenderEmail { get; set; } = string.Empty;
    
    [Required]
    public string SenderName { get; set; } = string.Empty;
    
    [Required]
    public string Password { get; set; } = string.Empty;
}
```

#### EmailTemplateDto
```csharp
public class EmailTemplateDto
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string BodyTemplate { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
}
```

#### SaveEmailTemplateDto
```csharp
public class SaveEmailTemplateDto
{
    [Required]
    public string Subject { get; set; } = string.Empty;
    
    [Required]
    public string BodyTemplate { get; set; } = string.Empty;
}
```

### Database Schema Changes

#### EmailReminders Table
```sql
CREATE TABLE EmailReminders (
    Id INT PRIMARY KEY IDENTITY(1,1),
    TenantId INT NOT NULL,
    AppointmentId INT NOT NULL,
    CustomerId INT NOT NULL,
    ScheduledSendTime DATETIME2 NOT NULL,
    Status INT NOT NULL,
    RetryCount INT NOT NULL DEFAULT 0,
    SentAt DATETIME2 NULL,
    ErrorMessage NVARCHAR(MAX) NULL,
    CreatedAt DATETIME2 NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(Id),
    FOREIGN KEY (AppointmentId) REFERENCES Appointments(Id),
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
);

CREATE INDEX IX_EmailReminders_ScheduledSendTime_Status 
    ON EmailReminders(ScheduledSendTime, Status);
CREATE INDEX IX_EmailReminders_AppointmentId 
    ON EmailReminders(AppointmentId);
```

#### TenantEmailSettings Table
```sql
CREATE TABLE TenantEmailSettings (
    Id INT PRIMARY KEY IDENTITY(1,1),
    TenantId INT NOT NULL UNIQUE,
    SmtpHost NVARCHAR(255) NOT NULL,
    SmtpPort INT NOT NULL,
    UseSsl BIT NOT NULL,
    SenderEmail NVARCHAR(255) NOT NULL,
    SenderName NVARCHAR(255) NOT NULL,
    EncryptedPassword NVARCHAR(MAX) NOT NULL,
    IsEnabled BIT NOT NULL DEFAULT 1,
    LastTestedAt DATETIME2 NULL,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(Id)
);
```

#### EmailTemplates Table
```sql
CREATE TABLE EmailTemplates (
    Id INT PRIMARY KEY IDENTITY(1,1),
    TenantId INT NOT NULL UNIQUE,
    Subject NVARCHAR(500) NOT NULL,
    BodyTemplate NVARCHAR(MAX) NOT NULL,
    IsDefault BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NOT NULL,
    FOREIGN KEY (TenantId) REFERENCES Tenants(Id)
);
```

## Correctness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system-essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*

### Property Reflection

After analyzing all acceptance criteria, the following properties have been identified. Some properties have been consolidated to avoid redundancy:

- Properties 3.1-3.4 (mail content validation) can be combined into a single comprehensive property that validates all required fields in the email content
- Properties 5.2-5.4 (email history display) can be combined into a single property that validates the complete history response
- Property 1.3 and 5.1 are redundant - both test that email sending updates the database record

### Correctness Properties

**Property 1: Reminder creation on appointment**
*For any* appointment that is created, the system should automatically create an EmailReminder record with ScheduledSendTime set to 24 hours before the appointment DateTime
**Validates: Requirements 1.1**

**Property 2: Email sending at scheduled time**
*For any* EmailReminder with Status=Pending and ScheduledSendTime <= current time, the system should send the email and update the Status to Sent
**Validates: Requirements 1.2**

**Property 3: Email sending updates status**
*For any* EmailReminder that is successfully sent, the system should update Status to Sent and set SentAt to the current timestamp
**Validates: Requirements 1.3, 5.1**

**Property 4: Correct sender email**
*For any* email that is sent, the sender email address should match the TenantEmailSettings.SenderEmail for that tenant
**Validates: Requirements 1.4**

**Property 5: Reminder cancellation on appointment cancellation**
*For any* appointment that is cancelled, if an EmailReminder exists with Status=Pending, the system should update its Status to Cancelled
**Validates: Requirements 1.5**

**Property 6: Email settings persistence**
*For any* valid SaveEmailSettingsDto, the system should create or update a TenantEmailSettings record with all fields populated
**Validates: Requirements 2.1**

**Property 7: Password encryption round-trip**
*For any* password string, encrypting then decrypting should produce the original value, and the encrypted value should not equal the plain text
**Validates: Requirements 2.2**

**Property 8: Test email updates timestamp**
*For any* successful test email operation, the system should update TenantEmailSettings.LastTestedAt to the current timestamp
**Validates: Requirements 2.3**

**Property 9: Email content completeness**
*For any* rendered email body, it should contain the appointment date/time, trainer name, room name, and tenant contact information
**Validates: Requirements 3.1, 3.2, 3.3, 3.4**

**Property 10: Email subject is non-empty**
*For any* rendered email, the subject line should be non-empty and contain relevant keywords (e.g., "randevu", "hatırlatma")
**Validates: Requirements 3.5**

**Property 11: Retry limit enforcement**
*For any* EmailReminder that fails to send, the system should retry up to 3 times, incrementing RetryCount each time, and set Status to Failed after the 3rd failure
**Validates: Requirements 4.3**

**Property 12: Failed email error logging**
*For any* EmailReminder with Status=Failed, the ErrorMessage field should be non-empty
**Validates: Requirements 4.4**

**Property 13: Email history completeness**
*For any* email history query result, each EmailReminderDto should have CustomerName, AppointmentDateTime, and Status populated
**Validates: Requirements 5.2, 5.3, 5.4**

**Property 14: Template persistence**
*For any* valid SaveEmailTemplateDto, the system should create or update an EmailTemplate record with Subject and BodyTemplate populated
**Validates: Requirements 6.1**

**Property 15: Placeholder support**
*For any* EmailTemplate, the BodyTemplate should support placeholders like {{AppointmentDate}}, {{TrainerName}}, {{RoomName}}, {{CustomerName}}
**Validates: Requirements 6.2**

**Property 16: Template rendering replaces placeholders**
*For any* appointment and template with placeholders, rendering the template should replace all placeholders with actual appointment data
**Validates: Requirements 6.3**

**Property 17: Default template fallback**
*For any* tenant without a custom EmailTemplate, the system should use the default template when rendering emails
**Validates: Requirements 6.4**


## Error Handling

### Email Sending Errors

1. **SMTP Connection Failures**
   - Retry up to 3 times with exponential backoff
   - Log error details in EmailReminder.ErrorMessage
   - Set Status to Failed after max retries
   - Continue processing other pending emails

2. **Invalid Email Settings**
   - Validate settings before attempting to send
   - Return clear error messages to user
   - Prevent background service from attempting sends with invalid settings

3. **Missing Customer Email**
   - Skip reminder creation if customer email is empty
   - Log warning for monitoring

4. **Template Rendering Errors**
   - Fall back to default template if custom template fails
   - Log error for investigation
   - Ensure email is still sent with default content

### Database Errors

1. **Transaction Failures**
   - Wrap reminder creation in transactions
   - Rollback on failure to maintain consistency
   - Retry transient failures

2. **Concurrency Issues**
   - Use optimistic concurrency for EmailReminder updates
   - Handle race conditions in background service

### Background Service Errors

1. **Service Startup Failures**
   - Log startup errors
   - Retry service initialization
   - Alert administrators if service cannot start

2. **Processing Loop Errors**
   - Catch and log exceptions in processing loop
   - Continue processing other reminders
   - Prevent single failure from stopping entire service

## Testing Strategy

### Unit Testing

Unit tests will verify individual components and business logic:

1. **Service Layer Tests**
   - EmailReminderService: reminder creation, cancellation
   - EmailService: email rendering, sending logic
   - EmailSettingsService: CRUD operations, validation
   - EmailTemplateService: template rendering, placeholder replacement

2. **Repository Tests**
   - Query methods return correct data
   - Filtering and sorting work correctly
   - Database operations succeed

3. **Validation Tests**
   - Email settings validation
   - Template validation
   - DTO validation

4. **Encryption Tests**
   - Password encryption/decryption
   - Encrypted values are not plain text

### Property-Based Testing

Property-based tests will verify universal properties across many inputs using a PBT library. We will use **FsCheck** for .NET, which integrates well with xUnit.

**Configuration**: Each property test should run a minimum of 100 iterations.

**Test Tagging**: Each property-based test must include a comment with this format:
```csharp
// **Feature: randevu-hatirlatma-sistemi, Property {number}: {property_text}**
```

**Property Tests to Implement**:

1. **Property 1**: Reminder creation on appointment
2. **Property 2**: Email sending at scheduled time
3. **Property 3**: Email sending updates status
4. **Property 4**: Correct sender email
5. **Property 5**: Reminder cancellation on appointment cancellation
6. **Property 6**: Email settings persistence
7. **Property 7**: Password encryption round-trip
8. **Property 8**: Test email updates timestamp
9. **Property 9**: Email content completeness
10. **Property 10**: Email subject is non-empty
11. **Property 11**: Retry limit enforcement
12. **Property 12**: Failed email error logging
13. **Property 13**: Email history completeness
14. **Property 14**: Template persistence
15. **Property 15**: Placeholder support
16. **Property 16**: Template rendering replaces placeholders
17. **Property 17**: Default template fallback

### Integration Testing

Integration tests will verify end-to-end workflows:

1. **Appointment to Email Flow**
   - Create appointment → Verify reminder created
   - Cancel appointment → Verify reminder cancelled

2. **Background Service Integration**
   - Service processes pending reminders
   - Emails are sent at correct time
   - Status updates are persisted

3. **Email Settings Flow**
   - Save settings → Test connection → Send email
   - Verify settings are used correctly

4. **Template Customization Flow**
   - Save custom template → Create appointment → Verify custom template used
   - Delete custom template → Verify default template used

### Manual Testing Scenarios

1. **Email Delivery Verification**
   - Send test email and verify receipt
   - Check email formatting in different clients
   - Verify all placeholders are replaced

2. **Background Service Monitoring**
   - Verify service starts on application startup
   - Monitor service logs for errors
   - Verify 5-minute interval timing

3. **Error Scenarios**
   - Invalid SMTP settings
   - Network failures
   - Missing customer emails

## Implementation Notes

### Security Considerations

1. **Password Encryption**
   - Use AES-256 encryption for SMTP passwords
   - Store encryption key in secure configuration (Azure Key Vault, AWS Secrets Manager, or appsettings with user secrets)
   - Never log or expose decrypted passwords

2. **Email Content**
   - Sanitize user input in templates
   - Prevent HTML injection in custom templates
   - Validate email addresses before sending

3. **API Security**
   - Require authentication for all email settings endpoints
   - Ensure tenant isolation (users can only access their own settings)
   - Rate limit test email endpoint to prevent abuse

### Performance Considerations

1. **Background Service**
   - Use efficient queries with proper indexes
   - Batch process reminders (e.g., 50 at a time)
   - Use async/await for non-blocking operations

2. **Database Queries**
   - Index on (ScheduledSendTime, Status) for pending reminders query
   - Index on AppointmentId for quick lookups
   - Use AsNoTracking for read-only queries

3. **Email Sending**
   - Use connection pooling for SMTP
   - Send emails asynchronously
   - Consider queue-based approach for high volume

### Default Email Template

```html
<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8">
    <style>
        body { font-family: Arial, sans-serif; line-height: 1.6; color: #333; }
        .container { max-width: 600px; margin: 0 auto; padding: 20px; }
        .header { background-color: #4CAF50; color: white; padding: 20px; text-align: center; }
        .content { padding: 20px; background-color: #f9f9f9; }
        .appointment-details { background-color: white; padding: 15px; margin: 15px 0; border-left: 4px solid #4CAF50; }
        .footer { text-align: center; padding: 20px; font-size: 12px; color: #666; }
    </style>
</head>
<body>
    <div class="container">
        <div class="header">
            <h1>Randevu Hatırlatma</h1>
        </div>
        <div class="content">
            <p>Merhaba {{CustomerName}},</p>
            <p>Yarın randevunuz bulunmaktadır. Detaylar aşağıdadır:</p>
            
            <div class="appointment-details">
                <p><strong>Tarih ve Saat:</strong> {{AppointmentDate}}</p>
                <p><strong>Eğitmen:</strong> {{TrainerName}}</p>
                <p><strong>Salon:</strong> {{RoomName}}</p>
            </div>
            
            <p>Randevunuza zamanında gelmenizi rica ederiz.</p>
            <p>İyi günler dileriz!</p>
        </div>
        <div class="footer">
            <p>{{TenantName}}</p>
            <p>{{TenantEmail}} | {{TenantPhone}}</p>
        </div>
    </div>
</body>
</html>
```

### Placeholder Definitions

The following placeholders are supported in email templates:

- `{{CustomerName}}`: Customer's full name
- `{{AppointmentDate}}`: Appointment date and time (formatted)
- `{{TrainerName}}`: Trainer's full name
- `{{RoomName}}`: Room/salon name
- `{{TenantName}}`: Studio/tenant name
- `{{TenantEmail}}`: Studio contact email
- `{{TenantPhone}}`: Studio contact phone

### Migration Strategy

1. **Phase 1: Core Infrastructure**
   - Add database tables and entities
   - Implement repositories
   - Create basic services

2. **Phase 2: Email Functionality**
   - Implement email service with SMTP
   - Add encryption for passwords
   - Create template rendering

3. **Phase 3: Background Service**
   - Implement background service
   - Add retry logic
   - Integrate with appointment creation

4. **Phase 4: UI and API**
   - Add email settings endpoints
   - Add email template endpoints
   - Add email history endpoints
   - Create frontend components

5. **Phase 5: Testing and Refinement**
   - Write comprehensive tests
   - Performance optimization
   - Error handling improvements

### Dependencies

- **MailKit**: Modern, cross-platform email library for .NET
- **MimeKit**: MIME message creation and parsing
- **FsCheck**: Property-based testing library
- **System.Security.Cryptography**: For password encryption

### Configuration

Add to `appsettings.json`:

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
  }
}
```
