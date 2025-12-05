# Spor Salonu Randevu Sistemi - Prerequisites Verification Script
# Bu script tüm prerequisite'lerin doğru kurulduğunu doğrular

#Requires -RunAsAdministrator

$ErrorActionPreference = "Continue"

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

Write-Host @"
╔════════════════════════════════════════════════════════════════╗
║   Spor Salonu Randevu Sistemi - Prerequisites Verification    ║
╚════════════════════════════════════════════════════════════════╝
"@ -ForegroundColor Cyan

$allChecksPassed = $true

# 1. İşletim Sistemi Kontrolü
Write-Step "İşletim Sistemi Kontrolü"

$OSInfo = Get-CimInstance Win32_OperatingSystem
Write-Info "İşletim Sistemi: $($OSInfo.Caption)"
Write-Info "Versiyon: $($OSInfo.Version)"

if ($OSInfo.Caption -like "*Server*") {
    Write-Success "Windows Server tespit edildi"
} else {
    Write-Warning "Windows Server değil, bazı özellikler farklı çalışabilir"
}

# 2. Donanım Gereksinimleri Kontrolü
Write-Step "Donanım Gereksinimleri Kontrolü"

$ComputerInfo = Get-CimInstance Win32_ComputerSystem
$RAMInGB = [math]::Round($ComputerInfo.TotalPhysicalMemory / 1GB, 2)
$CPUCores = $ComputerInfo.NumberOfLogicalProcessors

Write-Info "RAM: $RAMInGB GB"
Write-Info "CPU Cores: $CPUCores"

if ($RAMInGB -ge 4) {
    Write-Success "RAM yeterli (Minimum: 4 GB)"
} else {
    Write-Error "RAM yetersiz! Minimum 4 GB gerekli"
    $allChecksPassed = $false
}

if ($CPUCores -ge 2) {
    Write-Success "CPU yeterli (Minimum: 2 Core)"
} else {
    Write-Error "CPU yetersiz! Minimum 2 Core gerekli"
    $allChecksPassed = $false
}

# Disk alanı kontrolü
$SystemDrive = Get-PSDrive -Name C
$FreeSpaceGB = [math]::Round($SystemDrive.Free / 1GB, 2)
Write-Info "C:\ Boş Alan: $FreeSpaceGB GB"

if ($FreeSpaceGB -ge 20) {
    Write-Success "Disk alanı yeterli (Minimum: 20 GB)"
} else {
    Write-Error "Disk alanı yetersiz! Minimum 20 GB gerekli"
    $allChecksPassed = $false
}

# 3. IIS Kontrolü
Write-Step "IIS Kontrolü"

$IISInstalled = (Get-WindowsFeature -Name Web-Server -ErrorAction SilentlyContinue).Installed

if ($IISInstalled) {
    Write-Success "IIS kurulu"
    
    # IIS versiyonu
    $IISVersion = Get-ItemProperty "HKLM:\SOFTWARE\Microsoft\InetStp" -ErrorAction SilentlyContinue
    if ($IISVersion) {
        Write-Info "IIS Versiyonu: $($IISVersion.MajorVersion).$($IISVersion.MinorVersion)"
        
        if ($IISVersion.MajorVersion -ge 10) {
            Write-Success "IIS versiyonu uygun (10.0+)"
        } else {
            Write-Warning "IIS versiyonu 10.0'dan düşük"
        }
    }
    
    # IIS servisi kontrolü
    $w3svc = Get-Service W3SVC -ErrorAction SilentlyContinue
    if ($w3svc -and $w3svc.Status -eq "Running") {
        Write-Success "IIS servisi çalışıyor"
    } else {
        Write-Error "IIS servisi çalışmıyor!"
        $allChecksPassed = $false
    }
    
    # Gerekli IIS feature'ları kontrolü
    $requiredFeatures = @(
        "Web-Server",
        "Web-Static-Content",
        "Web-Default-Doc",
        "Web-Http-Logging",
        "Web-Stat-Compression",
        "Web-Dyn-Compression",
        "Web-Filtering",
        "Web-WebSockets",
        "Web-Mgmt-Console"
    )
    
    $missingFeatures = @()
    foreach ($feature in $requiredFeatures) {
        $installed = (Get-WindowsFeature -Name $feature -ErrorAction SilentlyContinue).Installed
        if (-not $installed) {
            $missingFeatures += $feature
        }
    }
    
    if ($missingFeatures.Count -eq 0) {
        Write-Success "Tüm gerekli IIS feature'ları kurulu"
    } else {
        Write-Error "Eksik IIS feature'ları: $($missingFeatures -join ', ')"
        $allChecksPassed = $false
    }
    
} else {
    Write-Error "IIS kurulu değil!"
    $allChecksPassed = $false
}

# 4. .NET Runtime Kontrolü
Write-Step ".NET Runtime Kontrolü"

try {
    $dotnetVersion = & dotnet --version 2>$null
    if ($dotnetVersion) {
        Write-Info ".NET SDK/Runtime Versiyonu: $dotnetVersion"
        
        if ($dotnetVersion -like "10.*") {
            Write-Success ".NET 10.0 kurulu"
        } else {
            Write-Warning ".NET 10.0 bulunamadı, mevcut versiyon: $dotnetVersion"
        }
    }
} catch {
    Write-Error ".NET Runtime bulunamadı!"
    $allChecksPassed = $false
}

# ASP.NET Core Runtime kontrolü
$runtimeList = & dotnet --list-runtimes 2>$null
if ($runtimeList) {
    $aspNetCoreRuntime = $runtimeList | Where-Object { $_ -like "*Microsoft.AspNetCore.App*10.*" }
    if ($aspNetCoreRuntime) {
        Write-Success "ASP.NET Core 10.0 Runtime kurulu"
        Write-Info $aspNetCoreRuntime[0]
    } else {
        Write-Error "ASP.NET Core 10.0 Runtime bulunamadı!"
        $allChecksPassed = $false
    }
}

# 5. ASP.NET Core Module Kontrolü
Write-Step "ASP.NET Core Module Kontrolü"

$aspNetCoreModule = Get-WebGlobalModule -Name "AspNetCoreModuleV2" -ErrorAction SilentlyContinue
if ($aspNetCoreModule) {
    Write-Success "ASP.NET Core Module V2 kurulu"
} else {
    Write-Error "ASP.NET Core Module V2 bulunamadı!"
    Write-Info "Hosting Bundle kurulumu gerekli"
    $allChecksPassed = $false
}

# 6. URL Rewrite Module Kontrolü
Write-Step "URL Rewrite Module Kontrolü"

$urlRewritePath = "C:\Program Files\IIS\Microsoft URL Rewrite"
$urlRewriteInstalled = Test-Path $urlRewritePath

if ($urlRewriteInstalled) {
    Write-Success "URL Rewrite Module kurulu"
    
    # Versiyon kontrolü
    $urlRewriteDll = Get-ChildItem "$urlRewritePath\rewrite.dll" -ErrorAction SilentlyContinue
    if ($urlRewriteDll) {
        Write-Info "Versiyon: $($urlRewriteDll.VersionInfo.FileVersion)"
    }
} else {
    Write-Error "URL Rewrite Module bulunamadı!"
    Write-Info "Frontend SPA routing için gerekli"
    $allChecksPassed = $false
}

# 7. Port Kullanılabilirlik Kontrolü
Write-Step "Port Kullanılabilirlik Kontrolü"

$requiredPorts = @(80, 5000)

foreach ($port in $requiredPorts) {
    $portInUse = Get-NetTCPConnection -LocalPort $port -ErrorAction SilentlyContinue
    
    if ($portInUse) {
        Write-Warning "Port $port kullanımda"
        Write-Info "  Process: $(Get-Process -Id $portInUse[0].OwningProcess -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Name)"
    } else {
        Write-Success "Port $port kullanılabilir"
    }
}

# 8. Firewall Kontrolü
Write-Step "Firewall Kontrolü"

$firewallProfile = Get-NetFirewallProfile -Profile Domain,Public,Private
$firewallEnabled = $firewallProfile | Where-Object { $_.Enabled -eq $true }

if ($firewallEnabled) {
    Write-Info "Windows Firewall aktif"
    Write-Warning "Deployment sonrası port 80 ve 5000 için firewall kuralları eklemeniz gerekebilir"
} else {
    Write-Info "Windows Firewall devre dışı"
}

# 9. SQL Server Bağlantı Bilgileri Kontrolü
Write-Step "SQL Server Bağlantı Bilgileri"

if (Test-Path ".\sql-connection-info.json") {
    $connectionInfo = Get-Content ".\sql-connection-info.json" | ConvertFrom-Json
    Write-Success "SQL Server bağlantı bilgileri mevcut"
    Write-Info "Server: $($connectionInfo.Server)"
    Write-Info "Auth Type: $($connectionInfo.AuthType)"
    Write-Info "Test Tarihi: $($connectionInfo.TestedAt)"
} else {
    Write-Warning "SQL Server bağlantı bilgileri bulunamadı"
    Write-Info "install-prerequisites.ps1 script'ini çalıştırarak SQL bağlantısını test edin"
}

# 10. Özet
Write-Step "Doğrulama Özeti"

if ($allChecksPassed) {
    Write-Host @"

╔════════════════════════════════════════════════════════════════╗
║              ✓ Tüm Kontroller Başarılı!                        ║
║                                                                ║
║  Sistem deployment için hazır.                                ║
║  Sonraki adım: Veritabanı kurulumu                            ║
╚════════════════════════════════════════════════════════════════╝

"@ -ForegroundColor Green
    
    Write-Info "Sonraki adım için:"
    Write-Info "  cd ..\database\scripts"
    Write-Info "  .\setup-database.ps1"
    
    exit 0
} else {
    Write-Host @"

╔════════════════════════════════════════════════════════════════╗
║              ✗ Bazı Kontroller Başarısız!                      ║
║                                                                ║
║  Lütfen yukarıdaki hataları düzeltin ve tekrar deneyin.      ║
╚════════════════════════════════════════════════════════════════╝

"@ -ForegroundColor Red
    
    Write-Info "Eksik bileşenleri kurmak için:"
    Write-Info "  .\install-prerequisites.ps1"
    
    Write-Info "`nManuel kurulum için:"
    Write-Info "  MANUAL_INSTALLATION.md dosyasına bakın"
    
    exit 1
}
