# Spor Salonu Randevu Takip Sistemi

Multi-tenant spor salonu randevu yönetim sistemi.

## Proje Yapısı

Proje Clean Architecture prensiplerine göre organize edilmiştir:

```
SporSalonuRandevuSistemi/
├── src/
│   ├── SporSalonuRandevuSistemi.Domain/          # Domain katmanı (Entities, Value Objects, Enums)
│   ├── SporSalonuRandevuSistemi.Application/     # Application katmanı (Interfaces, Services)
│   ├── SporSalonuRandevuSistemi.Infrastructure/  # Infrastructure katmanı (Data Access, EF Core)
│   └── SporSalonuRandevuSistemi.API/             # Presentation katmanı (Web API, Controllers)
└── SporSalonuRandevuSistemi.sln
```

## Teknoloji Stack

- **Backend:** .NET 10.0 (Preview)
- **Database:** Microsoft SQL Server (LocalDB)
- **ORM:** Entity Framework Core 10.0
- **Authentication:** JWT Bearer Tokens
- **API:** ASP.NET Core Web API
- **Documentation:** Swagger/OpenAPI

## Özellikler

### Tamamlanan Özellikler (Task 1)

✅ Clean Architecture katman yapısı
✅ Entity Framework Core ile MSSQL entegrasyonu
✅ Multi-tenancy altyapısı (TenantId filtering)
✅ JWT authentication middleware
✅ Dependency injection yapılandırması
✅ Temel domain entities (Tenant, User)
✅ ApplicationDbContext ile otomatik tenant filtering
✅ TenantResolutionMiddleware
✅ AuthenticationService ve AuthController
✅ Initial database migration

## Kurulum

### Gereksinimler

- .NET 10.0 SDK (Preview)
- SQL Server LocalDB veya SQL Server

### Adımlar

1. Repository'yi klonlayın
2. Veritabanını oluşturun:
   ```bash
   dotnet ef database update --project src/SporSalonuRandevuSistemi.Infrastructure --startup-project src/SporSalonuRandevuSistemi.API
   ```
3. Uygulamayı çalıştırın:
   ```bash
   dotnet run --project src/SporSalonuRandevuSistemi.API
   ```
4. Swagger UI'a erişin: `https://localhost:5001/swagger`

## Yapılandırma

`appsettings.json` dosyasında aşağıdaki ayarları yapılandırabilirsiniz:

- **ConnectionStrings:DefaultConnection** - Veritabanı bağlantı dizesi
- **Jwt:Key** - JWT token için secret key (production'da değiştirilmeli)
- **Jwt:Issuer** - Token issuer
- **Jwt:Audience** - Token audience
- **Jwt:ExpirationHours** - Token geçerlilik süresi (saat)

## Multi-Tenancy

Sistem, her tenant için veri izolasyonu sağlar:

- Her entity `TenantId` alanı içerir
- `ApplicationDbContext` otomatik olarak tenant filtering uygular
- JWT token içinde `TenantId` claim'i bulunur
- `TenantResolutionMiddleware` her request'te tenant'ı belirler

## Authentication

JWT Bearer token authentication kullanılır:

1. `/api/auth/login` endpoint'ine email ve password gönderin
2. Dönen token'ı `Authorization: Bearer {token}` header'ında kullanın
3. Token içinde `TenantId`, `UserId`, `Email` ve `Role` claim'leri bulunur

## Geliştirme

### Migration Ekleme

```bash
dotnet ef migrations add MigrationName --project src/SporSalonuRandevuSistemi.Infrastructure --startup-project src/SporSalonuRandevuSistemi.API
```

### Veritabanını Güncelleme

```bash
dotnet ef database update --project src/SporSalonuRandevuSistemi.Infrastructure --startup-project src/SporSalonuRandevuSistemi.API
```

### Build

```bash
dotnet build
```

### Test

```bash
dotnet test
```

## Lisans

Bu proje özel bir projedir.
