# Manuel Kurulum Kılavuzu

Bu doküman, otomatik kurulum script'lerinin çalışmaması durumunda manuel kurulum adımlarını içerir.

## İçindekiler

1. [IIS Kurulumu](#1-iis-kurulumu)
2. [.NET 10.0 Runtime ve Hosting Bundle](#2-net-100-runtime-ve-hosting-bundle)
3. [URL Rewrite Module](#3-url-rewrite-module)
4. [SQL Server Kurulumu](#4-sql-server-kurulumu)

---

## 1. IIS Kurulumu

### Windows Server'da IIS Kurulumu

#### Yöntem 1: Server Manager ile

1. **Server Manager**'ı açın
2. **Manage** → **Add Roles and Features** seçin
3. **Next** ile ilerleyin
4. **Role-based or feature-based installation** seçin
5. Sunucunuzu seçin ve **Next**
6. **Server Roles** bölümünde **Web Server (IIS)** seçin
7. **Add Features** butonuna tıklayın
8. **Next** ile ilerleyin
9. **Role Services** bölümünde aşağıdaki özellikleri seçin:

**Common HTTP Features:**
- ✓ Default Document
- ✓ Directory Browsing
- ✓ HTTP Errors
- ✓ Static Content
- ✓ HTTP Redirection

**Health and Diagnostics:**
- ✓ HTTP Logging
- ✓ Custom Logging
- ✓ Logging Tools
- ✓ Request Monitor
- ✓ Tracing

**Performance:**
- ✓ Static Content Compression
- ✓ Dynamic Content Compression

**Security:**
- ✓ Request Filtering
- ✓ Basic Authentication
- ✓ Windows Authentication

**Application Development:**
- ✓ .NET Extensibility 4.8
- ✓ ASP.NET 4.8
- ✓ ISAPI Extensions
- ✓ ISAPI Filters
- ✓ WebSocket Protocol

**Management Tools:**
- ✓ IIS Management Console
- ✓ IIS Management Scripts and Tools

10. **Install** butonuna tıklayın
11. Kurulum tamamlanana kadar bekleyin
12. **Close** butonuna tıklayın

#### Yöntem 2: PowerShell ile

```powershell
# Administrator olarak PowerShell açın
Install-WindowsFeature -Name Web-Server -IncludeManagementTools
Install-WindowsFeature -Name Web-Common-Http
Install-WindowsFeature -Name Web-Default-Doc
Install-WindowsFeature -Name Web-Dir-Browsing
Install-WindowsFeature -Name Web-Http-Errors
Install-WindowsFeature -Name Web-Static-Content
Install-WindowsFeature -Name Web-Http-Redirect
Install-WindowsFeature -Name Web-Health
Install-WindowsFeature -Name Web-Http-Logging
Install-WindowsFeature -Name Web-Custom-Logging
Install-WindowsFeature -Name Web-Log-Libraries
Install-WindowsFeature -Name Web-Request-Monitor
Install-WindowsFeature -Name Web-Http-Tracing
Install-WindowsFeature -Name Web-Performance
Install-WindowsFeature -Name Web-Stat-Compression
Install-WindowsFeature -Name Web-Dyn-Compression
Install-WindowsFeature -Name Web-Security
Install-WindowsFeature -Name Web-Filtering
Install-WindowsFeature -Name Web-Basic-Auth
Install-WindowsFeature -Name Web-Windows-Auth
Install-WindowsFeature -Name Web-App-Dev
Install-WindowsFeature -Name Web-Net-Ext45
Install-WindowsFeature -Name Web-Asp-Net45
Install-WindowsFeature -Name Web-ISAPI-Ext
Install-WindowsFeature -Name Web-ISAPI-Filter
Install-WindowsFeature -Name Web-WebSockets
Install-WindowsFeature -Name Web-Mgmt-Tools
Install-WindowsFeature -Name Web-Mgmt-Console
```

### IIS Kurulumunu Doğrulama

1. Tarayıcıda `http://localhost` adresine gidin
2. IIS varsayılan sayfasını görmelisiniz
3. Veya PowerShell'de:
```powershell
Get-Service W3SVC
# Status: Running olmalı
```

---

## 2. .NET 10.0 Runtime ve Hosting Bundle

### İndirme

1. Tarayıcıda şu adresi açın:
   ```
   https://dotnet.microsoft.com/download/dotnet/10.0
   ```

2. **ASP.NET Core Runtime 10.0.x** bölümünü bulun

3. **Hosting Bundle** linkine tıklayın
   - Dosya adı: `dotnet-hosting-10.0.x-win.exe` şeklinde olacak

### Kurulum

1. İndirilen `dotnet-hosting-10.0.x-win.exe` dosyasını çalıştırın

2. **Install** butonuna tıklayın

3. Kurulum tamamlanana kadar bekleyin

4. **Close** butonuna tıklayın

5. **IIS'i yeniden başlatın:**
   ```powershell
   net stop was /y
   net start w3svc
   ```

### Kurulumu Doğrulama

```powershell
# .NET versiyonunu kontrol et
dotnet --version

# ASP.NET Core Runtime'ı kontrol et
dotnet --list-runtimes

# Çıktıda şunları görmelisiniz:
# Microsoft.AspNetCore.App 10.0.x [...]
# Microsoft.NETCore.App 10.0.x [...]
```

### ASP.NET Core Module Kontrolü

```powershell
# IIS'te module'ü kontrol et
Get-WebGlobalModule -Name "AspNetCoreModuleV2"

# Çıktı:
# Name                       : AspNetCoreModuleV2
# Image                      : aspnetcorev2.dll
```

---

## 3. URL Rewrite Module

### İndirme

1. Tarayıcıda şu adresi açın:
   ```
   https://www.iis.net/downloads/microsoft/url-rewrite
   ```

2. **Install this extension** butonuna tıklayın

3. Veya doğrudan indirme linki:
   ```
   https://download.microsoft.com/download/1/2/8/128E2E22-C1B9-44A4-BE2A-5859ED1D4592/rewrite_amd64_en-US.msi
   ```

### Kurulum

1. İndirilen `rewrite_amd64_en-US.msi` dosyasını çalıştırın

2. **I accept the terms in the License Agreement** seçin

3. **Install** butonuna tıklayın

4. UAC uyarısında **Yes** seçin

5. Kurulum tamamlanana kadar bekleyin

6. **Finish** butonuna tıklayın

### Kurulumu Doğrulama

1. **IIS Manager**'ı açın

2. Bir site seçin

3. **URL Rewrite** ikonunu görmelisiniz

4. Veya PowerShell'de:
```powershell
Test-Path "C:\Program Files\IIS\Microsoft URL Rewrite"
# True dönmeli
```

---

## 4. SQL Server Kurulumu

### SQL Server Express (Ücretsiz)

Eğer SQL Server kurulu değilse, SQL Server Express kullanabilirsiniz:

1. Tarayıcıda şu adresi açın:
   ```
   https://www.microsoft.com/sql-server/sql-server-downloads
   ```

2. **Download now** butonuna tıklayın (Express edition)

3. İndirilen dosyayı çalıştırın

4. **Basic** kurulum tipini seçin

5. Lisans sözleşmesini kabul edin

6. Kurulum konumunu seçin

7. **Install** butonuna tıklayın

8. Kurulum tamamlanana kadar bekleyin

### SQL Server Management Studio (SSMS) - Opsiyonel

1. Tarayıcıda şu adresi açın:
   ```
   https://docs.microsoft.com/sql/ssms/download-sql-server-management-studio-ssms
   ```

2. **Download SSMS** linkine tıklayın

3. İndirilen dosyayı çalıştırın ve kurulumu tamamlayın

### SQL Server Bağlantısını Test Etme

#### PowerShell ile:

```powershell
# SQL Server servisini kontrol et
Get-Service MSSQLSERVER

# Bağlantıyı test et
$connectionString = "Server=localhost;Database=master;Integrated Security=True;TrustServerCertificate=True"
$connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
try {
    $connection.Open()
    Write-Host "Bağlantı başarılı!" -ForegroundColor Green
    $connection.Close()
} catch {
    Write-Host "Bağlantı başarısız: $_" -ForegroundColor Red
}
```

#### SSMS ile:

1. SQL Server Management Studio'yu açın
2. **Server name**: `localhost` veya `.\SQLEXPRESS`
3. **Authentication**: Windows Authentication
4. **Connect** butonuna tıklayın

---

## Kurulum Sonrası Doğrulama

Tüm kurulumları tamamladıktan sonra doğrulama script'ini çalıştırın:

```powershell
cd deployment-package\prerequisites
.\verify-prerequisites.ps1
```

Bu script tüm gereksinimlerin karşılandığını doğrulayacaktır.

---

## Sorun Giderme

### IIS Başlatılamıyor

```powershell
# IIS servislerini yeniden başlat
net stop was /y
net start w3svc
```

### .NET Runtime Bulunamıyor

1. Hosting Bundle'ı tekrar kurun
2. IIS'i yeniden başlatın
3. Sunucuyu yeniden başlatın (gerekirse)

### URL Rewrite Çalışmıyor

1. IIS Manager'da modülü kontrol edin
2. IIS'i yeniden başlatın
3. Gerekirse URL Rewrite'ı kaldırıp tekrar kurun

### SQL Server Bağlantı Hatası

1. SQL Server servisinin çalıştığından emin olun:
   ```powershell
   Get-Service MSSQLSERVER
   Start-Service MSSQLSERVER
   ```

2. Firewall kurallarını kontrol edin

3. SQL Server Configuration Manager'da TCP/IP protokolünün aktif olduğundan emin olun

---

## İndirme Linkleri

Tüm indirme linkleri için `download-links.txt` dosyasına bakın.

---

## Destek

Sorun yaşamaya devam ederseniz:

1. Log dosyalarını kontrol edin
2. Windows Event Viewer'ı kontrol edin
3. Geliştirme ekibi ile iletişime geçin
