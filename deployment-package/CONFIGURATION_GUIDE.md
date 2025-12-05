# Configuration Guide

This guide explains how to configure the deployment package for your environment.

## Overview

Before deploying, you need to configure several files with your specific settings:

1. Database connection strings
2. JWT secret keys
3. Encryption keys
4. API URLs
5. CORS origins

## Configuration Files

### 1. Backend Configuration

⚠️ **IMPORTANT:** For production deployments, use environment variables instead of configuration files for sensitive data.

**Recommended Approach:** See `backend/config/SECURITY_CONFIGURATION.md` for detailed security setup.

**Quick Setup:**
```powershell
# Generate secure keys
.\backend\scripts\generate-secure-keys.ps1

# Configure environment variables interactively
.\backend\scripts\set-environment-variables.ps1 -Interactive
```

**Alternative: Configuration File (Less Secure)**

**File:** `backend/config/appsettings.Production.json.template`

Copy this file to your backend deployment and rename it to `appsettings.Production.json`, then update:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SQL_SERVER;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=YOUR_DATABASE_PASSWORD;..."
  },
  "Jwt": {
    "Key": "YOUR_JWT_SECRET_KEY_AT_LEAST_32_CHARACTERS_LONG"
  },
  "Encryption": {
    "Key": "YOUR_ENCRYPTION_KEY_AT_LEAST_32_CHARACTERS_LONG"
  },
  "Cors": {
    "AllowedOrigins": [
      "http://YOUR_DOMAIN_OR_IP",
      "http://45.13.190.241"
    ]
  }
}
```

**Required Changes:**

1. **ConnectionStrings.DefaultConnection**
   - Replace `YOUR_SQL_SERVER` with your SQL Server address (e.g., `localhost`, `45.13.190.241`)
   - Replace `YOUR_DATABASE_PASSWORD` with the password you set in `create-user.sql`

2. **Jwt.Key**
   - Generate a strong random key (at least 32 characters)
   - Use: `.\backend\scripts\generate-secure-keys.ps1`

3. **Cors.AllowedOrigins**
   - Add your frontend URL(s)
   - Include both domain name and IP if applicable
   - Keep this secret and secure!

3. **Encryption.Key**
   - Generate another strong random key (at least 32 characters)
   - Must be different from JWT key
   - Used for encrypting sensitive data like email passwords

4. **Cors.AllowedOrigins**
   - Add your frontend URL(s)
   - For same-server deployment: `["http://localhost", "http://YOUR_SERVER_IP"]`
   - For different servers: `["http://frontend.yourdomain.com"]`

### 2. Frontend Configuration

**File:** `frontend/config/.env.production.template`

Copy this file to the `client` directory as `.env.production` before building:

```
VITE_API_URL=http://YOUR_SERVER_IP_OR_DOMAIN:5000
```

**Required Changes:**

1. **VITE_API_URL**
   - Replace with your backend API URL
   - Same server: `http://localhost:5000` or `http://YOUR_SERVER_IP:5000`
   - Different server: `http://api.yourdomain.com`
   - HTTPS: `https://api.yourdomain.com`

### 3. Database Configuration

**File:** `database/scripts/create-user.sql`

Update the password before running:

```sql
DECLARE @Password NVARCHAR(128) = 'CHANGE_THIS_PASSWORD_123!';
```

**Required Changes:**

1. **@Password**
   - Replace with a strong password
   - Use letters, numbers, and special characters
   - Minimum 8 characters recommended

## Security Best Practices

### 1. Generate Strong Keys

Use these methods to generate secure keys:

**PowerShell:**
```powershell
# Generate 32-byte random key (base64 encoded)
$bytes = New-Object byte[] 32
[Security.Cryptography.RNGCryptoServiceProvider]::Create().GetBytes($bytes)
[Convert]::ToBase64String($bytes)
```

**OpenSSL (if available):**
```bash
openssl rand -base64 32
```

**Online Tools:**
- Use a reputable password generator
- Minimum 32 characters
- Include uppercase, lowercase, numbers, and symbols

### 2. Protect Sensitive Data

- **Never commit** `appsettings.Production.json` to source control
- **Never commit** `.env.production` to source control
- Store passwords in a secure password manager
- Use environment variables for extra security (see below)

### 3. Use Environment Variables (Recommended)

Instead of storing secrets in `appsettings.Production.json`, use IIS environment variables:

1. Open IIS Manager
2. Select the Application Pool (e.g., `SporSalonuAPIPool`)
3. Advanced Settings → Environment Variables
4. Add variables:
   - `ConnectionStrings__DefaultConnection` = your connection string
   - `Jwt__Key` = your JWT key
   - `Encryption__Key` = your encryption key

Note: Use double underscores (`__`) to represent nested configuration.

## Configuration Checklist

Before deployment, verify:

- [ ] Database password changed in `create-user.sql`
- [ ] Connection string updated in `appsettings.Production.json`
- [ ] JWT key generated and set (minimum 32 characters)
- [ ] Encryption key generated and set (minimum 32 characters)
- [ ] CORS origins configured with your domain/IP
- [ ] Frontend API URL configured in `.env.production`
- [ ] All passwords are strong and unique
- [ ] Sensitive files are not in source control

## Testing Configuration

After configuration, test each component:

### 1. Test Database Connection

```powershell
# From database/scripts directory
.\run-migrations.ps1 -ListMigrations
```

If this works, your connection string is correct.

### 2. Test Backend API

After deployment:
```powershell
Invoke-WebRequest -Uri "http://localhost:5000/health"
```

Should return status 200 with `{"status":"healthy"}`.

### 3. Test Frontend

Open browser and navigate to:
```
http://localhost
```

Check browser console for any API connection errors.

## Troubleshooting

### Connection String Issues

**Error:** "Login failed for user"
- Verify the password in connection string matches `create-user.sql`
- Ensure the SQL user was created successfully
- Check SQL Server allows SQL authentication

**Error:** "Cannot open database"
- Verify database name is correct: `SporSalonuRandevuDB`
- Ensure database was created using `create-database.sql`

### JWT Issues

**Error:** "IDX10603: The algorithm 'HS256' requires the SecurityKey.KeySize to be greater than '128' bits"
- Your JWT key is too short
- Must be at least 32 characters (256 bits)

### CORS Issues

**Error:** "CORS policy: No 'Access-Control-Allow-Origin' header"
- Add your frontend URL to `Cors.AllowedOrigins` in `appsettings.Production.json`
- Restart the API application pool
- Clear browser cache

### API URL Issues

**Error:** Frontend can't connect to API
- Verify `VITE_API_URL` in `.env.production` is correct
- Rebuild frontend after changing `.env.production`
- Check browser console for the actual URL being used

## Next Steps

After configuration:

1. Review the [README.md](README.md) for deployment instructions
2. Run `deploy-all.ps1` to deploy the application
3. Consult [TROUBLESHOOTING.md](docs/TROUBLESHOOTING.md) if issues arise
