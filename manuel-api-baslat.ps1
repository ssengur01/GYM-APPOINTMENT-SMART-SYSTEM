# Manuel API Baslatma
# Bu script API'yi manuel olarak baslatir

Write-Host "=== API Manuel Baslatma ===" -ForegroundColor Cyan
Write-Host ""

$deployPath = "C:\deploy"

Write-Host "API baslatiliyor..." -ForegroundColor Yellow
Write-Host "Konum: $deployPath" -ForegroundColor Gray
Write-Host ""

# API'yi baslatmak icin birden fazla yontem deneyelim

Write-Host "Yontem 1: Dogrudan dotnet ile calistirma" -ForegroundColor Cyan
Write-Host "Komut: cd $deployPath; dotnet SporSalonuRandevuSistemi.API.dll" -ForegroundColor Gray
Write-Host ""

Write-Host "Yontem 2: Windows Service olarak calistirma" -ForegroundColor Cyan
Write-Host "Komut: Start-Service -Name 'SporSalonuAPI'" -ForegroundColor Gray
Write-Host ""

Write-Host "Yontem 3: IIS Application Pool'u baslatma" -ForegroundColor Cyan
Write-Host "Komut: Start-WebAppPool -Name 'SporSalonuAppPool'" -ForegroundColor Gray
Write-Host ""

# Mevcut durumu kontrol et
Write-Host "Mevcut durum kontrol ediliyor..." -ForegroundColor Yellow
Write-Host ""

# Windows Service kontrolu
$service = Get-Service -Name "SporSalonuAPI" -ErrorAction SilentlyContinue
if ($service) {
    Write-Host "Windows Service bulundu: $($service.Status)" -ForegroundColor Green
    if ($service.Status -ne "Running") {
        Write-Host "Servis baslatiliyor..." -ForegroundColor Yellow
        Start-Service -Name "SporSalonuAPI"
        Start-Sleep -Seconds 5
        Write-Host "Servis baslatildi!" -ForegroundColor Green
    }
}
else {
    Write-Host "Windows Service bulunamadi" -ForegroundColor Yellow
}

# IIS Application Pool kontrolu
Import-Module WebAdministration -ErrorAction SilentlyContinue
if (Get-Module -Name WebAdministration) {
    $appPool = Get-WebAppPoolState -Name "SporSalonuAppPool" -ErrorAction SilentlyContinue
    if ($appPool) {
        Write-Host "IIS Application Pool bulundu: $($appPool.Value)" -ForegroundColor Green
        if ($appPool.Value -ne "Started") {
            Write-Host "Application Pool baslatiliyor..." -ForegroundColor Yellow
            Start-WebAppPool -Name "SporSalonuAppPool"
            Start-Sleep -Seconds 5
            Write-Host "Application Pool baslatildi!" -ForegroundColor Green
        }
    }
    else {
        Write-Host "IIS Application Pool bulunamadi" -ForegroundColor Yellow
    }
}

# Health check
Write-Host ""
Write-Host "Health check yapiliyor..." -ForegroundColor Yellow
Start-Sleep -Seconds 5

try {
    $healthUrl = "http://sporsisapi.kodlatech.com:5269/health"
    $response = Invoke-WebRequest -Uri $healthUrl -UseBasicParsing -TimeoutSec 10
    
    if ($response.StatusCode -eq 200) {
        Write-Host "API calisiyor!" -ForegroundColor Green
        Write-Host ""
        Write-Host "API URL: http://sporsisapi.kodlatech.com:5269" -ForegroundColor Cyan
        Write-Host "Health: http://sporsisapi.kodlatech.com:5269/health" -ForegroundColor Cyan
        Write-Host "Swagger: http://sporsisapi.kodlatech.com:5269/swagger" -ForegroundColor Cyan
    }
}
catch {
    Write-Host "API henuz calismiyor" -ForegroundColor Red
    Write-Host ""
    Write-Host "Manuel baslatma icin:" -ForegroundColor Yellow
    Write-Host "1. PowerShell'i Administrator olarak acin" -ForegroundColor Gray
    Write-Host "2. cd $deployPath" -ForegroundColor Gray
    Write-Host "3. dotnet SporSalonuRandevuSistemi.API.dll" -ForegroundColor Gray
    Write-Host ""
    Write-Host "Veya arka planda calistirmak icin:" -ForegroundColor Yellow
    Write-Host "Start-Process -FilePath 'dotnet' -ArgumentList 'SporSalonuRandevuSistemi.API.dll' -WorkingDirectory '$deployPath' -WindowStyle Hidden" -ForegroundColor Gray
}

Write-Host ""
