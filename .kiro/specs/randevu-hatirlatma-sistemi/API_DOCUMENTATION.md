# Email Reminder System - API Documentation

## Overview

This document describes the REST API endpoints for the Email Reminder System. All endpoints require authentication and are tenant-isolated.

## Base URL

```
https://your-domain.com/api
```

## Authentication

All endpoints require a valid JWT token in the Authorization header:

```
Authorization: Bearer <your-jwt-token>
```

## Endpoints

### Email Settings

#### Get Email Settings

Retrieves the current tenant's email settings.

**Endpoint:** `GET /api/email-settings`

**Authorization:** StudioAdmin role required

**Response:**

```json
{
  "id": 1,
  "smtpHost": "smtp.gmail.com",
  "smtpPort": 587,
  "useSsl": true,
  "senderEmail": "studio@example.com",
  "senderName": "My Studio",
  "isEnabled": true,
  "lastTestedAt": "2024-11-28T10:30:00Z"
}
```

**Status Codes:**
- `200 OK` - Settings retrieved successfully
- `404 Not Found` - No settings configured for this tenant
- `401 Unauthorized` - Invalid or missing authentication token
- `403 Forbidden` - User does not have StudioAdmin role

---

#### Save Email Settings

Creates or updates email settings for the current tenant.

**Endpoint:** `POST /api/email-settings`

**Authorization:** StudioAdmin role required

**Request Body:**

```json
{
  "smtpHost": "smtp.gmail.com",
  "smtpPort": 587,
  "useSsl": true,
  "senderEmail": "studio@example.com",
  "senderName": "My Studio",
  "password": "your-email-password"
}
```

**Validation Rules:**
- `smtpHost`: Required, non-empty string
- `smtpPort`: Required, integer between 1-65535
- `useSsl`: Boolean (default: true)
- `senderEmail`: Required, valid email format
- `senderName`: Required, non-empty string
- `password`: Required, non-empty string (will be encrypted)

**Response:**

```json
{
  "id": 1,
  "smtpHost": "smtp.gmail.com",
  "smtpPort": 587,
  "useSsl": true,
  "senderEmail": "studio@example.com",
  "senderName": "My Studio",
  "isEnabled": true,
  "lastTestedAt": null
}
```

**Status Codes:**
- `200 OK` - Settings saved successfully
- `400 Bad Request` - Invalid request data
- `401 Unauthorized` - Invalid or missing authentication token
- `403 Forbidden` - User does not have StudioAdmin role

---

#### Test Email Connection

Sends a test email to verify SMTP settings.

**Endpoint:** `POST /api/email-settings/test`

**Authorization:** StudioAdmin role required

**Request Body:**

```json
{
  "recipientEmail": "test@example.com"
}
```

**Response:**

```json
{
  "success": true,
  "message": "Test email sent successfully"
}
```

**Status Codes:**
- `200 OK` - Test email sent successfully
- `400 Bad Request` - Invalid email address or missing settings
- `500 Internal Server Error` - SMTP connection failed

**Error Response Example:**

```json
{
  "success": false,
  "message": "SMTP connection failed: Authentication failed"
}
```

---

#### Delete Email Settings

Deletes the current tenant's email settings.

**Endpoint:** `DELETE /api/email-settings`

**Authorization:** StudioAdmin role required

**Response:**

```json
{
  "success": true,
  "message": "Email settings deleted successfully"
}
```

**Status Codes:**
- `200 OK` - Settings deleted successfully
- `404 Not Found` - No settings found to delete
- `401 Unauthorized` - Invalid or missing authentication token
- `403 Forbidden` - User does not have StudioAdmin role

---

### Email Templates

#### Get Email Template

Retrieves the current tenant's custom email template.

**Endpoint:** `GET /api/email-template`

**Authorization:** StudioAdmin role required

**Response:**

```json
{
  "id": 1,
  "subject": "Randevu Hatırlatma - {{TenantName}}",
  "bodyTemplate": "<html>...</html>",
  "isDefault": false
}
```

**Status Codes:**
- `200 OK` - Template retrieved successfully
- `404 Not Found` - No custom template configured (use default)
- `401 Unauthorized` - Invalid or missing authentication token
- `403 Forbidden` - User does not have StudioAdmin role

---

#### Get Default Email Template

Retrieves the system default email template.

**Endpoint:** `GET /api/email-template/default`

**Authorization:** StudioAdmin role required

**Response:**

```json
{
  "id": 0,
  "subject": "Randevu Hatırlatma",
  "bodyTemplate": "<html>...</html>",
  "isDefault": true
}
```

**Status Codes:**
- `200 OK` - Default template retrieved successfully
- `401 Unauthorized` - Invalid or missing authentication token
- `403 Forbidden` - User does not have StudioAdmin role

---

#### Save Email Template

Creates or updates the email template for the current tenant.

**Endpoint:** `POST /api/email-template`

**Authorization:** StudioAdmin role required

**Request Body:**

```json
{
  "subject": "Randevu Hatırlatma - {{TenantName}}",
  "bodyTemplate": "<html><body>...</body></html>"
}
```

**Validation Rules:**
- `subject`: Required, non-empty string
- `bodyTemplate`: Required, non-empty string

**Supported Placeholders:**
- `{{CustomerName}}` - Customer's full name
- `{{AppointmentDate}}` - Appointment date and time
- `{{TrainerName}}` - Trainer's full name
- `{{RoomName}}` - Room/salon name
- `{{TenantName}}` - Studio name
- `{{TenantEmail}}` - Studio contact email
- `{{TenantPhone}}` - Studio contact phone

**Response:**

```json
{
  "id": 1,
  "subject": "Randevu Hatırlatma - {{TenantName}}",
  "bodyTemplate": "<html><body>...</body></html>",
  "isDefault": false
}
```

**Status Codes:**
- `200 OK` - Template saved successfully
- `400 Bad Request` - Invalid request data
- `401 Unauthorized` - Invalid or missing authentication token
- `403 Forbidden` - User does not have StudioAdmin role

---

#### Preview Email Template

Renders the email template with actual appointment data for preview.

**Endpoint:** `GET /api/email-template/preview/{appointmentId}`

**Authorization:** StudioAdmin role required

**Path Parameters:**
- `appointmentId` (integer) - ID of the appointment to use for preview

**Response:**

```json
{
  "subject": "Randevu Hatırlatma - My Studio",
  "body": "<html><body>Merhaba John Doe, Yarın randevunuz bulunmaktadır...</body></html>"
}
```

**Status Codes:**
- `200 OK` - Preview generated successfully
- `404 Not Found` - Appointment not found
- `401 Unauthorized` - Invalid or missing authentication token
- `403 Forbidden` - User does not have StudioAdmin role or appointment belongs to different tenant

---

### Email Reminder History

#### Get Email History

Retrieves the email reminder history for the current tenant.

**Endpoint:** `GET /api/email-reminders/history`

**Authorization:** StudioAdmin role required

**Query Parameters:**
- `startDate` (optional, ISO 8601 date) - Filter reminders from this date
- `endDate` (optional, ISO 8601 date) - Filter reminders until this date

**Example:**
```
GET /api/email-reminders/history?startDate=2024-11-01&endDate=2024-11-30
```

**Response:**

```json
[
  {
    "id": 1,
    "appointmentId": 123,
    "customerId": 45,
    "customerName": "John Doe",
    "customerEmail": "john@example.com",
    "appointmentDateTime": "2024-11-29T14:00:00Z",
    "scheduledSendTime": "2024-11-28T14:00:00Z",
    "status": "Sent",
    "retryCount": 0,
    "sentAt": "2024-11-28T14:05:00Z",
    "errorMessage": null
  },
  {
    "id": 2,
    "appointmentId": 124,
    "customerId": 46,
    "customerName": "Jane Smith",
    "customerEmail": "jane@example.com",
    "appointmentDateTime": "2024-11-30T10:00:00Z",
    "scheduledSendTime": "2024-11-29T10:00:00Z",
    "status": "Failed",
    "retryCount": 3,
    "sentAt": null,
    "errorMessage": "SMTP connection timeout"
  }
]
```

**Status Values:**
- `Pending` - Email scheduled but not yet sent
- `Sent` - Email sent successfully
- `Failed` - Email failed after maximum retries
- `Cancelled` - Email cancelled (appointment was cancelled)

**Status Codes:**
- `200 OK` - History retrieved successfully
- `401 Unauthorized` - Invalid or missing authentication token
- `403 Forbidden` - User does not have StudioAdmin role

---

#### Get Email Reminder Details

Retrieves details of a specific email reminder.

**Endpoint:** `GET /api/email-reminders/{id}`

**Authorization:** StudioAdmin role required

**Path Parameters:**
- `id` (integer) - ID of the email reminder

**Response:**

```json
{
  "id": 1,
  "appointmentId": 123,
  "customerId": 45,
  "customerName": "John Doe",
  "customerEmail": "john@example.com",
  "appointmentDateTime": "2024-11-29T14:00:00Z",
  "scheduledSendTime": "2024-11-28T14:00:00Z",
  "status": "Sent",
  "retryCount": 0,
  "sentAt": "2024-11-28T14:05:00Z",
  "errorMessage": null
}
```

**Status Codes:**
- `200 OK` - Reminder details retrieved successfully
- `404 Not Found` - Reminder not found
- `401 Unauthorized` - Invalid or missing authentication token
- `403 Forbidden` - User does not have StudioAdmin role or reminder belongs to different tenant

---

## Error Handling

All endpoints follow a consistent error response format:

```json
{
  "error": "Error message description",
  "details": "Additional error details (optional)"
}
```

### Common Error Codes

- `400 Bad Request` - Invalid request data or validation errors
- `401 Unauthorized` - Missing or invalid authentication token
- `403 Forbidden` - User lacks required permissions
- `404 Not Found` - Requested resource not found
- `500 Internal Server Error` - Server-side error

## Rate Limiting

The test email endpoint is rate-limited to prevent abuse:
- Maximum 5 test emails per tenant per hour
- Returns `429 Too Many Requests` if limit exceeded

## Tenant Isolation

All endpoints automatically filter data by the authenticated user's tenant. Users can only access data belonging to their own tenant.

## Background Service

The email reminder background service runs automatically and:
- Checks for pending reminders every 5 minutes
- Sends emails scheduled for the current time or earlier
- Retries failed emails up to 3 times
- Updates reminder status after each attempt

This service requires no API interaction and runs continuously in the background.

## Integration Notes

### Automatic Reminder Creation

Email reminders are automatically created when:
1. A new appointment is created via `POST /api/appointments`
2. A compensation appointment is created after cancellation

The reminder is scheduled for 24 hours before the appointment time.

### Automatic Reminder Cancellation

Email reminders are automatically cancelled when:
1. An appointment is cancelled via `DELETE /api/appointments/{id}`
2. The reminder status changes from `Pending` to `Cancelled`

## Security Considerations

1. **Password Encryption**: SMTP passwords are encrypted using AES-256 before storage
2. **Tenant Isolation**: All queries are automatically filtered by tenant ID
3. **Role-Based Access**: Only StudioAdmin users can access email settings
4. **HTTPS Required**: All API calls should use HTTPS in production
5. **Token Expiration**: JWT tokens expire after configured duration

## Example Usage

### Complete Setup Flow

```javascript
// 1. Save email settings
const settingsResponse = await fetch('/api/email-settings', {
  method: 'POST',
  headers: {
    'Authorization': `Bearer ${token}`,
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
    smtpHost: 'smtp.gmail.com',
    smtpPort: 587,
    useSsl: true,
    senderEmail: 'studio@example.com',
    senderName: 'My Studio',
    password: 'app-specific-password'
  })
});

// 2. Test connection
const testResponse = await fetch('/api/email-settings/test', {
  method: 'POST',
  headers: {
    'Authorization': `Bearer ${token}`,
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
    recipientEmail: 'admin@example.com'
  })
});

// 3. Customize email template (optional)
const templateResponse = await fetch('/api/email-template', {
  method: 'POST',
  headers: {
    'Authorization': `Bearer ${token}`,
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
    subject: 'Randevu Hatırlatma - {{TenantName}}',
    bodyTemplate: '<html>...</html>'
  })
});

// 4. View email history
const historyResponse = await fetch('/api/email-reminders/history?startDate=2024-11-01', {
  headers: {
    'Authorization': `Bearer ${token}`
  }
});
```

## Support

For additional support or questions about the API, please contact the development team.
