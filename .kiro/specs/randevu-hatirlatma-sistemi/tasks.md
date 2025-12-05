# Implementation Plan

- [x] 1. Set up domain entities and enums





  - Create EmailReminder entity with all required properties
  - Create TenantEmailSettings entity for SMTP configuration
  - Create EmailTemplate entity for customizable templates
  - Create EmailReminderStatus enum (Pending, Sent, Failed, Cancelled)
  - Add navigation properties to existing entities (Appointment, Customer, Tenant)
  - _Requirements: 1.1, 2.1, 6.1_

- [x] 2. Create database migration





  - Generate EF Core migration for new tables (EmailReminders, TenantEmailSettings, EmailTemplates)
  - Add indexes for performance (ScheduledSendTime+Status, AppointmentId, TenantId)
  - Apply migration to database
  - _Requirements: 1.1, 2.1, 5.1, 6.1_

- [x] 3. Implement repository interfaces and implementations




  - [x] 3.1 Create IEmailReminderRepository interface with query methods


    - GetPendingRemindersAsync(DateTime currentTime)
    - GetByAppointmentIdAsync(int appointmentId)
    - GetReminderHistoryAsync(int tenantId, DateTime startDate, DateTime endDate)
    - _Requirements: 1.2, 1.5, 5.2_

  - [x] 3.2 Implement EmailReminderRepository with EF Core


    - Implement all interface methods with proper includes
    - Use AsNoTracking for read-only queries
    - _Requirements: 1.2, 1.5, 5.2_

  - [x] 3.3 Create IEmailSettingsRepository interface


    - GetByTenantIdAsync, CreateAsync, UpdateAsync, DeleteAsync
    - _Requirements: 2.1_

  - [x] 3.4 Implement EmailSettingsRepository


    - Implement CRUD operations
    - _Requirements: 2.1_

  - [x] 3.5 Create IEmailTemplateRepository interface


    - GetByTenantIdAsync, CreateAsync, UpdateAsync, GetDefaultTemplateAsync
    - _Requirements: 6.1_

  - [x] 3.6 Implement EmailTemplateRepository


    - Implement CRUD operations with default template support
    - _Requirements: 6.1, 6.4_

- [x] 4. Implement encryption service for password security





  - [x] 4.1 Create IEncryptionService interface


    - EncryptAsync(string plainText), DecryptAsync(string encryptedText)
    - _Requirements: 2.2_

  - [x] 4.2 Implement EncryptionService using AES-256


    - Use System.Security.Cryptography
    - Load encryption key from configuration
    - _Requirements: 2.2_

  - [ ]* 4.3 Write property test for encryption round-trip
    - **Property 7: Password encryption round-trip**
    - **Validates: Requirements 2.2**

- [x] 5. Implement email template service




  - [x] 5.1 Create IEmailTemplateService interface


    - GetTemplateAsync, SaveTemplateAsync, RenderTemplateAsync
    - _Requirements: 6.1, 6.2, 6.3, 6.4_

  - [x] 5.2 Implement EmailTemplateService


    - CRUD operations for templates
    - Template rendering with placeholder replacement
    - Support for {{CustomerName}}, {{AppointmentDate}}, {{TrainerName}}, {{RoomName}}, {{TenantName}}, {{TenantEmail}}, {{TenantPhone}}
    - Fallback to default template if custom template not found
    - _Requirements: 6.1, 6.2, 6.3, 6.4_

  - [ ]* 5.3 Write property test for template persistence
    - **Property 14: Template persistence**
    - **Validates: Requirements 6.1**

  - [ ]* 5.4 Write property test for placeholder support
    - **Property 15: Placeholder support**
    - **Validates: Requirements 6.2**

  - [ ]* 5.5 Write property test for template rendering
    - **Property 16: Template rendering replaces placeholders**
    - **Validates: Requirements 6.3**

  - [ ]* 5.6 Write property test for default template fallback
    - **Property 17: Default template fallback**
    - **Validates: Requirements 6.4**

- [x] 6. Implement email settings service





  - [x] 6.1 Create IEmailSettingsService interface


    - GetSettingsAsync, SaveSettingsAsync, TestConnectionAsync, DeleteSettingsAsync
    - _Requirements: 2.1, 2.2, 2.3_

  - [x] 6.2 Implement EmailSettingsService


    - CRUD operations for email settings
    - Encrypt password before saving
    - Decrypt password when retrieving
    - Validate settings before saving
    - _Requirements: 2.1, 2.2_

  - [x] 6.3 Implement test email functionality

    - Send test email using configured SMTP settings
    - Update LastTestedAt timestamp on success
    - Return clear error messages on failure
    - _Requirements: 2.3_

  - [ ]* 6.4 Write property test for settings persistence
    - **Property 6: Email settings persistence**
    - **Validates: Requirements 2.1**

  - [ ]* 6.5 Write property test for test email timestamp
    - **Property 8: Test email updates timestamp**
    - **Validates: Requirements 2.3**

- [x] 7. Implement core email service






  - [x] 7.1 Create IEmailService interface

    - SendReminderEmailAsync(EmailReminder reminder)
    - SendTestEmailAsync(int tenantId, string recipientEmail)
    - RenderEmailBodyAsync(int appointmentId, int tenantId)
    - _Requirements: 1.2, 1.4, 2.3, 3.1, 3.2, 3.3, 3.4, 3.5_

  - [x] 7.2 Implement EmailService using MailKit


    - Load tenant email settings
    - Create SMTP client with settings
    - Render email body using template service
    - Send email with proper error handling
    - Use tenant's sender email and name
    - _Requirements: 1.2, 1.4, 2.3_

  - [x] 7.3 Implement email content rendering

    - Load appointment with related entities (Customer, Trainer, Room)
    - Load tenant information
    - Render template with all placeholders replaced
    - Generate email subject
    - _Requirements: 3.1, 3.2, 3.3, 3.4, 3.5_

  - [ ]* 7.4 Write property test for correct sender email
    - **Property 4: Correct sender email**
    - **Validates: Requirements 1.4**

  - [ ]* 7.5 Write property test for email content completeness
    - **Property 9: Email content completeness**
    - **Validates: Requirements 3.1, 3.2, 3.3, 3.4**

  - [ ]* 7.6 Write property test for email subject
    - **Property 10: Email subject is non-empty**
    - **Validates: Requirements 3.5**

- [x] 8. Implement email reminder service






  - [x] 8.1 Create IEmailReminderService interface

    - CreateReminderForAppointmentAsync(int appointmentId)
    - CancelReminderForAppointmentAsync(int appointmentId)
    - GetReminderHistoryAsync(DateTime startDate, DateTime endDate)
    - _Requirements: 1.1, 1.5, 5.2_


  - [x] 8.2 Implement EmailReminderService

    - Create reminder when appointment is created
    - Calculate ScheduledSendTime (24 hours before appointment)
    - Cancel reminder when appointment is cancelled
    - Query reminder history with proper filtering
    - _Requirements: 1.1, 1.5, 5.2_

  - [ ]* 8.3 Write property test for reminder creation
    - **Property 1: Reminder creation on appointment**
    - **Validates: Requirements 1.1**

  - [ ]* 8.4 Write property test for reminder cancellation
    - **Property 5: Reminder cancellation on appointment cancellation**
    - **Validates: Requirements 1.5**

  - [ ]* 8.5 Write property test for email history completeness
    - **Property 13: Email history completeness**
    - **Validates: Requirements 5.2, 5.3, 5.4**

- [x] 9. Integrate reminder creation with appointment service





  - [x] 9.1 Update AppointmentService.CreateAppointmentAsync


    - Call EmailReminderService.CreateReminderForAppointmentAsync after appointment creation
    - Handle errors gracefully (log but don't fail appointment creation)
    - _Requirements: 1.1_

  - [x] 9.2 Update AppointmentService.CancelAppointmentAsync


    - Call EmailReminderService.CancelReminderForAppointmentAsync after cancellation
    - Handle errors gracefully
    - _Requirements: 1.5_

  - [x] 9.3 Update AppointmentService.CreateCompensationAppointmentAsync


    - Call EmailReminderService.CreateReminderForAppointmentAsync for compensation appointments
    - _Requirements: 1.1_

- [x] 10. Implement background service for email sending




  - [x] 10.1 Create EmailReminderBackgroundService inheriting from BackgroundService


    - Override ExecuteAsync method
    - Implement timer-based loop (5 minute interval)
    - Use IServiceScope to resolve scoped services
    - _Requirements: 4.1, 4.2_

  - [x] 10.2 Implement email processing logic

    - Query pending reminders where ScheduledSendTime <= current time
    - Process reminders in batches (50 at a time)
    - For each reminder: send email, update status, handle errors
    - _Requirements: 1.2, 4.2_

  - [x] 10.3 Implement retry logic

    - Increment RetryCount on failure
    - Retry up to 3 times
    - Set Status to Failed after max retries
    - Log error message
    - _Requirements: 4.3, 4.4_

  - [x] 10.4 Implement status update logic

    - Update Status to Sent on success
    - Set SentAt timestamp
    - Save changes to database
    - _Requirements: 1.3_

  - [ ]* 10.5 Write property test for email sending at scheduled time
    - **Property 2: Email sending at scheduled time**
    - **Validates: Requirements 1.2**

  - [ ]* 10.6 Write property test for status update
    - **Property 3: Email sending updates status**
    - **Validates: Requirements 1.3, 5.1**

  - [ ]* 10.7 Write property test for retry limit
    - **Property 11: Retry limit enforcement**
    - **Validates: Requirements 4.3**

  - [ ]* 10.8 Write property test for error logging
    - **Property 12: Failed email error logging**
    - **Validates: Requirements 4.4**

- [x] 11. Register services in dependency injection




  - Update Program.cs to register all new services
  - Register EmailReminderBackgroundService as hosted service
  - Register repositories, services, and encryption service
  - Add MailKit dependencies to project
  - _Requirements: 4.1_

- [x] 12. Create DTOs for API




  - Create EmailReminderDto, TenantEmailSettingsDto, SaveEmailSettingsDto
  - Create EmailTemplateDto, SaveEmailTemplateDto
  - Add validation attributes
  - _Requirements: 2.1, 5.2, 6.1_

- [x] 13. Implement email settings API controller





  - [x] 13.1 Create EmailSettingsController


    - GET /api/email-settings - Get current tenant's settings
    - POST /api/email-settings - Save or update settings
    - POST /api/email-settings/test - Send test email
    - DELETE /api/email-settings - Delete settings
    - _Requirements: 2.1, 2.3_

  - [x] 13.2 Add authorization and tenant isolation


    - Require StudioAdmin role
    - Ensure tenant context is properly set
    - _Requirements: 2.1_

- [x] 14. Implement email template API controller





  - [x] 14.1 Create EmailTemplateController


    - GET /api/email-template - Get current tenant's template
    - POST /api/email-template - Save or update template
    - GET /api/email-template/default - Get default template
    - GET /api/email-template/preview/{appointmentId} - Preview rendered template
    - _Requirements: 6.1, 6.2, 6.3_

  - [x] 14.2 Add authorization and tenant isolation


    - Require StudioAdmin role
    - Ensure tenant context is properly set
    - _Requirements: 6.1_

- [x] 15. Implement email reminder history API controller






  - [x] 15.1 Create EmailReminderController

    - GET /api/email-reminders/history - Get reminder history with date range filter
    - GET /api/email-reminders/{id} - Get specific reminder details
    - _Requirements: 5.2, 5.3, 5.4_

  - [x] 15.2 Add authorization and tenant isolation


    - Require StudioAdmin role
    - Ensure tenant context is properly set
    - _Requirements: 5.2_

- [x] 16. Create frontend components for email settings





  - [x] 16.1 Create EmailSettingsForm component


    - Form fields for SMTP host, port, SSL, sender email, sender name, password
    - Save button to submit settings
    - Test connection button
    - Display last tested timestamp
    - _Requirements: 2.1, 2.3_

  - [x] 16.2 Create EmailSettingsPage


    - Integrate EmailSettingsForm
    - Handle API calls for save, test, and delete
    - Display success/error messages
    - _Requirements: 2.1, 2.3_

- [x] 17. Create frontend components for email templates





  - [x] 17.1 Create EmailTemplateEditor component


    - Rich text editor or textarea for template body
    - Subject line input
    - List of available placeholders
    - Preview button
    - Save button
    - _Requirements: 6.1, 6.2_

  - [x] 17.2 Create EmailTemplatePage


    - Integrate EmailTemplateEditor
    - Handle API calls for save and preview
    - Display success/error messages
    - Show default template option
    - _Requirements: 6.1, 6.3, 6.4_

- [x] 18. Create frontend component for email history






  - [x] 18.1 Create EmailHistoryTable component

    - Display list of sent emails
    - Columns: Customer name, appointment date, sent date, status
    - Filter by date range
    - Highlight failed emails
    - _Requirements: 5.2, 5.3, 5.4_


  - [x] 18.2 Create EmailHistoryPage

    - Integrate EmailHistoryTable
    - Handle API calls for history
    - Add date range picker
    - _Requirements: 5.2_

- [x] 19. Add navigation menu items





  - Add "Email Ayarları" menu item for StudioAdmin
  - Add "Email Şablonu" menu item for StudioAdmin
  - Add "Email Geçmişi" menu item for StudioAdmin
  - _Requirements: 2.1, 5.2, 6.1_

- [x] 20. Add configuration settings




  - Add EmailReminder section to appsettings.json
  - Add Encryption section with key name
  - Configure check interval, hours before appointment, max retry count, batch size
  - _Requirements: 1.2, 4.2, 4.3_

- [x] 21. Create default email template seed data





  - Create migration or seed method to insert default template
  - Use HTML template from design document
  - Mark as IsDefault = true
  - _Requirements: 6.4_

- [x] 22. Checkpoint - Ensure all tests pass





  - Ensure all tests pass, ask the user if questions arise.

- [x] 23. Documentation and deployment preparation





  - Update API documentation with new endpoints
  - Add user guide for email settings configuration
  - Add troubleshooting guide for common email issues
  - _Requirements: All_
