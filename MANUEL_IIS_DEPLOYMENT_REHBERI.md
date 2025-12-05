# 📘 Manuel IIS Deployment Rehberi - Uzak Sunucu

Bu rehber, uzak bir Windows Server'da IIS üzerinde ASP.NET Core API'nizi sıfırdan yayınlamanız için gereken **TÜM** adımları içerir.

---

## 📋 İçindekiler

1. [Ön Hazırlık - Yerel Bilgisayarda](#1-ön-hazırlık---yerel-bilgisayarda)
2. [Sunucu Gereksinimleri](#2-sunucu-gereksinimleri)
3. [IIS Kurulumu ve Yapılandırması](#3-iis-kurulumu-ve-yapılandırması)
4. [ASP.NET Core Hosting Bundle Kurulumu](#4-aspnet-core-hosting-bundle-kurulumu)
5. [Veritabanı Oluşturma](#5-veritabanı-oluşturma)
6. [Dosyaların Sunucuya Aktarılması](#6-dosyaların-sunucuya-aktarılması)
7. [IIS Site ve Application Pool Oluşturma](#7-iis-site-ve-application-pool-oluşturma)
8. [Klasör İzinlerinin Ayarlanması](#8-klasör-i̇zinlerinin-ayarlanması)
9. [web.config Yapılandırması](#9-webconfig-yapılandırması)
10. [Firewall Ayarları](#10-firewall-ayarları)
11. [Test ve Doğrulama](#11-test-ve-doğrulama)
12. [Sorun Giderme](#12-sorun-giderme)

---

## 1. Ön Hazırlık - Yerel Bilgisayarda

### 1.1. API'yi Publish Edin

Yerel bilgisayarınızda PowerShell veya CMD açın:

```powershell
# Proje klasörüne gidin
cd C:\SporSistemProje

# Release modunda publish edin
dotnet publish .\src\SporSalonuRandevuSistemi.API\SporSalonuRandevuSistemi.API.csproj `
    -c Release `
    -o .\publish `
    --self-contained false `
    -r win-x64

# Başarılı olursa "publish" klasöründe tüm dosyalar hazır olacak
```

**Kontrol:** `.\publish` klasöründe şu dosyalar olmalı:
- `SporSalonuRandevuSistemi.API.dll`
- `appsettings.json`
- `appsettings.Production.json` (varsa)
- Diğer DLL'ler ve bağımlılıklar

### 1.2. Publish Klasörünü Sıkıştırın

```powershell
# ZIP dosyası oluşturun
Compress-Archive -Path .\publish\* -DestinationPath .\api-deployment.zip -Force
```

**Sonuç:** `api-deployment.zip` dosyası oluşacak (yaklaşık 50-100 MB)

---

## 2. Sunucu Gereksinimleri

### 2.1. Sunucu Bilgileri

**Sunucu IP:** 45.13.190.241  
**İşletim Sistemi:** Windows Server 2016/2019/2022  
**SQL Server:** Aynı sunucuda veya erişilebilir

### 2.2. Gerekli Yazılımlar

- [x] Windows Server (2016 veya üzeri)
- [x] IIS (Internet Information Services)
- [x] .NET 10.0 Runtime
- [x] ASP.NET Core Hosting Bundle 10.0
- [x] SQL Server (kurulu ve erişilebilir)

### 2.3. Sunucuya Bağlanma

**Yöntem 1: Remote Desktop (RDP)**
```
1. Windows + R tuşlarına basın
2. "mstsc" yazın ve Enter'a basın
3. Bilgisayar: 45.13.190.241
4. Kullanıcı adı ve şifrenizi girin
5. Bağlan'a tıklayın
```

**Yöntem 2: PowerShell Remoting**
```powershell
Enter-PSSession -ComputerName 45.13.190.241 -Credential (Get-Credential)
```

---

## 3. IIS Kurulumu ve Yapılandırması

### 3.1. IIS'in Kurulu Olup Olmadığını Kontrol Edin

Sunucuda PowerShell açın (Administrator olarak):

```powershell
Get-WindowsFeature -Name Web-Server
```

**Sonuç:**
- `Installed` ise IIS kurulu ✅
- `Available` ise IIS kurulu değil ❌

### 3.2. IIS Kurulumu (Eğer Kurulu Değilse)

**Yöntem 1: PowerShell ile (Hızlı)**

```powershell
# IIS'i ve gerekli özellikleri kurun
Install-WindowsFeature -Name Web-Server -IncludeManagementTools
Install-WindowsFeature -Name Web-Asp-Net45
Install-WindowsFeature -Name Web-WebSockets
Install-WindowsFeature -Name Web-Http-Redirect
Install-WindowsFeature -Name Web-Custom-Logging

# Kurulumu doğrulayın
Get-Service W3SVC
```

**Yöntem 2: Server Manager ile (GUI)**

```
1. Server Manager'ı açın
2. "Add Roles and Features" tıklayın
3. "Role-based or feature-based installation" seçin
4. Sunucunuzu seçin
5. "Web Server (IIS)" işaretleyin
6. "Add Features" tıklayın
7. Next > Next > Install
8. Kurulum tamamlanana kadar bekleyin
```

### 3.3. IIS Manager'ı Açın

```
1. Windows tuşuna basın
2. "IIS" yazın
3. "Internet Information Services (IIS) Manager" açın
```

---

## 4. ASP.NET Core Hosting Bundle Kurulumu

### 4.1. Mevcut Runtime'ları Kontrol Edin

```powershell
dotnet --list-runtimes
```

**Aradığınız:** `Microsoft.AspNetCore.App 10.0.x`

### 4.2. Hosting Bundle İndirin

**Seçenek 1: Doğrudan Sunucuda İndirin**

```
1. Sunucuda tarayıcı açın
2. https://dotnet.microsoft.com/download/dotnet/10.0 adresine gidin
3. "ASP.NET Core Runtime 10.0.x" bölümünü bulun
4. "Hosting Bundle" linkine tıklayın (Windows için)
5. İndirilen dosya: dotnet-hosting-10.0.x-win.exe
```

**Seçenek 2: Yerel Bilgisayardan Aktarın**

```powershell
# Yerel bilgisayarda indirin, sonra RDP ile sunucuya kopyalayın
```

### 4.3. Hosting Bundle'ı Kurun

```
1. dotnet-hosting-10.0.x-win.exe dosyasını çalıştırın
2. "I agree to the license terms" işaretleyin
3. "Install" tıklayın
4. Kurulum tamamlanana kadar bekleyin (5-10 dakika)
5. "Close" tıklayın
```

### 4.4. IIS'i Yeniden Başlatın (ÖNEMLİ!)

```powershell
# IIS'i yeniden başlatın (hosting bundle'ın tanınması için)
net stop was /y
net start w3svc

# VEYA
iisreset
```

### 4.5. Kurulumu Doğrulayın

```powershell
dotnet --list-runtimes
```

**Görmeli:** 
```
Microsoft.AspNetCore.App 10.0.x [C:\Program Files\dotnet\shared\Microsoft.AspNetCore.App]
Microsoft.NETCore.App 10.0.x [C:\Program Files\dotnet\shared\Microsoft.NETCore.App]
```

---

## 5. Veritabanı Oluşturma

### 5.1. SQL Server Bağlantısını Test Edin

```powershell
# SQL Server'a bağlanabilir misiniz?
sqlcmd -S 45.13.190.241 -U sa -P "#Kodla1308?" -Q "SELECT @@VERSION"
```

**Başarılı ise:** SQL Server sürüm bilgisi görünecek  
**Başarısız ise:** Bağlantı ayarlarını kontrol edin

### 5.2. Veritabanını Oluşturun

**Yöntem 1: SQL Server Management Studio (SSMS)**

```
1. SSMS'i açın
2. Server: 45.13.190.241
3. Authentication: SQL Server Authentication
4. Login: sa
5. Password: #Kodla1308?
6. Connect tıklayın
7. Databases'e sağ tıklayın > New Database
8. Database name: SporSalonuRandevuDB
9. Collation: Turkish_CI_AS
10. OK tıklayın
```

**Yöntem 2: sqlcmd ile**

```powershell
sqlcmd -S 45.13.190.241 -U sa -P "#Kodla1308?" -Q "CREATE DATABASE SporSalonuRandevuDB COLLATE Turkish_CI_AS"
```

### 5.3. Migration Script'ini Oluşturun (Yerel Bilgisayarda)

```powershell
# Yerel bilgisayarınızda
cd C:\SporSistemProje

# Migration script'ini oluşturun
dotnet ef migrations script `
    --project .\src\SporSalonuRandevuSistemi.Infrastructure\SporSalonuRandevuSistemi.Infrastructure.csproj `
    --startup-project .\src\SporSalonuRandevuSistemi.API\SporSalonuRandevuSistemi.API.csproj `
    --output migration.sql `
    --idempotent

# migration.sql dosyası oluşacak
```

### 5.4. Migration Script'ini Çalıştırın

**Yöntem 1: SSMS ile**

```
1. SSMS'de SporSalonuRandevuDB'yi seçin
2. File > Open > File
3. migration.sql dosyasını seçin
4. Execute (F5) tıklayın
5. Tamamlanana kadar bekleyin
```

**Yöntem 2: sqlcmd ile**

```powershell
# migration.sql dosyasını sunucuya kopyalayın, sonra:
sqlcmd -S 45.13.190.241 -U sa -P "#Kodla1308?" -d SporSalonuRandevuDB -i migration.sql
```

### 5.5. Tabloları Doğrulayın

```powershell
sqlcmd -S 45.13.190.241 -U sa -P "#Kodla1308?" -d SporSalonuRandevuDB -Q "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES"
```

**Görmeli:** Tenants, Users, Appointments, vb. tablolar

---

## 6. Dosyaların Sunucuya Aktarılması

### 6.1. Hedef Klasörü Oluşturun

Sunucuda PowerShell açın:

```powershell
# API için klasör oluşturun
New-Item -ItemType Directory -Path "C:\inetpub\wwwroot\SporSalonuAPI" -Force

# Logs klasörü oluşturun
New-Item -ItemType Directory -Path "C:\inetpub\wwwroot\SporSalonuAPI\logs" -Force
```

### 6.2. Dosyaları Aktarın

**Yöntem 1: RDP ile Kopyala-Yapıştır**

```
1. Yerel bilgisayarda api-deployment.zip dosyasını kopyalayın (Ctrl+C)
2. RDP ile sunucuya bağlanın
3. Sunucuda C:\inetpub\wwwroot\SporSalonuAPI klasörüne gidin
4. Yapıştırın (Ctrl+V)
5. ZIP dosyasına sağ tıklayın > Extract All
6. Extract tıklayın
```

**Yöntem 2: PowerShell ile (Ağ Paylaşımı)**

```powershell
# Yerel bilgisayarda
Copy-Item -Path ".\api-deployment.zip" -Destination "\\45.13.190.241\C$\inetpub\wwwroot\SporSalonuAPI\" -Credential (Get-Credential)

# Sunucuda
Expand-Archive -Path "C:\inetpub\wwwroot\SporSalonuAPI\api-deployment.zip" -DestinationPath "C:\inetpub\wwwroot\SporSalonuAPI" -Force
```

**Yöntem 3: FTP/SFTP**

```
1. FileZilla veya WinSCP kullanın
2. Host: 45.13.190.241
3. Dosyaları C:\inetpub\wwwroot\SporSalonuAPI klasörüne yükleyin
```

### 6.3. Dosyaları Doğrulayın

```powershell
# Ana DLL dosyası var mı?
Test-Path "C:\inetpub\wwwroot\SporSalonuAPI\SporSalonuRandevuSistemi.API.dll"

# Tüm dosyaları listeleyin
Get-ChildItem "C:\inetpub\wwwroot\SporSalonuAPI" | Select-Object Name, Length
```

**Görmeli:**
- SporSalonuRandevuSistemi.API.dll
- appsettings.json
- web.config (yoksa sonraki adımda oluşturacağız)
- Diğer DLL'ler

---

## 7. IIS Site ve Application Pool Oluşturma

### 7.1. IIS Manager'ı Açın

```
1. Windows tuşuna basın
2. "IIS" yazın
3. "Internet Information Services (IIS) Manager" açın
```

### 7.2. Application Pool Oluşturun

```
1. Sol panelde "Application Pools" tıklayın
2. Sağ panelde "Add Application Pool..." tıklayın
3. Ayarlar:
   - Name: SporSalonuAppPool
   - .NET CLR version: No Managed Code (ÖNEMLİ!)
   - Managed pipeline mode: Integrated
   - Start application pool immediately: ✓
4. OK tıklayın
```

### 7.3. Application Pool Gelişmiş Ayarları

```
1. "SporSalonuAppPool" üzerine sağ tıklayın
2. "Advanced Settings..." seçin
3. Şu ayarları yapın:

   General:
   - .NET CLR Version: No Managed Code
   - Managed Pipeline Mode: Integrated
   - Start Mode: AlwaysRunning (opsiyonel, performans için)
   
   Process Model:
   - Identity: ApplicationPoolIdentity (varsayılan)
   - Idle Time-out (minutes): 20 (veya 0 = sınırsız)
   - Maximum Worker Processes: 1
   
   Recycling:
   - Regular Time Interval (minutes): 1740 (29 saat)
   
4. OK tıklayın
```

### 7.4. Web Site Oluşturun

```
1. Sol panelde "Sites" tıklayın
2. Sağ panelde "Add Website..." tıklayın
3. Ayarlar:
   - Site name: SporSalonuAPI
   - Application pool: SporSalonuAppPool (dropdown'dan seçin)
   - Physical path: C:\inetpub\wwwroot\SporSalonuAPI (Browse ile seçin)
   
   Binding:
   - Type: http
   - IP address: All Unassigned (veya 45.13.190.241)
   - Port: 80
   - Host name: (boş bırakın veya domain adınız)
   
4. OK tıklayın
```

### 7.5. Default Web Site'ı Durdurun (Çakışma Olmasın)

```
1. Sol panelde "Sites" > "Default Web Site" seçin
2. Sağ panelde "Stop" tıklayın
```

### 7.6. Site'ı Başlatın

```
1. Sol panelde "Sites" > "SporSalonuAPI" seçin
2. Sağ panelde "Start" tıklayın (veya "Restart")
```

---

## 8. Klasör İzinlerinin Ayarlanması

### 8.1. IIS Kullanıcılarına İzin Verin

**Yöntem 1: Windows Explorer ile (GUI)**

```
1. C:\inetpub\wwwroot\SporSalonuAPI klasörüne gidin
2. Klasöre sağ tıklayın > Properties
3. Security sekmesine gidin
4. Edit tıklayın
5. Add tıklayın
6. "IIS_IUSRS" yazın > Check Names > OK
7. Permissions:
   - Read & execute: ✓
   - List folder contents: ✓
   - Read: ✓
8. Apply > OK

9. Aynı işlemi "IUSR" kullanıcısı için tekrarlayın
```

**Yöntem 2: PowerShell ile (Hızlı)**

```powershell
# Ana klasöre okuma izni
icacls "C:\inetpub\wwwroot\SporSalonuAPI" /grant "IIS_IUSRS:(OI)(CI)RX" /T
icacls "C:\inetpub\wwwroot\SporSalonuAPI" /grant "IUSR:(OI)(CI)RX" /T

# Logs klasörüne yazma izni
icacls "C:\inetpub\wwwroot\SporSalonuAPI\logs" /grant "IIS_IUSRS:(OI)(CI)M" /T
icacls "C:\inetpub\wwwroot\SporSalonuAPI\logs" /grant "IUSR:(OI)(CI)M" /T
```

**İzin Açıklamaları:**
- `(OI)` = Object Inherit (alt klasörlere uygula)
- `(CI)` = Container Inherit (yeni dosyalara uygula)
- `RX` = Read & Execute
- `M` = Modify (okuma, yazma, silme)

### 8.2. İzinleri Doğrulayın

```powershell
# İzinleri listeleyin
icacls "C:\inetpub\wwwroot\SporSalonuAPI"
```

**Görmeli:**
```
IIS_IUSRS:(OI)(CI)(RX)
IUSR:(OI)(CI)(RX)
```

---

## 9. web.config Yapılandırması

### 9.1. web.config Dosyası Oluşturun

**Yöntem 1: Notepad ile**

```
1. C:\inetpub\wwwroot\SporSalonuAPI klasörüne gidin
2. Sağ tıklayın > New > Text Document
3. Adını "web.config" yapın (uzantıyı .txt'den .config'e değiştirin)
4. Dosyayı Notepad ile açın
5. Aşağıdaki içeriği yapıştırın
6. Kaydedin (Ctrl+S)
```

**Yöntem 2: PowerShell ile**

```powershell
$webConfigContent = @"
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
      <httpCompression>
        <dynamicTypes>
          <add mimeType="application/json" enabled="true" />
          <add mimeType="application/javascript" enabled="true" />
        </dynamicTypes>
      </httpCompression>
      <httpProtocol>
        <customHeaders>
          <remove name="X-Powered-By" />
          <add name="X-Content-Type-Options" value="nosniff" />
          <add name="X-Frame-Options" value="SAMEORIGIN" />
          <add name="X-XSS-Protection" value="1; mode=block" />
        </customHeaders>
      </httpProtocol>
    </system.webServer>
  </location>
</configuration>
"@

$webConfigContent | Out-File -FilePath "C:\inetpub\wwwroot\SporSalonuAPI\web.config" -Encoding UTF8 -Force
```

### 9.2. web.config Önemli Ayarları

**processPath:** `dotnet` (ASP.NET Core için)  
**arguments:** `.\SporSalonuRandevuSistemi.API.dll` (ana DLL dosyanız)  
**stdoutLogEnabled:** `true` (hata ayıklama için)  
**stdoutLogFile:** `.\logs\stdout` (log dosyası konumu)  
**hostingModel:** `inprocess` (daha hızlı performans)  
**ASPNETCORE_ENVIRONMENT:** `Production` (production modu)

### 9.3. Swagger'ı Etkinleştirmek İçin (Opsiyonel)

appsettings.json dosyasını düzenleyin:

```powershell
# Dosyayı açın
notepad "C:\inetpub\wwwroot\SporSalonuAPI\appsettings.json"

# En alta ekleyin (son } işaretinden önce):
,
"EnableSwagger": true
```

**VEYA** Program.cs'i düzenleyin (daha kalıcı):
```csharp
// Swagger'ı her zaman aç
app.UseSwagger();
app.UseSwaggerUI();
```

---

## 10. Firewall Ayarları

### 10.1. Windows Firewall'da HTTP Portunu Açın

**Yöntem 1: Windows Firewall GUI**

```
1. Windows tuşuna basın
2. "Windows Defender Firewall" yazın ve açın
3. Sol panelde "Advanced settings" tıklayın
4. "Inbound Rules" seçin
5. Sağ panelde "New Rule..." tıklayın
6. Rule Type: Port > Next
7. Protocol: TCP
8. Specific local ports: 80
9. Next
10. Action: Allow the connection > Next
11. Profile: Domain, Private, Public (hepsini işaretleyin) > Next
12. Name: HTTP Port 80 for IIS
13. Finish
```

**Yöntem 2: PowerShell ile (Hızlı)**

```powershell
# HTTP (Port 80) için kural ekleyin
New-NetFirewallRule -DisplayName "HTTP Port 80" -Direction Inbound -LocalPort 80 -Protocol TCP -Action Allow

# HTTPS (Port 443) için de ekleyin (gelecekte SSL için)
New-NetFirewallRule -DisplayName "HTTPS Port 443" -Direction Inbound -LocalPort 443 -Protocol TCP -Action Allow
```

### 10.2. Firewall Kuralını Doğrulayın

```powershell
Get-NetFirewallRule -DisplayName "HTTP Port 80"
```

### 10.3. Sunucu Sağlayıcısının Firewall'unu Kontrol Edin

Eğer sunucu bir hosting sağlayıcısındaysa (örn: DigitalOcean, AWS, Azure):

```
1. Hosting panel'e giriş yapın
2. Firewall/Security Groups bölümüne gidin
3. Port 80 (HTTP) ve 443 (HTTPS) için inbound kuralları ekleyin
4. Source: 0.0.0.0/0 (tüm IP'ler) veya belirli IP'ler
```

---

## 11. Test ve Doğrulama

### 11.1. IIS'i Yeniden Başlatın

```powershell
iisreset
```

### 11.2. Application Pool'un Çalıştığını Kontrol Edin

**GUI ile:**
```
1. IIS Manager'ı açın
2. Application Pools > SporSalonuAppPool
3. Status: Started olmalı
4. Değilse, sağ tıklayın > Start
```

**PowerShell ile:**
```powershell
Get-WebAppPoolState -Name "SporSalonuAppPool"
# Sonuç: Started olmalı
```

### 11.3. Site'ın Çalıştığını Kontrol Edin

```powershell
Get-Website | Where-Object {$_.Name -eq "SporSalonuAPI"}
# State: Started olmalı
```

### 11.4. Health Check Testi

**Sunucuda (localhost):**
```powershell
Invoke-WebRequest -Uri "http://localhost/health" -UseBasicParsing
```

**Başarılı yanıt:**
```json
{
  "status": "healthy",
  "timestamp": "2024-01-01T12:00:00Z",
  "database": "connected"
}
```

**Tarayıcıda:**
```
http://localhost/health
```

### 11.5. Dış Erişim Testi

**Yerel bilgisayarınızdan:**
```powershell
Invoke-WebRequest -Uri "http://45.13.190.241/health" -UseBasicParsing
```

**Tarayıcıda:**
```
http://45.13.190.241/health
```

### 11.6. Swagger Testi (Eğer Etkinleştirdiyseniz)

```
http://localhost/swagger
http://45.13.190.241/swagger
```

### 11.7. API Endpoint Testi

```powershell
# Login endpoint'ini test edin
Invoke-WebRequest -Uri "http://localhost/api/auth/login" -Method POST -ContentType "application/json" -Body '{"email":"test@test.com","password":"test123"}' -UseBasicParsing
```

---

## 12. Sorun Giderme

### 12.1. HTTP Error 500.19 - Internal Server Error

**Neden:** web.config hatalı veya ASP.NET Core Module yüklü değil

**Çözüm:**
```powershell
# 1. ASP.NET Core Hosting Bundle'ı yeniden kurun
# 2. IIS'i yeniden başlatın
iisreset

# 3. web.config'i kontrol edin
notepad "C:\inetpub\wwwroot\SporSalonuAPI\web.config"
```

### 12.2. HTTP Error 502.5 - Process Failure

**Neden:** .NET Runtime bulunamıyor veya DLL eksik

**Çözüm:**
```powershell
# 1. Runtime'ı kontrol edin
dotnet --list-runtimes

# 2. Ana DLL'in varlığını kontrol edin
Test-Path "C:\inetpub\wwwroot\SporSalonuAPI\SporSalonuRandevuSistemi.API.dll"

# 3. Log dosyalarını kontrol edin
Get-Content "C:\inetpub\wwwroot\SporSalonuAPI\logs\stdout*.log" -Tail 50
```

### 12.3. HTTP Error 503 - Service Unavailable

**Neden:** Application Pool durmuş

**Çözüm:**
```powershell
# Application Pool'u başlatın
Start-WebAppPool -Name "SporSalonuAppPool"

# Otomatik başlatmayı etkinleştirin
Set-ItemProperty "IIS:\AppPools\SporSalonuAppPool" -Name "autoStart" -Value $true
```

### 12.4. Database Connection Error

**Neden:** Connection string yanlış veya SQL Server erişilemiyor

**Çözüm:**
```powershell
# 1. SQL Server bağlantısını test edin
sqlcmd -S 45.13.190.241 -U sa -P "#Kodla1308?" -Q "SELECT @@VERSION"

# 2. Veritabanının varlığını kontrol edin
sqlcmd -S 45.13.190.241 -U sa -P "#Kodla1308?" -Q "SELECT name FROM sys.databases WHERE name = 'SporSalonuRandevuDB'"

# 3. appsettings.json'daki connection string'i kontrol edin
notepad "C:\inetpub\wwwroot\SporSalonuAPI\appsettings.json"
```

### 12.5. Access Denied / Permission Denied

**Neden:** IIS kullanıcısının dosya izinleri yok

**Çözüm:**
```powershell
# İzinleri yeniden ayarlayın
icacls "C:\inetpub\wwwroot\SporSalonuAPI" /grant "IIS_IUSRS:(OI)(CI)RX" /T
icacls "C:\inetpub\wwwroot\SporSalonuAPI\logs" /grant "IIS_IUSRS:(OI)(CI)M" /T

# Application Pool'u yeniden başlatın
Restart-WebAppPool -Name "SporSalonuAppPool"
```

### 12.6. Log Dosyalarını Kontrol Etme

**ASP.NET Core stdout logs:**
```powershell
Get-Content "C:\inetpub\wwwroot\SporSalonuAPI\logs\stdout*.log" -Tail 100
```

**IIS logs:**
```powershell
Get-Content "C:\inetpub\logs\LogFiles\W3SVC1\*.log" -Tail 50
```

**Windows Event Log:**
```powershell
Get-EventLog -LogName Application -Source "IIS*" -Newest 20 | Format-List
```

### 12.7. Detaylı Hata Mesajları İçin

web.config'e ekleyin (sadece geliştirme için!):

```xml
<aspNetCore ... >
  <environmentVariables>
    <environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Development" />
  </environmentVariables>
</aspNetCore>
```

**UYARI:** Production'da mutlaka "Production" olarak değiştirin!

---

## 📋 Hızlı Kontrol Listesi

Deployment'ınızın başarılı olup olmadığını kontrol edin:

### Sunucu Hazırlığı
- [ ] Windows Server kurulu ve erişilebilir
- [ ] IIS kurulu ve çalışıyor
- [ ] ASP.NET Core Hosting Bundle 10.0 kurulu
- [ ] SQL Server erişilebilir

### Veritabanı
- [ ] SporSalonuRandevuDB veritabanı oluşturuldu
- [ ] Migration'lar çalıştırıldı
- [ ] Tablolar oluşturuldu (Tenants, Users, vb.)
- [ ] Connection string doğru

### Dosyalar
- [ ] Publish dosyaları sunucuya kopyalandı
- [ ] Ana DLL dosyası mevcut: SporSalonuRandevuSistemi.API.dll
- [ ] appsettings.json mevcut ve doğru
- [ ] web.config oluşturuldu
- [ ] logs klasörü oluşturuldu

### IIS Yapılandırması
- [ ] Application Pool oluşturuldu (SporSalonuAppPool)
- [ ] Application Pool ayarları: No Managed Code
- [ ] Web Site oluşturuldu (SporSalonuAPI)
- [ ] Site binding: Port 80
- [ ] Physical path doğru: C:\inetpub\wwwroot\SporSalonuAPI

### İzinler
- [ ] IIS_IUSRS kullanıcısına Read & Execute izni verildi
- [ ] IUSR kullanıcısına Read & Execute izni verildi
- [ ] logs klasörüne Modify izni verildi

### Firewall
- [ ] Windows Firewall'da Port 80 açık
- [ ] Hosting sağlayıcısının firewall'unda Port 80 açık

### Test
- [ ] Application Pool çalışıyor (Started)
- [ ] Web Site çalışıyor (Started)
- [ ] Health check başarılı: http://localhost/health
- [ ] Dış erişim çalışıyor: http://45.13.190.241/health
- [ ] Swagger açılıyor (opsiyonel): http://45.13.190.241/swagger

---

## 🎯 Başarı Kriterleri

Deployment başarılı sayılır eğer:

1. **Health check yanıt veriyor:**
   ```json
   {
     "status": "healthy",
     "database": "connected"
   }
   ```

2. **Swagger açılıyor** (etkinleştirdiyseniz):
   - http://45.13.190.241/swagger

3. **API endpoint'leri çalışıyor:**
   - Login, Register, vb. endpoint'ler yanıt veriyor

4. **Log dosyaları oluşuyor:**
   - C:\inetpub\wwwroot\SporSalonuAPI\logs\stdout*.log

5. **Hata yok:**
   - Event Viewer'da kritik hata yok
   - IIS log'larında 500 hatası yok

---

## 📞 Yardım ve Destek

### Yaygın Sorunlar

| Sorun | Çözüm |
|-------|-------|
| localhost:5000 çalışmıyor | Port 80 kullanın: http://localhost |
| 502.5 hatası | Hosting Bundle'ı kurun ve IIS'i yeniden başlatın |
| 503 hatası | Application Pool'u başlatın |
| Database error | Connection string'i kontrol edin |
| Access denied | Klasör izinlerini kontrol edin |

### Log Dosyaları

```powershell
# ASP.NET Core logs
Get-Content "C:\inetpub\wwwroot\SporSalonuAPI\logs\stdout*.log" -Tail 100

# IIS logs
Get-Content "C:\inetpub\logs\LogFiles\W3SVC1\*.log" -Tail 50

# Event Viewer
Get-EventLog -LogName Application -Newest 20
```

### Yeniden Başlatma

```powershell
# Application Pool'u yeniden başlat
Restart-WebAppPool -Name "SporSalonuAppPool"

# IIS'i yeniden başlat
iisreset

# Sunucuyu yeniden başlat (son çare)
Restart-Computer -Force
```

---

## 🚀 Sonraki Adımlar

Deployment başarılı olduktan sonra:

1. **SSL/HTTPS Kurulumu**
   - SSL sertifikası edinin (Let's Encrypt, Cloudflare, vb.)
   - IIS'de HTTPS binding ekleyin
   - HTTP'den HTTPS'e yönlendirme yapın

2. **Domain Bağlama**
   - DNS kayıtlarını güncelleyin
   - IIS'de host name ekleyin

3. **Monitoring ve Logging**
   - Application Insights veya benzeri araç kurun
   - Otomatik log temizleme ayarlayın

4. **Backup Stratejisi**
   - Veritabanı yedekleme planı oluşturun
   - Dosya yedekleme ayarlayın

5. **Güvenlik**
   - Firewall kurallarını sıkılaştırın
   - SQL Server güvenlik ayarlarını yapın
   - API rate limiting ekleyin

---

## ✅ Deployment Tamamlandı!

Tebrikler! API'niz artık IIS'de çalışıyor. 🎉

**API URL'niz:** http://45.13.190.241  
**Health Check:** http://45.13.190.241/health  
**Swagger:** http://45.13.190.241/swagger (etkinleştirdiyseniz)

Herhangi bir sorun yaşarsanız, log dosyalarını kontrol edin ve sorun giderme bölümüne bakın.
