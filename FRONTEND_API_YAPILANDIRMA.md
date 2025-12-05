# Frontend API Yapılandırması

## ✅ Tamamlandı

Frontend başarıyla `http://sporsisapi.kodlatech.com:5269/api` adresine istek yapacak şekilde yapılandırıldı.

## Yapılan Değişiklikler

### 1. Hardcode API Path'leri Temizlendi

Tüm frontend kodlarında hardcode edilmiş `/api/` path'leri kaldırıldı:
- **31 dosya** güncellendi
- **133 hardcode path** temizlendi
- Artık tüm API çağrıları environment variable'dan gelen base URL'i kullanıyor

**Temizlenen Dosyalar:**
- `src/contexts/AuthContext.tsx` - Login endpoint
- `src/pages/*.tsx` - Tüm sayfa component'leri (31 dosya)
- `src/components/**/*.tsx` - Tüm alt component'ler
- `src/hooks/useAsyncOperation.ts` - Hook örneği

### 2. Environment Dosyaları Güncellendi

**client/.env**
```
VITE_API_BASE_URL=http://sporsisapi.kodlatech.com:5269/api
```

**client/.env.production**
```
VITE_API_BASE_URL=http://sporsisapi.kodlatech.com:5269/api
```

**client/.env.example**
```
VITE_API_BASE_URL=http://sporsisapi.kodlatech.com:5269/api
```

### 2. Frontend Build Edildi

```bash
cd client
npm run build
```

Build başarılı! Tüm dosyalar `client/dist` klasörüne oluşturuldu.

### 3. C:\deploy\frontend Klasörüne Deploy Edildi

```powershell
.\deploy-frontend.ps1
```

- Eski frontend yedeklendi: `C:\deploy\frontend.backup.20251129_130500`
- Yeni build kopyalandı: `C:\deploy\frontend`
- README oluşturuldu

## API Endpoint'leri

Frontend şu endpoint'lere istek yapacak:

- **Auth:** `http://sporsisapi.kodlatech.com:5269/api/auth/login`
- **Appointments:** `http://sporsisapi.kodlatech.com:5269/api/appointment`
- **Customers:** `http://sporsisapi.kodlatech.com:5269/api/customer`
- **Trainers:** `http://sporsisapi.kodlatech.com:5269/api/trainer`
- **Rooms:** `http://sporsisapi.kodlatech.com:5269/api/room`
- **Shifts:** `http://sporsisapi.kodlatech.com:5269/api/shift`
- **Holidays:** `http://sporsisapi.kodlatech.com:5269/api/holiday`
- **Packages:** `http://sporsisapi.kodlatech.com:5269/api/educationpackage`
- **Calendar:** `http://sporsisapi.kodlatech.com:5269/api/calendar`
- **Tenants:** `http://sporsisapi.kodlatech.com:5269/api/tenant`
- **Bonus:** `http://sporsisapi.kodlatech.com:5269/api/bonus`
- **Email:** `http://sporsisapi.kodlatech.com:5269/api/emailsettings`, `/emailtemplate`, `/emailreminder`

## Test Etme

### 1. API Health Check
```powershell
curl http://sporsis.kodlatech.com:5269/health
```

### 2. Frontend'i Tarayıcıda Aç

Frontend'i IIS veya başka bir web server ile serve edin ve tarayıcıda açın.

### 3. Network İsteklerini Kontrol Et

1. Tarayıcıda F12 ile Developer Tools'u açın
2. Network sekmesine gidin
3. Login yapın
4. İsteklerin `http://sporsisapi.kodlatech.com:5269/api/...` adresine gittiğini kontrol edin

## CORS Ayarları

Backend'in CORS ayarlarında frontend domain'inin olduğundan emin olun:

**src/SporSalonuRandevuSistemi.API/appsettings.json**
```json
{
  "Cors": {
    "AllowedOrigins": [
      "http://45.13.190.241",
      "http://localhost",
      "http://sporsis.kodlatech.com"
    ]
  }
}
```

## Sorun Giderme

### CORS Hatası Alıyorsanız

1. Backend'in CORS ayarlarını kontrol edin
2. Frontend domain'inin AllowedOrigins listesinde olduğundan emin olun
3. Backend'i yeniden başlatın

### API İstekleri Başarısız Oluyorsa

1. API'nin çalıştığından emin olun:
   ```powershell
   curl http://sporsis.kodlatech.com:5269/health
   ```

2. Network sekmesinde hata mesajlarını kontrol edin

3. Console'da JavaScript hatalarını kontrol edin

### 401 Unauthorized Hatası

- Token'ın geçerli olduğundan emin olun
- Login sayfasına yönlendiriliyorsanız, tekrar giriş yapın

## Güncelleme

Frontend'i güncellemek için:

```powershell
# 1. Environment dosyalarını kontrol et
cat client/.env.production

# 2. Build et
cd client
npm run build

# 3. Deploy et
cd ..
.\deploy-frontend.ps1
```

## Temizleme Detayları

### İlk Temizleme (fix-api-paths.ps1)
- **31 dosya** düzeltildi
- **79 replacement** yapıldı
- `api.get('/api/...')` → `api.get('/...')` formatındaki çağrılar düzeltildi

### İkinci Temizleme (fix-api-paths-v2.ps1)
- **31 dosya** düzeltildi
- **54 replacement** yapıldı
- Template string'lerdeki path'ler düzeltildi: `` api.get(`/api/...`) `` → `` api.get(`/...`) ``

### Toplam
- **133 hardcode path** temizlendi
- **Hiçbir hardcode API URL kalmadı** ✅

---

**Tarih:** 29 Kasım 2024, 13:18
**API URL:** http://sporsisapi.kodlatech.com:5269/api
**Deploy Konumu:** C:\deploy\frontend
**Hardcode Path'ler:** Tamamen temizlendi ✅
