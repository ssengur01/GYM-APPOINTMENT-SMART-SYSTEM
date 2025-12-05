# Spor Salonu Randevu Sistemi - Production Deployment Package

## Overview

Bu deployment package, Spor Salonu Randevu Sistemi'nin Windows Server + IIS + SQL Server ortamına deployment edilmesi için gerekli tüm script'leri ve dokümantasyonu içerir.

📖 **[DEPLOYMENT_GUIDE.md](DEPLOYMENT_GUIDE.md) - Kapsamlı deployment kılavuzu için buraya tıklayın**

📚 **[DOCUMENTATION_INDEX.md](DOCUMENTATION_INDEX.md) - Tüm dokümantasyon rehberi**

📋 **[DEPLOYMENT_CHECKLIST.md](DEPLOYMENT_CHECKLIST.md) - Deployment kontrol listesi**

📦 **[PACKAGE_MANIFEST.md](PACKAGE_MANIFEST.md) - Paket içeriği ve manifest**

📝 **[RELEASE_NOTES.md](RELEASE_NOTES.md) - Sürüm notları ve değişiklikler**

Bu README hızlı başlangıç içindir. Detaylı adım adım talimatlar, sorun giderme ve bakım prosedürleri için yukarıdaki kılavuzlara bakın.

## Sunucu Gereksinimleri

### İşletim Sistemi
- Windows Server 2016 veya üzeri

### Donanım Gereksinimleri (Minimum)
- CPU: 2 Core
- RAM: 4 GB
- Disk: 20 GB boş alan

### Yazılım Gereksinimleri
- IIS 10.0 veya üzeri
- .NET 10.0 Runtime (ASP.NET Core Runtime dahil)
- ASP.NET Core Hosting Bundle
- URL Rewrite Module 2.1
- Microsoft SQL Server 2016 veya üzeri

## Deployment Adımları

### Adım 0: Konfigürasyon (ÖNEMLİ!)

Deployment öncesi mutlaka konfigürasyon yapın:

1. **Veritabanı Şifresi**
   - `database/scripts/create-user.sql` dosyasını açın
   - Güçlü bir şifre belirleyin

2. **Backend Konfigürasyonu**
   - `backend/config/appsettings.Production.json.template` dosyasını kopyalayın
   - `appsettings.Production.json` olarak kaydedin
   - Connection string, JWT key ve Encryption key'i güncelleyin

3. **Frontend Konfigürasyonu**
   - `frontend/config/.env.production.template` dosyasını kopyalayın
   - `client/.env.production` olarak kaydedin
   - API URL'ini güncelleyin

**Detaylı konfigürasyon için:** `CONFIGURATION_GUIDE.md` dosyasına bakın.

### Adım 1: Sunucu Hazırlığı

**Otomatik Kurulum:**
```powershell
cd deployment-package/prerequisites
.\install-prerequisites.ps1
```

**Doğrulama:**
```powershell
.\verify-prerequisites.ps1
```

**Manuel Kurulum:**
Eğer otomatik kurulum çalışmazsa, `prerequisites/MANUAL_INSTALLATION.md` dosyasına bakın.

### Adım 2: Veritabanı Kurulumu

**SQL Script'leri Çalıştırın:**
1. SQL Server Management Studio'yu açın
2. `database/scripts/create-database.sql` dosyasını çalıştırın
3. `database/scripts/create-user.sql` dosyasını çalıştırın (şifreyi güncelledikten sonra)

**Migration'ları Çalıştırın:**
```powershell
cd deployment-package/database/scripts
.\run-migrations.ps1
```

### Adım 3: Backend API Deployment

**Build:**
```powershell
cd deployment-package/backend/scripts
.\build-api.ps1
```

**Deploy:**
```powershell
.\deploy-api.ps1
```

### Adım 4: Frontend Deployment

**Build:**
```powershell
cd deployment-package/frontend/scripts
.\build-frontend.ps1 -ApiUrl "http://YOUR_SERVER_IP:5000"
```

**Deploy:**
```powershell
.\deploy-frontend.ps1
```

### Adım 5: Tüm Sistemi Deploy Etme (Otomatik - Önerilen)

```powershell
cd deployment-package
.\deploy-all.ps1 -ApiUrl "http://YOUR_SERVER_IP:5000"
```

**Opsiyonlar:**
```powershell
# Backup'sız deploy
.\deploy-all.ps1 -ApiUrl "http://localhost:5000" -SkipBackup

# Sadece backend deploy
.\deploy-all.ps1 -SkipFrontend -SkipDatabase

# Sadece frontend deploy
.\deploy-all.ps1 -SkipBackend -SkipDatabase
```

### Adım 6: Doğrulama

**Backend API Testi:**
```powershell
Invoke-WebRequest -Uri "http://localhost:5000/health"
```

**Frontend Testi:**
- Tarayıcıda `http://localhost` adresini açın
- Giriş yapabildiğinizi kontrol edin

**IIS Kontrolü:**
- IIS Manager'ı açın
- Her iki site'ın da çalıştığını doğrulayın:
  - SporSalonuFrontend (Port 80)
  - SporSalonuAPI (Port 5000)

## Klasör Yapısı

```
deployment-package/
├── README.md                          # Bu dosya
├── CONFIGURATION_GUIDE.md             # Konfigürasyon kılavuzu
├── DEPLOYMENT_PACKAGE_STRUCTURE.md    # Paket yapısı dokümantasyonu
├── deploy-all.ps1                     # Master deployment script
│
├── prerequisites/                     # Sunucu hazırlık script'leri
│   ├── install-prerequisites.ps1      # Otomatik kurulum
│   ├── verify-prerequisites.ps1       # Doğrulama
│   ├── CHECKLIST.md                   # Kontrol listesi
│   ├── MANUAL_INSTALLATION.md         # Manuel kurulum kılavuzu
│   └── download-links.txt             # İndirme linkleri
│
├── backend/                           # Backend API deployment
│   ├── scripts/
│   │   ├── build-api.ps1              # API build script
│   │   ├── deploy-api.ps1             # API deployment script
│   │   └── create-apppool.ps1         # Application pool oluşturma
│   ├── config/
│   │   ├── appsettings.Production.json.template  # Konfigürasyon template
│   │   └── web.config.template        # IIS konfigürasyon template
│   ├── files/                         # Build output (script tarafından oluşturulur)
│   └── README.md
│
├── frontend/                          # Frontend deployment
│   ├── scripts/
│   │   ├── build-frontend.ps1         # Frontend build script
│   │   ├── deploy-frontend.ps1        # Frontend deployment script
│   │   └── create-apppool.ps1         # Application pool oluşturma
│   ├── config/
│   │   ├── web.config                 # IIS konfigürasyonu (SPA routing)
│   │   └── .env.production.template   # Environment variables template
│   ├── files/                         # Build output (script tarafından oluşturulur)
│   └── README.md
│
├── database/                          # Database setup
│   ├── scripts/
│   │   ├── create-database.sql        # Veritabanı oluşturma
│   │   ├── create-user.sql            # Kullanıcı oluşturma
│   │   ├── run-migrations.ps1         # Migration çalıştırma
│   │   └── backup-database.ps1        # Database backup script
│   └── README.md
│
├── scripts/                           # Genel script'ler
│   ├── backup-application.ps1         # Application files backup
│   └── rollback.ps1                   # Rollback script
│
├── backup-recovery/                   # Backup ve recovery dokümantasyonu
│   └── README.md                      # Detaylı backup/recovery kılavuzu
│
├── ssl/                               # SSL sertifika kurulumu
│   ├── install-certificate.ps1        # Sertifika kurulum script
│   └── README.md
│
└── docs/                              # Ek dokümantasyon
    └── TROUBLESHOOTING.md             # Sorun giderme kılavuzu
```

## SSL/HTTPS Kurulumu (Opsiyonel)

HTTPS kullanmak için:

1. SSL sertifikası edinin (.pfx formatında)
2. Sertifikayı `ssl/` klasörüne koyun
3. Kurulum script'ini çalıştırın:
   ```powershell
   cd ssl
   .\install-certificate.ps1 -CertificatePath ".\your-certificate.pfx"
   ```

## Önemli Notlar

⚠️ **Güvenlik Uyarısı:**
- Production ortamında mutlaka güçlü şifreler kullanın
- JWT ve Encryption key'lerini güvenli şekilde saklayın
- Hassas bilgileri environment variables ile yönetin
- `appsettings.Production.json` ve `.env.production` dosyalarını source control'e eklemeyin

⚠️ **Backup Uyarısı:**
- Deployment öncesi mutlaka backup alın
- Rollback planınızı hazır bulundurun
- Deployment script'leri otomatik backup alır (SkipBackup kullanmadıysanız)

⚠️ **Konfigürasyon Uyarısı:**
- Deployment öncesi mutlaka `CONFIGURATION_GUIDE.md` dosyasını okuyun
- Tüm template dosyalarını kopyalayıp güncelleyin
- Connection string'leri ve key'leri doğru ayarlayın

## Sık Karşılaşılan Sorunlar

### Backend API başlamıyor
- `appsettings.Production.json` dosyasının varlığını kontrol edin
- Connection string'in doğru olduğunu doğrulayın
- .NET 10.0 Runtime'ın kurulu olduğunu kontrol edin
- Application pool'un çalıştığını kontrol edin

### Frontend API'ye bağlanamıyor
- `VITE_API_URL` değerinin doğru olduğunu kontrol edin
- `.env.production` değişikliğinden sonra frontend'i yeniden build edin
- Backend'in çalıştığını doğrulayın
- CORS ayarlarını kontrol edin

### Veritabanı bağlantı hatası
- SQL Server'ın çalıştığını kontrol edin
- Veritabanı ve kullanıcının oluşturulduğunu doğrulayın
- Connection string'i test edin
- Firewall'un SQL Server portuna izin verdiğini kontrol edin

## Testing (Staging/Test Environment)

⚠️ **ÖNEMLİ:** Production'a deploy etmeden önce mutlaka test/staging ortamında test edin!

### Otomatik Test Suite

```powershell
cd deployment-package/scripts
.\test-deployment.ps1 -TestEnvironment "staging"
```

Bu script şunları test eder:
- ✓ Tüm script'lerin varlığı ve syntax'ı
- ✓ Konfigürasyon dosyalarının varlığı
- ✓ Pre-deployment validation
- ✓ Backup script'leri
- ✓ Full deployment (opsiyonel)
- ✓ Post-deployment validation
- ✓ Smoke tests (API ve Frontend)
- ✓ Rollback functionality

### Test Dokümantasyonu

📋 **[TESTING_GUIDE.md](TESTING_GUIDE.md)** - Kapsamlı test kılavuzu
- Test ortamı kurulumu
- Test senaryoları
- Manuel test prosedürleri
- Sorun giderme

⚡ **[TESTING_QUICK_REFERENCE.md](TESTING_QUICK_REFERENCE.md)** - Hızlı test referansı
- Temel test komutları
- Test checklist'leri
- Hızlı sorun giderme

📝 **[TEST_REPORT_TEMPLATE.md](TEST_REPORT_TEMPLATE.md)** - Test raporu şablonu
- Test sonuçlarını dokümante etmek için

### Test Checklist

Deployment öncesi mutlaka test edin:
- [ ] Test ortamında fresh installation
- [ ] Update deployment testi
- [ ] Rollback testi
- [ ] Smoke tests (Frontend + Backend)
- [ ] Performance tests
- [ ] Tüm test sonuçları dokümante edildi

## Backup ve Recovery

### Otomatik Backup

Deployment script'leri otomatik olarak backup alır:
- Application files: `C:\ApplicationBackups\`
- Database: `C:\DatabaseBackups\`

### Manuel Backup

**Application Files:**
```powershell
cd deployment-package/scripts
.\backup-application.ps1
```

**Database:**
```powershell
cd deployment-package/database/scripts
.\backup-database.ps1
```

### Rollback

Deployment başarısız olursa veya önceki versiyona dönmek isterseniz:

```powershell
cd deployment-package/scripts
.\rollback.ps1
```

**Rollback Seçenekleri:**
```powershell
# Sadece backend rollback
.\rollback.ps1 -RollbackFrontend:$false -RollbackDatabase:$false

# Sadece frontend rollback
.\rollback.ps1 -RollbackBackend:$false -RollbackDatabase:$false

# Database ile birlikte rollback (DİKKAT: Veri kaybı!)
.\rollback.ps1 -RollbackDatabase

# Belirli bir backup'a rollback
.\rollback.ps1 -SpecificBackendBackup "C:\ApplicationBackups\backend_20251128_143022"
```

**Detaylı bilgi için:** `backup-recovery/README.md` dosyasına bakın.

## Destek ve Dokümantasyon

### Ana Dokümantasyon

📖 **[DEPLOYMENT_GUIDE.md](DEPLOYMENT_GUIDE.md)** - Kapsamlı deployment kılavuzu (ÖNERİLEN)
- Adım adım deployment talimatları
- Konfigürasyon detayları
- Doğrulama ve test prosedürleri
- Bakım ve monitoring

🚀 **[QUICK_START.md](QUICK_START.md)** - Hızlı başlangıç kılavuzu
- Deneyimli yöneticiler için özet
- Temel komutlar
- Hızlı sorun giderme

🔄 **[ROLLBACK_PROCEDURES.md](ROLLBACK_PROCEDURES.md)** - Rollback prosedürleri
- Ne zaman rollback yapılmalı
- Otomatik ve manuel rollback
- Rollback senaryoları
- Acil durum prosedürleri

### Ek Dokümantasyon

Sorun yaşarsanız:
1. `CONFIGURATION_GUIDE.md` - Konfigürasyon sorunları için
2. `docs/TROUBLESHOOTING.md` - Genel sorun giderme için
3. `prerequisites/MANUAL_INSTALLATION.md` - Kurulum sorunları için
4. `backup-recovery/README.md` - Backup ve recovery detayları
5. Log dosyalarını kontrol edin:
   - Backend: `C:\inetpub\api\sporsalonu-api\logs\`
   - IIS: Event Viewer → Windows Logs → Application

## Versiyon

- Package Version: 1.0.0
- Application Version: 1.0.0
- Last Updated: 2025-11-28
