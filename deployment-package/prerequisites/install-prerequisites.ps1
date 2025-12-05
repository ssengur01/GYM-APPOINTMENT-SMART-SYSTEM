# Spor Salonu Randevu Sistemi - Prerequisites Installation Script
# Bu script Windows Server'da gerekli tüm prerequisite'leri kurar

#Requires -RunAsAdministrator

param(
    [switch]$SkipIIS,
    [switch]$SkipDotNet,
    [switch]$SkipURLRewrite,
    [switch]$SkipSQLVerification
)

$ErrorActionPreference = "Stop"
$ProgressPreference = "SilentlyContinue"

# Renkli output için helper fonksiyonlar
function Write-Success {
    param([string]$Message)
    Write-Host "✓ $Message" -ForegroundColor Green
}

function Write-Info {
    param([string]$Message)
    Write-Host "ℹ $Message" -ForegroundColor Cyan
}

function Write-Warning {
    param([string]$Message)
    Write-Host "⚠ $Message" -ForegroundColor Yellow
}

function Write-Error {
    param([string]$Message)
    Write-Host "✗ $Message" -ForegroundColor Red
}

function Write-Step {
    param([string]$Message)
    Write-Host "`n=== $Message ===" -ForegroundColor Magenta
}

# Log dosyası oluştur
$LogFile = ".\install-prerequisites-$(Get-Date -Format 'yyyyMMdd-HHmmss').log"
Start-Transcript -Path $LogFile

Write-Host @"
╔════════════════════════════════════════════════════════════════╗
║   Spor Salonu Randevu Sistemi - Prerequisites Installation    ║
║                                                                ║
║   Bu script aşağıdaki bileşenleri kuracak:                    ║
║   • IIS ve gerekli features                                   ║
║   • .NET 10.0 Runtime ve Hosting Bundle                       ║
║   • URL Rewrite Module                                        ║
║   • SQL Server bağlantı doğrulaması                           ║
╚════════════════════════════════════════════════════════════════╝
"@ -ForegroundColor Cyan

# 1. Sistem Bilgilerini Kontrol Et
Write-Step "Sistem Bilgileri Kontrol Ediliyor"

$OSInfo = Get-CimInstance Win32_OperatingSystem
$ComputerInfo = Get-CimInstance Win32_ComputerSystem

Write-Info "İşletim Sistemi: $($OSInfo.Caption)"
Write-Info "Versiyon: $($OSInfo.Version)"
Write-Info "Mimari: $($OSInfo.OSArchitecture)"
Write-Info "Bilgisayar Adı: $($ComputerInfo.Name)"
Write-Info "RAM: $([math]::Round($ComputerInfo.TotalPhysicalMemory / 1GB, 2)) GB"
Write-Info "CPU: $($ComputerInfo.NumberOfLogicalProcessors) Core"

# Windows Server kontrolü
if ($OSInfo.Caption -notlike "*Server*") {
    Write-Warning "Bu sistem Windows Server değil. Bazı özellikler farklı çalışabilir."
}

# Minimum gereksinimler kontrolü
$MinRAMGB = 4
$MinCores = 2
$ActualRAMGB = [math]::Round($ComputerInfo.TotalPhysicalMemory / 1GB, 2)

if ($ActualRAMGB -lt $MinRAMGB) {
    Write-Warning "RAM yetersiz! Minimum $MinRAMGB GB gerekli, mevcut: $ActualRAMGB GB"
}

if ($ComputerInfo.NumberOfLogicalProcessors -lt $MinCores) {
    Write-Warning "CPU yetersiz! Minimum $MinCores core gerekli, mevcut: $($ComputerInfo.NumberOfLogicalProcessors)"
}

Write-Success "Sistem bilgileri kontrol edildi"

# 2. IIS Kurulumu ve Konfigürasyonu
if (-not $SkipIIS) {
    Write-Step "IIS Kurulumu ve Konfigürasyonu"
    
    # IIS kurulu mu kontrol et
    $IISInstalled = (Get-WindowsFeature -Name Web-Server -ErrorAction SilentlyContinue).Installed
    
    if ($IISInstalled) {
        Write-Info "IIS zaten kurulu"
    } else {
        Write-Info "IIS kuruluyor..."
        
        try {
            # IIS ve gerekli feature'ları kur
            $features = @(
                "Web-Server",
                "Web-WebServer",
                "Web-Common-Http",
                "Web-Default-Doc",
                "Web-Dir-Browsing",
                "Web-Http-Errors",
                "Web-Static-Content",
                "Web-Http-Redirect",
                "Web-Health",
                "Web-Http-Logging",
                "Web-Custom-Logging",
                "Web-Log-Libraries",
                "Web-ODBC-Logging",
                "Web-Request-Monitor",
                "Web-Http-Tracing",
                "Web-Performance",
                "Web-Stat-Compression",
                "Web-Dyn-Compression",
                "Web-Security",
                "Web-Filtering",
                "Web-Basic-Auth",
                "Web-Windows-Auth",
                "Web-App-Dev",
                "Web-Net-Ext45",
                "Web-Asp-Net45",
                "Web-ISAPI-Ext",
                "Web-ISAPI-Filter",
                "Web-WebSockets",
                "Web-Mgmt-Tools",
                "Web-Mgmt-Console"
            )
            
            foreach ($feature in $features) {
                $result = Get-WindowsFeature -Name $feature -ErrorAction SilentlyContinue
                if ($result -and -not $result.Installed) {
                    Write-Info "  Installing $feature..."
                    Install-WindowsFeature -Name $feature -IncludeManagementTools | Out-Null
                }
            }
            
            Write-Success "IIS başarıyla kuruldu"
        } catch {
            Write-Error "IIS kurulumu başarısız: $_"
            throw
        }
    }
    
    # IIS versiyonunu kontrol et
    $IISVersion = Get-ItemProperty "HKLM:\SOFTWARE\Microsoft\InetStp" -ErrorAction SilentlyContinue
    if ($IISVersion) {
        Write-Info "IIS Versiyonu: $($IISVersion.MajorVersion).$($IISVersion.MinorVersion)"
        
        if ($IISVersion.MajorVersion -lt 10) {
            Write-Warning "IIS versiyonu 10.0'dan düşük. Bazı özellikler çalışmayabilir."
        }
    }
    
    # IIS servisini başlat
    $w3svc = Get-Service W3SVC -ErrorAction SilentlyContinue
    if ($w3svc) {
        if ($w3svc.Status -ne "Running") {
            Write-Info "IIS servisi başlatılıyor..."
            Start-Service W3SVC
        }
        Write-Success "IIS servisi çalışıyor"
    }
} else {
    Write-Info "IIS kurulumu atlandı (SkipIIS parametresi)"
}

# 3. .NET 10.0 Runtime ve Hosting Bundle Kurulumu
if (-not $SkipDotNet) {
    Write-Step ".NET 10.0 Runtime ve Hosting Bundle Kurulumu"
    
    # .NET 10.0 kurulu mu kontrol et
    $dotnetInstalled = $false
    try {
        $dotnetVersion = & dotnet --version 2>$null
        if ($dotnetVersion -like "10.*") {
            Write-Info ".NET SDK/Runtime zaten kurulu: $dotnetVersion"
            $dotnetInstalled = $true
        }
    } catch {
        Write-Info ".NET kurulu değil"
    }
    
    if (-not $dotnetInstalled) {
        Write-Warning ".NET 10.0 Runtime otomatik olarak kurulamıyor"
        Write-Info "Lütfen aşağıdaki adımları manuel olarak yapın:"
        Write-Info "1. https://dotnet.microsoft.com/download/dotnet/10.0 adresine gidin"
        Write-Info "2. 'ASP.NET Core Runtime 10.0.x - Windows Hosting Bundle' indirin"
        Write-Info "3. İndirilen dosyayı çalıştırın"
        Write-Info "4. Kurulum tamamlandıktan sonra bu script'i tekrar çalıştırın"
        Write-Info ""
        Write-Info "Alternatif: Manuel kurulum için download-links.txt dosyasına bakın"
        
        $continue = Read-Host "Manuel kurulum yaptınız mı? (E/H)"
        if ($continue -ne "E") {
            Write-Warning ".NET kurulumu atlandı. Deployment başarısız olabilir!"
        }
    } else {
        Write-Success ".NET 10.0 Runtime kurulu"
    }
    
    # ASP.NET Core Module kontrolü
    $aspNetCoreModule = Get-WebGlobalModule -Name "AspNetCoreModuleV2" -ErrorAction SilentlyContinue
    if ($aspNetCoreModule) {
        Write-Success "ASP.NET Core Module V2 kurulu"
    } else {
        Write-Warning "ASP.NET Core Module V2 bulunamadı"
        Write-Info "Hosting Bundle kurulumu gerekli olabilir"
    }
} else {
    Write-Info ".NET kurulumu atlandı (SkipDotNet parametresi)"
}

# 4. URL Rewrite Module Kurulumu
if (-not $SkipURLRewrite) {
    Write-Step "URL Rewrite Module Kurulumu"
    
    # URL Rewrite kurulu mu kontrol et
    $urlRewriteInstalled = Test-Path "C:\Program Files\IIS\Microsoft URL Rewrite"
    
    if ($urlRewriteInstalled) {
        Write-Success "URL Rewrite Module zaten kurulu"
    } else {
        Write-Warning "URL Rewrite Module otomatik olarak kurulamıyor"
        Write-Info "Lütfen aşağıdaki adımları manuel olarak yapın:"
        Write-Info "1. https://www.iis.net/downloads/microsoft/url-rewrite adresine gidin"
        Write-Info "2. 'URL Rewrite Module 2.1' indirin"
        Write-Info "3. İndirilen dosyayı çalıştırın"
        Write-Info ""
        Write-Info "Alternatif: Manuel kurulum için download-links.txt dosyasına bakın"
        
        $continue = Read-Host "Manuel kurulum yaptınız mı? (E/H)"
        if ($continue -ne "E") {
            Write-Warning "URL Rewrite kurulumu atlandı. Frontend routing çalışmayabilir!"
        }
    }
} else {
    Write-Info "URL Rewrite kurulumu atlandı (SkipURLRewrite parametresi)"
}

# 5. SQL Server Bağlantı Doğrulaması
if (-not $SkipSQLVerification) {
    Write-Step "SQL Server Bağlantı Doğrulaması"
    
    Write-Info "SQL Server bağlantısı test ediliyor..."
    Write-Warning "Bu adım için SQL Server bilgilerinizi girmeniz gerekiyor"
    
    $sqlServer = Read-Host "SQL Server adresi (örn: localhost veya 45.13.190.241)"
    $sqlUser = Read-Host "SQL Server kullanıcı adı (Windows Auth için boş bırakın)"
    
    if ([string]::IsNullOrWhiteSpace($sqlUser)) {
        # Windows Authentication
        $connectionString = "Server=$sqlServer;Database=master;Integrated Security=True;TrustServerCertificate=True"
        Write-Info "Windows Authentication kullanılıyor"
    } else {
        # SQL Authentication
        $sqlPassword = Read-Host "SQL Server şifresi" -AsSecureString
        $BSTR = [System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($sqlPassword)
        $plainPassword = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto($BSTR)
        $connectionString = "Server=$sqlServer;Database=master;User Id=$sqlUser;Password=$plainPassword;TrustServerCertificate=True"
        Write-Info "SQL Authentication kullanılıyor"
    }
    
    try {
        # SQL Server bağlantısını test et
        $sqlConnection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
        $sqlConnection.Open()
        
        $sqlCommand = $sqlConnection.CreateCommand()
        $sqlCommand.CommandText = "SELECT @@VERSION"
        $sqlVersion = $sqlCommand.ExecuteScalar()
        
        Write-Success "SQL Server bağlantısı başarılı"
        Write-Info "SQL Server Versiyonu: $($sqlVersion.Split("`n")[0])"
        
        $sqlConnection.Close()
        
        # Bağlantı bilgilerini kaydet
        $connectionInfo = @{
            Server = $sqlServer
            User = $sqlUser
            AuthType = if ([string]::IsNullOrWhiteSpace($sqlUser)) { "Windows" } else { "SQL" }
            TestedAt = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
        }
        $connectionInfo | ConvertTo-Json | Out-File ".\sql-connection-info.json"
        Write-Info "Bağlantı bilgileri sql-connection-info.json dosyasına kaydedildi"
        
    } catch {
        Write-Error "SQL Server bağlantısı başarısız: $_"
        Write-Warning "Lütfen SQL Server'ın çalıştığından ve bağlantı bilgilerinin doğru olduğundan emin olun"
    }
} else {
    Write-Info "SQL Server doğrulaması atlandı (SkipSQLVerification parametresi)"
}

# 6. Özet ve Sonraki Adımlar
Write-Step "Kurulum Özeti"

Write-Host @"

╔════════════════════════════════════════════════════════════════╗
║                    Kurulum Tamamlandı!                         ║
╚════════════════════════════════════════════════════════════════╝

Sonraki Adımlar:

1. Doğrulama Script'ini Çalıştırın:
   .\verify-prerequisites.ps1

2. Veritabanı Kurulumuna Geçin:
   cd ..\database\scripts
   .\setup-database.ps1

3. Backend API Deployment:
   cd ..\..\backend\scripts
   .\deploy-api.ps1

4. Frontend Deployment:
   cd ..\..\frontend\scripts
   .\deploy-frontend.ps1

Veya tüm deployment'ı tek seferde yapın:
   cd ..\..
   .\deploy-all.ps1

Log dosyası: $LogFile

"@ -ForegroundColor Green

Stop-Transcript

Write-Success "Prerequisites kurulumu tamamlandı!"
