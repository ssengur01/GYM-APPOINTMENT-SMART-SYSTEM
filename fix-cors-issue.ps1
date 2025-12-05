# CORS Sorunu Duzeltme ve Yeniden Deployment
# Bu script CORS ayarlarini duzelttikten sonra backend'i yeniden deploy eder

Write-Host "=== CORS Sorunu Duzeltme ===" -ForegroundColor Cyan
Write-Host ""

# 1. Backend'i Build Et
Write-Host "[1/4] Backend build ediliyor..." -ForegroundColor Yellow

dotnet build .\src\SporSalonuRandevuSistemi.API\SporSalonuRandevuSistemi.API.csproj -c Release

if ($LASTEXITCODE -ne 0) {
    Write-Host "Build hatasi!" -ForegroundColor Red
    exit 1
}

Write-Host "Build basarili" -ForegroundColor Green

# 2. Backend'i Publish Et
Write-Host ""
Write-Host "[2/4] Backend publish ediliyor..." -ForegroundColor Yellow

$publishPath = ".\publish-cors-fix"

dotnet publish .\src\SporSalonuRandevuSistemi.API\SporSalonuRandevuSistemi.API.csproj -c Release -o $publishPath

if ($LASTEXITCODE -ne 0) {
    Write-Host "Publish hatasi!" -ForegroundColor Red
    exit 1
}

Write-Host "Publish basarili" -ForegroundColor Green

# 3. Dosyalari Sunucuya Kopyala
Write-Host ""
Write-Host "[3/4] Dosyalar sunucuya kopyalaniyor..." -ForegroundColor Yellow

$deployPath = "C:\deploy"

# Deploy klasorunu olustur
if (!(Test-Path $deployPath)) {
    New-Item -ItemType Directory -Path $deployPath -Force | Out-Null
}

# Eski dosyalari yedekle
$backupPath = "$deployPath\backup-$(Get-Date -Format 'yyyyMMdd-HHmmss')"
if (Test-Path "$deployPath\*") {
    Write-Host "  Yedek olusturuluyor..." -ForegroundColor Gray
    New-Item -ItemType Directory -Path $backupPath -Force | Out-Null
    Copy-Item -Path "$deployPath\*" -Destination $backupPath -Recurse -Force -Exclude "backup-*"
}

# Yeni dosyalari kopyala
Copy-Item -Path "$publishPath\*" -Destination $deployPath -Recurse -Force

Write-Host "Dosyalar kopyalandi" -ForegroundColor Green

# 4. Servisi Yeniden Baslat
Write-Host ""
Write-Host "[4/4] Servis yeniden baslatiliyor..." -ForegroundColor Yellow

$serviceName = "SporSalonuAPI"
$service = Get-Service -Name $serviceName -ErrorAction SilentlyContinue

if ($service) {
    Write-Host "  Windows Service durduruluyor..." -ForegroundColor Gray
    Stop-Service -Name $serviceName -Force
    Start-Sleep -Seconds 3
    
    Write-Host "  Windows Service baslatiliyor..." -ForegroundColor Gray
    Start-Service -Name $serviceName
    Start-Sleep -Seconds 5
    
    Write-Host "Servis yeniden baslatildi" -ForegroundColor Green
}
else {
    Write-Host "  Windows Service bulunamadi, manuel baslatma gerekebilir" -ForegroundColor Yellow
}

# 5. Health Check
Write-Host ""
Write-Host "Health check yapiliyor..." -ForegroundColor Yellow
Start-Sleep -Seconds 5

try {
    $healthUrl = "http://sporsisapi.kodlatech.com:5269/health"
    $response = Invoke-WebRequest -Uri $healthUrl -UseBasicParsing -TimeoutSec 10
    
    if ($response.StatusCode -eq 200) {
        Write-Host "API calisiyor!" -ForegroundColor Green
        Write-Host ""
        Write-Host "=== CORS Duzeltmesi Tamamlandi! ===" -ForegroundColor Green
        Write-Host ""
        Write-Host "API URL: http://sporsisapi.kodlatech.com:5269" -ForegroundColor Cyan
        Write-Host "Frontend URL: http://sporsis.kodlatech.com" -ForegroundColor Cyan
        Write-Host ""
        Write-Host "Simdi frontend'den giris yapmayi deneyin." -ForegroundColor Yellow
    }
}
catch {
    Write-Host "Health check basarisiz" -ForegroundColor Red
    Write-Host "Hata: $_" -ForegroundColor Red
}

Write-Host ""
Write-Host "Yedek klasor: $backupPath" -ForegroundColor Gray
Write-Host ""

# Temizlik
Remove-Item -Path $publishPath -Recurse -Force -ErrorAction SilentlyContinue

Write-Host "Duzeltilen CORS ayarlari:" -ForegroundColor Cyan
Write-Host "- http://sporsis.kodlatech.com" -ForegroundColor Gray
Write-Host "- https://sporsis.kodlatech.com" -ForegroundColor Gray
Write-Host "- http://sporsisapi.kodlatech.com" -ForegroundColor Gray
Write-Host "- http://sporsisapi.kodlatech.com:5269" -ForegroundColor Gray
Write-Host ""
