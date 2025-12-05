# Quick Start Guide - Spor Salonu Randevu Sistemi

Bu kılavuz, deneyimli sistem yöneticileri için hızlı deployment talimatlarını içerir.

**İlk kez deployment yapıyorsanız, [DEPLOYMENT_GUIDE.md](DEPLOYMENT_GUIDE.md) dosyasını okuyun.**

---

## Ön Gereksinimler (5 dakika)

```powershell
# 1. Prerequisite'leri kur
cd deployment-package\prerequisites
.\install-prerequisites.ps1

# 2. Doğrula
.\verify-prerequisites.ps1
```

✓ Tüm kontroller yeşil olmalı

---

## Konfigürasyon (10 dakika)

### 1. Güvenli Key'ler Oluştur

```powershell
cd ..\backend\scripts
.\generate-secure-keys.ps1
```

Çıktıyı kaydet!

### 2. Database Şifresi Ayarla

`database\scripts\create-user.sql` dosyasını düzenle:
```sql
DECLARE @Password NVARCHAR(128) = 'GÜÇLÜ_ŞİFRE_BURAYA';
```

### 3. Backend Konfigürasyonu

**Seçenek A: Environment Variables (Önerilen)**
```powershell
.\set-environment-variables.ps1 -Interactive
```

**Seçenek B: Config Dosyası**
```powershell
Copy-Item ..\config\appsettings.Production.json.template `
          ..\config\appsettings.Production.json
# Dosyayı düzenle: Connection string, JWT key, Encryption key
```

### 4. Frontend Konfigürasyonu

```powershell
Copy-Item ..\..\frontend\config\.env.production.template `
          ..\..\..\client\.env.production
# VITE_API_URL=http://SUNUCU_IP:5000 olarak ayarla
```

---

## Deployment (15-20 dakika)

### Otomatik Deployment (Önerilen)

```powershell
cd deployment-package
.\deploy-all.ps1 -ApiUrl "http://SUNUCU_IP:5000"
```

Script şunları yapar:
1. ✓ Backup alır
2. ✓ Database kurar
3. ✓ Backend deploy eder
4. ✓ Frontend deploy eder
5. ✓ Doğrulama yapar

### Manuel Deployment

```powershell
# Database
cd database\scripts
.\run-migrations.ps1

# Backend
cd ..\..\backend\scripts
.\build-api.ps1
.\deploy-api.ps1

# Frontend
cd ..\..\frontend\scripts
.\build-frontend.ps1 -ApiUrl "http://SUNUCU_IP:5000"
.\deploy-frontend.ps1
```

---

## Doğrulama (2 dakika)

```powershell
# API test
Invoke-WebRequest -Uri "http://localhost:5000/health"
# Beklenen: Status 200

# Frontend test
Start-Process "http://localhost"
# Giriş sayfası açılmalı

# IIS kontrol
Get-IISSite
Get-IISAppPool
# Her ikisi de "Started" olmalı
```

---

## Sorun Giderme

### Backend 503 Hatası
```powershell
Start-WebAppPool -Name "SporSalonuAPIPool"
Get-Content C:\inetpub\api\sporsalonu-api\logs\*.log -Tail 50
```

### Frontend API'ye Bağlanamıyor
- `.env.production` dosyasını kontrol et
- Frontend'i yeniden build et
- CORS ayarlarını kontrol et

### Database Bağlantı Hatası
```powershell
cd database\scripts
.\test-connection.ps1
```

**Detaylı sorun giderme:** [TROUBLESHOOTING.md](docs/TROUBLESHOOTING.md)

---

## Rollback

```powershell
cd deployment-package\scripts
.\rollback.ps1
```

En son backup'a geri döner.

---

## Günlük Bakım

```powershell
# Health check
Invoke-WebRequest -Uri "http://localhost:5000/health"

# Backup
cd database\scripts
.\backup-database.ps1

# Logları kontrol et
Get-Content C:\inetpub\api\sporsalonu-api\logs\*.log -Tail 100
```

---

## Önemli Dosyalar

- **DEPLOYMENT_GUIDE.md** - Kapsamlı kılavuz
- **CONFIGURATION_GUIDE.md** - Detaylı konfigürasyon
- **TROUBLESHOOTING.md** - Sorun giderme
- **backup-recovery/README.md** - Backup prosedürleri

---

## Yardım

Sorun mu yaşıyorsunuz?

1. [DEPLOYMENT_GUIDE.md](DEPLOYMENT_GUIDE.md) - Adım adım talimatlar
2. [TROUBLESHOOTING.md](docs/TROUBLESHOOTING.md) - Yaygın sorunlar
3. Log dosyalarını kontrol edin
4. Destek ekibiyle iletişime geçin

---

**Başarılı deployment'lar! 🚀**
