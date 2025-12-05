# Backend Hizli Deployment Scripti
$ErrorActionPreference = "Stop"

Write-Host "`n=== BACKEND DEPLOYMENT BASLADI ===" -ForegroundColor Cyan

# Parametreler
$sourcePath = "backend-deploy"
$targetPath = "C:\deploy"
$appPoolName = "SporSalonuAPI"

# 1. Kaynak klasor kontrolu
Write-Host "`n[1/6] Kaynak klasor kontrol ediliyor..." -ForegroundColor Yellow
if (-not (Test-Path $sourcePath)) {
    Write-Host "[HATA] $sourcePath klasoru bulunamadi!" -ForegroundColor Red
    Write-Host "Once 'dotnet publish' komutunu calistirin." -ForegroundColor Yellow
    exit 1
}
Write-Host "[OK] Kaynak klasor bulundu: $((Get-ChildItem -Path $sourcePath -Recurse -File).Count) dosya" -ForegroundColor Green

# 2. Hedef klasor kontrolu
Write-Host "`n[2/6] Hedef klasor kontrol ediliyor..." -ForegroundColor Yellow
if (-not (Test-Path $targetPath)) {
    Write-Host "[UYARI] $targetPath klasoru bulunamadi, olusturuluyor..." -ForegroundColor Yellow
    New-Item -ItemType Directory -Path $targetPath -Force | Out-Null
}
Write-Host "[OK] Hedef klasor hazir" -ForegroundColor Green

# 3. Yedek olustur
Write-Host "`n[3/6] Yedek olusturuluyor..." -ForegroundColor Yellow
$backupPath = "C:\deploy-backup-$(Get-Date -Format 'yyyyMMdd-HHmmss')"
try {
    if (Test-Path "$targetPath\*") {
        New-Item -ItemType Directory -Path $backupPath -Force | Out-Null
        Copy-Item -Path "$targetPath\*" -Destination $backupPath -Recurse -Force -ErrorAction SilentlyContinue
        Write-Host "[OK] Yedek olusturuldu: $backupPath" -ForegroundColor Green
    } else {
        Write-Host "[BILGI] Yedeklenecek dosya yok" -ForegroundColor Gray
    }
} catch {
    Write-Host "[UYARI] Yedek olusturulamadi: $($_.Exception.Message)" -ForegroundColor Yellow
}

# 4. IIS Application Pool'u durdur
Write-Host "`n[4/6] IIS Application Pool durduruluyor..." -ForegroundColor Yellow
try {
    $pool = Get-WebAppPoolState -Name $appPoolName -ErrorAction SilentlyContinue
    if ($pool) {
        Stop-WebAppPool -Name $appPoolName
        Start-Sleep -Seconds 3
        Write-Host "[OK] Application Pool durduruldu" -ForegroundColor Green
    } else {
        Write-Host "[UYARI] Application Pool bulunamadi: $appPoolName" -ForegroundColor Yellow
    }
} catch {
    Write-Host "[UYARI] Application Pool durdurulamadi: $($_.Exception.Message)" -ForegroundColor Yellow
    Write-Host "Manuel olarak durdurun ve devam edin..." -ForegroundColor Yellow
    Read-Host "Devam etmek icin Enter'a basin"
}

# 5. Dosyalari kopyala
Write-Host "`n[5/6] Dosyalar kopyalaniyor..." -ForegroundColor Yellow

# appsettings.json'u yedekle
$appsettingsBackup = $null
if (Test-Path "$targetPath\appsettings.json") {
    $appsettingsBackup = Get-Content "$targetPath\appsettings.json" -Raw
    Write-Host "[BILGI] appsettings.json yedeklendi" -ForegroundColor Gray
}

# Eski dosyalari temizle (logs haric)
Get-ChildItem -Path $targetPath -Exclude "logs","*.log" -ErrorAction SilentlyContinue | 
    Remove-Item -Recurse -Force -ErrorAction SilentlyContinue

# Yeni dosyalari kopyala
Copy-Item -Path "$sourcePath\*" -Destination $targetPath -Recurse -Force

# appsettings.json'u geri yukle
if ($appsettingsBackup) {
    Set-Content -Path "$targetPath\appsettings.json" -Value $appsettingsBackup
    Write-Host "[OK] appsettings.json geri yuklendi" -ForegroundColor Green
}

Write-Host "[OK] Dosyalar kopyalandi" -ForegroundColor Green

# 6. IIS Application Pool'u baslat
Write-Host "`n[6/6] IIS Application Pool baslatiliyor..." -ForegroundColor Yellow
try {
    Start-WebAppPool -Name $appPoolName
    Start-Sleep -Seconds 5
    Write-Host "[OK] Application Pool baslatildi" -ForegroundColor Green
} catch {
    Write-Host "[UYARI] Application Pool baslatilamadi: $($_.Exception.Message)" -ForegroundColor Yellow
    Write-Host "Manuel olarak baslatin..." -ForegroundColor Yellow
}

# 7. Test
Write-Host "`n[7/7] API test ediliyor..." -ForegroundColor Yellow
Start-Sleep -Seconds 3

try {
    $response = Invoke-RestMethod -Uri "http://localhost:5000/health" -Method Get -TimeoutSec 10
    Write-Host "`n[OK] API CALISIYOR!" -ForegroundColor Green
    Write-Host "Status: $($response.status)" -ForegroundColor Gray
    Write-Host "Database: $($response.database)" -ForegroundColor Gray
    Write-Host "Timestamp: $($response.timestamp)" -ForegroundColor Gray
} catch {
    Write-Host "`n[UYARI] API henuz hazir degil" -ForegroundColor Yellow
    Write-Host "Birkaç saniye bekleyip tekrar deneyin:" -ForegroundColor Yellow
    Write-Host "  Invoke-RestMethod -Uri 'http://sporsisapi.kodlatech.com:5269/health'" -ForegroundColor Cyan
}

Write-Host "`n=== DEPLOYMENT TAMAMLANDI ===" -ForegroundColor Green
Write-Host "`nAPI URL:" -ForegroundColor Yellow
Write-Host "  http://sporsisapi.kodlatech.com:5269" -ForegroundColor White
Write-Host "  http://sporsisapi.kodlatech.com:5269/swagger" -ForegroundColor White
Write-Host "`nSuperAdmin:" -ForegroundColor Yellow
Write-Host "  Email: superadmin@test.com" -ForegroundColor White
Write-Host "  Sifre: Admin123!" -ForegroundColor White
Write-Host "`nYedek:" -ForegroundColor Yellow
Write-Host "  $backupPath" -ForegroundColor White
Write-Host ""
