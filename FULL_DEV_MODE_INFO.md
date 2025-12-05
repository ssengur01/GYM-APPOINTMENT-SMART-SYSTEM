# 🚀 Full Stack Development Mode - Çalışan Sistem

## ✅ Durum: BACKEND + FRONTEND ÇALIŞIYOR

Hem backend API hem de frontend React uygulaması başarıyla development modda çalıştırıldı.

## 🌐 Erişim Bilgileri

### Frontend (React + Vite)
- **URL:** http://localhost:5173
- **Framework:** React 18 + Vite
- **Durum:** ✅ Çalışıyor
- **Process ID:** 4

### Backend API (.NET)
- **Swagger UI:** http://localhost:5269/swagger
- **Health Check:** http://localhost:5269/health
- **API Base:** http://localhost:5269/api
- **Durum:** ✅ Çalışıyor
- **Process ID:** 3

## 💾 Veritabanı

- **Sunucu:** 45.13.190.241
- **Database:** SporSalonuRandevuDB
- **Kullanıcı:** sa
- **Durum:** ✅ Bağlı ve çalışıyor
- **Tablolar:** 18 adet

## 🔐 Test Kullanıcıları

### SuperAdmin
- **Email:** superadmin@test.com
- **Şifre:** Admin123!
- **Role:** SuperAdmin
- **Durum:** ✅ Otomatik oluşturuldu

## 📊 Çalışan Process'ler

| Service | Port | Process ID | Durum |
|---------|------|------------|-------|
| Frontend | 5173 | 4 | ✅ Running |
| Backend API | 5269 | 3 | ✅ Running |

## 🧪 Test Senaryosu

1. **Frontend'e Git:** http://localhost:5173
2. **Login Sayfasında:**
   - Email: `superadmin@test.com`
   - Şifre: `Admin123!`
3. **Login Yap** ve sisteme giriş yap
4. **Dashboard'u Gör** ve tüm özellikleri test et

## 🛠️ Yönetim Komutları

### Process'leri Görüntüle
```powershell
# Tüm çalışan process'leri listele
Get-Process | Where-Object {$_.ProcessName -like "*dotnet*" -or $_.ProcessName -like "*node*"}
```

### Backend'i Durdur
```powershell
# Process ID 3'ü durdur
Stop-Process -Id 3
```

### Frontend'i Durdur
```powershell
# Process ID 4'ü durdur
Stop-Process -Id 4
```

### Her İkisini Birden Durdur
```powershell
Stop-Process -Id 3,4
```

### Yeniden Başlat

**Backend:**
```powershell
.\run-dev.ps1
```

**Frontend:**
```powershell
.\run-frontend-dev.ps1
```

## 📝 Yapılandırma Dosyaları

### Backend: appsettings.Development.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=45.13.190.241;Database=SporSalonuRandevuDB;User Id=sa;Password=#Kodla1308?;..."
  }
}
```

### Frontend: client/.env.local
```
VITE_API_BASE_URL=http://localhost:5269/api
```

## 🔧 Geliştirme İpuçları

### Hot Reload
- **Frontend:** Dosya değişikliklerinde otomatik yenilenir
- **Backend:** Kod değişikliklerinde yeniden başlatma gerekir

### Debug
- **Frontend:** Browser DevTools (F12)
- **Backend:** Visual Studio / VS Code debugger

### API Test
- **Swagger:** http://localhost:5269/swagger
- **Postman:** Import OpenAPI spec from Swagger

## 🧪 Test Komutları

### Backend Login Testi
```powershell
.\test-dev-login.ps1
```

### Veritabanı Bağlantı Testi
```powershell
.\test-remote-db-connection.ps1
```

### Health Check
```powershell
Invoke-RestMethod -Uri "http://localhost:5269/health"
```

## 📊 Sistem Mimarisi

```
┌─────────────────────────────────────────────────────────┐
│                    Browser                              │
│              http://localhost:5173                      │
└────────────────────┬────────────────────────────────────┘
                     │
                     │ HTTP Requests
                     ▼
┌─────────────────────────────────────────────────────────┐
│              Frontend (React + Vite)                    │
│                   Port: 5173                            │
│              Process ID: 4                              │
└────────────────────┬────────────────────────────────────┘
                     │
                     │ API Calls
                     ▼
┌─────────────────────────────────────────────────────────┐
│            Backend API (.NET 10)                        │
│                   Port: 5269                            │
│              Process ID: 3                              │
└────────────────────┬────────────────────────────────────┘
                     │
                     │ SQL Connection
                     ▼
┌─────────────────────────────────────────────────────────┐
│          SQL Server (Remote)                            │
│            45.13.190.241                                │
│       SporSalonuRandevuDB                               │
└─────────────────────────────────────────────────────────┘
```

## ✅ Özellikler

### Backend
- ✅ JWT Authentication
- ✅ Multi-tenancy
- ✅ CORS yapılandırması
- ✅ Swagger UI
- ✅ Health checks
- ✅ Database seeding
- ✅ Entity Framework migrations

### Frontend
- ✅ React 18
- ✅ Vite build tool
- ✅ Hot module replacement
- ✅ API integration
- ✅ Responsive design

## 🔍 Sorun Giderme

### Frontend API'ye Bağlanamıyor
1. Backend'in çalıştığını kontrol edin: http://localhost:5269/health
2. CORS ayarlarını kontrol edin
3. `.env.local` dosyasındaki API URL'ini kontrol edin

### Backend Veritabanına Bağlanamıyor
1. Sunucu erişimini test edin: `.\test-remote-db-connection.ps1`
2. Firewall ayarlarını kontrol edin
3. SQL Server'ın çalıştığını kontrol edin

### Login Çalışmıyor
1. SuperAdmin kullanıcısının oluşturulduğunu kontrol edin
2. Şifrenin doğru olduğundan emin olun: `Admin123!`
3. Browser console'da hataları kontrol edin (F12)

## 📞 Hızlı Erişim

- **Frontend:** http://localhost:5173
- **Backend Swagger:** http://localhost:5269/swagger
- **Backend Health:** http://localhost:5269/health

## 🎯 Geliştirme Akışı

1. **Kod Değişikliği Yap**
   - Frontend: Otomatik yenilenir
   - Backend: Process'i yeniden başlat

2. **Test Et**
   - Browser'da test et
   - Swagger'da API test et

3. **Debug**
   - Browser DevTools (F12)
   - Backend logs

4. **Commit**
   - Git commit
   - Push to repository

---

**Başlatma Zamanı:** $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')
**Backend Process ID:** 3
**Frontend Process ID:** 4
**Durum:** ✅ Her İkisi de Çalışıyor
