# 🚀 Backend Deployment Özeti

## ✅ Hazırlanan Dosyalar

### 1. Deploy Paketi
- **Klasör:** `backend-deploy\` (127 dosya)
- **ZIP:** `backend-deployment-package.zip` (12.72 MB)
- **İçerik:** Tüm backend dosyaları (DLL'ler, config, dependencies)

### 2. Deployment Scriptleri
- `deploy-backend-now.ps1` - Otomatik deployment scripti
- `BACKEND_DEPLOYMENT_INSTRUCTIONS.md` - Detaylı talimatlar

### 3. Yardımcı Scriptler
- `create-superadmin-direct.sql` - SuperAdmin kullanıcısı oluşturma
- `test-login.ps1` - Login testi
- `test-api-endpoints.ps1` - API endpoint testleri

## 🎯 Hızlı Deployment (Önerilen)

### Otomatik Deployment
```powershell
.\deploy-backend-now.ps1
```

Bu script:
1. ✅ Mevcut dosyaları yedekler
2. ✅ IIS Application Pool'u durdurur
3. ✅ Yeni dosyaları kopyalar
4. ✅ appsettings.json'u korur
5. ✅ IIS Application Pool'u başlatır
6. ✅ API'yi test eder

## 📋 Manuel Deployment

### Adım 1: IIS'i Durdur
```powershell
Stop-WebAppPool -Name "SporSalonuAPI"
```

### Adım 2: Dosyaları Kopyala
```powershell
# Yedek oluştur
$backup = "C:\deploy-backup-$(Get-Date -Format 'yyyyMMdd-HHmmss')"
Copy-Item -Path "C:\deploy\*" -Destination $backup -Recurse -Force

# Yeni dosyaları kopyala
Copy-Item -Path "backend-deploy\*" -Destination "C:\deploy\" -Recurse -Force
```

### Adım 3: appsettings.json Kontrolü
**ÖNEMLİ:** `C:\deploy\appsettings.json` dosyasını kontrol edin:
- Connection string doğru mu?
- JWT ayarları var mı?
- CORS ayarları doğru mu?

### Adım 4: IIS'i Başlat
```powershell
Start-WebAppPool -Name "SporSalonuAPI"
```

### Adım 5: Test Et
```powershell
Invoke-RestMethod -Uri "http://sporsisapi.kodlatech.com:5269/health"
```

## 🔐 SuperAdmin Kullanıcısı

Uygulama ilk başladığında otomatik oluşturulur:

**Email:** `superadmin@test.com`
**Şifre:** `Admin123!`
**Role:** SuperAdmin

### Manuel Oluşturma (Gerekirse)
```powershell
sqlcmd -S localhost -d SporSalonuRandevuDB -E -i create-superadmin-direct.sql
```

## 🧪 Test Komutları

### Health Check
```powershell
Invoke-RestMethod -Uri "http://sporsisapi.kodlatech.com:5269/health"
```

### Login Test
```powershell
.\test-login.ps1
```

### Tüm Endpoint'leri Test Et
```powershell
.\test-api-endpoints.ps1
```

## 📁 Sunucuda Olması Gereken Dosyalar

### C:\deploy\ Klasörü İçeriği
```
C:\deploy\
├── SporSalonuRandevuSistemi.API.dll
├── SporSalonuRandevuSistemi.API.exe
├── SporSalonuRandevuSistemi.Application.dll
├── SporSalonuRandevuSistemi.Domain.dll
├── SporSalonuRandevuSistemi.Infrastructure.dll
├── appsettings.json (PRODUCTION AYARLARI)
├── web.config
├── wwwroot\
└── [diğer DLL'ler ve dependencies]
```

### Kritik Dosyalar
1. **appsettings.json** - Production ayarları (ÜZERİNE YAZMAYIN!)
2. **web.config** - IIS yapılandırması
3. **SporSalonuRandevuSistemi.API.dll** - Ana uygulama

## ⚙️ appsettings.json Örneği

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=SporSalonuRandevuDB;Integrated Security=true;TrustServerCertificate=true;"
  },
  "Jwt": {
    "Key": "your-super-secret-key-min-32-characters-long",
    "Issuer": "SporSalonuAPI",
    "Audience": "SporSalonuClient",
    "ExpirationHours": "24"
  },
  "Cors": {
    "AllowedOrigins": [
      "http://sporsistem.kodlatech.com",
      "http://45.13.190.241"
    ]
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

## 🔧 Sorun Giderme

### API Çalışmıyor
1. IIS Application Pool durumunu kontrol edin
2. Event Viewer'da hataları kontrol edin
3. `C:\deploy\logs\` klasöründeki logları inceleyin

### Login Çalışmıyor
```powershell
# SuperAdmin kontrolü
.\check-superadmin.ps1

# Şifre güncelleme
sqlcmd -S localhost -d SporSalonuRandevuDB -E -i update-superadmin-password.sql
```

### 500 Hatası
1. Connection string'i kontrol edin
2. Veritabanı erişimini test edin
3. IIS Application Pool'un .NET 10.0 kullandığını kontrol edin

## 📊 Deployment Checklist

- [ ] Backend build edildi (`backend-deploy` klasörü var)
- [ ] IIS Application Pool durduruldu
- [ ] Mevcut dosyalar yedeklendi
- [ ] Yeni dosyalar `C:\deploy\` klasörüne kopyalandı
- [ ] `appsettings.json` production ayarları kontrol edildi
- [ ] IIS Application Pool başlatıldı
- [ ] Health endpoint test edildi (200 OK)
- [ ] SuperAdmin kullanıcısı ile login test edildi
- [ ] Swagger erişilebilir (http://sporsisapi.kodlatech.com:5269/swagger)

## 🌐 API Endpoint'leri

- **Health:** http://sporsisapi.kodlatech.com:5269/health
- **Swagger:** http://sporsisapi.kodlatech.com:5269/swagger
- **API Base:** http://sporsisapi.kodlatech.com:5269/api

## 📞 Destek

Sorun yaşarsanız:
1. Log dosyalarını kontrol edin
2. Event Viewer'ı inceleyin
3. Test scriptlerini çalıştırın

---

**Deployment Tarihi:** $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')
**Backend Versiyonu:** .NET 10.0
**Dosya Sayısı:** 127
**Paket Boyutu:** 12.72 MB
