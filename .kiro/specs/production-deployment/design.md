# Production Deployment Design Document

## Overview

Bu doküman, Spor Salonu Randevu Sistemi'nin production ortamına deployment edilmesi için detaylı teknik tasarımı içerir. Sistem, Windows Server + IIS + SQL Server altyapısı üzerinde çalışacak şekilde tasarlanmıştır. Deployment süreci, backend API ve frontend client olmak üzere iki ana bileşenin ayrı ayrı deploy edilmesini içerir.

### Deployment Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    Windows Server 2016+                      │
│                                                               │
│  ┌────────────────────────────────────────────────────────┐ │
│  │                    IIS 10.0+                            │ │
│  │                                                          │ │
│  │  ┌──────────────────┐      ┌──────────────────┐       │ │
│  │  │  Frontend Site   │      │   Backend API    │       │ │
│  │  │  (Port 80/443)   │─────▶│   (Port 5000)    │       │ │
│  │  │  React SPA       │      │   ASP.NET Core   │       │ │
│  │  │  + URL Rewrite   │      │   + App Pool     │       │ │
│  │  └──────────────────┘      └──────────────────┘       │ │
│  │                                      │                  │ │
│  └──────────────────────────────────────┼──────────────────┘ │
│                                         │                    │
│                                         ▼                    │
│  ┌────────────────────────────────────────────────────────┐ │
│  │              SQL Server 2016+                           │ │
│  │         SporSalonuRandevuDB Database                    │ │
│  │         Connection Pool: 5-100                          │ │
│  └────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────┘
```

## Architecture

### Deployment Structure

```
C:\inetpub\
├── wwwroot\
│   └── sporsalonu-frontend\          # Frontend deployment
│       ├── assets\
│       ├── index.html
│       ├── web.config                # URL Rewrite rules
│       └── ...
│
└── api\
    └── sporsalonu-api\               # Backend API deployment
        ├── appsettings.json
        ├── appsettings.Production.json
        ├── web.config                # ASP.NET Core Module config
        ├── SporSalonuRandevuSistemi.API.dll
        └── ...
```

### IIS Site Configuration

**Frontend Site:**
- Site Name: SporSalonuFrontend
- Physical Path: C:\inetpub\wwwroot\sporsalonu-frontend
- Bindings: 
  - HTTP: *:80
- Application Pool: SporSalonuFrontendPool
  - .NET CLR Version: No Managed Code
  - Pipeline Mode: Integrated
  - Identity: ApplicationPoolIdentity

**Backend API Site:**
- Site Name: SporSalonuAPI
- Physical Path: C:\inetpub\api\sporsalonu-api
- Bindings:
  - HTTP: *:5000
- Application Pool: SporSalonuAPIPool
  - .NET CLR Version: No Managed Code
  - Pipeline Mode: Integrated
  - Identity: ApplicationPoolIdentity
  - Start Mode: AlwaysRunning
  - Idle Timeout: 0 (Always running)

## Components and Interfaces

### 1. Server Prerequisites Component

**Responsibilities:**
- Windows Server kurulumu ve konfigürasyonu
- IIS kurulumu ve feature'ların aktifleştirilmesi
- .NET Runtime kurulumu
- SQL Server kurulumu ve konfigürasyonu

**Required IIS Features:**
- Web Server (IIS)
- Web Server → Common HTTP Features → Default Document
- Web Server → Common HTTP Features → Static Content
- Web Server → Application Development → WebSocket Protocol
- Web Server → Health and Diagnostics → HTTP Logging
- Web Server → Performance → Dynamic Content Compression
- Web Server → Performance → Static Content Compression
- Web Server → Security → Request Filtering
- Management Tools → IIS Management Console

**Required Software:**
- .NET 10.0 Runtime (ASP.NET Core Runtime)
- ASP.NET Core Hosting Bundle
- URL Rewrite Module 2.1
- SQL Server 2016+ (or access to existing instance)

### 2. Database Setup Component

**Responsibilities:**
- Database oluşturma
- SQL User ve permissions ayarlama
- Migrations çalıştırma
- Initial data seeding

**Database Configuration:**
```sql
-- Database creation
CREATE DATABASE SporSalonuRandevuDB
COLLATE Turkish_CI_AS;

-- Login creation
CREATE LOGIN sporsalonu_app WITH PASSWORD = 'StrongPassword123!';

-- User creation and permissions
USE SporSalonuRandevuDB;
CREATE USER sporsalonu_app FOR LOGIN sporsalonu_app;
ALTER ROLE db_datareader ADD MEMBER sporsalonu_app;
ALTER ROLE db_datawriter ADD MEMBER sporsalonu_app;
ALTER ROLE db_ddladmin ADD MEMBER sporsalonu_app;
```

**Connection String Format:**
```
Server=45.13.190.241;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=StrongPassword123!;TrustServerCertificate=True;MultipleActiveResultSets=true;Min Pool Size=5;Max Pool Size=100;Pooling=true;Connection Timeout=30
```

### 3. Backend API Deployment Component

**Build Command:**
```powershell
dotnet publish src/SporSalonuRandevuSistemi.API/SporSalonuRandevuSistemi.API.csproj `
  -c Release `
  -o ./publish/api `
  --self-contained false `
  -p:PublishSingleFile=false
```

**Configuration Files:**

**appsettings.Production.json:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=45.13.190.241;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=PRODUCTION_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true;Min Pool Size=5;Max Pool Size=100;Pooling=true;Connection Timeout=30"
  },
  "Jwt": {
    "Key": "PRODUCTION_JWT_KEY_AT_LEAST_32_CHARACTERS_LONG",
    "Issuer": "SporSalonuRandevuSistemi",
    "Audience": "SporSalonuRandevuSistemiUsers",
    "ExpirationHours": "24"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Error"
    }
  },
  "AllowedHosts": "*",
  "Encryption": {
    "Key": "PRODUCTION_ENCRYPTION_KEY_AT_LEAST_32_CHARACTERS"
  }
}
```

**web.config (Auto-generated by publish):**
```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <location path="." inheritInChildApplications="false">
    <system.webServer>
      <handlers>
        <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
      </handlers>
      <aspNetCore processPath="dotnet" 
                  arguments=".\SporSalonuRandevuSistemi.API.dll" 
                  stdoutLogEnabled="true" 
                  stdoutLogFile=".\logs\stdout" 
                  hostingModel="inprocess">
        <environmentVariables>
          <environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Production" />
        </environmentVariables>
      </aspNetCore>
      <httpCompression>
        <dynamicTypes>
          <add mimeType="application/json" enabled="true" />
        </dynamicTypes>
      </httpCompression>
    </system.webServer>
  </location>
</configuration>
```

### 4. Frontend Deployment Component

**Build Command:**
```bash
cd client
npm install
npm run build
```

**Environment Configuration:**

**client/.env.production:**
```
VITE_API_URL=https://yourdomain.com/api
```

**web.config for SPA Routing:**
```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <system.webServer>
    <rewrite>
      <rules>
        <rule name="React Routes" stopProcessing="true">
          <match url=".*" />
          <conditions logicalGrouping="MatchAll">
            <add input="{REQUEST_FILENAME}" matchType="IsFile" negate="true" />
            <add input="{REQUEST_FILENAME}" matchType="IsDirectory" negate="true" />
            <add input="{REQUEST_URI}" pattern="^/(api)" negate="true" />
          </conditions>
          <action type="Rewrite" url="/" />
        </rule>
      </rules>
    </rewrite>
    <staticContent>
      <clientCache cacheControlMode="UseMaxAge" cacheControlMaxAge="7.00:00:00" />
      <remove fileExtension=".js" />
      <mimeMap fileExtension=".js" mimeType="application/javascript" />
      <remove fileExtension=".json" />
      <mimeMap fileExtension=".json" mimeType="application/json" />
    </staticContent>
    <httpCompression>
      <dynamicTypes>
        <add mimeType="application/javascript" enabled="true" />
        <add mimeType="application/json" enabled="true" />
      </dynamicTypes>
      <staticTypes>
        <add mimeType="application/javascript" enabled="true" />
        <add mimeType="text/css" enabled="true" />
      </staticTypes>
    </httpCompression>
  </system.webServer>
</configuration>
```

### 5. Security Configuration Component

**CORS Configuration:**
Update Program.cs for production:
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("Production", policy =>
    {
        policy.WithOrigins("http://yourdomain.com", "http://your-server-ip")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// In middleware
app.UseCors("Production");

// Remove HTTPS redirect for HTTP-only deployment
// app.UseHttpsRedirection(); // COMMENT THIS OUT
```

**Environment Variables (Recommended):**
Instead of appsettings.json, use environment variables for sensitive data:
- `ConnectionStrings__DefaultConnection`
- `Jwt__Key`
- `Encryption__Key`

Set in IIS Application Pool → Advanced Settings → Environment Variables

## Data Models

### Deployment Configuration Model

```typescript
interface DeploymentConfig {
  server: {
    hostname: string;
    os: string;
    iisVersion: string;
    dotnetVersion: string;
  };
  database: {
    server: string;
    database: string;
    username: string;
    password: string;
  };
  api: {
    siteName: string;
    physicalPath: string;
    appPoolName: string;
    bindings: Binding[];
  };
  frontend: {
    siteName: string;
    physicalPath: string;
    appPoolName: string;
    bindings: Binding[];
  };
  ssl: {
    certificatePath: string;
    certificatePassword: string;
  };
}

interface Binding {
  protocol: 'http' | 'https';
  port: number;
  hostname?: string;
}
```

### Deployment Package Structure

```
deployment-package/
├── backend/
│   ├── files/                    # Published API files
│   ├── scripts/
│   │   ├── deploy-api.ps1
│   │   ├── create-apppool.ps1
│   │   └── run-migrations.ps1
│   └── config/
│       ├── appsettings.Production.json.template
│       └── web.config
│
├── frontend/
│   ├── files/                    # Built React app
│   ├── scripts/
│   │   ├── deploy-frontend.ps1
│   │   └── create-apppool.ps1
│   └── config/
│       └── web.config
│
├── database/
│   ├── scripts/
│   │   ├── create-database.sql
│   │   ├── create-user.sql
│   │   └── run-migrations.ps1
│   └── migrations/               # EF Core migrations
│
└── deploy-all.ps1                # Master deployment script
```

## Correctness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system-essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*

### Property 1: Deployment Idempotency
*For any* deployment script execution, running the script multiple times should produce the same result as running it once, without causing errors or inconsistent state.
**Validates: Requirements 10.1, 10.3**

### Property 2: Configuration Validation
*For any* configuration file (appsettings.json, web.config), all required fields must be present and valid before deployment proceeds.
**Validates: Requirements 3.4, 6.1, 6.2**

### Property 3: Database Migration Consistency
*For any* database migration execution, applying migrations should result in the database schema matching the application's expected schema exactly.
**Validates: Requirements 5.4**

### Property 4: Service Availability After Deployment
*For any* successful deployment, the API health check endpoint should return a successful response within 30 seconds of deployment completion.
**Validates: Requirements 7.5, 10.5**



### Property 5: Static File Caching
*For any* static asset request (JS, CSS, images), the response should include appropriate cache-control headers.
**Validates: Requirements 4.5, 9.4**

### Property 6: Connection String Security
*For any* production configuration, sensitive connection strings and keys should not be stored in plain text in source control.
**Validates: Requirements 6.5**

### Property 7: Backup Verification
*For any* backup operation, the backup file should be restorable and produce a functional database.
**Validates: Requirements 8.5**

### Property 8: Log Rotation
*For any* log file that exceeds the configured size limit, the system should automatically rotate the log file.
**Validates: Requirements 7.2**

### Property 9: Rollback Capability
*For any* deployment, the previous version's files should be backed up and restorable within 5 minutes.
**Validates: Requirements 10.4**

## Error Handling

### Deployment Errors

**Pre-deployment Validation Errors:**
- Missing prerequisites (IIS, .NET Runtime)
- Invalid configuration values
- Insufficient permissions
- Port conflicts

**Deployment Errors:**
- File copy failures
- IIS configuration errors
- Database connection failures
- Migration errors

**Post-deployment Errors:**
- Application pool startup failures
- Health check failures
- SSL certificate errors

**Error Handling Strategy:**
1. Validate all prerequisites before starting deployment
2. Create backup of existing deployment
3. Use transaction-like approach (rollback on failure)
4. Log all errors with detailed context
5. Provide clear error messages with remediation steps

### Runtime Errors

**Application Errors:**
- Database connection pool exhaustion
- Unhandled exceptions
- Authentication failures
- Authorization failures

**Logging Configuration:**
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Error",
      "SporSalonuRandevuSistemi": "Information"
    },
    "File": {
      "Path": "logs/app-.log",
      "RollingInterval": "Day",
      "RetainedFileCountLimit": 30
    }
  }
}
```

## Testing Strategy

### Pre-Deployment Testing

**Unit Tests:**
- Run all existing unit tests before deployment
- Ensure 100% pass rate

**Integration Tests:**
- Test database connectivity
- Test API endpoints
- Test authentication flow

### Deployment Testing

**Smoke Tests:**
1. API health check endpoint responds
2. Database connection successful
3. Frontend loads successfully
4. Login functionality works
5. Basic CRUD operations work

**Security Tests:**
1. JWT authentication works
3. CORS policy enforced
4. SQL injection protection active

### Post-Deployment Testing

**Performance Tests:**
- Response time < 500ms for API calls
- Page load time < 3 seconds
- Database query performance acceptable

**Load Tests:**
- System handles expected concurrent users
- Connection pool doesn't exhaust
- Memory usage stable

### Monitoring and Health Checks

**Health Check Endpoint:**
```csharp
app.MapGet("/health", async (ApplicationDbContext db) =>
{
    try
    {
        await db.Database.CanConnectAsync();
        return Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: ex.Message, statusCode: 503);
    }
});
```

**Monitoring Checklist:**
- CPU usage < 70%
- Memory usage < 80%
- Disk space > 20% free
- Database connection pool usage < 80%
- Error rate < 1%
- Average response time < 500ms

### Testing Framework

**Backend Testing:**
- xUnit for unit tests
- Integration tests with WebApplicationFactory
- Postman/Newman for API testing

**Frontend Testing:**
- Vitest for unit tests
- React Testing Library for component tests
- Playwright/Cypress for E2E tests (optional)

**Deployment Testing:**
- PowerShell Pester for script testing
- Manual smoke testing checklist
- Automated health check monitoring

## Deployment Checklist

### Pre-Deployment
- [ ] Backup current production database
- [ ] Backup current application files
- [ ] Review and test all configuration changes
- [ ] Notify users of maintenance window
- [ ] Verify all prerequisites installed

### Deployment
- [ ] Stop IIS application pools
- [ ] Deploy backend API files
- [ ] Deploy frontend files
- [ ] Update configuration files
- [ ] Run database migrations
- [ ] Start IIS application pools


### Post-Deployment
- [ ] Run smoke tests
- [ ] Check application logs
- [ ] Monitor performance metrics
- [ ] Verify user access
- [ ] Update documentation
- [ ] Notify users of completion

### Rollback Plan
- [ ] Stop IIS application pools
- [ ] Restore previous application files
- [ ] Restore database backup (if needed)
- [ ] Start IIS application pools
- [ ] Verify system functionality
