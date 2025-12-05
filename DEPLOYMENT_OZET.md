# Backend Deployment Özeti

## ✅ Tamamlanan İşlemler

### 1. Veritabanı Ayarları Güncellendi
- **Server:** 192.168.10.10
- **Database:** SporSalonuRandevuDB
- **User:** sa
- **Password:** MrtYkr2656#?

### 2. Otomatik Migration Eklendi
- API ilk çalıştığında otomatik olarak migration'ları uygular
- `appsettings.json` içinde `"AutoMigrate": true` ayarı eklendi

### 3. Backend C:\deploy Klasörüne Deploy Edildi
- **Konum:** C:\deploy\backend
- Tüm dosyalar kopyalandı
- Çalıştırma script'leri oluşturuldu
- README dosyası eklendi

## 📁 Dosya Yapısı

```
C:\deploy\
├── backend\
│   ├── SporSalonuRandevuSistemi.API.exe
│   ├── appsettings.json
│   ├── run-api.bat
│   ├── run-api.ps1
│   ├── README.md
│   └── [diğer DLL'ler ve dosyalar]
└── backend.backup.YYYYMMDD_HHMMSS\  (yedek)
```

## 🚀 API'yi Başlatma

### Yöntem 1: PowerShell Script (Önerilen)
```powershell
cd C:\deploy\backend
.\run-api.ps1
```

### Yöntem 2: Batch Script
```cmd
cd C:\deploy\backend
run-api.bat
```

### Yöntem 3: Manuel
```powershell
cd C:\deploy\backend
.\SporSalonuRandevuSistemi.API.exe
```

## 🧪 Test Komutları

### 1. Deployed API'yi Test Et
```powershell
.\test-deployed-api.ps1
```

### 2. Health Check
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/health" -Method GET
```

### 3. Tam API Testi
```powershell
.\test-api.ps1
```

## 🔧 Veritabanı Kurulumu

### İlk Kurulum
```powershell
.\setup-database.ps1
```

Bu script:
- SQL Server bağlantısını test eder
- Veritabanını oluşturur (yoksa)
- Migration'ları uygular

### Manuel Migration
```powershell
cd src\SporSalonuRandevuSistemi.API
dotnet ef database update
```

## 📊 API Endpoint'leri

### Authentication
- `POST /api/auth/login` - Giriş yap
- `POST /api/auth/refresh` - Token yenile

### Resources (Authentication Required)
- `GET /api/tenant` - Tenant listesi
- `GET /api/trainer` - Eğitmen listesi
- `GET /api/customer` - Müşteri listesi
- `GET /api/appointment` - Randevu listesi
- `GET /api/holiday` - Tatil günleri
- `GET /api/room` - Salon listesi
- `GET /api/educationpackage` - Eğitim paketleri

### Swagger UI
- http://localhost:5000/swagger

## 🔄 Güncelleme

Backend'i güncellemek için:

```powershell
.\deploy-to-cdeploy.ps1
```

Bu komut:
- Yeni build oluşturur
- Eski versiyonu yedekler
- Yeni dosyaları kopyalar
- Ayarları günceller

## 📝 Önemli Notlar

1. **İlk Çalıştırma:** API ilk çalıştığında otomatik olarak migration'ları uygular
2. **Veritabanı:** 192.168.10.10 adresindeki SQL Server'a bağlanır
3. **Port:** API 5000 portunda çalışır
4. **Swagger:** Production'da da aktif (test için)
5. **Yedekler:** Her deployment'ta otomatik yedek alınır

## 🐛 Sorun Giderme

### API Başlamıyor
```powershell
# Log dosyalarını kontrol edin
cd C:\deploy\backend\logs
dir
```

### 503 Hatası (Veritabanı Bağlantısı)
```powershell
# SQL Server bağlantısını test edin
.\test-sql-connection.ps1
```

### Port Kullanımda
```powershell
# 5000 portunu kullanan uygulamayı bulun
netstat -ano | findstr :5000
```

## 📞 Test Senaryosu

### 1. API'yi Başlat
```powershell
cd C:\deploy\backend
.\run-api.ps1
```

### 2. Health Check
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/health"
```

### 3. Login
```powershell
$body = @{
    email = "admin@example.com"
    password = "Admin123!"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/login" -Method POST -Body $body -ContentType "application/json"
$token = $response.token
```

### 4. Authenticated Request
```powershell
$headers = @{
    "Authorization" = "Bearer $token"
}

Invoke-RestMethod -Uri "http://localhost:5000/api/tenant" -Headers $headers
```

## 📚 Ek Kaynaklar

- `VERITABANI_KURULUM.md` - Detaylı veritabanı kurulum rehberi
- `API_TEST_REHBERI.md` - API test komutları
- `C:\deploy\backend\README.md` - Deploy klasörü dokümantasyonu

---

**Deployment Tarihi:** $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')
**Deployment Konumu:** C:\deploy\backend
**API URL:** http://localhost:5000
