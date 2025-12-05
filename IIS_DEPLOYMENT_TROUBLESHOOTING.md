# IIS Deployment Sorun Giderme Rehberi

## Sorun 1: IIS'de API Çalışmıyor (localhost:5000 erişilemiyor)

### Neden Çalışmıyor?

IIS'de çalışan bir ASP.NET Core uygulaması **port 5000'i kullanmaz**. IIS kendi port yapılandırmasını kullanır:
- Varsayılan HTTP: **Port 80**
- Varsayılan HTTPS: **Port 443**

### Çözüm Adımları

#### 1. IIS Site Binding'ini Kontrol Edin

```powershell
# IIS Manager'ı açın
# Site'a sağ tıklayın -> "Edit Bindings"
# Hangi port'un kullanıldığını kontrol edin
```

**Doğru URL'ler:**
- `http://localhost` (port 80)
- `http://localhost:80` (açık port belirtimi)
- `http://45.13.190.241` (sunucu IP'si)

**YANLIŞ URL:**
- ~~`http://localhost:5000`~~ (Bu sadece Kestrel'de çalışır)

#### 2. IIS'de Uygulama Havuzu (Application Pool) Ayarları

```powershell
# IIS Manager -> Application Pools
# Uygulamanızın pool'unu seçin
# Advanced Settings:
```

**Önemli Ayarlar:**
- **.NET CLR Version:** No Managed Code
- **Managed Pipeline Mode:** Integrated
- **Start Mode:** AlwaysRunning (opsiyonel, performans için)
- **Identity:** ApplicationPoolIdentity veya özel bir hesap

#### 3. ASP.NET Core Hosting Bundle Kurulumu

IIS'de ASP.NET Core çalıştırmak için gerekli:

```powershell
# Kurulu olup olmadığını kontrol edin
dotnet --list-runtimes

# Eğer yoksa indirin:
# https://dotnet.microsoft.com/download/dotnet/10.0
# "ASP.NET Core Runtime 10.0.x - Windows Hosting Bundle" seçin
```

#### 4. Web.config Dosyası Oluşturun

API klasörünüzde `web.config` dosyası olmalı:

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <location path="." inheritInChildApplications="false">
    <system.webServer>
      <handlers>
        <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
      </handlers>
      <aspNetCore processPath="dotnet" 
                  arguments=".\SporSalonuRandevuSistemi.API.dll" 
                  stdoutLogEnabled="true" 
                  stdoutLogFile=".\logs\stdout" 
                  hostingModel="inprocess">
        <environmentVariables>
          <environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Production" />
        </environmentVariables>
      </aspNetCore>
    </system.webServer>
  </location>
</configuration>
```

#### 5. Dosya İzinlerini Kontrol Edin

```powershell
# API klasörüne sağ tıklayın -> Properties -> Security
# "IIS_IUSRS" ve "IUSR" kullanıcılarına Read & Execute izni verin
# "logs" klasörüne Write izni verin
```

#### 6. Swagger'a Erişim

**Production'da Swagger varsayılan olarak KAPALI!**

Program.cs'de sadece Development'ta açık:
```csharp
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

**Swagger'ı Production'da Açmak İçin:**

Program.cs'i düzenleyin:
```csharp
// Swagger'ı her zaman aç (GÜVENLİK RİSKİ - sadece test için!)
app.UseSwagger();
app.UseSwaggerUI();
```

**Veya sadece belirli IP'lerden erişime izin verin:**
```csharp
if (app.Environment.IsDevelopment() || 
    app.Configuration.GetValue<bool>("EnableSwagger"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

appsettings.json'a ekleyin:
```json
{
  "EnableSwagger": true
}
```

#### 7. Health Check ile Test Edin

```powershell
# Tarayıcıda veya PowerShell'de:
Invoke-WebRequest -Uri "http://localhost/health" -UseBasicParsing

# Veya curl ile:
curl http://localhost/health
```

Başarılı yanıt:
```json
{
  "status": "healthy",
  "timestamp": "2024-01-01T12:00:00Z",
  "database": "connected"
}
```

---

## Sorun 2: Veritabanı Otomatik Oluşturulmuyor

### Neden Oluşturulmuyor?

ASP.NET Core uygulamaları **varsayılan olarak veritabanını otomatik oluşturmaz**. 
Entity Framework Core migration'ları manuel olarak çalıştırmanız gerekir.

### Çözüm Adımları

#### Yöntem 1: Migration'ları Manuel Çalıştırma (ÖNERİLEN)

```powershell
# API klasörüne gidin
cd C:\inetpub\wwwroot\YourApiFolder

# Migration'ları çalıştırın
dotnet ef database update --project SporSalonuRandevuSistemi.Infrastructure.dll

# Veya doğrudan SQL Server'da:
# Migration script'lerini oluşturun ve çalıştırın
```

#### Yöntem 2: Uygulama Başlangıcında Otomatik Migration (RİSKLİ)

**UYARI:** Production'da önerilmez, sadece development/test için!

Program.cs'e ekleyin:

```csharp
// Configure the HTTP request pipeline
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        
        // Veritabanını oluştur (yoksa)
        context.Database.EnsureCreated();
        
        // VEYA migration'ları çalıştır (daha güvenli)
        // context.Database.Migrate();
        
        // Seed data ekle (opsiyonel)
        // await SeedData.Initialize(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Veritabanı oluşturulurken hata oluştu");
    }
}
```

#### Yöntem 3: PowerShell Script ile Deployment

```powershell
# deploy-with-database.ps1

# 1. API'yi durdur
Stop-WebAppPool -Name "YourAppPoolName"

# 2. Dosyaları kopyala
Copy-Item -Path ".\publish\*" -Destination "C:\inetpub\wwwroot\YourApiFolder" -Recurse -Force

# 3. Migration'ları çalıştır
cd "C:\inetpub\wwwroot\YourApiFolder"
dotnet SporSalonuRandevuSistemi.Infrastructure.dll database update

# 4. API'yi başlat
Start-WebAppPool -Name "YourAppPoolName"

Write-Host "Deployment tamamlandı!" -ForegroundColor Green
```

#### Yöntem 4: SQL Script ile Manuel Oluşturma

```powershell
# Migration script'ini oluştur
dotnet ef migrations script --output migration.sql --idempotent

# SQL Server Management Studio'da çalıştır
# veya sqlcmd ile:
sqlcmd -S 45.13.190.241 -U sa -P "#Kodla1308?" -d SporSalonuRandevuDB -i migration.sql
```

---

## Hızlı Kontrol Listesi

### IIS Çalışıyor mu?

```powershell
# 1. IIS servisini kontrol et
Get-Service W3SVC

# 2. Site'ın çalıştığını kontrol et
Get-Website | Where-Object {$_.Name -eq "YourSiteName"}

# 3. Application Pool'u kontrol et
Get-WebAppPoolState -Name "YourAppPoolName"

# 4. Health check
Invoke-WebRequest -Uri "http://localhost/health"
```

### Veritabanı Bağlantısı Çalışıyor mu?

```powershell
# SQL Server'a bağlan
sqlcmd -S 45.13.190.241 -U sa -P "#Kodla1308?"

# Veritabanını kontrol et
SELECT name FROM sys.databases WHERE name = 'SporSalonuRandevuDB'
GO

# Tabloları kontrol et
USE SporSalonuRandevuDB
GO
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES
GO
```

### Log Dosyalarını Kontrol Et

```powershell
# IIS log'ları
Get-Content "C:\inetpub\logs\LogFiles\W3SVC1\*.log" -Tail 50

# ASP.NET Core stdout log'ları
Get-Content "C:\inetpub\wwwroot\YourApiFolder\logs\stdout*.log" -Tail 50

# Windows Event Log
Get-EventLog -LogName Application -Source "IIS*" -Newest 20
```

---

## Yaygın Hatalar ve Çözümleri

### Hata: "HTTP Error 500.19 - Internal Server Error"

**Neden:** web.config hatalı veya ASP.NET Core Module yüklü değil

**Çözüm:**
```powershell
# ASP.NET Core Hosting Bundle'ı yükleyin
# https://dotnet.microsoft.com/download/dotnet/10.0
```

### Hata: "HTTP Error 502.5 - Process Failure"

**Neden:** .NET Runtime bulunamıyor veya DLL eksik

**Çözüm:**
```powershell
# Runtime'ı kontrol edin
dotnet --list-runtimes

# Tüm dosyaların kopyalandığını kontrol edin
dir C:\inetpub\wwwroot\YourApiFolder\*.dll
```

### Hata: "Unable to connect to database"

**Neden:** Connection string yanlış veya SQL Server erişilemiyor

**Çözüm:**
```powershell
# Bağlantıyı test edin
sqlcmd -S 45.13.190.241 -U sa -P "#Kodla1308?" -Q "SELECT @@VERSION"

# Firewall'u kontrol edin
Test-NetConnection -ComputerName 45.13.190.241 -Port 1433
```

### Hata: "Access Denied" veya "Permission Denied"

**Neden:** IIS kullanıcısının dosya izinleri yok

**Çözüm:**
```powershell
# İzinleri düzeltin
icacls "C:\inetpub\wwwroot\YourApiFolder" /grant "IIS_IUSRS:(OI)(CI)RX" /T
icacls "C:\inetpub\wwwroot\YourApiFolder\logs" /grant "IIS_IUSRS:(OI)(CI)M" /T
```

---

## Önerilen Deployment Süreci

### 1. İlk Kurulum

```powershell
# a. ASP.NET Core Hosting Bundle'ı yükle
# b. IIS'de site ve application pool oluştur
# c. Dosyaları kopyala
# d. web.config'i yapılandır
# e. İzinleri ayarla
# f. Migration'ları çalıştır
# g. Site'ı başlat
# h. Health check ile test et
```

### 2. Güncellemeler

```powershell
# a. Application pool'u durdur
# b. Yeni dosyaları kopyala
# c. Migration'ları çalıştır (gerekirse)
# d. Application pool'u başlat
# e. Health check ile test et
```

### 3. Rollback

```powershell
# a. Application pool'u durdur
# b. Eski dosyaları geri yükle
# c. Veritabanını geri yükle (gerekirse)
# d. Application pool'u başlat
```

---

## Sonraki Adımlar

1. **IIS'de doğru URL'yi kullanın:** `http://localhost` (port 5000 değil!)
2. **Health check'i test edin:** `http://localhost/health`
3. **Swagger için Production ayarını yapın** (gerekirse)
4. **Migration'ları manuel çalıştırın:** `dotnet ef database update`
5. **Log dosyalarını kontrol edin:** `logs\stdout*.log`

Sorun devam ederse, log dosyalarını paylaşın!
