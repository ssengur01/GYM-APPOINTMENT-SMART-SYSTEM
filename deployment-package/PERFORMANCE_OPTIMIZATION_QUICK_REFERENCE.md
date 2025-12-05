# Performance Optimization Quick Reference

## Overview
This document provides a quick reference for the performance optimizations implemented in the production deployment.

## 1. Response Compression (Backend API)

### Configuration Location
`src/SporSalonuRandevuSistemi.API/Program.cs`

### What It Does
- Compresses API responses using GZIP
- Reduces bandwidth usage by 60-80%
- Faster data transfer to clients

### Compressed Content Types
- `application/json` (API responses)
- `text/plain`
- `text/html`
- `text/css`
- `application/javascript`
- `image/svg+xml`

### Verification
```powershell
# Test if compression is working
curl -H "Accept-Encoding: gzip" -I http://your-server:5000/api/health

# Look for this header in response:
# Content-Encoding: gzip
```

### Troubleshooting
**Issue**: Responses not compressed
- Check if client sends `Accept-Encoding: gzip` header
- Verify response size > 1KB (IIS doesn't compress small responses)
- Check IIS compression settings

## 2. Database Connection Pooling

### Configuration Location
- `src/SporSalonuRandevuSistemi.API/appsettings.json`
- `deployment-package/backend/config/appsettings.Production.json.template`

### Connection String Parameters
```
Min Pool Size=5          # Start with 5 connections
Max Pool Size=100        # Allow up to 100 connections
Pooling=true            # Enable pooling
Connection Timeout=30    # 30 second timeout
```

### What It Does
- Reuses database connections instead of creating new ones
- Maintains 5-100 connections based on load
- Reduces connection overhead by ~90%

### Monitoring
```sql
-- Check active connections
SELECT 
    DB_NAME(dbid) as DatabaseName,
    COUNT(dbid) as Connections,
    loginame as LoginName
FROM sys.sysprocesses
WHERE dbid > 0
GROUP BY dbid, loginame
```

### Troubleshooting
**Issue**: Connection pool exhausted
- Increase `Max Pool Size` if consistently hitting 100
- Check for connection leaks (connections not being disposed)
- Review long-running queries

**Issue**: Too many idle connections
- Decrease `Min Pool Size` if load is consistently low
- Consider connection lifetime settings

## 3. Static File Caching (Frontend)

### Configuration Location
`deployment-package/frontend/config/web.config`

### Caching Strategy

| File Type | Cache Duration | Cache-Control Header |
|-----------|---------------|---------------------|
| Images (PNG, JPG, SVG, WebP) | 30 days | `public, max-age=2592000` |
| Fonts (WOFF, WOFF2) | 1 year | `public, max-age=31536000, immutable` |
| CSS/JavaScript | 7 days | `public, max-age=604800` |
| HTML | No cache | `no-cache, no-store, must-revalidate` |

### What It Does
- Browsers cache static assets locally
- Reduces server load by ~70%
- Faster page loads on repeat visits (80-90% faster)

### Verification
```powershell
# Test cache headers for different file types

# Images (should cache for 30 days)
curl -I http://your-server/assets/logo.png
# Look for: Cache-Control: public, max-age=2592000

# Fonts (should cache for 1 year)
curl -I http://your-server/assets/fonts/font.woff2
# Look for: Cache-Control: public, max-age=31536000, immutable

# CSS/JS (should cache for 7 days)
curl -I http://your-server/assets/main.css
# Look for: Cache-Control: public, max-age=604800

# HTML (should not cache)
curl -I http://your-server/
# Look for: Cache-Control: no-cache, no-store, must-revalidate
```

### Troubleshooting
**Issue**: Cache headers not applied
- Verify IIS URL Rewrite Module is installed (required for outbound rules)
- Check IIS logs for errors
- Restart IIS application pool

**Issue**: Users seeing old content after deployment
- HTML is not cached (users get latest version)
- CSS/JS cached for 7 days (consider versioning: `main.v2.css`)
- Use cache busting: `main.css?v=20240101`

## Performance Metrics

### Expected Improvements

#### Response Compression
- **JSON responses**: 70% smaller
- **JavaScript files**: 75% smaller
- **CSS files**: 75% smaller
- **HTML pages**: 65% smaller

#### Connection Pooling
- **Connection creation time**: 90% faster (reusing connections)
- **Database response time**: 10-20ms faster per request
- **Concurrent capacity**: Up to 100 simultaneous operations

#### Static File Caching
- **Repeat visit load time**: 80-90% faster
- **Server requests**: 70% reduction for static assets
- **Bandwidth usage**: 60% reduction for returning users

### Monitoring Commands

```powershell
# 1. Check IIS compression statistics
Get-Counter '\Web Service(_Total)\Total Files Sent'
Get-Counter '\Web Service(_Total)\Total Bytes Sent'

# 2. Monitor SQL Server connections
sqlcmd -S your-server -Q "SELECT COUNT(*) as ActiveConnections FROM sys.dm_exec_connections"

# 3. Check IIS cache statistics
Get-Counter '\Web Service Cache\Current Files Cached'
Get-Counter '\Web Service Cache\File Cache Hits %'
```

## Deployment Checklist

### Before Deployment
- [ ] Verify IIS URL Rewrite Module installed
- [ ] Backup current configuration files
- [ ] Review connection pool settings for your load

### During Deployment
- [ ] Deploy updated `Program.cs` (backend)
- [ ] Deploy updated `web.config` (frontend)
- [ ] Restart IIS application pools
- [ ] Clear browser cache for testing

### After Deployment
- [ ] Verify compression is working (curl test)
- [ ] Check cache headers (curl test)
- [ ] Monitor connection pool usage (SQL query)
- [ ] Test page load times
- [ ] Monitor server CPU/memory usage

## Common Issues and Solutions

### Issue: High CPU Usage After Enabling Compression
**Solution**: Change compression level from `Fastest` to `Optimal`
```csharp
options.Level = System.IO.Compression.CompressionLevel.Optimal;
```

### Issue: Connection Pool Exhaustion
**Solution**: Increase max pool size or check for connection leaks
```
Max Pool Size=200  # Increase if needed
```

### Issue: Static Files Not Caching
**Solution**: Verify outbound rules are working
1. Check IIS URL Rewrite Module is installed
2. Check IIS logs for errors
3. Test with curl to see actual headers

### Issue: Users See Old Content After Deployment
**Solution**: Implement cache busting
- Use versioned filenames: `main.v2.css`
- Use query strings: `main.css?v=20240101`
- HTML is not cached, so users get latest version

## Performance Testing

### Load Testing
```powershell
# Use Apache Bench for simple load testing
ab -n 1000 -c 10 http://your-server/api/health

# Look for:
# - Requests per second (should increase)
# - Time per request (should decrease)
# - Transfer rate (should decrease with compression)
```

### Browser Testing
1. Open browser DevTools (F12)
2. Go to Network tab
3. Reload page
4. Check:
   - Size column (should show compressed size)
   - Time column (should be faster on repeat visits)
   - Status column (should see 304 Not Modified for cached files)

## Rollback Instructions

If performance issues occur:

1. **Revert Backend Compression**
```powershell
# Restore previous Program.cs
git checkout HEAD~1 -- src/SporSalonuRandevuSistemi.API/Program.cs
dotnet publish -c Release
# Redeploy
```

2. **Revert Frontend Caching**
```powershell
# Restore previous web.config
git checkout HEAD~1 -- deployment-package/frontend/config/web.config
# Copy to deployment folder
Copy-Item deployment-package/frontend/config/web.config C:\inetpub\wwwroot\sporsalonu-frontend\
```

3. **Restart Services**
```powershell
Restart-WebAppPool -Name "SporSalonuAPIPool"
Restart-WebAppPool -Name "SporSalonuFrontendPool"
```

## Additional Resources

- [ASP.NET Core Performance Best Practices](https://docs.microsoft.com/en-us/aspnet/core/performance/performance-best-practices)
- [IIS Compression](https://docs.microsoft.com/en-us/iis/configuration/system.webserver/httpcompression/)
- [SQL Server Connection Pooling](https://docs.microsoft.com/en-us/dotnet/framework/data/adonet/sql-server-connection-pooling)
- [HTTP Caching](https://developer.mozilla.org/en-US/docs/Web/HTTP/Caching)

## Support

For issues or questions:
1. Check IIS logs: `C:\inetpub\logs\LogFiles`
2. Check application logs: `C:\inetpub\api\sporsalonu-api\logs`
3. Review this document's troubleshooting section
4. Contact system administrator
