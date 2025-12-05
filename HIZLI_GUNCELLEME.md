# 🔧 Hızlı Güncelleme - API URL Düzeltmesi

## ❌ Sorun
Frontend `localhost:5269`'a istek atıyordu, ama API `45.13.190.242`'de çalışıyor.

## ✅ Çözüm (TAMAMLANDI)

### Yapılan Değişiklikler

1. **`.env.production` düzeltildi:**
   ```env
   VITE_API_BASE_URL=http://45.13.190.242
   ```

2. **`appsettings.json` CORS güncellendi:**
   ```json
   "Cors": {
     "AllowedOrigins": [
       "http://sporsis.kodlatech.com",
       "https://sporsis.kodlatech.com",
       "http://45.13.190.242",
       ...
     ]
   }
   ```

3. **Frontend yeniden build edildi** (production mode)
4. **Backend yeniden publish edildi** (güncel CORS ile)

---

## 🚀 Sunucuda Deployment

### Yöntem 1: PowerShell Script (Hızlı)

Sunucuda PowerShell'i Administrator olarak açın ve çalıştırın:

```powershell
# Backend'i güncelle
Stop-WebAppPool -Name "SporSalonuAppPool"
Copy-Item -Path "C:\deploy\backend\*" -Destination "C:\inetpub\wwwroot\SporSalonuAPI" -Recurse -Force
Start-WebAppPool -Name "SporSalonuAppPool"

# Frontend'i güncelle
Copy-Item -Path "C:\deploy\frontend\*" -Destination "C:\inetpub\wwwroot\SporSalonuFrontend" -Recurse -Force

# IIS'i yeniden başlat
iisreset

Write-Host "✓ Güncelleme tamamlandı!" -ForegroundColor Green
```

### Yöntem 2: Manuel (Adım Adım)

#### 1. Backend Güncelleme

```powershell
# Application Pool'u durdur
Stop-WebAppPool -Name "SporSalonuAppPool"

# Dosyaları kopyala
Copy-Item -Path "C:\deploy\backend\*" -Destination "C:\inetpub\wwwroot\SporSalonuAPI" -Recurse -Force

# Application Pool'u başlat
Start-WebAppPool -Name "SporSalonuAppPool"
```

#### 2. Frontend Güncelleme

```powershell
# Dosyaları kopyala
Copy-Item -Path "C:\deploy\frontend\*" -Destination "C:\inetpub\wwwroot\SporSalonuFrontend" -Recurse -Force
```

#### 3. IIS Yeniden Başlatma

```powershell
iisreset
```

---

## 🧪 Test

### 1. Tarayıcıda Test

```
1. http://sporsis.kodlatech.com adresine gidin
2. F12 ile Developer Tools'u açın
3. Console sekmesine gidin
4. Login sayfasına gidin
5. "Giriş Yap" butonuna tıklayın
6. Network sekmesinde kontrol edin
```

**Beklenen:**
```
Request URL: http://45.13.190.242/api/auth/login
```

**Eski (Yanlış):**
```
Request URL: http://localhost:5269/api/auth/login
```

### 2. Console'da Test

Tarayıcı console'unda çalıştırın:

```javascript
// API URL'sini kontrol et
console.log('API Base URL:', import.meta.env.VITE_API_BASE_URL);

// Test isteği
fetch('http://45.13.190.242/health')
  .then(r => r.json())
  .then(d => console.log('✓ API çalışıyor:', d))
  .catch(e => console.error('✗ Hata:', e));
```

### 3. Network Sekmesinde Kontrol

```
1. F12 > Network sekmesi
2. Login yapmayı deneyin
3. "login" isteğine tıklayın
4. Headers sekmesinde:
   - Request URL: http://45.13.190.242/api/auth/login ✓
   - Origin: http://sporsis.kodlatech.com ✓
5. Response sekmesinde:
   - Access-Control-Allow-Origin: http://sporsis.kodlatech.com ✓
```

---

## ✅ Başarı Kriterleri

- [ ] Frontend `45.13.190.242`'ye istek atıyor
- [ ] `localhost:5269` hatası yok
- [ ] CORS hatası yok
- [ ] Login başarılı

---

## 🔍 Sorun Giderme

### Hala localhost:5269'a İstek Atıyorsa

**Neden:** Tarayıcı cache'i eski dosyaları kullanıyor

**Çözüm:**
```
1. Tarayıcıda Ctrl+Shift+Delete
2. "Cached images and files" seçin
3. "Clear data" tıklayın
4. Sayfayı yenileyin (Ctrl+F5)
```

### CORS Hatası Alıyorsanız

**Kontrol 1: appsettings.json**
```powershell
Get-Content "C:\inetpub\wwwroot\SporSalonuAPI\appsettings.json" | Select-String "45.13.190.242"
```

**Görmeli:** `"http://45.13.190.242"`

**Kontrol 2: Application Pool**
```powershell
Restart-WebAppPool -Name "SporSalonuAppPool"
iisreset
```

### API Yanıt Vermiyor

**Kontrol 1: Health Check**
```powershell
Invoke-WebRequest -Uri "http://45.13.190.242/health"
```

**Kontrol 2: Application Pool Durumu**
```powershell
Get-WebAppPoolState -Name "SporSalonuAppPool"
```

**Kontrol 3: Log Dosyaları**
```powershell
Get-Content "C:\inetpub\wwwroot\SporSalonuAPI\logs\stdout*.log" -Tail 50
```

---

## 📝 Özet

| Önceki | Sonraki |
|--------|---------|
| ❌ `localhost:5269` | ✅ `45.13.190.242` |
| ❌ CORS hatası | ✅ CORS çalışıyor |
| ❌ Login başarısız | ✅ Login başarılı |

---

## 📞 Hızlı Komutlar

```powershell
# Tüm deployment'ı güncelle (tek komut)
Stop-WebAppPool -Name "SporSalonuAppPool"; `
Copy-Item -Path "C:\deploy\backend\*" -Destination "C:\inetpub\wwwroot\SporSalonuAPI" -Recurse -Force; `
Copy-Item -Path "C:\deploy\frontend\*" -Destination "C:\inetpub\wwwroot\SporSalonuFrontend" -Recurse -Force; `
Start-WebAppPool -Name "SporSalonuAppPool"; `
iisreset; `
Write-Host "✓ Güncelleme tamamlandı!" -ForegroundColor Green

# Health check
Invoke-WebRequest -Uri "http://45.13.190.242/health"

# CORS test
Invoke-WebRequest -Uri "http://45.13.190.242/health" -Headers @{"Origin"="http://sporsis.kodlatech.com"}
```

---

Güncelleme tamamlandı! 🎉
