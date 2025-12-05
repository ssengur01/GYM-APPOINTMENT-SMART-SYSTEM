# Frontend Deployment

Bu klasör, React frontend uygulamasının deployment dosyalarını ve script'lerini içerir.

## Klasör Yapısı

```
frontend/
├── scripts/            # Deployment script'leri
│   ├── build-frontend.ps1     # Frontend build script
│   ├── deploy-frontend.ps1    # Frontend deployment script
│   └── create-apppool.ps1     # Application pool oluşturma
├── config/             # Configuration dosyaları
│   ├── web.config             # IIS konfigürasyonu (SPA routing)
│   └── .env.production.template
└── files/              # Build output (script tarafından oluşturulur)
```

## Hızlı Başlangıç

### 1. Konfigürasyon

```powershell
# Template'i client klasörüne kopyala
Copy-Item config\.env.production.template ..\..\..\client\.env.production

# Düzenle
notepad ..\..\..\client\.env.production
```

`VITE_API_URL` değerini backend API URL'iniz ile güncelleyin:
```
VITE_API_URL=http://YOUR_SERVER_IP:5000
```

### 2. Build ve Deploy

```powershell
cd scripts

# Build
.\build-frontend.ps1 -ApiUrl "http://YOUR_SERVER_IP:5000"

# Deploy
.\deploy-frontend.ps1
```

### 3. Test

Tarayıcıda açın: `http://localhost`

## Detaylı Kullanım

### Build Script

```powershell
.\build-frontend.ps1 [options]
```

**Opsiyonlar:**
- `-ApiUrl` - Backend API URL (zorunlu)
- `-ClientPath` - Client klasör path
- `-OutputPath` - Build output path

**Örnek:**
```powershell
# Yerel sunucu
.\build-frontend.ps1 -ApiUrl "http://localhost:5000"

# Uzak sunucu
.\build-frontend.ps1 -ApiUrl "http://45.13.190.241:5000"

# HTTPS
.\build-frontend.ps1 -ApiUrl "https://api.yourdomain.com"
```

**Script ne yapar:**
1. Node.js ve npm kontrolü
2. `.env.production` dosyası oluşturur
3. `npm install` çalıştırır
4. `npm run build` çalıştırır
5. Build output'u `files/` klasörüne kopyalar
6. `web.config` dosyasını kopyalar

### Deploy Script

```powershell
.\deploy-frontend.ps1 [options]
```

**Opsiyonlar:**
- `-SkipBackup` - Backup almadan deploy et
- `-Port` - Özel port (varsayılan: 80)
- `-DestinationPath` - Özel deployment path
- `-Protocol` - http veya https (varsayılan: http)

**Örnek:**
```powershell
# Normal deployment
.\deploy-frontend.ps1

# Backup olmadan
.\deploy-frontend.ps1 -SkipBackup

# Özel port
.\deploy-frontend.ps1 -Port 8080
```

**Script ne yapar:**
1. Mevcut deployment'ın backup'ını alır
2. Application pool ve site'ı durdurur
3. Dosyaları kopyalar
4. `web.config` varlığını kontrol eder
5. Application pool ve site'ı başlatır

## Web.config (SPA Routing)

Frontend için özel `web.config` dosyası içerir:

**Özellikler:**
- URL Rewrite rules (React Router için)
- Static content caching (7 gün)
- MIME types (JS, JSON, fonts)
- HTTP compression (GZIP)
- Security headers

Bu dosya otomatik olarak deployment'a dahil edilir.

## Deployment Sonrası Kontroller

### 1. Site Erişimi

```powershell
# PowerShell ile test
$response = Invoke-WebRequest -Uri "http://localhost"
$response.StatusCode  # 200 olmalı
```

Veya tarayıcıda: `http://localhost`

### 2. IIS Kontrolü

```powershell
Import-Module WebAdministration

# Site durumu
Get-Website -Name "SporSalonuFrontend"

# Application pool durumu
Get-WebAppPoolState -Name "SporSalonuFrontendPool"
```

### 3. API Bağlantısı

1. Tarayıcıda frontend'i açın
2. F12 ile Developer Tools'u açın
3. Console'da API isteklerini kontrol edin
4. Network tab'ında API çağrılarını izleyin

## Sorun Giderme

### Frontend Açılmıyor

**1. IIS Kontrolü:**
```powershell
# Site çalışıyor mu?
Get-Website -Name "SporSalonuFrontend"

# Çalışmıyorsa başlat
Start-Website -Name "SporSalonuFrontend"
```

**2. Dosya Kontrolü:**
```powershell
# index.html var mı?
Test-Path "C:\inetpub\wwwroot\sporsalonu-frontend\index.html"
```

**3. IIS Logs:**
- IIS Manager → Sites → SporSalonuFrontend
- Logging → View Log Files

### API'ye Bağlanamıyor

**1. API URL Kontrolü:**
- Browser console'da hangi URL'e istek atıldığını kontrol edin
- `.env.production` dosyasının doğru olduğunu doğrulayın
- Build'i yeniden yapın (değişiklik sonrası)

**2. CORS Hatası:**
```
Access to XMLHttpRequest has been blocked by CORS policy
```

**Çözüm:**
- Backend'in `appsettings.Production.json` dosyasında CORS ayarlarını kontrol edin
- Frontend URL'ini `Cors.AllowedOrigins` listesine ekleyin
- Backend application pool'u restart edin

**3. Network Hatası:**
- Backend API'nin çalıştığını doğrulayın: `http://localhost:5000/health`
- Firewall ayarlarını kontrol edin
- Port'ların açık olduğunu doğrulayın

### 404 Hatası (Routing)

React Router route'larında 404 alıyorsanız:

**1. URL Rewrite Kontrolü:**
- `web.config` dosyasının deployment'ta olduğunu kontrol edin
- URL Rewrite Module'ün kurulu olduğunu doğrulayın

**2. URL Rewrite Test:**
```powershell
# URL Rewrite Module kurulu mu?
Get-WindowsFeature -Name Web-Url-Rewrite
```

Kurulu değilse:
```powershell
Install-WindowsFeature -Name Web-Url-Rewrite
```

### Statik Dosyalar Yüklenmiyor

**1. MIME Types:**
- `web.config` dosyasında MIME types tanımlı
- IIS'te MIME types ayarlarını kontrol edin

**2. Dosya İzinleri:**
```powershell
# IIS_IUSRS grubuna okuma izni ver
$path = "C:\inetpub\wwwroot\sporsalonu-frontend"
$acl = Get-Acl $path
$rule = New-Object System.Security.AccessControl.FileSystemAccessRule("IIS_IUSRS","Read","Allow")
$acl.SetAccessRule($rule)
Set-Acl $path $acl
```

## Build Optimizasyonu

### Production Build Özellikleri

Build script otomatik olarak:
- Minification (JS, CSS)
- Tree shaking (kullanılmayan kod kaldırma)
- Code splitting (chunk'lara bölme)
- Asset optimization (resim, font)

### Cache Stratejisi

`web.config` dosyası statik dosyalar için 7 günlük cache ayarlar:
- JavaScript dosyaları
- CSS dosyaları
- Resimler
- Fontlar

### Compression

IIS otomatik olarak şunları sıkıştırır:
- JavaScript (GZIP)
- CSS (GZIP)
- JSON (GZIP)
- HTML (GZIP)

## Güvenlik

### Security Headers

`web.config` dosyası güvenlik header'ları içerir:
- `X-Content-Type-Options: nosniff`
- `X-Frame-Options: SAMEORIGIN`
- `X-XSS-Protection: 1; mode=block`
- `Referrer-Policy: strict-origin-when-cross-origin`

### HTTPS (Opsiyonel)

HTTPS kullanmak için:
1. SSL sertifikası edinin
2. `ssl/install-certificate.ps1` script'ini çalıştırın
3. Frontend'i HTTPS URL ile yeniden build edin

## Rollback

Deployment başarısız olursa:

```powershell
# 1. Site'ı durdur
Stop-Website -Name "SporSalonuFrontend"

# 2. Backup'tan geri yükle
$backupPath = "C:\inetpub\wwwroot\sporsalonu-frontend-backup-TIMESTAMP"
Copy-Item "$backupPath\*" "C:\inetpub\wwwroot\sporsalonu-frontend" -Recurse -Force

# 3. Site'ı başlat
Start-Website -Name "SporSalonuFrontend"
```

## Ek Bilgi

- Deployment path: `C:\inetpub\wwwroot\sporsalonu-frontend`
- Application pool: `SporSalonuFrontendPool`
- Default port: 80
- Build tool: Vite
- Framework: React 19

### Performans İpuçları

1. **CDN Kullanımı:**
   - Statik dosyaları CDN'e taşıyın
   - `web.config` dosyasında CDN URL'lerini yapılandırın

2. **Caching:**
   - Browser caching zaten aktif (7 gün)
   - Gerekirse süreyi artırın

3. **Compression:**
   - GZIP compression aktif
   - Brotli için IIS 10+ gerekli

Daha fazla bilgi için ana `README.md` ve `CONFIGURATION_GUIDE.md` dosyalarına bakın.
