# 🔧 CORS Sorunu Çözümü

## 🚨 Sorun

React uygulamanız (`http://sporsis.kodlatech.com`) API'nize (`http://localhost:5269`) istek attığında CORS hatası alıyorsunuz:

```
Access to XMLHttpRequest at 'http://localhost:5269/api/auth/login' 
from origin 'http://sporsis.kodlatech.com' has been blocked by CORS policy: 
The request client is not a secure context and the resource is in 
more-private address space `loopback`.
```

## 🎯 Sorunun Nedenleri

1. **Yanlış API URL:** React uygulaması `localhost:5269`'a istek atıyor (production'da sunucu IP'sine atmalı)
2. **CORS yapılandırması eksik:** `sporsis.kodlatech.com` allowed origins listesinde yok
3. **Private network güvenlik:** Tarayıcı, public bir siteden localhost'a istek atmayı engelliyor

## ✅ Çözüm (3 Adım)

---

## Adım 1: API'de CORS Yapılandırması (TAMAMLANDI ✓)

### 1.1. appsettings.json Güncellendi

`src/SporSalonuRandevuSistemi.API/appsettings.json` dosyasına CORS ayarları eklendi:

```json
{
  "Cors": {
    "AllowedOrigins": [
      "http://sporsis.kodlatech.com",
      "https://sporsis.kodlatech.com",
      "http://45.13.190.241",
      "http://localhost:3000",
      "http://localhost:5173"
    ]
  }
}
```

### 1.2. Program.cs Güncellendi

CORS policy'sine `SetIsOriginAllowedToAllowWildcardSubdomains()` eklendi.

---

## Adım 2: React Uygulamasında API URL'sini Değiştirin

### 2.1. Production için .env Dosyası Oluşturun

**Yerel geliştirme için:** `client/.env` (mevcut)
```env
VITE_API_BASE_URL=http://localhost:5269
```

**Production için:** `client/.env.production` (YENİ OLUŞTURUN)
```env
VITE_API_BASE_URL=http://45.13.190.241
```

### 2.2. .env.production Dosyasını Oluşturun

```powershell
# client klasöründe
cd client

# .env.production dosyası oluşturun
@"
VITE_API_BASE_URL=http://45.13.190.241
"@ | Out-File -FilePath ".env.production" -Encoding UTF8
```

**VEYA** Notepad ile:
```
1. client klasörüne gidin
2. Yeni dosya oluşturun: .env.production
3. İçeriği ekleyin:
   VITE_API_BASE_URL=http://45.13.190.241
4. Kaydedin
```

### 2.3. React Uygulamasını Yeniden Build Edin

```powershell
cd client

# Production build
npm run build

# dist klasörü oluşacak
```

---

## Adım 3: API'yi Yeniden Deploy Edin

### 3.1. API'yi Yeniden Publish Edin

```powershell
# Ana klasöre dönün
cd ..

# API'yi publish edin
dotnet publish .\src\SporSalonuRandevuSistemi.API\SporSalonuRandevuSistemi.API.csproj `
    -c Release `
    -o .\publish
```

### 3.2. Dosyaları Sunucuya Kopyalayın

**Yöntem 1: Manuel (RDP ile)**
```
1. publish klasörünü ZIP yapın
2. RDP ile sunucuya bağlanın
3. C:\inetpub\wwwroot\SporSalonuAPI klasörüne kopyalayın
4. Extract edin
```

**Yöntem 2: PowerShell ile**
```powershell
# Sunucuda Application Pool'u durdurun
Stop-WebAppPool -Name "SporSalonuAppPool"

# Dosyaları kopyalayın
Copy-Item -Path ".\publish\*" -Destination "C:\inetpub\wwwroot\SporSalonuAPI" -Recurse -Force

# Application Pool'u başlatın
Start-WebAppPool -Name "SporSalonuAppPool"
```

### 3.3. IIS'i Yeniden Başlatın

```powershell
# Sunucuda
iisreset
```

---

## Adım 4: Frontend'i Deploy Edin

### 4.1. Build Edilen Dosyaları Sunucuya Kopyalayın

```powershell
# client/dist klasöründeki dosyaları IIS'deki frontend klasörüne kopyalayın
# Örnek: C:\inetpub\wwwroot\SporSalonuFrontend
```

**IIS'de Frontend Site Oluşturma:**
```
1. IIS Manager'ı açın
2. Sites > Add Website
3. Site name: SporSalonuFrontend
4. Physical path: C:\inetpub\wwwroot\SporSalonuFrontend
5. Binding:
   - Type: http
   - IP: All Unassigned
   - Port: 80
   - Host name: sporsis.kodlatech.com
6. OK
```

---

## 🧪 Test Etme

### Test 1: API CORS Testi

```powershell
# Sunucuda veya yerel bilgisayarda
Invoke-WebRequest -Uri "http://45.13.190.241/health" `
    -Headers @{"Origin"="http://sporsis.kodlatech.com"} `
    -Method GET
```

**Başarılı yanıt:**
```
Headers:
  Access-Control-Allow-Origin: http://sporsis.kodlatech.com
  Access-Control-Allow-Credentials: true
```

### Test 2: Tarayıcıda Test

```javascript
// Tarayıcı console'unda (sporsis.kodlatech.com'da)
fetch('http://45.13.190.241/health', {
  method: 'GET',
  headers: {
    'Content-Type': 'application/json'
  }
})
.then(response => response.json())
.then(data => console.log('Success:', data))
.catch(error => console.error('Error:', error));
```

### Test 3: Login Testi

```javascript
// Tarayıcı console'unda
fetch('http://45.13.190.241/api/auth/login', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
    email: 'test@test.com',
    password: 'test123'
  })
})
.then(response => response.json())
.then(data => console.log('Login:', data))
.catch(error => console.error('Error:', error));
```

---

## 🔍 Sorun Giderme

### Hala CORS Hatası Alıyorsanız

#### 1. API'nin CORS Header'larını Kontrol Edin

```powershell
# PowerShell'de
$response = Invoke-WebRequest -Uri "http://45.13.190.241/health" `
    -Headers @{"Origin"="http://sporsis.kodlatech.com"} `
    -Method OPTIONS

$response.Headers
```

**Görmeli:**
- `Access-Control-Allow-Origin: http://sporsis.kodlatech.com`
- `Access-Control-Allow-Methods: GET, POST, PUT, DELETE, OPTIONS`
- `Access-Control-Allow-Headers: *`

#### 2. appsettings.json Doğru Yüklendi mi?

```powershell
# Sunucuda
Get-Content "C:\inetpub\wwwroot\SporSalonuAPI\appsettings.json" | Select-String "Cors"
```

**Görmeli:**
```json
"Cors": {
  "AllowedOrigins": [
    "http://sporsis.kodlatech.com",
    ...
  ]
}
```

#### 3. Environment Production mu?

```powershell
# web.config'de kontrol edin
Get-Content "C:\inetpub\wwwroot\SporSalonuAPI\web.config" | Select-String "ASPNETCORE_ENVIRONMENT"
```

**Görmeli:**
```xml
<environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Production" />
```

#### 4. IIS Log'larını Kontrol Edin

```powershell
# Sunucuda
Get-Content "C:\inetpub\wwwroot\SporSalonuAPI\logs\stdout*.log" -Tail 50
```

**Arayın:**
- CORS policy hatası
- Origin rejected
- Configuration errors

---

## 🚀 Alternatif Çözüm: Geliştirme Ortamında Test

Eğer hala sorun yaşıyorsanız, geçici olarak Development modunda test edin:

### web.config'i Düzenleyin (GEÇİCİ!)

```xml
<environmentVariables>
  <environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Development" />
</environmentVariables>
```

**UYARI:** Bu, tüm origin'lere izin verir. Sadece test için kullanın!

### Test Ettikten Sonra Geri Alın

```xml
<environmentVariables>
  <environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Production" />
</environmentVariables>
```

---

## 📋 Özet Kontrol Listesi

- [ ] appsettings.json'da CORS yapılandırması eklendi
- [ ] Program.cs'de CORS policy güncellendi
- [ ] client/.env.production dosyası oluşturuldu (API URL: http://45.13.190.241)
- [ ] React uygulaması production modunda build edildi
- [ ] API yeniden publish edildi
- [ ] API dosyaları sunucuya kopyalandı
- [ ] IIS yeniden başlatıldı
- [ ] Frontend dosyaları sunucuya kopyalandı
- [ ] CORS header'ları test edildi
- [ ] Login endpoint'i test edildi

---

## 🎯 Beklenen Sonuç

✅ **Başarılı:**
```
http://sporsis.kodlatech.com → http://45.13.190.241/api/auth/login
Status: 200 OK
Headers:
  Access-Control-Allow-Origin: http://sporsis.kodlatech.com
  Access-Control-Allow-Credentials: true
```

❌ **Başarısız:**
```
CORS policy: No 'Access-Control-Allow-Origin' header is present
```

---

## 💡 Önemli Notlar

1. **localhost kullanmayın:** Production'da API URL'si `http://45.13.190.241` olmalı
2. **HTTPS önerilir:** Gelecekte SSL sertifikası ekleyin
3. **Wildcard kullanmayın:** Güvenlik için sadece bilinen origin'lere izin verin
4. **Credentials:** Cookie/token kullanıyorsanız `AllowCredentials()` gerekli
5. **Preflight:** OPTIONS request'leri otomatik handle edilir

---

## 🔐 Güvenlik İyileştirmeleri (Gelecek)

```csharp
// Program.cs'de daha güvenli CORS
options.AddPolicy("Production", policy =>
{
    policy.WithOrigins(
            "http://sporsis.kodlatech.com",
            "https://sporsis.kodlatech.com"
          )
          .WithMethods("GET", "POST", "PUT", "DELETE") // Sadece gerekli metodlar
          .WithHeaders("Content-Type", "Authorization") // Sadece gerekli header'lar
          .AllowCredentials()
          .SetPreflightMaxAge(TimeSpan.FromMinutes(10)); // Cache preflight
});
```

---

Sorun devam ederse, log dosyalarını paylaşın!
