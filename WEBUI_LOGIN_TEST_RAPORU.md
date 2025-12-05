# WebUI Login Test Raporu

## Test Bilgileri

**Tarih:** 29 Kasım 2024, 13:38
**API URL:** http://sporsisapi.kodlatech.com:5269/api
**Test Edilen Endpoint:** /auth/login

## Test Sonuçları

### ✅ API Health Check
```
Status: healthy
Database: connected
Timestamp: 2025-11-29T10:38:04Z
```

API çalışıyor ve veritabanına bağlı.

### ❌ Login Testleri

Denenen kullanıcılar:
1. `admin@test.com` / `Admin123!` → **401 Unauthorized**
2. `superadmin@test.com` / `Admin123!` → **401 Unauthorized**
3. `test@test.com` / `Test123!` → **401 Unauthorized**

## Sorun Analizi

401 Unauthorized hatası alınması şu sebeplerden olabilir:

1. **Veritabanında kullanıcı yok**
   - Kullanıcılar henüz oluşturulmamış olabilir
   - Migration çalıştırılmamış olabilir

2. **Şifre hash'i uyuşmuyor**
   - Veritabanındaki şifre hash'i farklı olabilir
   - Şifre algoritması farklı olabilir

3. **Email adresi yanlış**
   - Veritabanında farklı email adresleri kayıtlı olabilir

## Çözüm Önerileri

### 1. Veritabanını Kontrol Et

```sql
-- Kullanıcıları listele
SELECT Id, Email, Role, TenantId 
FROM Users;

-- SuperAdmin kullanıcılarını listele
SELECT Id, Email, Role 
FROM Users 
WHERE Role = 0;
```

### 2. Test Kullanıcısı Oluştur

Eğer veritabanında kullanıcı yoksa, SQL ile oluşturabilirsiniz:

```sql
-- seed-users.sql dosyasını çalıştırın
-- veya
-- create-test-user.sql dosyasını çalıştırın
```

### 3. Swagger'dan Test Et

Swagger UI üzerinden test edebilirsiniz:
- URL: http://sporsisapi.kodlatech.com:5269/swagger
- Endpoint: POST /api/auth/login
- Body:
  ```json
  {
    "email": "superadmin@test.com",
    "password": "Admin123!"
  }
  ```

### 4. Frontend'den Test Et

Frontend'i bir web server ile serve edip tarayıcıdan test edebilirsiniz:

```powershell
cd C:\deploy\frontend
npx http-server -p 3000
```

Sonra tarayıcıda `http://localhost:3000` adresine gidip login sayfasından test edin.

## API Endpoint'leri

✅ **Health Check:** http://sporsisapi.kodlatech.com:5269/health
✅ **Swagger UI:** http://sporsisapi.kodlatech.com:5269/swagger
❓ **Login:** http://sporsisapi.kodlatech.com:5269/api/auth/login

## Sonraki Adımlar

1. Veritabanında kullanıcı olup olmadığını kontrol edin
2. Eğer yoksa, seed script'lerini çalıştırın
3. Doğru email ve şifre ile tekrar test edin
4. Frontend'i tarayıcıda açıp gerçek kullanıcı deneyimini test edin

## Not

API çalışıyor ve erişilebilir durumda. Sorun sadece authentication ile ilgili. Veritabanında doğru kullanıcı bilgileri olduğunda login başarılı olacaktır.
