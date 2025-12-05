# CORS Hatası Çözümü

## Sorun
Frontend'den API'ye istek atarken şu hata alınıyor:
```
Access to XMLHttpRequest at 'http://sporsis.kodlatech.com:5269/api/auth/login' 
from origin 'http://sporsis.kodlatech.com' has been blocked by CORS policy
```

## Neden Oluştu?
Backend'deki `appsettings.json` dosyasında CORS ayarlarında frontend URL'i eksikti veya port numarası belirtilmemişti.

## Çözüm

### 1. CORS Ayarları Güncellendi
`src/SporSalonuRandevuSistemi.API/appsettings.json` dosyasında şu URL'ler eklendi:
- `http://sporsis.kodlatech.com`
- `https://sporsis.kodlatech.com`
- `http://sporsisapi.kodlatech.com`
- `http://sporsisapi.kodlatech.com:5269`

### 2. Backend'i Yeniden Deploy Etme

#### Otomatik Yöntem (Önerilen)
```powershell
.\fix-cors-issue.ps1
```

Bu script:
1. Backend'i build eder
2. Publish eder
3. C:\deploy klasörüne kopyalar
4. Servisi yeniden başlatır
5. Health check yapar

#### Manuel Yöntem
```powershell
# 1. Build
dotnet build .\src\SporSalonuRandevuSistemi.API\SporSalonuRandevuSistemi.API.csproj -c Release

# 2. Publish
dotnet publish .\src\SporSalonuRandevuSistemi.API\SporSalonuRandevuSistemi.API.csproj -c Release -o .\publish

# 3. Dosyaları kopyala
Copy-Item -Path ".\publish\*" -Destination "C:\deploy" -Recurse -Force

# 4. Servisi yeniden başlat
Restart-Service -Name "SporSalonuAPI"
```

### 3. Test Etme
1. Tarayıcıda `http://sporsis.kodlatech.com` adresine gidin
2. Giriş yapmayı deneyin
3. Console'da CORS hatası olmamalı

## Kontrol Listesi
- [x] appsettings.json'da CORS ayarları güncellendi
- [ ] Backend yeniden build edildi
- [ ] Backend yeniden deploy edildi
- [ ] Servis yeniden başlatıldı
- [ ] Frontend'den giriş test edildi

## Ek Notlar

### CORS Nasıl Çalışır?
1. Tarayıcı, farklı bir domain'e istek atmadan önce "preflight" isteği gönderir
2. Backend, izin verilen origin'leri kontrol eder
3. Origin izin listesindeyse, isteğe izin verir
4. Değilse, tarayıcı isteği bloke eder

### Production CORS Politikası
Backend'de iki CORS politikası var:
- **Development**: Tüm origin'lere izin verir
- **Production**: Sadece belirtilen origin'lere izin verir

Production ortamında `Production` politikası kullanılır.

### Güvenlik Notu
CORS ayarlarına sadece güvendiğiniz domain'leri ekleyin. Wildcard (`*`) kullanmak güvenlik riski oluşturur.

## Sorun Devam Ederse

### 1. Backend Loglarını Kontrol Edin
```powershell
# Windows Service logları
Get-EventLog -LogName Application -Source "SporSalonuAPI" -Newest 50

# Uygulama logları
Get-Content "C:\deploy\logs\*.log" -Tail 50
```

### 2. CORS Ayarlarını Doğrulayın
```powershell
# appsettings.json'u kontrol et
Get-Content "C:\deploy\appsettings.json" | ConvertFrom-Json | Select-Object -ExpandProperty Cors
```

### 3. Servis Durumunu Kontrol Edin
```powershell
Get-Service -Name "SporSalonuAPI"
```

### 4. Health Check Yapın
```powershell
Invoke-WebRequest -Uri "http://sporsisapi.kodlatech.com:5269/health" -UseBasicParsing
```

### 5. Firewall Kontrolü
Port 5269'un açık olduğundan emin olun:
```powershell
Test-NetConnection -ComputerName localhost -Port 5269
```

## İletişim
Sorun devam ederse, lütfen şu bilgileri paylaşın:
- Browser console'daki tam hata mesajı
- Backend health check sonucu
- Servis durumu
- Backend logları
