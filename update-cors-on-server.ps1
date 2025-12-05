# Sunucudaki CORS Ayarlarini Guncelle
# Bu script sadece appsettings.json dosyasini gunceller ve API'yi yeniden baslatir

Write-Host "=== Sunucuda CORS Ayarlarini Guncelleme ===" -ForegroundColor Cyan
Write-Host ""

$deployPath = "C:\deploy"
$appsettingsPath = "$deployPath\appsettings.json"

# 1. Mevcut dosyayi yedekle
Write-Host "[1/3] Mevcut appsettings.json yedekleniyor..." -ForegroundColor Yellow

if (Test-Path $appsettingsPath) {
    $backupFile = "$deployPath\appsettings.json.backup-$(Get-Date -Format 'yyyyMMdd-HHmmss')"
    Copy-Item -Path $appsettingsPath -Destination $backupFile
    Write-Host "Yedek olusturuldu: $backupFile" -ForegroundColor Green
}
else {
    Write-Host "HATA: appsettings.json bulunamadi: $appsettingsPath" -ForegroundColor Red
    exit 1
}

# 2. Yeni dosyayi kopyala
Write-Host ""
Write-Host "[2/3] Yeni appsettings.json kopyalaniyor..." -ForegroundColor Yellow

$sourceFile = ".\src\SporSalonuRandevuSistemi.API\appsettings.json"

if (Test-Path $sourceFile) {
    Copy-Item -Path $sourceFile -Destination $appsettingsPath -Force
    Write-Host "Dosya guncellendi" -ForegroundColor Green
}
else {
    Write-Host "HATA: Kaynak dosya bulunamadi: $sourceFile" -ForegroundColor Red
    exit 1
}

# 3. API'yi yeniden baslat
Write-Host ""
Write-Host "[3/3] API yeniden baslatiliyor..." -ForegroundColor Yellow

# Windows Service kontrolu
$service = Get-Service -Name "SporSalonuAPI" -ErrorAction SilentlyContinue
if ($service) {
    Write-Host "  Windows Service durduruluyor..." -ForegroundColor Gray
    Stop-Service -Name "SporSalonuAPI" -Force
    Start-Sleep -Seconds 3
    
    Write-Host "  Windows Service baslatiliyor..." -ForegroundColor Gray
    Start-Service -Name "SporSalonuAPI"
    Start-Sleep -Seconds 5
    
    Write-Host "Servis yeniden baslatildi" -ForegroundColor Green
}
else {
    # IIS Application Pool kontrolu
    Import-Module WebAdministration -ErrorAction SilentlyContinue
    if (Get-Module -Name WebAdministration) {
        $appPool = Get-WebAppPoolState -Name "SporSalonuAppPool" -ErrorAction SilentlyContinue
        if ($appPool) {
            Write-Host "  IIS Application Pool durduruluyor..." -ForegroundColor Gray
            Stop-WebAppPool -Name "SporSalonuAppPool"
            Start-Sleep -Seconds 3
            
            Write-Host "  IIS Application Pool baslatiliyor..." -ForegroundColor Gray
            Start-WebAppPool -Name "SporSalonuAppPool"
            Start-Sleep -Seconds 5
            
            Write-Host "Application Pool yeniden baslatildi" -ForegroundColor Green
        }
        else {
            Write-Host "UYARI: Servis veya Application Pool bulunamadi" -ForegroundColor Yellow
            Write-Host "API'yi manuel olarak yeniden baslatmaniz gerekiyor" -ForegroundColor Yellow
        }
    }
}

# 4. Health Check
Write-Host ""
Write-Host "Health check yapiliyor..." -ForegroundColor Yellow
Start-Sleep -Seconds 5

try {
    $healthUrl = "http://sporsisapi.kodlatech.com:5269/health"
    $response = Invoke-WebRequest -Uri $healthUrl -UseBasicParsing -TimeoutSec 10
    
    if ($response.StatusCode -eq 200) {
        Write-Host "API calisiyor!" -ForegroundColor Green
        Write-Host ""
        Write-Host "=== CORS Guncelleme Basarili! ===" -ForegroundColor Green
        Write-Host ""
        Write-Host "Guncellenen CORS ayarlari:" -ForegroundColor Cyan
        Write-Host "- http://sporsis.kodlatech.com" -ForegroundColor Gray
        Write-Host "- https://sporsis.kodlatech.com" -ForegroundColor Gray
        Write-Host "- http://sporsisapi.kodlatech.com" -ForegroundColor Gray
        Write-Host "- http://sporsisapi.kodlatech.com:5269" -ForegroundColor Gray
        Write-Host ""
        Write-Host "Simdi web sayfasindan giris yapmayi deneyin:" -ForegroundColor Yellow
        Write-Host "http://sporsis.kodlatech.com" -ForegroundColor Cyan
    }
}
catch {
    Write-Host "UYARI: Health check basarisiz" -ForegroundColor Yellow
    Write-Host "Hata: $_" -ForegroundColor Red
    Write-Host ""
    Write-Host "API henuz baslamadi olabilir. Birkaç saniye bekleyip tekrar deneyin:" -ForegroundColor Yellow
    Write-Host "Invoke-WebRequest -Uri 'http://sporsisapi.kodlatech.com:5269/health'" -ForegroundColor Gray
}

Write-Host ""
