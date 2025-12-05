# Troubleshooting Guide

Bu doküman, deployment sırasında karşılaşılabilecek yaygın sorunları ve çözümlerini içerir.

## İçindekiler

1. [Prerequisites Sorunları](#prerequisites-sorunları)
2. [IIS Sorunları](#iis-sorunları)
3. [.NET Runtime Sorunları](#net-runtime-sorunları)
4. [SQL Server Sorunları](#sql-server-sorunları)
5. [Deployment Sorunları](#deployment-sorunları)
6. [Runtime Sorunları](#runtime-sorunları)

---

## Prerequisites Sorunları

### Sorun: PowerShell Script Çalıştırılamıyor

**Hata:**
```
.\install-prerequisites.ps1 : File cannot be loaded because running scripts is disabled on this system.
```

**Çözüm:**
```powershell
# Execution policy'yi değiştir (Administrator olarak)
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser

# Veya sadece bu script için:
PowerShell -ExecutionPolicy Bypass -File .\install-prerequisites.ps1
```

### Sorun: "Administrator Olarak Çalıştırılmalı" Hatası

**Hata:**
```
#Requires -RunAsAdministrator
```

**Çözüm:**
1. PowerShell'i sağ tıklayın
2. "Run as Administrator" seçin
3. Script'i tekrar çalıştırın

### Sorun: Windows Feature Kurulumu Başarısız

**Hata:**
```
Install-WindowsFeature : The request to add or remove features on the specified server failed.
```

**Çözüm:**
1. Windows Update'i çalıştırın
2. Sunucuyu yeniden başlatın
3. Disk alanını kontrol edin
4. Windows Update servisinin çalıştığından emin olun:
```powershell
Get-Service wuauserv
Start-Service wuauserv
```

---

## IIS Sorunları

### Sorun: IIS Servisi Başlamıyor

**Hata:**
```
Service 'W3SVC' cannot be started
```

**Çözüm 1: Servisleri Yeniden Başlat**
```powershell
net stop was /y
net start w3svc
```

**Çözüm 2: Port Çakışması Kontrolü**
```powershell
# Port 80'i kullanan process'i bul
Get-NetTCPConnection -LocalPort 80 | Select-Object -Property OwningProcess
Get-Process -Id [ProcessID]

# Gerekirse process'i sonlandır
Stop-Process -Id [ProcessID] -Force
```

**Çözüm 3: IIS Konfigürasyonunu Sıfırla**
```powershell
# IIS konfigürasyonunu yedekle
Copy-Item C:\Windows\System32\inetsrv\config\applicationHost.config C:\Windows\System32\inetsrv\config\applicationHost.config.backup

# IIS'i sıfırla
iisreset /restart
```

### Sorun: Application Pool Başlamıyor

**Hata:**
```
The worker process failed to initialize communication with the W3SVC
```

**Çözüm:**
1. Application Pool identity'yi kontrol edin
2. .NET Runtime'ın kurulu olduğundan emin olun
3. Event Viewer'da detaylı hata mesajını kontrol edin:
```powershell
Get-EventLog -LogName Application -Source "IIS*" -Newest 10
```

### Sorun: 503 Service Unavailable

**Olası Nedenler:**
- Application Pool durmuş
- Application Pool başlatılamıyor
- web.config hatalı

**Çözüm:**
```powershell
# Application Pool'u kontrol et
Get-IISAppPool -Name "YourAppPoolName"

# Application Pool'u başlat
Start-WebAppPool -Name "YourAppPoolName"

# IIS loglarını kontrol et
Get-Content "C:\inetpub\logs\LogFiles\W3SVC1\*.log" -Tail 50
```

---

## .NET Runtime Sorunları

### Sorun: .NET Runtime Bulunamıyor

**Hata:**
```
dotnet : The term 'dotnet' is not recognized
```

**Çözüm:**
1. .NET Runtime'ın kurulu olduğunu doğrulayın:
```powershell
# PATH'i kontrol et
$env:PATH -split ';' | Where-Object { $_ -like "*dotnet*" }

# Eğer yoksa, PATH'e ekle
$env:PATH += ";C:\Program Files\dotnet"
```

2. Hosting Bundle'ı yeniden kurun
3. Sunucuyu yeniden başlatın

### Sorun: ASP.NET Core Module Bulunamıyor

**Hata:**
```
HTTP Error 500.0 - ANCM In-Process Handler Load Failure
```

**Çözüm:**
1. Hosting Bundle'ın kurulu olduğunu doğrulayın:
```powershell
Get-WebGlobalModule -Name "AspNetCoreModuleV2"
```

2. Eğer kurulu değilse, Hosting Bundle'ı kurun
3. IIS'i yeniden başlatın:
```powershell
net stop was /y
net start w3svc
```

### Sorun: Yanlış .NET Versiyonu

**Hata:**
```
It was not possible to find any compatible framework version
```

**Çözüm:**
1. Kurulu runtime'ları listeleyin:
```powershell
dotnet --list-runtimes
```

2. Gerekli versiyonu kurun (10.0.x)
3. Application'ın doğru versiyonu hedeflediğinden emin olun

---

## SQL Server Sorunları

### Sorun: SQL Server'a Bağlanılamıyor

**Hata:**
```
A network-related or instance-specific error occurred while establishing a connection to SQL Server
```

**Çözüm 1: SQL Server Servisini Kontrol Et**
```powershell
Get-Service MSSQLSERVER
Start-Service MSSQLSERVER
```

**Çözüm 2: TCP/IP Protokolünü Aktifleştir**
1. SQL Server Configuration Manager'ı açın
2. SQL Server Network Configuration → Protocols for MSSQLSERVER
3. TCP/IP'yi sağ tıklayın → Enable
4. SQL Server servisini yeniden başlatın

**Çözüm 3: Firewall Kuralı Ekle**
```powershell
New-NetFirewallRule -DisplayName "SQL Server" -Direction Inbound -Protocol TCP -LocalPort 1433 -Action Allow
```

### Sorun: Login Failed for User

**Hata:**
```
Login failed for user 'sporsalonu_app'
```

**Çözüm:**
1. User'ın var olduğunu kontrol edin:
```sql
USE master;
SELECT name FROM sys.sql_logins WHERE name = 'sporsalonu_app';
```

2. User'ı yeniden oluşturun:
```sql
DROP LOGIN sporsalonu_app;
CREATE LOGIN sporsalonu_app WITH PASSWORD = 'YourPassword';
USE SporSalonuRandevuDB;
CREATE USER sporsalonu_app FOR LOGIN sporsalonu_app;
ALTER ROLE db_datareader ADD MEMBER sporsalonu_app;
ALTER ROLE db_datawriter ADD MEMBER sporsalonu_app;
```

### Sorun: Database Bulunamıyor

**Hata:**
```
Cannot open database "SporSalonuRandevuDB" requested by the login
```

**Çözüm:**
1. Database'in var olduğunu kontrol edin:
```sql
SELECT name FROM sys.databases WHERE name = 'SporSalonuRandevuDB';
```

2. Database'i oluşturun:
```sql
CREATE DATABASE SporSalonuRandevuDB;
```

---

## Deployment Sorunları

### Sorun: Dosya Kopyalama Hatası

**Hata:**
```
Access to the path is denied
```

**Çözüm:**
1. IIS Application Pool'u durdurun:
```powershell
Stop-WebAppPool -Name "YourAppPoolName"
```

2. Dosyaları kopyalayın
3. Application Pool'u başlatın:
```powershell
Start-WebAppPool -Name "YourAppPoolName"
```

### Sorun: web.config Hatası

**Hata:**
```
HTTP Error 500.19 - Internal Server Error
```

**Çözüm:**
1. web.config syntax'ını kontrol edin
2. XML validation yapın
3. Gerekli IIS modüllerinin kurulu olduğundan emin olun

### Sorun: Migration Başarısız

**Hata:**
```
Unable to create an object of type 'ApplicationDbContext'
```

**Çözüm:**
1. Connection string'i kontrol edin
2. SQL Server'a erişilebildiğinden emin olun
3. Migration'ı manuel çalıştırın:
```powershell
cd [API_Path]
dotnet ef database update
```

---

## Runtime Sorunları

### Sorun: CORS Hatası

**Hata (Browser Console):**
```
Access to XMLHttpRequest has been blocked by CORS policy
```

**Çözüm:**
1. Backend'de CORS policy'yi kontrol edin (Program.cs)
2. Frontend URL'inin allowed origins'da olduğundan emin olun
3. Credentials ayarını kontrol edin

### Sorun: JWT Authentication Başarısız

**Hata:**
```
401 Unauthorized
```

**Çözüm:**
1. JWT key'in doğru ayarlandığından emin olun
2. Token expiration'ı kontrol edin
3. Issuer ve Audience değerlerini kontrol edin

### Sorun: Frontend Routing Çalışmıyor

**Hata:**
```
404 Not Found (when refreshing page)
```

**Çözüm:**
1. URL Rewrite Module'ün kurulu olduğundan emin olun
2. web.config'deki rewrite rules'u kontrol edin
3. IIS'i yeniden başlatın

### Sorun: Yavaş Performans

**Olası Nedenler:**
- Connection pool tükendi
- Database query'leri optimize edilmemiş
- Caching yapılmıyor
- Compression aktif değil

**Çözüm:**
1. Connection pool ayarlarını optimize edin
2. Database indexleri kontrol edin
3. Response compression'ı aktifleştirin
4. Caching stratejisi uygulayın

---

## Log Dosyalarını Kontrol Etme

### IIS Logları
```powershell
Get-Content "C:\inetpub\logs\LogFiles\W3SVC1\*.log" -Tail 100
```

### Application Logları
```powershell
Get-Content "C:\inetpub\api\sporsalonu-api\logs\*.log" -Tail 100
```

### Windows Event Logs
```powershell
Get-EventLog -LogName Application -Source "IIS*" -Newest 50
Get-EventLog -LogName System -Newest 50
```

### SQL Server Logs
```sql
EXEC xp_readerrorlog 0, 1
```

---

## Yararlı Komutlar

### IIS Komutları
```powershell
# IIS'i yeniden başlat
iisreset

# Application Pool'ları listele
Get-IISAppPool

# Site'ları listele
Get-IISSite

# Application Pool'u yeniden başlat
Restart-WebAppPool -Name "YourAppPoolName"
```

### .NET Komutları
```powershell
# Runtime'ları listele
dotnet --list-runtimes

# SDK'ları listele
dotnet --list-sdks

# Versiyon bilgisi
dotnet --info
```

### SQL Server Komutları
```powershell
# Servis durumu
Get-Service MSSQLSERVER

# Servis başlat/durdur
Start-Service MSSQLSERVER
Stop-Service MSSQLSERVER
```

---

## Acil Durum Prosedürü

Eğer sistem tamamen çalışmıyorsa:

1. **Rollback Yapın:**
```powershell
cd deployment-package
.\rollback.ps1
```

2. **Logları Toplayın:**
```powershell
.\collect-logs.ps1
```

3. **Destek Ekibi ile İletişime Geçin:**
- Log dosyalarını paylaşın
- Hata mesajlarını kaydedin
- Yapılan değişiklikleri listeleyin

---

## Ek Kaynaklar

- [IIS Troubleshooting](https://docs.microsoft.com/iis/troubleshoot/)
- [ASP.NET Core Troubleshooting](https://docs.microsoft.com/aspnet/core/test/troubleshoot)
- [SQL Server Troubleshooting](https://docs.microsoft.com/sql/relational-databases/errors-events/)

---

**Son Güncelleme:** 2025-11-28
