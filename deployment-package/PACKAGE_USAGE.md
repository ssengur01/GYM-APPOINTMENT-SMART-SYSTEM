# Deployment Package Usage Guide

## Overview

Bu kılavuz, deployment package'ın nasıl oluşturulacağını, dağıtılacağını ve kullanılacağını açıklar.

## Package Creation (Paket Oluşturma)

### Otomatik Paket Oluşturma

Deployment package'ı ZIP dosyası olarak oluşturmak için:

```powershell
cd deployment-package
.\create-package.ps1
```

Bu komut:
1. Tüm deployment dosyalarını toplar
2. Gereksiz dosyaları filtreler (.git, node_modules, vb.)
3. VERSION.txt dosyası oluşturur
4. ZIP paketi oluşturur: `sporsalonu-deployment-package.zip`

### Özel Paket Oluşturma

**Özel çıktı yolu:**
```powershell
.\create-package.ps1 -OutputPath "C:\Deployments\my-package.zip"
```

**Özel versiyon:**
```powershell
.\create-package.ps1 -Version "1.1.0"
```

**Her ikisi birlikte:**
```powershell
.\create-package.ps1 -OutputPath "C:\Deployments\v1.1.0.zip" -Version "1.1.0"
```

### Paket İçeriği

Oluşturulan paket şunları içerir:

```
sporsalonu-deployment-package-v1.0.0.zip
├── VERSION.txt                        # Paket versiyon bilgisi
├── README.md                          # Ana dokümantasyon
├── PACKAGE_MANIFEST.md                # Paket manifest
├── RELEASE_NOTES.md                   # Sürüm notları
├── DEPLOYMENT_CHECKLIST.md            # Deployment checklist
├── DEPLOYMENT_GUIDE.md                # Kapsamlı kılavuz
├── QUICK_START.md                     # Hızlı başlangıç
├── CONFIGURATION_GUIDE.md             # Konfigürasyon
├── ROLLBACK_PROCEDURES.md             # Rollback prosedürleri
├── DOCUMENTATION_INDEX.md             # Dokümantasyon indeksi
├── deploy-all.ps1                     # Master deployment script
│
├── prerequisites/                     # Ön gereksinimler
├── backend/                           # Backend deployment
├── frontend/                          # Frontend deployment
├── database/                          # Database setup
├── scripts/                           # Genel script'ler
├── backup-recovery/                   # Backup/recovery
├── ssl/                               # SSL kurulumu
└── docs/                              # Ek dokümantasyon
```

## Package Distribution (Paket Dağıtımı)

### Paketi Hedef Sunucuya Aktarma

**Yöntem 1: Remote Desktop**
1. Hedef sunucuya Remote Desktop ile bağlanın
2. ZIP dosyasını kopyalayın (örn: `C:\Temp\`)
3. ZIP'i extract edin

**Yöntem 2: Network Share**
```powershell
# Kaynak bilgisayarda
Copy-Item "sporsalonu-deployment-package.zip" "\\SERVER\Share\"

# Hedef sunucuda
Copy-Item "\\SHARE\sporsalonu-deployment-package.zip" "C:\Temp\"
```

**Yöntem 3: FTP/SFTP**
- FTP client kullanarak ZIP'i upload edin
- Sunucuda download edin

**Yöntem 4: Cloud Storage**
- OneDrive, Google Drive, Dropbox'a upload edin
- Sunucuda download edin

### Paketi Extract Etme

**PowerShell ile:**
```powershell
Expand-Archive -Path "C:\Temp\sporsalonu-deployment-package.zip" -DestinationPath "C:\Deployments\sporsalonu"
```

**Windows Explorer ile:**
1. ZIP dosyasına sağ tıklayın
2. "Extract All..." seçin
3. Hedef klasörü seçin
4. "Extract" tıklayın

## Package Usage (Paket Kullanımı)

### İlk Deployment

**Adım 1: Paketi Extract Edin**
```powershell
cd C:\Deployments\sporsalonu
```

**Adım 2: Dokümantasyonu Okuyun**
```powershell
# README'yi açın
notepad README.md

# Deployment checklist'i açın
notepad DEPLOYMENT_CHECKLIST.md
```

**Adım 3: Prerequisites'ları Doğrulayın**
```powershell
.\prerequisites\verify-prerequisites.ps1
```

**Adım 4: Konfigürasyonu Hazırlayın**
- `CONFIGURATION_GUIDE.md` dosyasını okuyun
- Template dosyalarını kopyalayıp düzenleyin
- Güvenlik key'lerini oluşturun

**Adım 5: Deployment'ı Çalıştırın**
```powershell
.\deploy-all.ps1
```

**Adım 6: Doğrulama Yapın**
```powershell
.\scripts\post-deployment-validation.ps1
```

### Güncelleme Deployment

**Adım 1: Mevcut Sistemi Yedekleyin**
```powershell
.\scripts\backup-application.ps1
.\database\scripts\backup-database.ps1
```

**Adım 2: Yeni Paketi Extract Edin**
```powershell
Expand-Archive -Path "sporsalonu-deployment-package-v1.1.0.zip" -DestinationPath "C:\Deployments\sporsalonu-v1.1.0"
```

**Adım 3: Konfigürasyonu Kopyalayın**
```powershell
# Eski konfigürasyonu yeni pakete kopyalayın
Copy-Item "C:\Deployments\sporsalonu\backend\config\appsettings.Production.json" `
          "C:\Deployments\sporsalonu-v1.1.0\backend\config\"
```

**Adım 4: Deployment'ı Çalıştırın**
```powershell
cd C:\Deployments\sporsalonu-v1.1.0
.\deploy-all.ps1
```

**Adım 5: Doğrulama Yapın**
```powershell
.\scripts\post-deployment-validation.ps1
```

## Package Verification (Paket Doğrulama)

### Paket Bütünlüğünü Kontrol Etme

**Dosya sayısını kontrol edin:**
```powershell
cd deployment-package
(Get-ChildItem -Recurse -File).Count
```

**Önemli dosyaların varlığını kontrol edin:**
```powershell
$requiredFiles = @(
    "README.md",
    "deploy-all.ps1",
    "DEPLOYMENT_GUIDE.md",
    "PACKAGE_MANIFEST.md",
    "prerequisites\verify-prerequisites.ps1",
    "backend\scripts\deploy-api.ps1",
    "frontend\scripts\deploy-frontend.ps1",
    "database\scripts\run-migrations.ps1"
)

foreach ($file in $requiredFiles) {
    if (Test-Path $file) {
        Write-Host "✓ $file" -ForegroundColor Green
    } else {
        Write-Host "✗ $file MISSING!" -ForegroundColor Red
    }
}
```

### Paket Versiyonunu Kontrol Etme

Extract edilen pakette:
```powershell
Get-Content VERSION.txt
```

## Package Customization (Paket Özelleştirme)

### Özel Script Ekleme

Kendi script'lerinizi eklemek için:

1. Script'i uygun klasöre ekleyin:
   - Backend script'leri: `backend/scripts/`
   - Frontend script'leri: `frontend/scripts/`
   - Genel script'ler: `scripts/`

2. Paketi yeniden oluşturun:
   ```powershell
   .\create-package.ps1
   ```

### Özel Dokümantasyon Ekleme

1. Dokümantasyonu `docs/` klasörüne ekleyin
2. `DOCUMENTATION_INDEX.md` dosyasını güncelleyin
3. Paketi yeniden oluşturun

### Konfigürasyon Template'lerini Özelleştirme

1. Template dosyalarını düzenleyin:
   - `backend/config/appsettings.Production.json.template`
   - `frontend/config/.env.production.template`

2. Paketi yeniden oluşturun

## Package Maintenance (Paket Bakımı)

### Paket Güncelleme

Yeni özellikler veya düzeltmeler eklerken:

1. **Değişiklikleri yapın**
   - Script'leri güncelleyin
   - Dokümantasyonu güncelleyin
   - Versiyon numarasını artırın

2. **RELEASE_NOTES.md'yi güncelleyin**
   ```markdown
   ## Version 1.1.0 (2025-12-01)
   - Added: New feature X
   - Fixed: Bug Y
   - Updated: Documentation Z
   ```

3. **Yeni paket oluşturun**
   ```powershell
   .\create-package.ps1 -Version "1.1.0"
   ```

### Paket Arşivleme

Eski paketleri arşivlemek için:

```powershell
# Arşiv klasörü oluşturun
New-Item -ItemType Directory -Path "C:\Deployments\Archive" -Force

# Eski paketi taşıyın
Move-Item "sporsalonu-deployment-package-v1.0.0.zip" "C:\Deployments\Archive\"
```

## Best Practices (En İyi Uygulamalar)

### Paket Oluşturma

✅ **Yapılması Gerekenler:**
- Her major değişiklikten sonra yeni paket oluşturun
- Anlamlı versiyon numaraları kullanın (Semantic Versioning)
- RELEASE_NOTES.md'yi her zaman güncelleyin
- Paketi oluşturmadan önce test edin

❌ **Yapılmaması Gerekenler:**
- Hassas bilgileri (şifreler, key'ler) pakete eklemeyin
- Test veya geliştirme dosyalarını pakete eklemeyin
- Büyük binary dosyaları pakete eklemeyin (gerekmedikçe)

### Paket Dağıtımı

✅ **Yapılması Gerekenler:**
- Paketi güvenli bir şekilde transfer edin
- Transfer sonrası bütünlüğü doğrulayın
- Paketi güvenli bir konumda saklayın
- Eski paketleri arşivleyin

❌ **Yapılmaması Gerekenler:**
- Paketi public erişilebilir yerlere koymayın
- Şifrelenmemiş kanallarla transfer etmeyin (mümkünse)
- Extract edilmiş paketi source control'e eklemeyin

### Paket Kullanımı

✅ **Yapılması Gerekenler:**
- Deployment öncesi dokümantasyonu okuyun
- Checklist kullanın
- Backup alın
- Test ortamında önce deneyin

❌ **Yapılmaması Gerekenler:**
- Dokümantasyonu okumadan deployment yapmayın
- Production'da direkt test etmeyin
- Backup almadan deployment yapmayın

## Troubleshooting (Sorun Giderme)

### Paket Oluşturma Sorunları

**Sorun: "Access Denied" hatası**
```powershell
# Çözüm: PowerShell'i Administrator olarak çalıştırın
Start-Process powershell -Verb RunAs
```

**Sorun: ZIP oluşturulamıyor**
```powershell
# Çözüm: .NET Framework'ün yüklü olduğunu doğrulayın
[System.Reflection.Assembly]::LoadWithPartialName("System.IO.Compression.FileSystem")
```

**Sorun: Bazı dosyalar pakete eklenmiyor**
```powershell
# Çözüm: create-package.ps1'deki ExcludeItems listesini kontrol edin
# Dosyanızın exclude listesinde olmadığından emin olun
```

### Paket Extract Sorunları

**Sorun: "Path too long" hatası**
```powershell
# Çözüm: Daha kısa bir path kullanın
Expand-Archive -Path "package.zip" -DestinationPath "C:\Deploy"
```

**Sorun: Extract çok yavaş**
```powershell
# Çözüm: Antivirus'ü geçici olarak devre dışı bırakın
# veya extract klasörünü antivirus exception'larına ekleyin
```

## Version History (Versiyon Geçmişi)

### Version 1.0.0 (2025-11-28)
- Initial package creation script
- Complete deployment automation
- Comprehensive documentation
- Backup and recovery procedures
- Security hardening guides

## Support (Destek)

Paket kullanımı hakkında sorularınız için:

1. **Dokümantasyonu kontrol edin:**
   - README.md
   - PACKAGE_MANIFEST.md
   - DEPLOYMENT_GUIDE.md

2. **Troubleshooting guide'a bakın:**
   - docs/TROUBLESHOOTING.md

3. **Sistem yöneticisiyle iletişime geçin**

4. **Geliştirme ekibine ulaşın**

---

**Package Version:** 1.0.0  
**Last Updated:** 2025-11-28  
**Maintained By:** Development Team
