# 🧪 API Test Rehberi

## 🎯 Sorun
- API manuel çalıştığında sadece `localhost:5000`'i dinliyor
- Dışarıdan erişilemiyor
- Swagger açılmıyor (Production'da kapalıydı)

## ✅ Çözüm (TAMAMLANDI)

### Yapılan Değişiklikler

1. **Swagger Production'da açıldı**
   - Artık her ortamda Swagger kullanılabilir
   - URL: `http://45.13.190.242/swagger`

2. **API tüm IP'leri dinliyor**
   - `0.0.0.0:5000` → Tüm network interface'lerden erişilebilir
   - `localhost:5000` → Yerel erişim

3. **appsettings.json güncellendi**
   ```json
   "Urls": "http://0.0.0.0:5000;http://localhost:5000"
   ```

---

## 🚀 Sunucuda Deployment

### 1. Güncellenmiş API'yi Deploy Edin

```powershell
# PowerShell'i Administrator olarak açın

# Application Pool'u durdurun
Stop-WebAppPool -Name "SporSalonuAppPool"

# Dosyaları kopyalayın
Copy-Item -Path "C:\deploy\backend\*" -Destination "C:\inetpub\wwwroot\SporSalonuAPI" -Recurse -Force

# Application Pool'u başlatın
Start-WebAppPool -Name "SporSalonuAppPool"

# IIS'i yeniden başlatın
iisreset
```

---

## 🧪 API Test Yöntemleri

### Yöntem 1: Health Check (En Basit)

#### PowerShell'de:
```powershell
# Localhost'tan test
Invoke-WebRequest -Uri "http://localhost/health" -UseBasicParsing

# IP'den test
Invoke-WebRequest -Uri "http://45.13.190.242/health" -UseBasicParsing

# Dış ağdan test (yerel bilgisayarınızdan)
Invoke-WebRequest -Uri "http://45.13.190.242/health" -UseBasicParsing
```

#### Tarayıcıda:
```
http://45.13.190.242/health
```

**Beklenen Yanıt:**
```json
{
  "status": "healthy",
  "timestamp": "2024-01-01T12:00:00Z",
  "database": "connected"
}
```

---

### Yöntem 2: Swagger UI (Görsel Test)

#### Tarayıcıda:
```
http://45.13.190.242/swagger
```

**Swagger'da Yapabilecekleriniz:**
1. Tüm endpoint'leri görün
2. "Try it out" ile test edin
3. Request/Response örneklerini görün
4. Authentication test edin

#### Swagger'da Login Test:
```
1. POST /api/auth/login endpoint'ini bulun
2. "Try it out" tıklayın
3. Request body:
   {
     "email": "admin@test.com",
     "password": "Admin123!"
   }
4. "Execute" tıklayın
5. Response'u kontrol edin
```

---

### Yöntem 3: PowerShell ile Endpoint Test

#### Login Test:
```powershell
$body = @{
    email = "admin@test.com"
    password = "Admin123!"
} | ConvertTo-Json

$response = Invoke-WebRequest `
    -Uri "http://45.13.190.242/api/auth/login" `
    -Method POST `
    -ContentType "application/json" `
    -Body $body `
    -UseBasicParsing

$response.Content | ConvertFrom-Json
```

#### CORS Test:
```powershell
$response = Invoke-WebRequest `
    -Uri "http://45.13.190.242/health" `
    -Headers @{"Origin"="http://sporsis.kodlatech.com"} `
    -Method GET `
    -UseBasicParsing

# CORS header'ını kontrol et
$response.Headers["Access-Control-Allow-Origin"]
```

#### Authenticated Request Test:
```powershell
# Önce login olun ve token alın
$loginBody = @{
    email = "admin@test.com"
    password = "Admin123!"
} | ConvertTo-Json

$loginResponse = Invoke-WebRequest `
    -Uri "http://45.13.190.242/api/auth/login" `
    -Method POST `
    -ContentType "application/json" `
    -Body $loginBody `
    -UseBasicParsing

$token = ($loginResponse.Content | ConvertFrom-Json).token

# Token ile istek atın
$response = Invoke-WebRequest `
    -Uri "http://45.13.190.242/api/tenants" `
    -Headers @{"Authorization"="Bearer $token"} `
    -UseBasicParsing

$response.Content | ConvertFrom-Json
```

---

### Yöntem 4: Postman ile Test

#### Postman Kurulumu:
1. Postman'i indirin: https://www.postman.com/downloads/
2. Yeni bir Collection oluşturun: "Spor Salonu API"

#### Health Check Request:
```
Method: GET
URL: http://45.13.190.242/health
```

#### Login Request:
```
Method: POST
URL: http://45.13.190.242/api/auth/login
Headers:
  Content-Type: application/json
Body (raw JSON):
{
  "email": "admin@test.com",
  "password": "Admin123!"
}
```

#### Authenticated Request:
```
Method: GET
URL: http://45.13.190.242/api/tenants
Headers:
  Authorization: Bearer {token_buraya}
```

---

### Yöntem 5: curl ile Test (Linux/Mac/Windows)

#### Health Check:
```bash
curl http://45.13.190.242/health
```

#### Login:
```bash
curl -X POST http://45.13.190.242/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@test.com","password":"Admin123!"}'
```

#### CORS Test:
```bash
curl -H "Origin: http://sporsis.kodlatech.com" \
  -I http://45.13.190.242/health
```

---

## 🔍 Sorun Giderme

### Swagger Açılmıyor

**Kontrol 1: URL doğru mu?**
```
✓ http://45.13.190.242/swagger
✗ http://45.13.190.242/swagger/index.html
```

**Kontrol 2: API çalışıyor mu?**
```powershell
Invoke-WebRequest -Uri "http://45.13.190.242/health"
```

**Kontrol 3: Application Pool çalışıyor mu?**
```powershell
Get-WebAppPoolState -Name "SporSalonuAppPool"
```

**Kontrol 4: Log dosyalarını kontrol edin**
```powershell
Get-Content "C:\inetpub\wwwroot\SporSalonuAPI\logs\stdout*.log" -Tail 50
```

---

### API Yanıt Vermiyor

**Kontrol 1: IIS Site çalışıyor mu?**
```powershell
Get-Website | Where-Object {$_.Name -eq "SporSalonuAPI"}
```

**Kontrol 2: Firewall açık mı?**
```powershell
Get-NetFirewallRule -DisplayName "HTTP Port 80"
```

**Kontrol 3: Port 80 dinleniyor mu?**
```powershell
netstat -ano | findstr :80
```

**Kontrol 4: IIS'i yeniden başlatın**
```powershell
iisreset
```

---

### Manuel Çalıştırma (Geliştirme İçin)

**IIS yerine manuel çalıştırmak isterseniz:**

```powershell
# API klasörüne gidin
cd C:\inetpub\wwwroot\SporSalonuAPI

# Çalıştırın
.\SporSalonuRandevuSistemi.API.exe

# Veya dotnet ile
dotnet SporSalonuRandevuSistemi.API.dll
```

**Artık şu URL'lerden erişebilirsiniz:**
- Health: `http://localhost:5000/health`
- Swagger: `http://localhost:5000/swagger`
- API: `http://localhost:5000/api/...`

**Dışarıdan erişim için:**
- Health: `http://45.13.190.242:5000/health`
- Swagger: `http://45.13.190.242:5000/swagger`

**NOT:** Production'da IIS kullanın, manuel çalıştırma sadece test için!

---

## ✅ Test Kontrol Listesi

### Temel Testler
- [ ] Health check çalışıyor: `http://45.13.190.242/health`
- [ ] Swagger açılıyor: `http://45.13.190.242/swagger`
- [ ] Login endpoint çalışıyor
- [ ] CORS header'ları doğru

### CORS Testleri
- [ ] `sporsis.kodlatech.com`'dan istek atılabiliyor
- [ ] `Access-Control-Allow-Origin` header'ı var
- [ ] Preflight (OPTIONS) request'leri çalışıyor

### Authentication Testleri
- [ ] Login başarılı
- [ ] Token alınabiliyor
- [ ] Token ile authenticated request atılabiliyor
- [ ] Geçersiz token reddediliyor

### Database Testleri
- [ ] Health check'te database "connected"
- [ ] Tenant listesi alınabiliyor
- [ ] CRUD işlemleri çalışıyor

---

## 📊 Test Sonuçları Şablonu

```
=== API Test Sonuçları ===

Tarih: _______________
Tester: _______________

[ ] Health Check: http://45.13.190.242/health
    Sonuç: _______________
    
[ ] Swagger UI: http://45.13.190.242/swagger
    Sonuç: _______________
    
[ ] Login Endpoint
    Email: admin@test.com
    Sonuç: _______________
    Token: _______________
    
[ ] CORS Test
    Origin: http://sporsis.kodlatech.com
    Sonuç: _______________
    
[ ] Database Connection
    Sonuç: _______________
    
Notlar:
_______________________________________________
_______________________________________________
```

---

## 🎯 Hızlı Test Script'i

Sunucuda çalıştırın:

```powershell
Write-Host "=== API Test Script ===" -ForegroundColor Cyan
Write-Host ""

# Test 1: Health Check
Write-Host "[1/5] Health Check..." -ForegroundColor Yellow
try {
    $health = Invoke-WebRequest -Uri "http://localhost/health" -UseBasicParsing
    Write-Host "✓ Health Check başarılı" -ForegroundColor Green
    $health.Content
} catch {
    Write-Host "✗ Health Check başarısız: $_" -ForegroundColor Red
}

# Test 2: Swagger
Write-Host "`n[2/5] Swagger UI..." -ForegroundColor Yellow
try {
    $swagger = Invoke-WebRequest -Uri "http://localhost/swagger/index.html" -UseBasicParsing
    Write-Host "✓ Swagger açılıyor" -ForegroundColor Green
} catch {
    Write-Host "✗ Swagger açılmıyor: $_" -ForegroundColor Red
}

# Test 3: CORS
Write-Host "`n[3/5] CORS Test..." -ForegroundColor Yellow
try {
    $cors = Invoke-WebRequest -Uri "http://localhost/health" `
        -Headers @{"Origin"="http://sporsis.kodlatech.com"} `
        -UseBasicParsing
    $corsHeader = $cors.Headers["Access-Control-Allow-Origin"]
    if ($corsHeader) {
        Write-Host "✓ CORS çalışıyor: $corsHeader" -ForegroundColor Green
    } else {
        Write-Host "✗ CORS header yok" -ForegroundColor Red
    }
} catch {
    Write-Host "✗ CORS test başarısız: $_" -ForegroundColor Red
}

# Test 4: Application Pool
Write-Host "`n[4/5] Application Pool..." -ForegroundColor Yellow
$poolState = Get-WebAppPoolState -Name "SporSalonuAppPool"
Write-Host "Application Pool: $poolState" -ForegroundColor Cyan

# Test 5: Site Status
Write-Host "`n[5/5] Site Status..." -ForegroundColor Yellow
$site = Get-Website | Where-Object {$_.Name -eq "SporSalonuAPI"}
Write-Host "Site State: $($site.State)" -ForegroundColor Cyan

Write-Host "`n=== Test Tamamlandı ===" -ForegroundColor Cyan
```

---

Başarılı testler! 🎉
