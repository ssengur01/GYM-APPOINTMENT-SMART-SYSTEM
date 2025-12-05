# Security Configuration Guide

## Overview

This guide explains how to securely configure sensitive data for the Spor Salonu Randevu Sistemi in production. All sensitive information (connection strings, JWT keys, encryption keys) should be stored as environment variables rather than in configuration files.

## Table of Contents

1. [Environment Variables Overview](#environment-variables-overview)
2. [Generating Secure Keys](#generating-secure-keys)
3. [Setting Environment Variables in IIS](#setting-environment-variables-in-iis)
4. [Configuration Validation](#configuration-validation)
5. [Security Best Practices](#security-best-practices)

---

## Environment Variables Overview

### Required Environment Variables

The following environment variables must be configured for production deployment:

| Variable Name | Description | Minimum Length | Example |
|--------------|-------------|----------------|---------|
| `ConnectionStrings__DefaultConnection` | SQL Server connection string | N/A | See below |
| `Jwt__Key` | JWT signing key | 32 characters | See generation section |
| `Encryption__Key` | Email encryption key | 32 characters | See generation section |
| `Cors__AllowedOrigins__0` | First allowed CORS origin | N/A | `http://45.13.190.241` |
| `Cors__AllowedOrigins__1` | Second allowed CORS origin | N/A | `http://yourdomain.com` |

### Optional Environment Variables

| Variable Name | Description | Default Value |
|--------------|-------------|---------------|
| `ASPNETCORE_ENVIRONMENT` | Application environment | `Production` |
| `Jwt__Issuer` | JWT issuer | `SporSalonuRandevuSistemi` |
| `Jwt__Audience` | JWT audience | `SporSalonuRandevuSistemiUsers` |
| `Jwt__ExpirationHours` | Token expiration time | `24` |

---

## Generating Secure Keys

### Method 1: Using PowerShell (Recommended)

Generate a secure random key using PowerShell:

```powershell
# Generate a 64-character secure key (recommended for JWT and Encryption)
$bytes = New-Object byte[] 32
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
$key = [Convert]::ToBase64String($bytes)
Write-Host "Generated Key: $key"
```

**Example Output:**
```
Generated Key: 8kJ9mN2pQ5rS7tU0vW3xY6zA1bC4dE7fG9hI2jK5lM8nO1pQ4rS7tU0vW3xY6zA=
```

### Method 2: Using OpenSSL

If OpenSSL is installed:

```bash
# Generate a 64-character base64 encoded key
openssl rand -base64 48
```

### Method 3: Using Online Generator (Less Secure)

For development/testing only, you can use: https://generate-random.org/api-key-generator

**⚠️ WARNING:** Never use online generators for production keys!

### Method 4: Using C# Console Application

Create a simple console app to generate keys:

```csharp
using System;
using System.Security.Cryptography;

class Program
{
    static void Main()
    {
        byte[] keyBytes = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(keyBytes);
        }
        string key = Convert.ToBase64String(keyBytes);
        Console.WriteLine($"Generated Key: {key}");
    }
}
```

### Key Requirements

- **JWT Key**: Minimum 32 characters (256 bits recommended)
- **Encryption Key**: Minimum 32 characters (256 bits recommended)
- **Complexity**: Use base64 encoded random bytes for maximum entropy
- **Uniqueness**: Generate different keys for each environment (dev, staging, production)

---

## Setting Environment Variables in IIS

### Method 1: Using IIS Manager (GUI)

#### Step 1: Open IIS Manager
1. Press `Win + R`, type `inetmgr`, press Enter
2. Navigate to your server in the left panel

#### Step 2: Configure Application Pool Environment Variables
1. Click on **Application Pools** in the left panel
2. Right-click on **SporSalonuAPIPool** (your API's application pool)
3. Select **Advanced Settings**
4. Scroll down to **Environment Variables**
5. Click the **...** button to open the collection editor

#### Step 3: Add Environment Variables
Click **Add** for each variable and enter:

**Example 1: Connection String**
- **Name**: `ConnectionStrings__DefaultConnection`
- **Value**: `Server=45.13.190.241;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=YourSecurePassword123!;TrustServerCertificate=True;MultipleActiveResultSets=true;Min Pool Size=5;Max Pool Size=100;Pooling=true;Connection Timeout=30`

**Example 2: JWT Key**
- **Name**: `Jwt__Key`
- **Value**: `8kJ9mN2pQ5rS7tU0vW3xY6zA1bC4dE7fG9hI2jK5lM8nO1pQ4rS7tU0vW3xY6zA=`

**Example 3: Encryption Key**
- **Name**: `Encryption__Key`
- **Value**: `3pL7qM9nR2sT5uV8wX1yZ4aB6cD9eF2gH5iJ8kL1mN4oP7qR0sT3uV6wX9yZ2aB=`

**Example 4: CORS Origins (Array)**
- **Name**: `Cors__AllowedOrigins__0`
- **Value**: `http://45.13.190.241`

- **Name**: `Cors__AllowedOrigins__1`
- **Value**: `http://yourdomain.com`

#### Step 4: Restart Application Pool
1. Right-click on **SporSalonuAPIPool**
2. Select **Recycle** or **Stop** then **Start**

### Method 2: Using PowerShell Script

Create a PowerShell script to set environment variables:

```powershell
# Set-EnvironmentVariables.ps1

# Import WebAdministration module
Import-Module WebAdministration

$appPoolName = "SporSalonuAPIPool"

# Define environment variables
$envVars = @{
    "ConnectionStrings__DefaultConnection" = "Server=45.13.190.241;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=YOUR_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true;Min Pool Size=5;Max Pool Size=100;Pooling=true;Connection Timeout=30"
    "Jwt__Key" = "YOUR_GENERATED_JWT_KEY_HERE"
    "Encryption__Key" = "YOUR_GENERATED_ENCRYPTION_KEY_HERE"
    "Cors__AllowedOrigins__0" = "http://45.13.190.241"
    "Cors__AllowedOrigins__1" = "http://yourdomain.com"
    "ASPNETCORE_ENVIRONMENT" = "Production"
}

# Get the application pool
$appPool = Get-Item "IIS:\AppPools\$appPoolName"

# Clear existing environment variables (optional)
# $appPool.environmentVariables.Clear()

# Add each environment variable
foreach ($key in $envVars.Keys) {
    $value = $envVars[$key]
    
    # Check if variable already exists
    $existing = $appPool.environmentVariables | Where-Object { $_.name -eq $key }
    
    if ($existing) {
        Write-Host "Updating existing variable: $key"
        $existing.value = $value
    } else {
        Write-Host "Adding new variable: $key"
        $envVar = $appPool.environmentVariables.Add($key, $value)
    }
}

# Save changes
$appPool | Set-Item

# Recycle the application pool to apply changes
Write-Host "Recycling application pool: $appPoolName"
Restart-WebAppPool -Name $appPoolName

Write-Host "Environment variables configured successfully!"
```

**Usage:**
```powershell
# Run as Administrator
.\Set-EnvironmentVariables.ps1
```

### Method 3: Using appcmd.exe (Command Line)

```cmd
REM Set environment variables using appcmd
cd %windir%\system32\inetsrv

REM Set Connection String
appcmd.exe set config -section:system.applicationHost/applicationPools /+"[name='SporSalonuAPIPool'].environmentVariables.[name='ConnectionStrings__DefaultConnection',value='Server=45.13.190.241;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=YOUR_PASSWORD;TrustServerCertificate=True']" /commit:apphost

REM Set JWT Key
appcmd.exe set config -section:system.applicationHost/applicationPools /+"[name='SporSalonuAPIPool'].environmentVariables.[name='Jwt__Key',value='YOUR_JWT_KEY']" /commit:apphost

REM Set Encryption Key
appcmd.exe set config -section:system.applicationHost/applicationPools /+"[name='SporSalonuAPIPool'].environmentVariables.[name='Encryption__Key',value='YOUR_ENCRYPTION_KEY']" /commit:apphost

REM Recycle application pool
appcmd.exe recycle apppool /apppool.name:"SporSalonuAPIPool"
```

---

## Configuration Validation

### Verify Environment Variables are Loaded

Create a temporary endpoint to verify configuration (remove after verification):

```csharp
// Add to Program.cs temporarily for testing
app.MapGet("/config-test", (IConfiguration config) =>
{
    return Results.Ok(new
    {
        HasConnectionString = !string.IsNullOrEmpty(config.GetConnectionString("DefaultConnection")),
        HasJwtKey = !string.IsNullOrEmpty(config["Jwt:Key"]),
        HasEncryptionKey = !string.IsNullOrEmpty(config["Encryption:Key"]),
        Environment = config["ASPNETCORE_ENVIRONMENT"],
        CorsOrigins = config.GetSection("Cors:AllowedOrigins").Get<string[]>()
    });
}).RequireAuthorization(); // Remove RequireAuthorization for initial test
```

**Test the endpoint:**
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/config-test" -Method Get
```

**Expected Output:**
```json
{
  "hasConnectionString": true,
  "hasJwtKey": true,
  "hasEncryptionKey": true,
  "environment": "Production",
  "corsOrigins": ["http://45.13.190.241", "http://yourdomain.com"]
}
```

### Check Application Pool Environment Variables

```powershell
Import-Module WebAdministration
$appPool = Get-Item "IIS:\AppPools\SporSalonuAPIPool"
$appPool.environmentVariables | Format-Table name, value -AutoSize
```

---

## Security Best Practices

### 1. Never Commit Secrets to Source Control

**❌ BAD:**
```json
{
  "Jwt": {
    "Key": "MySecretKey123"
  }
}
```

**✅ GOOD:**
```json
{
  "Jwt": {
    "Key": "REPLACE_WITH_ENVIRONMENT_VARIABLE"
  }
}
```

### 2. Use Different Keys for Each Environment

- **Development**: Use simple keys for local testing
- **Staging**: Use production-strength keys, but different from production
- **Production**: Use unique, strong keys

### 3. Rotate Keys Regularly

- Change JWT keys every 90 days
- Change encryption keys every 180 days
- Document key rotation dates

### 4. Restrict Access to Configuration

- Limit who can access IIS Manager
- Use Windows authentication for IIS
- Audit configuration changes

### 5. Use Secure Connection Strings

**✅ GOOD - SQL Authentication:**
```
Server=45.13.190.241;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=SecurePassword123!;TrustServerCertificate=True;Encrypt=True
```

**✅ BETTER - Windows Authentication (if possible):**
```
Server=45.13.190.241;Database=SporSalonuRandevuDB;Integrated Security=True;TrustServerCertificate=True
```

### 6. Enable HTTPS in Production

While this deployment uses HTTP, for production you should:
1. Obtain an SSL certificate
2. Configure HTTPS binding in IIS
3. Uncomment `app.UseHttpsRedirection()` in Program.cs
4. Update CORS origins to use `https://`

### 7. Monitor and Log Security Events

- Enable IIS logging
- Monitor failed authentication attempts
- Set up alerts for suspicious activity

### 8. Backup Configuration Securely

- Store environment variable backups in a secure location
- Encrypt backup files
- Limit access to backup files

---

## Troubleshooting

### Issue: Environment Variables Not Loading

**Solution 1:** Verify application pool is using the correct identity
```powershell
Import-Module WebAdministration
$appPool = Get-Item "IIS:\AppPools\SporSalonuAPIPool"
$appPool.processModel.identityType
```

**Solution 2:** Restart IIS completely
```powershell
iisreset
```

**Solution 3:** Check for typos in variable names
- ASP.NET Core uses double underscores `__` to represent nested configuration
- Example: `Jwt:Key` becomes `Jwt__Key`

### Issue: Connection String Not Working

**Solution:** Verify SQL Server allows remote connections and firewall rules are configured

```powershell
# Test SQL connection
Test-NetConnection -ComputerName 45.13.190.241 -Port 1433
```

### Issue: CORS Errors in Browser

**Solution:** Verify CORS origins match exactly (including protocol and port)

```javascript
// Browser console - check the origin
console.log(window.location.origin);
```

---

## Quick Reference

### Environment Variable Naming Convention

| appsettings.json Path | Environment Variable Name |
|----------------------|---------------------------|
| `ConnectionStrings:DefaultConnection` | `ConnectionStrings__DefaultConnection` |
| `Jwt:Key` | `Jwt__Key` |
| `Jwt:Issuer` | `Jwt__Issuer` |
| `Encryption:Key` | `Encryption__Key` |
| `Cors:AllowedOrigins:0` | `Cors__AllowedOrigins__0` |
| `Cors:AllowedOrigins:1` | `Cors__AllowedOrigins__1` |

### PowerShell Commands Cheat Sheet

```powershell
# Generate secure key
$bytes = New-Object byte[] 32; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes); [Convert]::ToBase64String($bytes)

# List app pool environment variables
Import-Module WebAdministration; (Get-Item "IIS:\AppPools\SporSalonuAPIPool").environmentVariables

# Recycle app pool
Restart-WebAppPool -Name "SporSalonuAPIPool"

# Reset IIS
iisreset
```

---

## Additional Resources

- [ASP.NET Core Configuration Documentation](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/configuration/)
- [IIS Environment Variables](https://docs.microsoft.com/en-us/iis/configuration/system.applicationhost/applicationpools/add/environmentvariables/)
- [JWT Best Practices](https://tools.ietf.org/html/rfc8725)
- [OWASP Security Guidelines](https://owasp.org/www-project-top-ten/)

