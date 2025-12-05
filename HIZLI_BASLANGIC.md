# 🚀 IIS Deployment - Hızlı Başlangıç

## Sorunlarınızın Hızlı Çözümü

### ❌ Sorun 1: localhost:5000 çalışmıyor

**YANLIŞ:** `http://localhost:5000`  
**DOĞRU:** `http://localhost` veya `http://localhost:80`

IIS'de port 5000 kullanılmaz! IIS varsayılan olarak port 80 kullanır.

---

### ❌ Sorun 2: Veritabanı oluşturulmuyor

Veritabanı otomatik oluşturulmaz. Manuel olarak migration çalıştırmanız gerekir.

---

## ⚡ Tek Komutla Deployment

### Yöntem 1: Otomatik Script (ÖNERİLEN)

```powershell
# PowerShell'i Administrator olarak açın

# 1. Veritabanını oluştur
.\create-database.ps1 -SeedData

# 2. API'yi IIS'e deploy et
.\deploy-to-iis.ps1 -CreateDatabase -EnableSwagger

# 3. Test et
Start-Process "http://localhost/health"
Start-Process "http://localhost/swagger"
```

**Bu kadar! 🎉**

---

## 📋 Manuel Deployment (Adım Adım)

### Adım 1: Ön Gereksinimler

```powershell
# ASP.NET Core Hosting Bundle kurulu mu?
dotnet --list-runtimes

# Yoksa indir ve kur:
# https://dotnet.microsoft.com/download/dotnet/10.0
# "ASP.NET Core Runtime 10.0.x - Windows Hosting Bundle"
```

### Adım 2: Veritabanını Oluştur

```powershell
# Yöntem A: PowerShell Script (Kolay)
.\create-database.ps1

# Yöntem B: Entity Framework (Manuel)
cd .\src\SporSalonuRandevuSistemi.Infrastructure
dotnet ef database update --startup-project ..\SporSalonuRandevuSistemi.API

# Yöntem C: SQL Script (En Güvenli)
dotnet ef migrations script --output migration.sql --idempotent
# migration.sql dosyasını SQL Server Management Studio'da çalıştır
```

### Adım 3: API'yi Publish Et

```powershell
dotnet publish .\src\SporSalonuRandevuSistemi.API\SporSalonuRandevuSistemi.API.csproj `
    -c Release `
    -o .\publish
```

### Adım 4: IIS'de Site Oluştur

```powershell
# PowerShell'i Administrator olarak açın

Import-Module WebAdministration

# Application Pool oluştur
New-WebAppPool -Name "SporSalonuAppPool"
Set-ItemProperty "IIS:\AppPools\SporSalonuAppPool" -Name "managedRuntimeVersion" -Value ""

# Site oluştur
New-Website -Name "SporSalonuAPI" `
    -PhysicalPath "C:\inetpub\wwwroot\SporSalonuAPI" `
    -ApplicationPool "SporSalonuAppPool" `
    -Port 80
```

### Adım 5: Dosyaları Kopyala

```powershell
# Hedef klasörü oluştur
New-Item -ItemType Directory -Path "C:\inetpub\wwwroot\SporSalonuAPI" -Force

# Dosyaları kopyala
Copy-Item -Path ".\publish\*" -Destination "C:\inetpub\wwwroot\SporSalonuAPI" -Recurse -Force

# Logs klasörü oluştur
New-Item -ItemType Directory -Path "C:\inetpub\wwwroot\SporSalonuAPI\logs" -Force
```

### Adım 6: web.config Oluştur

`C:\inetpub\wwwroot\SporSalonuAPI\web.config` dosyasını oluşturun:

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

### Adım 7: İzinleri Ayarla

```powershell
# IIS kullanıcılarına izin ver
icacls "C:\inetpub\wwwroot\SporSalonuAPI" /grant "IIS_IUSRS:(OI)(CI)RX" /T
icacls "C:\inetpub\wwwroot\SporSalonuAPI\logs" /grant "IIS_IUSRS:(OI)(CI)M" /T
```

### Adım 8: Site'ı Başlat

```powershell
Start-WebAppPool -Name "SporSalonuAppPool"
Start-Website -Name "SporSalonuAPI"
```

### Adım 9: Test Et

```powershell
# Health check
Invoke-WebRequest -Uri "http://localhost/health"

# Tarayıcıda aç
Start-Process "http://localhost/health"
```

---

## 🔍 Sorun Giderme

### API Çalışmıyor

```powershell
# 1. Application Pool çalışıyor mu?
Get-WebAppPoolState -Name "SporSalonuAppPool"

# 2. Site çalışıyor mu?
Get-Website | Where-Object {$_.Name -eq "SporSalonuAPI"}

# 3. Log dosyalarını kontrol et
Get-Content "C:\inetpub\wwwroot\SporSalonuAPI\logs\stdout*.log" -Tail 50

# 4. Windows Event Log'u kontrol et
Get-EventLog -LogName Application -Source "IIS*" -Newest 20
```

### Veritabanı Bağlantı Hatası

```powershell
# SQL Server'a bağlanabilir misiniz?
sqlcmd -S 45.13.190.241 -U sa -P "#Kodla1308?" -Q "SELECT @@VERSION"

# Firewall açık mı?
Test-NetConnection -ComputerName 45.13.190.241 -Port 1433

# Veritabanı var mı?
sqlcmd -S 45.13.190.241 -U sa -P "#Kodla1308?" -Q "SELECT name FROM sys.databases WHERE name = 'SporSalonuRandevuDB'"
```

### Swagger Açılmıyor

Production'da Swagger varsayılan olarak kapalıdır. Açmak için:

**Yöntem 1: Script ile**
```powershell
.\deploy-to-iis.ps1 -EnableSwagger
```

**Yöntem 2: Manuel**

`appsettings.json` dosyasına ekleyin:
```json
{
  "EnableSwagger": true
}
```

`Program.cs` dosyasını düzenleyin:
```csharp
// Swagger'ı her zaman aç
app.UseSwagger();
app.UseSwaggerUI();
```

---

## 📊 Doğru URL'ler

| Servis | URL | Açıklama |
|--------|-----|----------|
| Health Check | `http://localhost/health` | API çalışıyor mu? |
| Swagger UI | `http://localhost/swagger` | API dokümantasyonu |
| API Base | `http://localhost/api` | API endpoint'leri |
| Sunucu IP | `http://45.13.190.241` | Dış erişim |

---

## 🎯 Hızlı Komutlar

```powershell
# API'yi yeniden başlat
Restart-WebAppPool -Name "SporSalonuAppPool"

# Log'ları temizle
Remove-Item "C:\inetpub\wwwroot\SporSalonuAPI\logs\*.log"

# Health check
Invoke-WebRequest -Uri "http://localhost/health"

# Veritabanı tabloları
sqlcmd -S 45.13.190.241 -U sa -P "#Kodla1308?" -d SporSalonuRandevuDB -Q "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES"

# IIS'i yeniden başlat (son çare)
iisreset
```

---

## 📞 Yardım

Sorun devam ediyorsa:

1. **Log dosyalarını kontrol edin:**
   - `C:\inetpub\wwwroot\SporSalonuAPI\logs\stdout*.log`
   - Windows Event Viewer → Application Log

2. **Detaylı rehberi okuyun:**
   - `IIS_DEPLOYMENT_TROUBLESHOOTING.md`

3. **Script'leri kullanın:**
   - `deploy-to-iis.ps1` - Otomatik deployment
   - `create-database.ps1` - Veritabanı oluşturma

---

## ✅ Başarı Kontrol Listesi

- [ ] ASP.NET Core Hosting Bundle kurulu
- [ ] SQL Server'a bağlanabiliyor
- [ ] Veritabanı oluşturuldu
- [ ] Migration'lar çalıştırıldı
- [ ] IIS Application Pool oluşturuldu
- [ ] IIS Site oluşturuldu
- [ ] Dosyalar kopyalandı
- [ ] web.config oluşturuldu
- [ ] İzinler ayarlandı
- [ ] Health check başarılı: `http://localhost/health`
- [ ] Swagger açılıyor (opsiyonel): `http://localhost/swagger`

**Hepsi tamamsa, deployment başarılı! 🎉**
