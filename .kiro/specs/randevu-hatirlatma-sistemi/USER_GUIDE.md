# Email Reminder System - User Guide

## Overview

The Email Reminder System automatically sends reminder emails to customers 24 hours before their scheduled appointments. This guide will help you configure and use the system effectively.

## Table of Contents

1. [Getting Started](#getting-started)
2. [Configuring Email Settings](#configuring-email-settings)
3. [Customizing Email Templates](#customizing-email-templates)
4. [Viewing Email History](#viewing-email-history)
5. [Best Practices](#best-practices)
6. [FAQ](#faq)

---

## Getting Started

### Prerequisites

Before you can use the email reminder system, you need:

1. **StudioAdmin Role**: Only studio administrators can configure email settings
2. **Email Account**: A valid email account with SMTP access (Gmail, Outlook, etc.)
3. **SMTP Credentials**: Your email provider's SMTP server details

### Initial Setup Steps

1. Log in to the system with your StudioAdmin account
2. Navigate to **Email Ayarları** (Email Settings) from the main menu
3. Configure your SMTP settings
4. Test the connection
5. (Optional) Customize your email template

---

## Configuring Email Settings

### Step 1: Access Email Settings

1. Click on **Email Ayarları** in the navigation menu
2. You'll see the email settings configuration form

### Step 2: Enter SMTP Information

Fill in the following fields:

#### SMTP Host (SMTP Sunucusu)
The address of your email provider's SMTP server.

**Common SMTP Hosts:**
- Gmail: `smtp.gmail.com`
- Outlook/Hotmail: `smtp-mail.outlook.com`
- Yahoo: `smtp.mail.yahoo.com`
- Custom domain: Contact your email provider

#### SMTP Port (SMTP Portu)
The port number for SMTP connection.

**Common Ports:**
- `587` - TLS/STARTTLS (recommended)
- `465` - SSL
- `25` - Non-encrypted (not recommended)

#### Use SSL (SSL Kullan)
Enable this option for secure email transmission. **Recommended: Always enabled**

#### Sender Email (Gönderici Email)
The email address that will appear as the sender of reminder emails.

**Example:** `studio@example.com`

**Important:** This must be a valid email address that you have access to.

#### Sender Name (Gönderici Adı)
The name that will appear as the sender in customers' inboxes.

**Example:** `My Fitness Studio`

#### Password (Şifre)
Your email account password or app-specific password.

**Security Note:** Your password is encrypted before being stored in the database.

### Step 3: Save Settings

1. Click the **Kaydet** (Save) button
2. Wait for the confirmation message
3. Your settings are now saved

### Step 4: Test Connection

1. Click the **Bağlantıyı Test Et** (Test Connection) button
2. A test email will be sent to your sender email address
3. Check your inbox to confirm receipt
4. If successful, you'll see a success message and the "Last Tested" timestamp will update

**Troubleshooting:** If the test fails, see the [Troubleshooting Guide](#troubleshooting-guide) section.

---

## Setting Up Gmail for Email Reminders

Gmail requires special configuration for third-party applications:

### Option 1: App-Specific Password (Recommended)

1. Enable 2-Step Verification on your Google account
2. Go to [Google Account Security](https://myaccount.google.com/security)
3. Click on **2-Step Verification**
4. Scroll down to **App passwords**
5. Generate a new app password for "Mail"
6. Use this 16-character password in the system (not your regular Gmail password)

### Option 2: Less Secure Apps (Not Recommended)

1. Go to [Less secure app access](https://myaccount.google.com/lesssecureapps)
2. Turn on "Allow less secure apps"
3. Use your regular Gmail password

**Note:** Google may disable this option in the future. App-specific passwords are more secure.

### Gmail Settings Summary

```
SMTP Host: smtp.gmail.com
SMTP Port: 587
Use SSL: Yes
Sender Email: your-email@gmail.com
Sender Name: Your Studio Name
Password: Your app-specific password
```

---

## Setting Up Outlook/Hotmail

### Outlook.com / Hotmail Configuration

1. Ensure your account has SMTP access enabled
2. Use the following settings:

```
SMTP Host: smtp-mail.outlook.com
SMTP Port: 587
Use SSL: Yes
Sender Email: your-email@outlook.com
Sender Name: Your Studio Name
Password: Your Outlook password
```

### Microsoft 365 / Office 365

If you have a custom domain with Microsoft 365:

```
SMTP Host: smtp.office365.com
SMTP Port: 587
Use SSL: Yes
Sender Email: your-email@yourdomain.com
Sender Name: Your Studio Name
Password: Your Microsoft 365 password
```

---

## Customizing Email Templates

### Accessing the Template Editor

1. Click on **Email Şablonu** (Email Template) in the navigation menu
2. You'll see the template editor with the current template

### Understanding Placeholders

Placeholders are special tags that get replaced with actual appointment data when emails are sent.

**Available Placeholders:**

| Placeholder | Description | Example Output |
|------------|-------------|----------------|
| `{{CustomerName}}` | Customer's full name | "John Doe" |
| `{{AppointmentDate}}` | Appointment date and time | "29 Kasım 2024, 14:00" |
| `{{TrainerName}}` | Trainer's full name | "Jane Smith" |
| `{{RoomName}}` | Room/salon name | "Yoga Studio A" |
| `{{TenantName}}` | Your studio name | "My Fitness Studio" |
| `{{TenantEmail}}` | Your contact email | "info@mystudio.com" |
| `{{TenantPhone}}` | Your contact phone | "+90 555 123 4567" |

### Editing the Template

#### Subject Line (Konu)
The email subject line. You can use placeholders here too.

**Example:**
```
Randevu Hatırlatma - {{TenantName}}
```

#### Email Body (Email İçeriği)
The main content of the email. You can use HTML for formatting.

**Basic Example:**
```html
<p>Merhaba {{CustomerName}},</p>

<p>Yarın randevunuz bulunmaktadır:</p>

<p><strong>Tarih ve Saat:</strong> {{AppointmentDate}}</p>
<p><strong>Eğitmen:</strong> {{TrainerName}}</p>
<p><strong>Salon:</strong> {{RoomName}}</p>

<p>Randevunuza zamanında gelmenizi rica ederiz.</p>

<p>İyi günler dileriz,<br>
{{TenantName}}<br>
{{TenantEmail}} | {{TenantPhone}}</p>
```

### Using the Default Template

If you haven't created a custom template, the system uses a default template automatically. You can:

1. Click **Varsayılan Şablonu Görüntüle** (View Default Template) to see it
2. Copy and modify it for your needs
3. Or create your own from scratch

### Previewing Your Template

1. Click **Önizleme** (Preview) button
2. Select an existing appointment from the dropdown
3. See how your template looks with real data
4. Make adjustments as needed

### Saving Your Template

1. Click **Kaydet** (Save) button
2. Wait for confirmation
3. Your custom template is now active and will be used for all future reminder emails

### Reverting to Default

To stop using your custom template and revert to the default:

1. Delete your custom template content
2. Save with empty fields
3. The system will automatically use the default template

---

## Viewing Email History

### Accessing Email History

1. Click on **Email Geçmişi** (Email History) in the navigation menu
2. You'll see a list of all sent and scheduled reminder emails

### Understanding the Email History Table

The table shows the following information:

- **Müşteri Adı** (Customer Name): The recipient's name
- **Randevu Tarihi** (Appointment Date): When the appointment is scheduled
- **Gönderim Tarihi** (Send Date): When the email was sent
- **Durum** (Status): Current status of the email

### Email Status Types

| Status | Description | Color |
|--------|-------------|-------|
| **Pending** (Beklemede) | Email is scheduled but not yet sent | Blue |
| **Sent** (Gönderildi) | Email was sent successfully | Green |
| **Failed** (Başarısız) | Email failed after 3 retry attempts | Red |
| **Cancelled** (İptal Edildi) | Email was cancelled (appointment cancelled) | Gray |

### Filtering by Date Range

1. Use the date picker to select a start date
2. Select an end date
3. Click **Filtrele** (Filter) to view emails in that range
4. Click **Temizle** (Clear) to remove filters

### Viewing Failed Emails

Failed emails are highlighted in red. To see why an email failed:

1. Look for the error message in the details
2. Common reasons include:
   - Invalid SMTP settings
   - Network connectivity issues
   - Invalid customer email address
   - Email provider blocking

---

## How the System Works

### Automatic Reminder Creation

When you create a new appointment:

1. The system automatically creates an email reminder
2. The reminder is scheduled for **24 hours before** the appointment time
3. No manual action is required

**Example:**
- Appointment: November 29, 2024 at 14:00
- Reminder scheduled: November 28, 2024 at 14:00

### Automatic Email Sending

The system has a background service that:

1. Checks for pending reminders every **5 minutes**
2. Sends emails that are due
3. Updates the status to "Sent" on success
4. Retries up to **3 times** if sending fails
5. Marks as "Failed" after 3 unsuccessful attempts

### Automatic Cancellation

If you cancel an appointment:

1. The system automatically cancels the associated email reminder
2. The reminder status changes to "Cancelled"
3. No email will be sent

---

## Best Practices

### Email Settings

1. **Use App-Specific Passwords**: For Gmail, always use app-specific passwords instead of your main password
2. **Test Regularly**: Test your email connection monthly to ensure it's still working
3. **Keep Settings Updated**: If you change your email password, update it in the system immediately
4. **Use Professional Email**: Use a professional email address (e.g., info@yourstudio.com) rather than personal emails

### Email Templates

1. **Keep It Simple**: Clear, concise messages are more effective
2. **Include All Details**: Always include appointment date, time, trainer, and location
3. **Add Contact Info**: Make it easy for customers to reach you with questions
4. **Test Placeholders**: Use the preview feature to ensure all placeholders work correctly
5. **Mobile-Friendly**: Keep emails readable on mobile devices (avoid complex layouts)
6. **Professional Tone**: Maintain a friendly but professional tone

### Customer Communication

1. **Inform Customers**: Let customers know they'll receive reminder emails when they book
2. **Check Spam Folders**: Advise customers to check spam if they don't receive reminders
3. **Provide Opt-Out**: Consider adding an opt-out option for customers who don't want reminders
4. **Verify Email Addresses**: Ensure customer email addresses are correct when creating appointments

### Monitoring

1. **Check Email History Weekly**: Review the email history to identify any issues
2. **Address Failed Emails**: Investigate and resolve failed email issues promptly
3. **Monitor Delivery Rates**: Track what percentage of emails are successfully delivered
4. **Update Settings as Needed**: If you see consistent failures, review your SMTP settings

---

## FAQ

### Q: Why aren't my customers receiving reminder emails?

**A:** Check the following:
1. Are your email settings configured correctly?
2. Did you test the connection successfully?
3. Check the email history - are emails showing as "Sent"?
4. Ask customers to check their spam/junk folders
5. Verify customer email addresses are correct

### Q: Can I change when reminders are sent?

**A:** Currently, reminders are sent 24 hours before appointments. This timing is configured in the system settings and cannot be changed through the UI. Contact your system administrator if you need a different timing.

### Q: What happens if an email fails to send?

**A:** The system automatically retries up to 3 times. If all attempts fail, the email is marked as "Failed" and you can see the error message in the email history.

### Q: Can I send reminders for past appointments?

**A:** No, the system only sends reminders for future appointments. Reminders are automatically scheduled when appointments are created.

### Q: Can I manually send a reminder email?

**A:** Currently, reminders are sent automatically by the system. Manual sending is not supported. However, you can use the "Test Connection" feature to send a test email.

### Q: What if I change my email password?

**A:** You must update your password in the Email Settings page. Go to Email Ayarları, enter your new password, and save the settings.

### Q: Can I use multiple email addresses?

**A:** Each tenant (studio) can configure one email address. All reminder emails will be sent from this address.

### Q: Are email passwords stored securely?

**A:** Yes, all passwords are encrypted using AES-256 encryption before being stored in the database.

### Q: Can I see which customers opened the emails?

**A:** Currently, the system tracks whether emails were sent successfully but does not track open rates or click-through rates.

### Q: What if a customer's email address is invalid?

**A:** The email will fail to send and will be marked as "Failed" in the email history with an error message indicating the invalid address.

### Q: Can I disable email reminders temporarily?

**A:** Yes, you can delete your email settings to disable reminders. Go to Email Ayarları and click the delete button. You can reconfigure them later when you want to re-enable reminders.

### Q: Do reminders work for compensation appointments?

**A:** Yes, when a compensation appointment is created after a cancellation, a reminder email is automatically scheduled for that appointment as well.

### Q: Can I customize reminders for different types of appointments?

**A:** Currently, all appointments use the same email template. Template customization by appointment type is not supported.

### Q: What languages are supported?

**A:** The system interface is in Turkish, but you can write your email template in any language you prefer.

---

## Getting Help

If you encounter issues not covered in this guide:

1. Check the [Troubleshooting Guide](TROUBLESHOOTING_GUIDE.md)
2. Review the [API Documentation](API_DOCUMENTATION.md) for technical details
3. Contact your system administrator
4. Check the email history for specific error messages

---

## Updates and Changes

This guide is for the Email Reminder System version 1.0. Check for updates to this documentation as new features are added.

**Last Updated:** November 28, 2024
