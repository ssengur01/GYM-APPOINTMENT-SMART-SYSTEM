# Deploy to C:\deploy Script
# Backend'i C:\deploy klasorune deploy eder

Write-Host ""
Write-Host "========================================"
Write-Host "  BACKEND DEPLOYMENT - C:\deploy"
Write-Host "========================================"
Write-Host ""

$deployPath = "C:\deploy\backend"
$publishPath = ".\publish-temp"

# 1. Projeyi Build Et
Write-Host "[1/5] Backend build ediliyor..." -ForegroundColor Cyan

try {
    dotnet publish .\src\SporSalonuRandevuSistemi.API\SporSalonuRandevuSistemi.API.csproj `
        -c Release `
        -o $publishPath `
        --self-contained false
    
    Write-Host "   Build basarili!" -ForegroundColor Green
}
catch {
    Write-Host "   Build hatasi: $_" -ForegroundColor Red
    exit 1
}

# 2. Deploy Klasorunu Hazirla
Write-Host ""
Write-Host "[2/5] Deploy klasoru hazirlaniyor..." -ForegroundColor Cyan

# C:\deploy klasoru var mi?
if (!(Test-Path "C:\deploy")) {
    Write-Host "   C:\deploy klasoru olusturuluyor..." -ForegroundColor Yellow
    New-Item -ItemType Directory -Path "C:\deploy" -Force | Out-Null
}

# Eski backend'i yedekle
if (Test-Path $deployPath) {
    $backupPath = "C:\deploy\backend.backup.$(Get-Date -Format 'yyyyMMdd_HHmmss')"
    Write-Host "   Mevcut backend yedekleniyor: $backupPath" -ForegroundColor Yellow
    Move-Item -Path $deployPath -Destination $backupPath -Force
}

# Yeni klasor olustur
New-Item -ItemType Directory -Path $deployPath -Force | Out-Null
Write-Host "   Deploy klasoru hazir: $deployPath" -ForegroundColor Green

# 3. Dosyalari Kopyala
Write-Host ""
Write-Host "[3/5] Dosyalar kopyalaniyor..." -ForegroundColor Cyan

Copy-Item -Path "$publishPath\*" -Destination $deployPath -Recurse -Force
Write-Host "   Dosyalar kopyalandi!" -ForegroundColor Green

# 4. Appsettings.json'u Guncelle
Write-Host ""
Write-Host "[4/5] Appsettings.json guncelleniyor..." -ForegroundColor Cyan

$appsettingsPath = "$deployPath\appsettings.json"
if (Test-Path $appsettingsPath) {
    # Guncel appsettings.json'u kopyala
    Copy-Item -Path "src\SporSalonuRandevuSistemi.API\appsettings.json" -Destination $appsettingsPath -Force
    Write-Host "   Appsettings.json guncellendi!" -ForegroundColor Green
} else {
    Write-Host "   UYARI: appsettings.json bulunamadi!" -ForegroundColor Yellow
}

# 5. Calistirma Script'i Olustur
Write-Host ""
Write-Host "[5/5] Calistirma script'i olusturuluyor..." -ForegroundColor Cyan

$runScriptContent = @"
@echo off
echo ========================================
echo   SPOR SALONU API BASLATIYOR
echo ========================================
echo.

cd /d C:\deploy\backend

echo API baslatiliyor...
echo URL: http://localhost:5000
echo.

SporSalonuRandevuSistemi.API.exe

pause
"@

$runScriptContent | Out-File -FilePath "C:\deploy\backend\run-api.bat" -Encoding ASCII -Force

# PowerShell versiyonu
$runPsScriptContent = @"
# API Calistirma Script'i
Write-Host ""
Write-Host "========================================"
Write-Host "  SPOR SALONU API BASLATIYOR"
Write-Host "========================================"
Write-Host ""

Set-Location "C:\deploy\backend"

Write-Host "API baslatiliyor..." -ForegroundColor Cyan
Write-Host "URL: http://localhost:5269" -ForegroundColor Green
Write-Host ""
Write-Host "Durdurmak icin Ctrl+C basin" -ForegroundColor Yellow
Write-Host ""

.\SporSalonuRandevuSistemi.API.exe
"@

$runPsScriptContent | Out-File -FilePath "C:\deploy\backend\run-api.ps1" -Encoding UTF8 -Force

Write-Host "   Calistirma script'leri olusturuldu!" -ForegroundColor Green

# 6. README Olustur
$readmeContent = @"
# Spor Salonu API - Backend

## Kurulum Tamamlandi!

Backend basariyla C:\deploy\backend klasorune deploy edildi.

## API'yi Calistirma

### Yontem 1: Batch Script
``````
run-api.bat
``````

### Yontem 2: PowerShell Script
``````
.\run-api.ps1
``````

### Yontem 3: Manuel
``````
.\SporSalonuRandevuSistemi.API.exe
``````

## API Bilgileri

- **URL:** http://localhost:5000
- **Health Check:** http://localhost:5000/health
- **Swagger:** http://localhost:5000/swagger

## Veritabani Ayarlari

- **Server:** 192.168.10.10
- **Database:** SporSalonuRandevuDB
- **User:** sa
- **Password:** MrtYkr2656#?

## Test Komutlari

### Health Check
``````powershell
Invoke-RestMethod -Uri "http://localhost:5000/health" -Method GET
``````

### Login
``````powershell
`$body = @{
    email = "admin@example.com"
    password = "Admin123!"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/auth/login" -Method POST -Body `$body -ContentType "application/json"
``````

## Dosya Yapisi

``````
C:\deploy\
├── backend\
│   ├── SporSalonuRandevuSistemi.API.exe
│   ├── appsettings.json
│   ├── run-api.bat
│   ├── run-api.ps1
│   └── README.md
``````

## Sorun Giderme

### 503 Hatasi
Veritabani baglantisi kontrol edin:
``````powershell
# SQL Server'a baglanabilir misiniz?
Test-NetConnection -ComputerName 192.168.10.10 -Port 1433
``````

### Port Kullaniliyor
5000 portu baska bir uygulama tarafindan kullaniliyor olabilir:
``````powershell
netstat -ano | findstr :5000
``````

## Guncelleme

Backend'i guncellemek icin proje klasorunde:
``````powershell
.\deploy-to-cdeploy.ps1
``````

## Yedekler

Eski versiyonlar su klasorde saklanir:
``````
C:\deploy\backend.backup.YYYYMMDD_HHMMSS\
``````

---
Deploy Tarihi: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')
"@

$readmeContent | Out-File -FilePath "C:\deploy\backend\README.md" -Encoding UTF8 -Force

# Temizlik
Write-Host ""
Write-Host "Gecici dosyalar temizleniyor..." -ForegroundColor Gray
Remove-Item -Path $publishPath -Recurse -Force -ErrorAction SilentlyContinue

# Ozet
Write-Host ""
Write-Host "========================================"
Write-Host "  DEPLOYMENT BASARILI!"
Write-Host "========================================"
Write-Host ""
Write-Host "Backend Konumu:" -ForegroundColor Cyan
Write-Host "  C:\deploy\backend" -ForegroundColor White
Write-Host ""
Write-Host "API'yi Baslatmak icin:" -ForegroundColor Cyan
Write-Host "  cd C:\deploy\backend" -ForegroundColor White
Write-Host "  .\run-api.ps1" -ForegroundColor White
Write-Host ""
Write-Host "veya" -ForegroundColor Gray
Write-Host ""
Write-Host "  cd C:\deploy\backend" -ForegroundColor White
Write-Host "  run-api.bat" -ForegroundColor White
Write-Host ""
Write-Host "API URL: http://localhost:5000" -ForegroundColor Green
Write-Host "Swagger: http://localhost:5000/swagger" -ForegroundColor Green
Write-Host ""
