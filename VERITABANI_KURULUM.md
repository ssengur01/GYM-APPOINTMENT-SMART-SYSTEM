# Veritabanı Kurulum Rehberi

## Otomatik Kurulum (Önerilen)

### 1. Veritabanını Oluştur ve Migration'ları Uygula

```powershell
.\setup-database.ps1
```

Bu script:
- SQL Server bağlantısını test eder
- Veritabanı yoksa oluşturur
- Tüm migration'ları uygular

### 2. API'yi Başlat

API artık otomatik migration özelliği ile geliyor. İlk çalıştırmada:

```powershell
cd C:\inetpub\wwwroot\SporSalonuAPI
.\SporSalonuRandevuSistemi.API.exe
```

API başladığında otomatik olarak:
- Veritabanı bağlantısını kontrol eder
- Migration'ları uygular (eğer `AutoMigrate: true` ise)
- Hazır hale gelir

## Manuel Kurulum

### 1. SQL Server Bağlantısını Test Et

```powershell
.\test-sql-connection.ps1
```

### 2. Veritabanını Manuel Oluştur

SQL Server Management Studio veya sqlcmd ile:

```sql
CREATE DATABASE SporSalonuRandevuDB;
```

### 3. Migration'ları Uygula

```powershell
cd src\SporSalonuRandevuSistemi.API
dotnet ef database update
```

## Veritabanı Ayarları

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=192.168.10.10;Database=SporSalonuRandevuDB;User Id=sa;Password=MrtYkr2656#?;TrustServerCertificate=True;MultipleActiveResultSets=true"
  },
  "AutoMigrate": true
}
```

### Otomatik Migration'ı Kapatmak

Production ortamında otomatik migration'ı kapatmak isterseniz:

```json
{
  "AutoMigrate": false
}
```

## Test Komutları

### Health Check

```powershell
.\test-health-detailed.ps1
```

### Tam API Testi

```powershell
.\test-api.ps1
```

## Sorun Giderme

### 503 Hatası

API çalışıyor ama veritabanına bağlanamıyor:

1. SQL Server çalışıyor mu kontrol edin
2. Bağlantı bilgilerini kontrol edin
3. Firewall ayarlarını kontrol edin

```powershell
.\test-sql-connection.ps1
```

### Migration Hataları

Migration uygulanırken hata alırsanız:

```powershell
cd src\SporSalonuRandevuSistemi.API
dotnet ef database update --verbose
```

### Veritabanını Sıfırlamak

```powershell
cd src\SporSalonuRandevuSistemi.API
dotnet ef database drop
dotnet ef database update
```

## Veritabanı Bilgileri

- **Server:** 192.168.10.10
- **Database:** SporSalonuRandevuDB
- **User:** sa
- **Password:** MrtYkr2656#?
- **Port:** 1433 (default)

## İlk Kullanıcı

Veritabanı oluşturulduktan sonra ilk admin kullanıcısını oluşturmak için:

```sql
-- Bu script'i çalıştırın veya seed data ekleyin
```
