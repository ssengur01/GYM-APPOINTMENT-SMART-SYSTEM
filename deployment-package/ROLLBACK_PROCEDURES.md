# Rollback Procedures - Spor Salonu Randevu Sistemi

## Overview

Bu doküman, deployment sonrası sorun yaşandığında sistemi önceki çalışan versiyona geri döndürme prosedürlerini içerir.

⚠️ **UYARI:** Rollback işlemi ciddi bir operasyondur. Sadece gerekli durumlarda kullanın.

---

## When to Rollback (Ne Zaman Rollback Yapılmalı)

### Rollback Yapılması Gereken Durumlar

✓ **Kritik Hatalar:**
- Uygulama hiç başlamıyor
- Tüm kullanıcılar etkileniyor
- Veri bütünlüğü tehlikede
- Güvenlik açığı keşfedildi

✓ **Performans Sorunları:**
- Sistem kullanılamayacak kadar yavaş
- Database connection pool tükeniyor
- Memory leak tespit edildi

✓ **Fonksiyonel Sorunlar:**
- Kritik özellikler çalışmıyor
- Veri kaybı oluşuyor
- Authentication/Authorization başarısız

### Rollback Yapılmaması Gereken Durumlar

✗ **Küçük Hatalar:**
- Sadece birkaç kullanıcıyı etkileyen sorunlar
- UI kozmetik hataları
- Hotfix ile düzeltilebilecek sorunlar

✗ **Beklenen Davranışlar:**
- Yeni özellik öğrenme süreci
- Konfigürasyon ayarları ile düzeltilebilir
- Dokümantasyon eksikliği

---

## Rollback Decision Matrix

| Durum | Etki | Süre | Karar |
|-------|------|------|-------|
| Uygulama başlamıyor | Kritik | Hemen | ROLLBACK |
| API 50% hata veriyor | Yüksek | 15 dk | ROLLBACK |
| Bir endpoint hatalı | Orta | 1 saat | Hotfix dene |
| UI hatası | Düşük | 1 gün | Hotfix |
| Performans %20 düştü | Orta | 30 dk | Optimize et |
| Performans %80 düştü | Yüksek | 15 dk | ROLLBACK |

---

## Rollback Types (Rollback Türleri)

### 1. Application-Only Rollback (Sadece Uygulama)

**Ne zaman kullanılır:**
- Kod değişiklikleri sorunlu
- Database değişikliği yok
- Veri kaybı riski yok

**Etkilenen bileşenler:**
- Backend API dosyaları
- Frontend dosyaları

**Veri kaybı:** Yok

### 2. Database-Only Rollback (Sadece Database)

**Ne zaman kullanılır:**
- Migration hatalı
- Database şeması bozuk
- Veri bütünlüğü sorunu

**Etkilenen bileşenler:**
- Database şeması
- Database verileri

**Veri kaybı:** ⚠️ EVET - Son backup'tan sonraki tüm veriler

### 3. Full Rollback (Tam Rollback)

**Ne zaman kullanılır:**
- Hem kod hem database sorunlu
- Sistem tamamen çalışmıyor
- Güvenli başlangıç noktasına dönmek gerekiyor

**Etkilenen bileşenler:**
- Backend API
- Frontend
- Database

**Veri kaybı:** ⚠️ EVET - Database rollback yapılırsa

---

## Pre-Rollback Checklist

Rollback yapmadan önce:

- [ ] **Sorunu Doğrula**
  - Gerçekten rollback gerekli mi?
  - Hotfix ile düzeltilebilir mi?
  - Konfigürasyon değişikliği yeterli mi?

- [ ] **Kullanıcıları Bilgilendir**
  - Maintenance modu aktifleştir
  - Kullanıcılara duyuru yap
  - Tahmini süreyi bildir

- [ ] **Backup Kontrolü**
  - Son backup'ın varlığını doğrula
  - Backup'ın sağlıklı olduğunu kontrol et
  - Backup tarihini not et

- [ ] **Ekibi Bilgilendir**
  - Rollback kararını dokümante et
  - İlgili kişileri bilgilendir
  - Rollback sorumlusunu belirle

- [ ] **Rollback Planı**
  - Hangi bileşenler rollback edilecek?
  - Database rollback gerekli mi?
  - Tahmini süre ne kadar?

---

## Rollback Procedures

### Method 1: Automated Rollback (Otomatik - Önerilen)

#### Step 1: Prepare for Rollback

```powershell
# Kullanıcıları bilgilendir
# Maintenance modu aktifleştir (opsiyonel)

# Mevcut durumu dokümante et
Get-IISSite | Out-File C:\rollback-pre-state.txt
Get-IISAppPool | Out-File C:\rollback-pre-state.txt -Append
```

#### Step 2: Run Rollback Script

**Application-Only Rollback:**
```powershell
cd deployment-package\scripts
.\rollback.ps1 -RollbackDatabase:$false
```

**Full Rollback (with Database):**
```powershell
cd deployment-package\scripts
.\rollback.ps1 -RollbackDatabase
```

**Specific Component Rollback:**
```powershell
# Sadece Backend
.\rollback.ps1 -RollbackFrontend:$false -RollbackDatabase:$false

# Sadece Frontend
.\rollback.ps1 -RollbackBackend:$false -RollbackDatabase:$false
```

#### Step 3: Verify Rollback

```powershell
# API health check
Invoke-WebRequest -Uri "http://localhost:5000/health"

# Frontend test
Start-Process "http://localhost"

# IIS status
Get-IISSite
Get-IISAppPool

# Database test (if rolled back)
cd ..\database\scripts
.\test-connection.ps1
```

#### Step 4: Post-Rollback Actions

```powershell
# Logları kontrol et
Get-Content C:\inetpub\api\sporsalonu-api\logs\*.log -Tail 50

# Rollback logunu kaydet
Get-Content C:\rollback-log.txt

# Kullanıcıları bilgilendir
# Maintenance modunu kapat
```

---

### Method 2: Manual Rollback

Otomatik rollback başarısız olursa manuel prosedür:

#### Step 1: Stop Services

```powershell
Import-Module WebAdministration

# Application pool'ları durdur
Stop-WebAppPool -Name "SporSalonuAPIPool"
Stop-WebAppPool -Name "SporSalonuFrontendPool"

# 5 saniye bekle
Start-Sleep -Seconds 5

# Durumu kontrol et
Get-IISAppPool | Select-Object Name, State
```

#### Step 2: Identify Backup

```powershell
# Backend backup'ları listele
Get-ChildItem C:\ApplicationBackups\backend_* | 
    Sort-Object LastWriteTime -Descending | 
    Select-Object Name, LastWriteTime -First 5

# Frontend backup'ları listele
Get-ChildItem C:\ApplicationBackups\frontend_* | 
    Sort-Object LastWriteTime -Descending | 
    Select-Object Name, LastWriteTime -First 5

# Database backup'ları listele
Get-ChildItem C:\DatabaseBackups\*.bak | 
    Sort-Object LastWriteTime -Descending | 
    Select-Object Name, LastWriteTime -First 5
```

#### Step 3: Restore Backend

```powershell
# En son backup'ı bul
$backendBackup = Get-ChildItem C:\ApplicationBackups\backend_* | 
                 Sort-Object LastWriteTime -Descending | 
                 Select-Object -First 1

Write-Host "Restoring from: $($backendBackup.FullName)"

# Mevcut dosyaları temizle
Remove-Item C:\inetpub\api\sporsalonu-api\* -Recurse -Force

# Backup'tan geri yükle
Copy-Item "$($backendBackup.FullName)\*" `
          C:\inetpub\api\sporsalonu-api\ -Recurse -Force

Write-Host "Backend restored successfully"
```

#### Step 4: Restore Frontend

```powershell
# En son backup'ı bul
$frontendBackup = Get-ChildItem C:\ApplicationBackups\frontend_* | 
                  Sort-Object LastWriteTime -Descending | 
                  Select-Object -First 1

Write-Host "Restoring from: $($frontendBackup.FullName)"

# Mevcut dosyaları temizle
Remove-Item C:\inetpub\wwwroot\sporsalonu-frontend\* -Recurse -Force

# Backup'tan geri yükle
Copy-Item "$($frontendBackup.FullName)\*" `
          C:\inetpub\wwwroot\sporsalonu-frontend\ -Recurse -Force

Write-Host "Frontend restored successfully"
```

#### Step 5: Restore Database (if needed)

⚠️ **UYARI:** Bu işlem tüm mevcut verileri siler!

```powershell
# En son backup'ı bul
$dbBackup = Get-ChildItem C:\DatabaseBackups\*.bak | 
            Sort-Object LastWriteTime -Descending | 
            Select-Object -First 1

Write-Host "Restoring database from: $($dbBackup.FullName)"
Write-Host "WARNING: This will overwrite all current data!"

# Onay al
$confirmation = Read-Host "Type 'YES' to continue"
if ($confirmation -ne "YES") {
    Write-Host "Database restore cancelled"
    exit
}

# Database restore SQL
$restoreSQL = @"
USE master;
ALTER DATABASE [SporSalonuRandevuDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;

RESTORE DATABASE [SporSalonuRandevuDB]
FROM DISK = N'$($dbBackup.FullName)'
WITH FILE = 1,
     NOUNLOAD,
     REPLACE,
     STATS = 10;

ALTER DATABASE [SporSalonuRandevuDB] SET MULTI_USER;
"@

# SQL Server'a bağlan ve restore et
$connectionString = "Server=localhost;Database=master;Integrated Security=True;TrustServerCertificate=True;"
$connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
$command = New-Object System.Data.SqlClient.SqlCommand($restoreSQL, $connection)
$command.CommandTimeout = 1800 # 30 minutes

try {
    $connection.Open()
    Write-Host "Restoring database (this may take several minutes)..."
    $command.ExecuteNonQuery() | Out-Null
    Write-Host "Database restored successfully"
} catch {
    Write-Host "ERROR: Database restore failed: $_"
    # Try to set back to multi-user
    $fixSQL = "ALTER DATABASE [SporSalonuRandevuDB] SET MULTI_USER;"
    $fixCommand = New-Object System.Data.SqlClient.SqlCommand($fixSQL, $connection)
    try { $fixCommand.ExecuteNonQuery() | Out-Null } catch { }
} finally {
    $connection.Close()
}
```

#### Step 6: Start Services

```powershell
# Application pool'ları başlat
Start-WebAppPool -Name "SporSalonuAPIPool"
Start-WebAppPool -Name "SporSalonuFrontendPool"

# 5 saniye bekle
Start-Sleep -Seconds 5

# Durumu kontrol et
Get-IISAppPool | Select-Object Name, State
```

#### Step 7: Verify System

```powershell
# API test
try {
    $response = Invoke-WebRequest -Uri "http://localhost:5000/health" -UseBasicParsing
    if ($response.StatusCode -eq 200) {
        Write-Host "✓ API is healthy" -ForegroundColor Green
    }
} catch {
    Write-Host "✗ API health check failed: $_" -ForegroundColor Red
}

# Frontend test
try {
    $response = Invoke-WebRequest -Uri "http://localhost" -UseBasicParsing
    if ($response.StatusCode -eq 200) {
        Write-Host "✓ Frontend is accessible" -ForegroundColor Green
    }
} catch {
    Write-Host "✗ Frontend check failed: $_" -ForegroundColor Red
}

# Database test
cd ..\database\scripts
.\test-connection.ps1
```

---

## Post-Rollback Actions

### 1. Verify System Functionality

**Smoke Tests:**
- [ ] Login functionality works
- [ ] Basic CRUD operations work
- [ ] No errors in logs
- [ ] Performance is acceptable

**User Acceptance:**
- [ ] Notify users system is back online
- [ ] Monitor for user-reported issues
- [ ] Check error rates

### 2. Document the Rollback

Create a rollback report:

```markdown
# Rollback Report

**Date:** [Date and Time]
**Performed By:** [Name]
**Reason:** [Why rollback was necessary]

## Components Rolled Back
- [ ] Backend API
- [ ] Frontend
- [ ] Database

## Backup Used
- Backend: [Backup path and timestamp]
- Frontend: [Backup path and timestamp]
- Database: [Backup file and timestamp]

## Verification Results
- API Health: [Pass/Fail]
- Frontend: [Pass/Fail]
- Database: [Pass/Fail]

## Data Loss
- Estimated data loss: [Time period]
- Affected records: [Number if known]

## Issues Encountered
[Any problems during rollback]

## Next Steps
[What needs to be done next]
```

### 3. Root Cause Analysis

After successful rollback:

- [ ] Identify what went wrong
- [ ] Document the issue
- [ ] Plan fix for next deployment
- [ ] Update deployment procedures if needed
- [ ] Schedule post-mortem meeting

### 4. Plan Next Deployment

- [ ] Fix identified issues
- [ ] Test thoroughly in staging
- [ ] Update deployment checklist
- [ ] Schedule new deployment window
- [ ] Communicate plan to stakeholders

---

## Rollback Scenarios and Solutions

### Scenario 1: Backend API Won't Start After Deployment

**Symptoms:**
- 503 Service Unavailable
- Application pool crashes immediately
- Errors in logs

**Rollback Strategy:**
```powershell
# Rollback only backend
cd deployment-package\scripts
.\rollback.ps1 -RollbackFrontend:$false -RollbackDatabase:$false
```

**Estimated Time:** 5 minutes

### Scenario 2: Database Migration Failed

**Symptoms:**
- Migration errors in logs
- Database schema inconsistent
- Application can't connect to database

**Rollback Strategy:**
```powershell
# Rollback database only
cd deployment-package\scripts
.\rollback.ps1 -RollbackBackend:$false -RollbackFrontend:$false -RollbackDatabase
```

**Estimated Time:** 10-15 minutes
**Data Loss:** Yes - since last backup

### Scenario 3: Frontend Can't Connect to API

**Symptoms:**
- Frontend loads but shows errors
- CORS errors in browser console
- API calls fail

**Rollback Strategy:**
```powershell
# Usually a configuration issue, try fixing first
# If unfixable, rollback frontend
cd deployment-package\scripts
.\rollback.ps1 -RollbackBackend:$false -RollbackDatabase:$false
```

**Estimated Time:** 3 minutes

### Scenario 4: Complete System Failure

**Symptoms:**
- Nothing works
- Multiple components failing
- Critical errors everywhere

**Rollback Strategy:**
```powershell
# Full rollback
cd deployment-package\scripts
.\rollback.ps1 -RollbackDatabase
```

**Estimated Time:** 15-20 minutes
**Data Loss:** Yes - since last backup

---

## Emergency Rollback Procedure

For critical situations requiring immediate action:

### 1. Quick Stop (30 seconds)

```powershell
# Stop everything immediately
Stop-WebAppPool -Name "SporSalonuAPIPool"
Stop-WebAppPool -Name "SporSalonuFrontendPool"

# Display maintenance page (if configured)
```

### 2. Fast Rollback (5 minutes)

```powershell
# Use latest backups without prompts
cd deployment-package\scripts
.\rollback.ps1 -Force
```

### 3. Quick Verify (1 minute)

```powershell
# Basic health check
Invoke-WebRequest -Uri "http://localhost:5000/health"
Start-Process "http://localhost"
```

### 4. Notify (1 minute)

- Send notification to users
- Update status page
- Alert team

**Total Time:** ~7 minutes

---

## Rollback Testing

### Test Rollback in Staging

Before production deployment, test rollback procedure:

1. **Deploy to Staging**
2. **Create Test Backup**
3. **Perform Rollback**
4. **Verify Functionality**
5. **Document Any Issues**

### Rollback Drill

Periodically practice rollback:

- Schedule quarterly rollback drills
- Test both automated and manual procedures
- Time the process
- Update documentation based on findings

---

## Troubleshooting Rollback Issues

### Issue: Rollback Script Fails

**Solution:**
1. Check error message in `C:\rollback-log.txt`
2. Verify backup files exist
3. Try manual rollback procedure
4. Check permissions

### Issue: Application Pool Won't Start After Rollback

**Solution:**
```powershell
# Check application pool status
Get-IISAppPool -Name "SporSalonuAPIPool"

# Check event logs
Get-EventLog -LogName Application -Source "IIS*" -Newest 10

# Verify files were restored
Get-ChildItem C:\inetpub\api\sporsalonu-api\

# Try recycling
Restart-WebAppPool -Name "SporSalonuAPIPool"
```

### Issue: Database Restore Fails

**Solution:**
```powershell
# Check if database is in use
# Close all connections
Stop-WebAppPool -Name "SporSalonuAPIPool"

# Try setting to single user manually
# Then retry restore

# If still fails, check backup file integrity
```

### Issue: Files Locked During Restore

**Solution:**
```powershell
# Ensure application pools are stopped
Get-IISAppPool | Where-Object {$_.State -ne "Stopped"} | Stop-WebAppPool

# Wait longer
Start-Sleep -Seconds 10

# Check for locked files
# Use Process Explorer or similar tool

# Restart server if necessary (last resort)
```

---

## Best Practices

### Before Deployment

✓ **Always Create Backups:**
- Automated backups before deployment
- Verify backup integrity
- Test restore procedure

✓ **Test in Staging:**
- Deploy to staging first
- Test rollback in staging
- Verify all functionality

✓ **Have Rollback Plan:**
- Document rollback steps
- Assign rollback responsibility
- Set rollback decision criteria

### During Rollback

✓ **Communicate:**
- Notify users immediately
- Keep stakeholders informed
- Document all actions

✓ **Be Methodical:**
- Follow documented procedures
- Don't skip verification steps
- Log all actions

✓ **Stay Calm:**
- Rollback is a normal procedure
- Follow the plan
- Ask for help if needed

### After Rollback

✓ **Verify Thoroughly:**
- Test all critical functionality
- Monitor for issues
- Check logs regularly

✓ **Document Everything:**
- What went wrong
- What was done
- Lessons learned

✓ **Plan Next Steps:**
- Fix root cause
- Update procedures
- Schedule new deployment

---

## Rollback Checklist

Print this checklist for quick reference:

### Pre-Rollback
- [ ] Verify rollback is necessary
- [ ] Notify users and stakeholders
- [ ] Verify backup availability
- [ ] Document current state
- [ ] Assign rollback responsibility

### During Rollback
- [ ] Stop application pools
- [ ] Identify correct backups
- [ ] Restore backend (if needed)
- [ ] Restore frontend (if needed)
- [ ] Restore database (if needed)
- [ ] Start application pools
- [ ] Verify each component

### Post-Rollback
- [ ] Run smoke tests
- [ ] Check logs for errors
- [ ] Notify users system is restored
- [ ] Document rollback actions
- [ ] Schedule root cause analysis
- [ ] Plan next deployment

---

## Support

For rollback assistance:

1. Check this document
2. Review logs: `C:\rollback-log.txt`
3. Check troubleshooting section
4. Contact system administrator
5. Escalate if needed

---

**Remember:** Rollback is a safety mechanism. Don't hesitate to use it when needed!

---

**Document Version:** 1.0.0  
**Last Updated:** 2025-11-28
