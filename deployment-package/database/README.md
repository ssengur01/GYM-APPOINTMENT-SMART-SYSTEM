# Database Setup

Bu klasör, veritabanı kurulum script'lerini içerir.

## Klasör Yapısı

```
database/
├── scripts/
│   ├── create-database.sql      # Veritabanı oluşturma
│   ├── create-user.sql          # Kullanıcı oluşturma ve izinler
│   ├── test-connection.ps1      # Bağlantı testi
│   ├── run-migrations.ps1       # Entity Framework migrations
│   └── rollback-migration.ps1   # Migration rollback
└── backups/                     # Otomatik backup'lar (oluşturulur)
```

## Hızlı Başlangıç

### 1. Şifre Ayarlama

`create-user.sql` dosyasını açın ve şifreyi değiştirin:

```sql
DECLARE @Password NVARCHAR(128) = 'CHANGE_THIS_PASSWORD_123!';
```

### 2. SQL Script'leri Çalıştırma

SQL Server Management Studio'da sırasıyla:
1. `create-database.sql` - Veritabanı oluşturur
2. `create-user.sql` - Kullanıcı oluşturur (şifreyi güncelledikten sonra)

### 3. Bağlantıyı Test Etme

```powershell
cd scripts
.\test-connection.ps1 -Server "localhost" -Database "SporSalonuRandevuDB" -Username "sporsalonu_app" -Password "YourPassword"
```

### 4. Migration'ları Çalıştırma

```powershell
.\run-migrations.ps1
```

## Script Detayları

### create-database.sql

- `SporSalonuRandevuDB` veritabanını oluşturur
- Turkish collation (Turkish_CI_AS) kullanır
- Veritabanı ayarlarını yapılandırır

### create-user.sql

- `sporsalonu_app` SQL login oluşturur
- Veritabanında user oluşturur
- İzinleri ayarlar: `db_datareader`, `db_datawriter`, `db_ddladmin`

**⚠️ Önemli:** Script'i çalıştırmadan önce şifreyi değiştirin!

### test-connection.ps1

Veritabanı bağlantısını test eder ve izinleri doğrular.

**Kullanım:**
```powershell
# Parametrelerle test
.\test-connection.ps1 -Server "localhost" -Database "SporSalonuRandevuDB" -Username "sporsalonu_app" -Password "YourPassword"

# Connection string ile test
.\test-connection.ps1 -ConnectionString "Server=localhost;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=YourPassword;TrustServerCertificate=True"
```

**Test edilen özellikler:**
- Bağlantı başarısı
- Veritabanı bilgileri
- Tablo varlığı kontrolü
- Read/Write/Schema modification izinleri

### run-migrations.ps1

Entity Framework migrations'ları çalıştırır. Başarı kontrolü ve rollback desteği içerir.

**Kullanım:**
```powershell
# Normal migration
.\run-migrations.ps1

# Migration'ları listele
.\run-migrations.ps1 -ListMigrations

# SQL script oluştur
.\run-migrations.ps1 -GenerateScript

# Sadece doğrulama (migration çalıştırmadan)
.\run-migrations.ps1 -ValidateOnly

# Backup ile migration
.\run-migrations.ps1 -CreateBackup

# Özel connection string
.\run-migrations.ps1 -ConnectionString "Server=...;Database=...;..."

# Rollback (belirli bir migration'a geri dön)
.\run-migrations.ps1 -Rollback -TargetMigration "MigrationName"
```

**Özellikler:**
- Otomatik bağlantı doğrulama
- Migration öncesi backup oluşturma
- Migration başarı kontrolü
- Detaylı hata mesajları
- Süre ölçümü

### rollback-migration.ps1

Migration'ları geri almak için kullanılır.

**Kullanım:**
```powershell
# Bir önceki migration'a geri dön
.\rollback-migration.ps1 -RollbackOne

# Belirli bir migration'a geri dön
.\rollback-migration.ps1 -TargetMigration "MigrationName"

# Tüm migration'ları geri al
.\rollback-migration.ps1 -RollbackAll

# Migration'ları listele
.\rollback-migration.ps1 -ListOnly
```

**Güvenlik:**
- Onay istemi (yanlışlıkla rollback'i önler)
- Mevcut migration bilgisi gösterimi
- Detaylı rollback raporu

## Connection String

Migration'lar için connection string gereklidir:

```
Server=YOUR_SERVER;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=YOUR_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true;Min Pool Size=5;Max Pool Size=100;Pooling=true;Connection Timeout=30
```

Bu connection string'i backend'in `appsettings.Production.json` dosyasında da kullanın.

## Doğrulama

### Veritabanı Kontrolü

```sql
-- Veritabanının oluşturulduğunu kontrol et
SELECT name, collation_name 
FROM sys.databases 
WHERE name = 'SporSalonuRandevuDB';
```

### User Kontrolü

```sql
-- Login kontrolü
SELECT name, type_desc 
FROM sys.server_principals 
WHERE name = 'sporsalonu_app';

-- User kontrolü
USE SporSalonuRandevuDB;
SELECT name FROM sys.database_principals 
WHERE name = 'sporsalonu_app';
```

### Migration Kontrolü

```sql
-- Migration history
USE SporSalonuRandevuDB;
SELECT * FROM __EFMigrationsHistory ORDER BY MigrationId;

-- Tabloları listele
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
```

## Sorun Giderme

### "Login failed for user"

- `create-user.sql` script'inin çalıştığını doğrulayın
- Şifrenin connection string ile eşleştiğini kontrol edin
- SQL Server'ın SQL Authentication'ı desteklediğini doğrulayın

### "Cannot open database"

- `create-database.sql` script'ini çalıştırın
- Veritabanı adının doğru olduğunu kontrol edin

### "Permission denied"

- User'ın gerekli rollere sahip olduğunu kontrol edin
- `create-user.sql` script'ini tekrar çalıştırın

### "dotnet ef not found"

```powershell
# dotnet ef tool'u kur
dotnet tool install --global dotnet-ef
```

## Güvenlik

⚠️ **Güvenlik Notları:**

1. **Güçlü şifre kullanın** (min 8 karakter, büyük/küçük harf, rakam, özel karakter)
2. **Şifreleri koruyun** (source control'e eklemeyin)
3. **Minimum izin prensibi** (sadece gerekli izinleri verin)
4. **Production'da `sa` kullanmayın**

## Backup

Deployment öncesi backup alın:

```sql
BACKUP DATABASE SporSalonuRandevuDB
TO DISK = 'C:\Backups\SporSalonuRandevuDB_Full.bak'
WITH FORMAT, INIT, NAME = 'Full Backup';
```

## Restore

Gerekirse geri yükleyin:

```sql
RESTORE DATABASE SporSalonuRandevuDB
FROM DISK = 'C:\Backups\SporSalonuRandevuDB_Full.bak'
WITH REPLACE, RECOVERY;
```

## Örnek Senaryolar

### Senaryo 1: İlk Kurulum

```powershell
# 1. Veritabanı oluştur
sqlcmd -S localhost -i create-database.sql

# 2. Kullanıcı oluştur (önce şifreyi değiştir!)
sqlcmd -S localhost -i create-user.sql

# 3. Bağlantıyı test et
.\test-connection.ps1 -Server "localhost" -Username "sporsalonu_app" -Password "YourPassword"

# 4. Migration'ları çalıştır
.\run-migrations.ps1 -ConnectionString "Server=localhost;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=YourPassword;TrustServerCertificate=True"
```

### Senaryo 2: Production Deployment (Backup ile)

```powershell
# 1. Mevcut durumu kontrol et
.\run-migrations.ps1 -ValidateOnly -ConnectionString "Server=...;..."

# 2. Backup oluşturarak migration çalıştır
.\run-migrations.ps1 -CreateBackup -ConnectionString "Server=...;..."

# 3. Başarıyı doğrula
.\test-connection.ps1 -ConnectionString "Server=...;..."
```

### Senaryo 3: Migration Rollback

```powershell
# 1. Mevcut migration'ı kontrol et
.\rollback-migration.ps1 -ListOnly

# 2. Bir önceki migration'a geri dön
.\rollback-migration.ps1 -RollbackOne -ConnectionString "Server=...;..."

# 3. Veya belirli bir migration'a geri dön
.\rollback-migration.ps1 -TargetMigration "20251125133552_InitialCreate" -ConnectionString "Server=...;..."
```

### Senaryo 4: SQL Script Oluşturma (Manuel Review için)

```powershell
# Migration SQL script'i oluştur
.\run-migrations.ps1 -GenerateScript

# Oluşturulan script'i SSMS'te incele ve manuel çalıştır
# Script: migration-script-YYYYMMDD-HHMMSS.sql
```

## Migration Başarı Kontrolü

Script otomatik olarak şunları kontrol eder:

1. **Bağlantı Doğrulama**: Migration öncesi database bağlantısı test edilir
2. **Migration Durumu**: Mevcut migration kaydedilir
3. **Execution Monitoring**: Migration süresi ölçülür
4. **Post-Migration Validation**: 
   - Yeni migration durumu kontrol edilir
   - `__EFMigrationsHistory` tablosu doğrulanır
   - Migration sayısı raporlanır
5. **Hata Yönetimi**: Hata durumunda detaylı troubleshooting bilgisi verilir

## Rollback Mekanizması

### Otomatik Rollback Özellikleri

- **Güvenli Rollback**: Onay istemi ile yanlışlıkla rollback önlenir
- **Migration Tracking**: Mevcut ve hedef migration gösterilir
- **Validation**: Rollback sonrası durum doğrulanır
- **Hata Yönetimi**: Rollback hatalarında detaylı bilgi

### Rollback Seçenekleri

1. **Tek Adım Geri**: `-RollbackOne` ile bir önceki migration'a dön
2. **Belirli Migration'a**: `-TargetMigration` ile istenen migration'a dön
3. **Tümünü Geri Al**: `-RollbackAll` ile tüm migration'ları kaldır

### Rollback Güvenlik Önlemleri

- Rollback öncesi onay istenir
- Mevcut ve hedef migration açıkça gösterilir
- "ROLLBACK ALL" için ek güvenlik (tam metin girişi gerekir)
- Rollback sonrası durum raporu

## Ek Bilgi

- Veritabanı: `SporSalonuRandevuDB`
- Collation: `Turkish_CI_AS`
- User: `sporsalonu_app`
- Roller: `db_datareader`, `db_datawriter`, `db_ddladmin`

Daha fazla bilgi için ana `README.md` ve `CONFIGURATION_GUIDE.md` dosyalarına bakın.
