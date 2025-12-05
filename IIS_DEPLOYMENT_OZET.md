# 🚀 IIS Deployment - Hızlı Özet Kart

## 📝 Adım Adım Özet

### 1️⃣ Yerel Bilgisayarda (5 dakika)
```powershell
# Publish et
dotnet publish .\src\SporSalonuRandevuSistemi.API\SporSalonuRandevuSistemi.API.csproj -c Release -o .\publish

# ZIP oluştur
Compress-Archive -Path .\publish\* -DestinationPath .\api-deployment.zip

# Migration script oluştur
dotnet ef migrations script --output migration.sql --idempotent
```

### 2️⃣ Sunucuda - Ön Hazırlık (10 dakika)
```powershell
# IIS kur (eğer yoksa)
Install-WindowsFeature -Name Web-Server -IncludeManagementTools

# ASP.NET Core Hosting Bundle kur
# https://dotnet.microsoft.com/download/dotnet/10.0
# "Hosting Bundle" indir ve kur

# IIS'i yeniden başlat
iisreset
```

### 3️⃣ Veritabanı (5 dakika)
```powershell
# Veritabanı oluştur
sqlcmd -S 45.13.190.241 -U sa -P "#Kodla1308?" -Q "CREATE DATABASE SporSalonuRandevuDB COLLATE Turkish_CI_AS"

# Migration'ları çalıştır
sqlcmd -S 45.13.190.241 -U sa -P "#Kodla1308?" -d SporSalonuRandevuDB -i migration.sql
```

### 4️⃣ Dosyalar (5 dakika)
```powershell
# Klasör oluştur
New-Item -ItemType Directory -Path "C:\inetpub\wwwroot\SporSalonuAPI" -Force
New-Item -ItemType Directory -Path "C:\inetpub\wwwroot\SporSalonuAPI\logs" -Force

# Dosyaları kopyala (RDP ile veya ağ paylaşımı)
# api-deployment.zip'i C:\inetpub\wwwroot\SporSalonuAPI'ye kopyala ve extract et
```

### 5️⃣ IIS Yapılandırma (5 dakika)
```powershell
Import-Module WebAdministration

# Application Pool oluştur
New-WebAppPool -Name "SporSalonuAppPool"
Set-ItemProperty "IIS:\AppPools\SporSalonuAppPool" -Name "managedRuntimeVersion" -Value ""

# Site oluştur
New-Website -Name "SporSalonuAPI" -PhysicalPath "C:\inetpub\wwwroot\SporSalonuAPI" -ApplicationPool "SporSalonuAppPool" -Port 80

# Default site'ı durdur
Stop-Website -Name "Default Web Site"
```

### 6️⃣ İzinler (2 dakika)
```powershell
# Klasör izinleri
icacls "C:\inetpub\wwwroot\SporSalonuAPI" /grant "IIS_IUSRS:(OI)(CI)RX" /T
icacls "C:\inetpub\wwwroot\SporSalonuAPI\logs" /grant "IIS_IUSRS:(OI)(CI)M" /T
```

### 7️⃣ web.config (2 dakika)
```powershell
# web.config oluştur
@"
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <location path="." inheritInChildApplications="false">
    <system.webServer>
      <handlers>
        <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
      </handlers>
      <aspNetCore processPath="dotnet" arguments=".\SporSalonuRandevuSistemi.API.dll" stdoutLogEnabled="true" stdoutLogFile=".\logs\stdout" hostingModel="inprocess">
        <environmentVariables>
          <environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Production" />
        </environmentVariables>
      </aspNetCore>
    </system.webServer>
  </location>
</configuration>
"@ | Out-File -FilePath "C:\inetpub\wwwroot\SporSalonuAPI\web.config" -Encoding UTF8
```

### 8️⃣ Firewall (1 dakika)
```powershell
# Port 80'i aç
New-NetFirewallRule -DisplayName "HTTP Port 80" -Direction Inbound -LocalPort 80 -Protocol TCP -Action Allow
```

### 9️⃣ Test (1 dakika)
```powershell
# Health check
Invoke-WebRequest -Uri "http://localhost/health"
Invoke-WebRequest -Uri "http://45.13.190.241/health"
```

---

## ⚡ Tek Komut Deployment (Tüm Adımlar)

```powershell
# SUNUCUDA ÇALIŞTIRIN (Administrator PowerShell)

# 1. Klasörleri oluştur
New-Item -ItemType Directory -Path "C:\inetpub\wwwroot\SporSalonuAPI\logs" -Force

# 2. Application Pool ve Site oluştur
Import-Module WebAdministration
New-WebAppPool -Name "SporSalonuAppPool"
Set-ItemProperty "IIS:\AppPools\SporSalonuAppPool" -Name "managedRuntimeVersion" -Value ""
New-Website -Name "SporSalonuAPI" -PhysicalPath "C:\inetpub\wwwroot\SporSalonuAPI" -ApplicationPool "SporSalonuAppPool" -Port 80
Stop-Website -Name "Default Web Site" -ErrorAction SilentlyContinue

# 3. İzinleri ayarla
icacls "C:\inetpub\wwwroot\SporSalonuAPI" /grant "IIS_IUSRS:(OI)(CI)RX" /T
icacls "C:\inetpub\wwwroot\SporSalonuAPI\logs" /grant "IIS_IUSRS:(OI)(CI)M" /T

# 4. Firewall'u aç
New-NetFirewallRule -DisplayName "HTTP Port 80" -Direction Inbound -LocalPort 80 -Protocol TCP -Action Allow -ErrorAction SilentlyContinue

# 5. IIS'i yeniden başlat
iisreset

Write-Host "Deployment hazır! Dosyaları C:\inetpub\wwwroot\SporSalonuAPI'ye kopyalayın." -ForegroundColor Green
```

---

## 🔍 Hızlı Kontrol Komutları

```powershell
# Application Pool durumu
Get-WebAppPoolState -Name "SporSalonuAppPool"

# Site durumu
Get-Website | Where-Object {$_.Name -eq "SporSalonuAPI"}

# Health check
Invoke-WebRequest -Uri "http://localhost/health"

# Log'ları görüntüle
Get-Content "C:\inetpub\wwwroot\SporSalonuAPI\logs\stdout*.log" -Tail 50

# IIS'i yeniden başlat
iisreset
```

---

## ❌ Yaygın Hatalar ve Hızlı Çözümler

| Hata | Çözüm |
|------|-------|
| **localhost:5000 çalışmıyor** | `http://localhost` kullanın (port 80) |
| **502.5 Process Failure** | Hosting Bundle kurun: `iisreset` |
| **503 Service Unavailable** | `Start-WebAppPool -Name "SporSalonuAppPool"` |
| **Database connection error** | Connection string kontrol, SQL Server erişilebilir mi? |
| **Access Denied** | İzinleri yeniden ayarlayın (icacls komutları) |
| **Swagger açılmıyor** | Production'da kapalı, appsettings.json'a `"EnableSwagger": true` ekleyin |

---

## 📂 Önemli Dosya Yolları

```
C:\inetpub\wwwroot\SporSalonuAPI\              # Ana klasör
├── SporSalonuRandevuSistemi.API.dll           # Ana DLL
├── appsettings.json                            # Ayarlar
├── web.config                                  # IIS yapılandırması
└── logs\                                       # Log dosyaları
    └── stdout*.log                             # ASP.NET Core log'ları

C:\inetpub\logs\LogFiles\W3SVC1\               # IIS log'ları
```

---

## 🎯 Başarı Kontrolü

✅ **Deployment başarılı eğer:**

1. Health check yanıt veriyor:
   ```
   http://45.13.190.241/health
   → {"status":"healthy","database":"connected"}
   ```

2. Application Pool çalışıyor:
   ```powershell
   Get-WebAppPoolState -Name "SporSalonuAppPool"
   → Started
   ```

3. Log dosyası oluşuyor:
   ```powershell
   Test-Path "C:\inetpub\wwwroot\SporSalonuAPI\logs\stdout*.log"
   → True
   ```

---

## 📞 Acil Durum Komutları

```powershell
# Her şeyi yeniden başlat
Restart-WebAppPool -Name "SporSalonuAppPool"
iisreset

# Log'ları temizle
Remove-Item "C:\inetpub\wwwroot\SporSalonuAPI\logs\*.log"

# İzinleri sıfırla
icacls "C:\inetpub\wwwroot\SporSalonuAPI" /reset /T

# Sunucuyu yeniden başlat (son çare!)
Restart-Computer -Force
```

---

## 📚 Detaylı Rehberler

- **Tam Rehber:** `MANUEL_IIS_DEPLOYMENT_REHBERI.md`
- **Sorun Giderme:** `IIS_DEPLOYMENT_TROUBLESHOOTING.md`
- **Hızlı Başlangıç:** `HIZLI_BASLANGIC.md`

---

**Toplam Süre:** ~35 dakika  
**Zorluk:** Orta  
**Gerekli Bilgi:** Windows Server, IIS, PowerShell temel bilgisi

🎉 **Başarılar!**
