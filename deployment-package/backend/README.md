# Backend API Deployment

Bu klasör, ASP.NET Core Web API'nin deployment dosyalarını ve script'lerini içerir.

## Klasör Yapısı

```
backend/
├── scripts/            # Deployment script'leri
│   ├── build-api.ps1          # API build script
│   ├── deploy-api.ps1         # API deployment script
│   └── create-apppool.ps1     # Application pool oluşturma
├── config/             # Configuration template'leri
│   ├── appsettings.Production.json.template
│   └── web.config.template
└── files/              # Build output (script tarafından oluşturulur)
```

## Hızlı Başlangıç

### 1. Konfigürasyon

```powershell
# Template'i kopyala ve düzenle
Copy-Item config\appsettings.Production.json.template config\appsettings.Production.json
notepad config\appsettings.Production.json
```

Güncellenecek değerler:
- Connection string
- JWT Key (minimum 32 karakter)
- Encryption Key (minimum 32 karakter)
- CORS origins

### 2. Build ve Deploy

```powershell
cd scripts

# Build
.\build-api.ps1

# Deploy
.\deploy-api.ps1
```

### 3. Logging Setup

```powershell
# Log klasörü ve permissions ayarla
.\setup-logging.ps1
```

### 4. Test

```powershell
Invoke-WebRequest -Uri "http://localhost:5000/health"
```

## Detaylı Kullanım

### Build Script

```powershell
.\build-api.ps1 [options]
```

**Opsiyonlar:**
- `-SelfContained` - Self-contained deployment oluştur
- `-OutputPath` - Özel output path
- `-ProjectPath` - Özel proje path

**Örnek:**
```powershell
# Framework-dependent (varsayılan)
.\build-api.ps1

# Self-contained
.\build-api.ps1 -SelfContained
```

### Deploy Script

```powershell
.\deploy-api.ps1 [options]
```

**Opsiyonlar:**
- `-SkipBackup` - Backup almadan deploy et
- `-Port` - Özel port (varsayılan: 5000)
- `-DestinationPath` - Özel deployment path
- `-Protocol` - http veya https (varsayılan: http)

**Örnek:**
```powershell
# Normal deployment
.\deploy-api.ps1

# Backup olmadan
.\deploy-api.ps1 -SkipBackup

# Özel port
.\deploy-api.ps1 -Port 8080
```

## Deployment Sonrası Kontroller

### 1. Health Check

```powershell
$response = Invoke-WebRequest -Uri "http://localhost:5000/health"
$response.StatusCode  # 200 olmalı
$response.Content     # {"status":"healthy"} içermeli
```

### 2. Log Kontrolü

```powershell
# Log klasörünü listele
Get-ChildItem C:\inetpub\api\sporsalonu-api\logs\

# Uygulama loglarını oku
Get-Content C:\inetpub\api\sporsalonu-api\logs\app-*.log -Tail 50

# IIS stdout loglarını oku
Get-Content C:\inetpub\api\sporsalonu-api\logs\stdout_*.log -Tail 50
```

### 3. IIS Kontrolü

```powershell
Import-Module WebAdministration

# Site durumu
Get-Website -Name "SporSalonuAPI"

# Application pool durumu
Get-WebAppPoolState -Name "SporSalonuAPIPool"
```

## Sorun Giderme

### API Başlamıyor

**1. Application Pool Kontrolü:**
```powershell
Get-WebAppPoolState -Name "SporSalonuAPIPool"
# Stopped ise:
Start-WebAppPool -Name "SporSalonuAPIPool"
```

**2. Log Kontrolü:**
```powershell
Get-Content C:\inetpub\api\sporsalonu-api\logs\stdout_*.log -Tail 100
```

**3. Event Viewer:**
- Windows Logs → Application
- "IIS AspNetCore Module" kaynaklı hataları ara

### Yaygın Hatalar

**"Failed to start application"**
- `appsettings.Production.json` eksik veya hatalı
- Connection string yanlış
- .NET Runtime kurulu değil

**"Database connection failed"**
- SQL Server çalışmıyor
- Connection string yanlış
- Firewall SQL Server portunu engelliyor

**"JWT key too short"**
- JWT Key en az 32 karakter olmalı
- `appsettings.Production.json` dosyasını kontrol et

## Güvenlik

⚠️ **Önemli Güvenlik Notları:**

**Detaylı güvenlik konfigürasyonu için:** `config/SECURITY_CONFIGURATION.md` dosyasına bakın.

### Hızlı Başlangıç

1. **Güvenli Key Oluşturma:**
   ```powershell
   # Otomatik key oluştur
   .\scripts\generate-secure-keys.ps1
   ```

2. **Environment Variables Ayarlama (Önerilen):**
   ```powershell
   # İnteraktif mod ile ayarla
   .\scripts\set-environment-variables.ps1 -Interactive
   ```

3. **Manuel Ayarlama:**
   - IIS Manager → Application Pools → SporSalonuAPIPool
   - Advanced Settings → Environment Variables
   - Gerekli değişkenler:
     - `ConnectionStrings__DefaultConnection`
     - `Jwt__Key`
     - `Encryption__Key`
     - `Cors__AllowedOrigins__0`

### Güvenlik En İyi Uygulamaları

✓ Environment variables kullanın (config dosyaları yerine)
✓ Her ortam için farklı key'ler kullanın
✓ Key'leri düzenli olarak değiştirin (90-180 gün)
✓ Hassas bilgileri source control'e eklemeyin
✓ Güçlü, rastgele key'ler oluşturun (minimum 32 karakter)

**Daha fazla bilgi:** `config/SECURITY_CONFIGURATION.md`

## Rollback

Deployment başarısız olursa:

```powershell
# 1. Application pool'u durdur
Stop-WebAppPool -Name "SporSalonuAPIPool"

# 2. Backup'tan geri yükle
$backupPath = "C:\inetpub\api\sporsalonu-api-backup-TIMESTAMP"
Copy-Item "$backupPath\*" "C:\inetpub\api\sporsalonu-api" -Recurse -Force

# 3. Application pool'u başlat
Start-WebAppPool -Name "SporSalonuAPIPool"
```

## Logging ve Monitoring

### Log Konfigürasyonu

Uygulama logları otomatik olarak yönetilir:

**Log Özellikleri:**
- **Konum:** `C:\inetpub\api\sporsalonu-api\logs\`
- **Format:** `app-YYYYMMDD.log`
- **Rotation:** Günlük (her gün yeni dosya)
- **Boyut Limiti:** 10 MB (aşıldığında yeni dosya)
- **Retention:** 30 gün (eski dosyalar otomatik silinir)

**Log Seviyeleri:**
- `Information` - Uygulama olayları
- `Warning` - Uyarılar
- `Error` - Hatalar
- `Critical` - Kritik hatalar

### Log Monitoring

```powershell
# Gerçek zamanlı log takibi
Get-Content C:\inetpub\api\sporsalonu-api\logs\app-*.log -Wait -Tail 20

# Hata loglarını filtrele
Select-String -Path "C:\inetpub\api\sporsalonu-api\logs\app-*.log" -Pattern "Error|Exception"

# Son 24 saatin logları
$yesterday = (Get-Date).AddDays(-1).ToString("yyyyMMdd")
$today = (Get-Date).ToString("yyyyMMdd")
Get-Content "C:\inetpub\api\sporsalonu-api\logs\app-$yesterday.log", "C:\inetpub\api\sporsalonu-api\logs\app-$today.log"
```

### Health Check Endpoint

API sağlık durumunu kontrol etmek için `/health` endpoint'ini kullanın:

```powershell
# Basit kontrol
Invoke-WebRequest -Uri "http://localhost:5000/health"

# Detaylı kontrol
$response = Invoke-RestMethod -Uri "http://localhost:5000/health"
$response.status      # "healthy" olmalı
$response.timestamp   # Son kontrol zamanı
```

**Beklenen Response:**
```json
{
  "status": "healthy",
  "timestamp": "2024-11-28T10:30:00Z"
}
```

**Hata Durumu (503):**
```json
{
  "status": "unhealthy",
  "error": "Database connection failed"
}
```

### Monitoring Best Practices

1. **Düzenli Health Check:**
   - Her 5 dakikada bir health endpoint'i kontrol edin
   - Monitoring tool (Nagios, Zabbix, vb.) kullanın

2. **Log Analizi:**
   - Günlük log dosyalarını inceleyin
   - Error ve Warning seviyesindeki logları takip edin
   - Anormal pattern'leri tespit edin

3. **Performance Monitoring:**
   - IIS performance counters
   - SQL Server query performance
   - Memory ve CPU kullanımı

4. **Alert Kurulumu:**
   - Health check başarısız olduğunda
   - Error log sayısı eşik değeri aştığında
   - Disk alanı %20'nin altına düştüğünde

## Ek Bilgi

- Deployment path: `C:\inetpub\api\sporsalonu-api`
- Application pool: `SporSalonuAPIPool`
- Default port: 5000
- Health endpoint: `/health`
- Logs: `C:\inetpub\api\sporsalonu-api\logs\`

Daha fazla bilgi için ana `README.md` ve `CONFIGURATION_GUIDE.md` dosyalarına bakın.
