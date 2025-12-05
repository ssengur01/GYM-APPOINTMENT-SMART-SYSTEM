# Hizli Deploy Scripti
$ErrorActionPreference = "Stop"

Write-Host "=== Hizli Deploy Basladi ===" -ForegroundColor Cyan

# 1. Build
Write-Host "`n[1/5] Proje build ediliyor..." -ForegroundColor Yellow
dotnet publish src/SporSalonuRandevuSistemi.API/SporSalonuRandevuSistemi.API.csproj `
    -c Release `
    -o publish `
    --no-restore

if ($LASTEXITCODE -ne 0) {
    Write-Host "[HATA] Build basarisiz!" -ForegroundColor Red
    exit 1
}
Write-Host "[OK] Build basarili" -ForegroundColor Green

# 2. IIS'i durdur
Write-Host "`n[2/5] IIS Application Pool durduruluyor..." -ForegroundColor Yellow
try {
    Import-Module WebAdministration
    Stop-WebAppPool -Name "SporSalonuAPI"
    Start-Sleep -Seconds 3
    Write-Host "[OK] Application Pool durduruldu" -ForegroundColor Green
} catch {
    Write-Host "[UYARI] Application Pool durdurulamadi: $($_.Exception.Message)" -ForegroundColor Yellow
}

# 3. Dosyalari kopyala
Write-Host "`n[3/5] Dosyalar kopyalaniyor..." -ForegroundColor Yellow
$deployPath = "C:\deploy"

# Eski dosyalari temizle (appsettings.json haric)
Get-ChildItem -Path $deployPath -Exclude "appsettings.json","logs","*.log" | Remove-Item -Recurse -Force -ErrorAction SilentlyContinue

# Yeni dosyalari kopyala
Copy-Item -Path "publish\*" -Destination $deployPath -Recurse -Force
Write-Host "[OK] Dosyalar kopyalandi" -ForegroundColor Green

# 4. IIS'i baslat
Write-Host "`n[4/5] IIS Application Pool baslatiliyor..." -ForegroundColor Yellow
try {
    Start-WebAppPool -Name "SporSalonuAPI"
    Start-Sleep -Seconds 5
    Write-Host "[OK] Application Pool baslatildi" -ForegroundColor Green
} catch {
    Write-Host "[HATA] Application Pool baslatilamadi: $($_.Exception.Message)" -ForegroundColor Red
}

# 5. Test et
Write-Host "`n[5/5] API test ediliyor..." -ForegroundColor Yellow
Start-Sleep -Seconds 3

try {
    $response = Invoke-RestMethod -Uri "http://localhost:5000/health" -Method Get -TimeoutSec 10
    Write-Host "[OK] API calisiyor!" -ForegroundColor Green
    Write-Host "Status: $($response.status)" -ForegroundColor Gray
    Write-Host "Database: $($response.database)" -ForegroundColor Gray
} catch {
    Write-Host "[UYARI] API henuz hazir degil: $($_.Exception.Message)" -ForegroundColor Yellow
    Write-Host "Birkaç saniye bekleyip tekrar deneyin" -ForegroundColor Yellow
}

Write-Host "`n=== Deploy Tamamlandi ===" -ForegroundColor Cyan
Write-Host "`nAPI URL: http://sporsisapi.kodlatech.com:5269" -ForegroundColor Green
Write-Host "Swagger: http://sporsisapi.kodlatech.com:5269/swagger" -ForegroundColor Green
Write-Host "`nSuperAdmin Kullanici:" -ForegroundColor Yellow
Write-Host "  Email: superadmin@test.com" -ForegroundColor White
Write-Host "  Sifre: Admin123!" -ForegroundColor White
