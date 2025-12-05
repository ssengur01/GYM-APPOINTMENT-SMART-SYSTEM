# Deployment Package Structure

Bu doküman, deployment package'ın tam klasör yapısını ve içeriğini gösterir.

## Klasör Yapısı

```
deployment-package/
│
├── README.md                                    # Ana dokümantasyon
├── deploy-all.ps1                              # Master deployment script (Task 10'da oluşturulacak)
├── DEPLOYMENT_PACKAGE_STRUCTURE.md             # Bu dosya
│
├── prerequisites/                               # ✓ TAMAMLANDI (Task 1)
│   ├── install-prerequisites.ps1               # Otomatik kurulum script'i
│   ├── verify-prerequisites.ps1                # Doğrulama script'i
│   ├── MANUAL_INSTALLATION.md                  # Manuel kurulum kılavuzu
│   ├── download-links.txt                      # İndirme linkleri
│   ├── QUICK_START.md                          # Hızlı başlangıç kılavuzu
│   ├── CHECKLIST.md                            # Kontrol listesi
│   ├── TASK_1_SUMMARY.md                       # Task 1 özeti
│   └── sql-connection-info.json                # SQL bağlantı bilgileri (script tarafından oluşturulur)
│
├── database/                                    # Task 3'te oluşturulacak
│   ├── README.md                               # Database kurulum dokümantasyonu
│   └── scripts/
│       ├── setup-database.ps1                  # Ana database kurulum script'i
│       ├── create-database.sql                 # Database oluşturma SQL
│       ├── create-user.sql                     # User ve permissions SQL
│       └── run-migrations.ps1                  # Migration çalıştırma script'i
│
├── backend/                                     # Task 4'te oluşturulacak
│   ├── README.md                               # Backend deployment dokümantasyonu
│   ├── files/                                  # Published API files (kullanıcı tarafından kopyalanacak)
│   ├── scripts/
│   │   ├── deploy-api.ps1                      # Backend deployment script'i
│   │   ├── create-apppool.ps1                  # Application Pool oluşturma
│   │   └── build-api.ps1                       # Build script'i
│   └── config/
│       ├── appsettings.Production.json.template # Production config template
│       └── web.config                          # IIS konfigürasyonu
│
├── frontend/                                    # Task 5'te oluşturulacak
│   ├── README.md                               # Frontend deployment dokümantasyonu
│   ├── files/                                  # Built React app (kullanıcı tarafından kopyalanacak)
│   ├── scripts/
│   │   ├── deploy-frontend.ps1                 # Frontend deployment script'i
│   │   ├── create-apppool.ps1                  # Application Pool oluşturma
│   │   └── build-frontend.ps1                  # Build script'i
│   └── config/
│       └── web.config                          # IIS + URL Rewrite konfigürasyonu
│
├── backup/                                      # Task 8'de oluşturulacak
│   └── scripts/
│       ├── backup-database.ps1                 # Database backup script'i
│       ├── backup-files.ps1                    # Application files backup
│       └── rollback.ps1                        # Rollback script'i
│
└── docs/                                        # ✓ TAMAMLANDI (Task 1)
    ├── TROUBLESHOOTING.md                      # Sorun giderme kılavuzu
    ├── ROLLBACK.md                             # Rollback prosedürü (Task 8'de oluşturulacak)
    └── DEPLOYMENT_GUIDE.md                     # Detaylı deployment kılavuzu (Task 11'de oluşturulacak)
```

## Tamamlanan Bileşenler

### ✓ Task 1: Prerequisites (Tamamlandı)

**Oluşturulan Dosyalar:**
- `prerequisites/install-prerequisites.ps1` - Otomatik kurulum
- `prerequisites/verify-prerequisites.ps1` - Doğrulama
- `prerequisites/MANUAL_INSTALLATION.md` - Manuel kurulum kılavuzu
- `prerequisites/download-links.txt` - İndirme linkleri
- `prerequisites/QUICK_START.md` - Hızlı başlangıç
- `prerequisites/CHECKLIST.md` - Kontrol listesi
- `docs/TROUBLESHOOTING.md` - Sorun giderme

**Özellikler:**
- IIS kurulumu ve konfigürasyonu
- .NET 10.0 Runtime kontrolü
- URL Rewrite Module kontrolü
- SQL Server bağlantı testi
- Kapsamlı doğrulama
- Detaylı dokümantasyon

## Bekleyen Bileşenler

### Task 2: Deployment Script'leri ve Klasör Yapısı
- Master deployment script
- Klasör yapısı oluşturma
- Configuration template'leri

### Task 3: Database Setup
- Database oluşturma script'leri
- User ve permissions
- Migration script'leri

### Task 4: Backend API Deployment
- Build script'leri
- Deployment script'leri
- IIS konfigürasyonu
- Application Pool yönetimi

### Task 5: Frontend Deployment
- Build script'leri
- Deployment script'leri
- URL Rewrite konfigürasyonu
- Static file optimization

### Task 6: Security Configuration
- CORS ayarları
- Environment variables
- Sensitive data protection

### Task 7: Logging ve Monitoring
- Logging konfigürasyonu
- Health check endpoint
- Log rotation

### Task 8: Backup ve Recovery
- Backup script'leri
- Rollback mekanizması
- Recovery prosedürü

### Task 9: Performance Optimization
- Response compression
- Connection pooling
- Caching konfigürasyonu

### Task 10: Master Deployment Script
- Pre-deployment validation
- Orchestration script
- Post-deployment validation

### Task 11: Deployment Dokümantasyonu
- Adım adım kılavuz
- Troubleshooting guide
- Rollback prosedürü

## Kullanım Senaryoları

### Senaryo 1: İlk Kurulum (Fresh Install)

```powershell
# 1. Prerequisites
cd deployment-package\prerequisites
.\install-prerequisites.ps1
.\verify-prerequisites.ps1

# 2. Database
cd ..\database\scripts
.\setup-database.ps1

# 3. Backend
cd ..\..\backend\scripts
.\deploy-api.ps1

# 4. Frontend
cd ..\..\frontend\scripts
.\deploy-frontend.ps1
```

### Senaryo 2: Tek Komutla Deployment

```powershell
cd deployment-package
.\deploy-all.ps1
```

### Senaryo 3: Sadece Backend Güncelleme

```powershell
cd deployment-package\backend\scripts
.\deploy-api.ps1
```

### Senaryo 4: Rollback

```powershell
cd deployment-package\backup\scripts
.\rollback.ps1
```

## Dosya Boyutları (Tahmini)

- **Prerequisites:** ~50 KB (script'ler ve dokümantasyon)
- **Database:** ~20 KB (script'ler)
- **Backend:** ~100 MB (published files dahil)
- **Frontend:** ~50 MB (built files dahil)
- **Docs:** ~100 KB (dokümantasyon)
- **Toplam:** ~150 MB

## Gereksinimler

### Geliştirme Ortamında
- PowerShell 5.1+
- .NET 10.0 SDK
- Node.js 18+ (frontend build için)
- Git

### Production Ortamında
- Windows Server 2016+
- IIS 10.0+
- .NET 10.0 Runtime
- SQL Server 2016+
- 20 GB+ disk alanı

## Güvenlik Notları

⚠️ **Önemli:**
- Hassas bilgileri (şifreler, key'ler) source control'e eklemeyin
- Production config dosyalarını `.gitignore`'a ekleyin
- Environment variables kullanın
- Güçlü şifreler oluşturun

## Versiyon Bilgisi

- **Package Version:** 1.0.0
- **Application Version:** 1.0.0
- **Last Updated:** 2025-11-28
- **Completed Tasks:** 1/13

## Sonraki Adımlar

1. Task 2'yi tamamla (Deployment script'leri)
2. Task 3'ü tamamla (Database setup)
3. Task 4'ü tamamla (Backend deployment)
4. Task 5'i tamamla (Frontend deployment)
5. Diğer task'leri sırayla tamamla

---

**Not:** Bu doküman deployment package geliştikçe güncellenecektir.
