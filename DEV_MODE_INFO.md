# 🚀 Development Mode - Çalışan API Bilgileri

## ✅ Durum: ÇALIŞIYOR

API başarıyla development modda çalıştırıldı ve uzak sunucuya bağlandı.

## 🌐 API Endpoint'leri

- **Health Check:** http://localhost:5269/health
- **Swagger UI:** http://localhost:5269/swagger
- **API Base URL:** http://localhost:5269/api

## 💾 Veritabanı Bağlantısı

- **Sunucu:** 45.13.190.241
- **Database:** SporSalonuRandevuDB
- **Kullanıcı:** sa
- **Durum:** ✅ Bağlantı başarılı
- **Tablolar:** 18 adet

## 🔐 SuperAdmin Kullanıcısı

Otomatik olarak oluşturuldu:

- **Email:** superadmin@test.com
- **Şifre:** Admin123!
- **Role:** SuperAdmin
- **TenantId:** 0 (No Tenant)

## ✅ Test Sonuçları

| Test | Durum |
|------|-------|
| Veritabanı Bağlantısı | ✅ BAŞARILI |
| Health Check | ✅ BAŞARILI |
| SuperAdmin Oluşturma | ✅ BAŞARILI |
| Login | ✅ BAŞARILI |
| Token Oluşturma | ✅ BAŞARILI |

## 🛠️ Yardımcı Komutlar

### API'yi Yeniden Başlat
```powershell
.\run-dev.ps1
```

### Login Testi
```powershell
.\test-dev-login.ps1
```

### Veritabanı Bağlantı Testi
```powershell
.\test-remote-db-connection.ps1
```

### API'yi Durdur
API arka planda çalışıyor (Process ID: 3). Durdurmak için:
```powershell
# Process listesini gör
Get-Process | Where-Object {$_.ProcessName -like "*dotnet*"}

# Veya Ctrl+C ile durdur
```

## 📊 API Logları

API çalışırken logları görmek için:
```powershell
# Son 50 satır
Get-Content -Path "process_output.log" -Tail 50 -Wait
```

## 🔧 Yapılandırma

### appsettings.Development.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=45.13.190.241;Database=SporSalonuRandevuDB;User Id=sa;Password=#Kodla1308?;TrustServerCertificate=True;..."
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

## 🧪 Örnek API Çağrıları

### Health Check
```powershell
Invoke-RestMethod -Uri "http://localhost:5269/health"
```

### Login
```powershell
$body = @{
    email = "superadmin@test.com"
    password = "Admin123!"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5269/api/auth/login" `
    -Method Post `
    -Body $body `
    -ContentType "application/json"
```

### Users Listesi (Token ile)
```powershell
$token = "YOUR_TOKEN_HERE"
$headers = @{
    "Authorization" = "Bearer $token"
}

Invoke-RestMethod -Uri "http://localhost:5269/api/users" `
    -Method Get `
    -Headers $headers
```

## 📝 Notlar

1. API port 5269'da çalışıyor
2. CORS Development modda tüm origin'lere açık
3. Swagger UI aktif ve kullanılabilir
4. SuperAdmin kullanıcısı her başlatmada kontrol edilir
5. Veritabanı migration'ları otomatik uygulanır

## 🔍 Sorun Giderme

### API Çalışmıyor
1. Process'in çalıştığını kontrol edin
2. Port 5269'un kullanımda olmadığını kontrol edin
3. Veritabanı bağlantısını test edin

### Login Çalışmıyor
1. SuperAdmin kullanıcısının oluşturulduğunu kontrol edin
2. Şifrenin doğru olduğundan emin olun
3. API loglarını kontrol edin

### Veritabanı Bağlantı Hatası
1. Sunucu 45.13.190.241'e erişilebildiğini kontrol edin
2. SQL Server'ın çalıştığını kontrol edin
3. Firewall ayarlarını kontrol edin

---

**Başlatma Zamanı:** $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')
**Environment:** Development
**Process ID:** 3
**Port:** 5269
