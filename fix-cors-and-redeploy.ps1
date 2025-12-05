# CORS Sorunu Çözümü ve Yeniden Deployment Script
# Bu script CORS sorununu çözer ve hem API hem Frontend'i yeniden deploy eder

param(
    [string]$ServerIP = "45.13.190.241",
    [string]$ApiPath = "C:\inetpub\wwwroot\SporSalonuAPI",
    [string]$FrontendPath = "C:\inetpub\wwwroot\SporSalonuFrontend",
    [string]$AppPoolName = "SporSalonuAppPool"
)

Write-Host "=== CORS Sorunu Çözümü ve Deployment ===" -ForegroundColor Cyan
Write-Host ""

# 1. API'yi Publish Et
Write-Host "[1/6] API publish ediliyor..." -ForegroundColor Yellow

try {
    dotnet publish .\src\SporSalonuRandevuSistemi.API\SporSalonuRandevuSistemi.API.csproj `
        -c Release `
        -o .\publish-api `
        --no-restore
    
    Write-Host "✓ API publish başarılı" -ForegroundColor Green
}
catch {
    Write-Host "✗ API publish hatası: $_" -ForegroundColor Red
    exit 1
}

# 2. Frontend'i Build Et
Write-Host "[2/6] Frontend build ediliyor..." -ForegroundColor Yellow

try {
    Push-Location client
    
    # Production build (otomatik olarak .env.production kullanır)
    npm run build
    
    Pop-Location
    Write-Host "✓ Frontend build başarılı" -ForegroundColor Green
}
catch {
    Pop-Location
    Write-Host "✗ Frontend build hatası: $_" -ForegroundColor Red
    exit 1
}

# 3. Sunucuya Bağlan (Bu kısım manuel yapılacak)
Write-Host "[3/6] Sunucuya dosya aktarımı için hazırlanıyor..." -ForegroundColor Yellow

# API dosyalarını ZIP'le
Compress-Archive -Path .\publish-api\* -DestinationPath .\api-deployment.zip -Force
Write-Host "✓ API ZIP oluşturuldu: api-deployment.zip" -ForegroundColor Green

# Frontend dosyalarını ZIP'le
Compress-Archive -Path .\client\dist\* -DestinationPath .\frontend-deployment.zip -Force
Write-Host "✓ Frontend ZIP oluşturuldu: frontend-deployment.zip" -ForegroundColor Green

Write-Host ""
Write-Host "=== MANUEL ADIMLAR ===" -ForegroundColor Yellow
Write-Host ""
Write-Host "Şimdi sunucuda şu adımları uygulayın:" -ForegroundColor Cyan
Write-Host ""
Write-Host "1. RDP ile sunucuya bağlanın (45.13.190.241)" -ForegroundColor White
Write-Host ""
Write-Host "2. API'yi güncelleyin:" -ForegroundColor White
Write-Host "   - api-deployment.zip dosyasını sunucuya kopyalayın" -ForegroundColor Gray
Write-Host "   - PowerShell'de (Administrator):" -ForegroundColor Gray
Write-Host "     Stop-WebAppPool -Name '$AppPoolName'" -ForegroundColor DarkGray
Write-Host "     Expand-Archive -Path 'api-deployment.zip' -DestinationPath '$ApiPath' -Force" -ForegroundColor DarkGray
Write-Host "     Start-WebAppPool -Name '$AppPoolName'" -ForegroundColor DarkGray
Write-Host ""
Write-Host "3. Frontend'i güncelleyin:" -ForegroundColor White
Write-Host "   - frontend-deployment.zip dosyasını sunucuya kopyalayın" -ForegroundColor Gray
Write-Host "   - PowerShell'de:" -ForegroundColor Gray
Write-Host "     Expand-Archive -Path 'frontend-deployment.zip' -DestinationPath '$FrontendPath' -Force" -ForegroundColor DarkGray
Write-Host ""
Write-Host "4. IIS'i yeniden başlatın:" -ForegroundColor White
Write-Host "     iisreset" -ForegroundColor DarkGray
Write-Host ""
Write-Host "5. Test edin:" -ForegroundColor White
Write-Host "   - API: http://$ServerIP/health" -ForegroundColor Gray
Write-Host "   - Frontend: http://sporsis.kodlatech.com" -ForegroundColor Gray
Write-Host ""

# 4. Test Script'i Oluştur
Write-Host "[4/6] Test script'i oluşturuluyor..." -ForegroundColor Yellow

$testScript = @"
# CORS Test Script
# Sunucuda çalıştırın

Write-Host "=== CORS Testi ===" -ForegroundColor Cyan

# Test 1: Health Check
Write-Host "`n[Test 1] Health Check..." -ForegroundColor Yellow
try {
    `$response = Invoke-WebRequest -Uri "http://localhost/health" -UseBasicParsing
    Write-Host "✓ Health Check başarılı" -ForegroundColor Green
    Write-Host `$response.Content
}
catch {
    Write-Host "✗ Health Check başarısız: `$_" -ForegroundColor Red
}

# Test 2: CORS Headers
Write-Host "`n[Test 2] CORS Headers..." -ForegroundColor Yellow
try {
    `$response = Invoke-WebRequest -Uri "http://localhost/health" ``
        -Headers @{"Origin"="http://sporsis.kodlatech.com"} ``
        -Method GET ``
        -UseBasicParsing
    
    `$corsHeader = `$response.Headers["Access-Control-Allow-Origin"]
    if (`$corsHeader) {
        Write-Host "✓ CORS Header mevcut: `$corsHeader" -ForegroundColor Green
    }
    else {
        Write-Host "✗ CORS Header bulunamadı!" -ForegroundColor Red
    }
}
catch {
    Write-Host "✗ CORS Test başarısız: `$_" -ForegroundColor Red
}

# Test 3: appsettings.json Kontrolü
Write-Host "`n[Test 3] appsettings.json Kontrolü..." -ForegroundColor Yellow
`$appsettingsPath = "$ApiPath\appsettings.json"
if (Test-Path `$appsettingsPath) {
    `$content = Get-Content `$appsettingsPath -Raw
    if (`$content -match "sporsis.kodlatech.com") {
        Write-Host "✓ CORS yapılandırması mevcut" -ForegroundColor Green
    }
    else {
        Write-Host "✗ CORS yapılandırması bulunamadı!" -ForegroundColor Red
    }
}

# Test 4: Application Pool Durumu
Write-Host "`n[Test 4] Application Pool Durumu..." -ForegroundColor Yellow
`$poolState = Get-WebAppPoolState -Name "$AppPoolName"
Write-Host "Application Pool: `$poolState" -ForegroundColor Cyan

Write-Host "`n=== Test Tamamlandı ===" -ForegroundColor Cyan
"@

$testScript | Out-File -FilePath ".\test-cors-on-server.ps1" -Encoding UTF8 -Force
Write-Host "✓ Test script'i oluşturuldu: test-cors-on-server.ps1" -ForegroundColor Green

# 5. Deployment Talimatları
Write-Host ""
Write-Host "[5/6] Deployment talimatları oluşturuluyor..." -ForegroundColor Yellow

$instructions = @"
# CORS Sorunu Çözümü - Deployment Talimatları

## Oluşturulan Dosyalar

1. api-deployment.zip - Güncellenmiş API dosyaları
2. frontend-deployment.zip - Güncellenmiş Frontend dosyaları
3. test-cors-on-server.ps1 - Sunucuda test script'i

## Sunucuda Yapılacaklar

### Adım 1: Dosyaları Sunucuya Kopyalayın

RDP ile sunucuya bağlanın ve şu dosyaları kopyalayın:
- api-deployment.zip
- frontend-deployment.zip
- test-cors-on-server.ps1

### Adım 2: API'yi Güncelleyin

PowerShell'i Administrator olarak açın:

``````powershell
# Application Pool'u durdurun
Stop-WebAppPool -Name "$AppPoolName"

# Eski dosyaları yedekleyin (opsiyonel)
Copy-Item -Path "$ApiPath" -Destination "$ApiPath.backup.`$(Get-Date -Format 'yyyyMMdd_HHmmss')" -Recurse

# Yeni dosyaları extract edin
Expand-Archive -Path "api-deployment.zip" -DestinationPath "$ApiPath" -Force

# Application Pool'u başlatın
Start-WebAppPool -Name "$AppPoolName"
``````

### Adım 3: Frontend'i Güncelleyin

``````powershell
# Frontend dosyalarını extract edin
Expand-Archive -Path "frontend-deployment.zip" -DestinationPath "$FrontendPath" -Force
``````

### Adım 4: IIS'i Yeniden Başlatın

``````powershell
iisreset
``````

### Adım 5: Test Edin

``````powershell
# Test script'ini çalıştırın
.\test-cors-on-server.ps1

# Manuel test
Invoke-WebRequest -Uri "http://localhost/health"
``````

### Adım 6: Tarayıcıda Test Edin

1. http://sporsis.kodlatech.com adresine gidin
2. F12 ile Developer Tools'u açın
3. Console sekmesine gidin
4. Login yapmayı deneyin
5. CORS hatası olmamalı!

## Sorun Giderme

### CORS Hatası Devam Ediyorsa

1. appsettings.json'u kontrol edin:
   ``````powershell
   Get-Content "$ApiPath\appsettings.json" | Select-String "Cors"
   ``````

2. Log dosyalarını kontrol edin:
   ``````powershell
   Get-Content "$ApiPath\logs\stdout*.log" -Tail 50
   ``````

3. CORS header'larını kontrol edin:
   ``````powershell
   `$response = Invoke-WebRequest -Uri "http://localhost/health" -Headers @{"Origin"="http://sporsis.kodlatech.com"} -Method GET
   `$response.Headers
   ``````

## Değişiklikler

### API (appsettings.json)
- CORS AllowedOrigins eklendi:
  - http://sporsis.kodlatech.com
  - https://sporsis.kodlatech.com
  - http://$ServerIP

### Frontend (.env.production)
- API URL değiştirildi:
  - Eski: http://localhost:5269
  - Yeni: http://$ServerIP

## Beklenen Sonuç

✅ http://sporsis.kodlatech.com → http://$ServerIP/api/auth/login
✅ CORS hatası yok
✅ Login başarılı
"@

$instructions | Out-File -FilePath ".\DEPLOYMENT_INSTRUCTIONS.txt" -Encoding UTF8 -Force
Write-Host "✓ Deployment talimatları oluşturuldu: DEPLOYMENT_INSTRUCTIONS.txt" -ForegroundColor Green

# 6. Özet
Write-Host ""
Write-Host "[6/6] Özet" -ForegroundColor Yellow
Write-Host ""
Write-Host "=== Hazır! ===" -ForegroundColor Green
Write-Host ""
Write-Host "Oluşturulan dosyalar:" -ForegroundColor Cyan
Write-Host "  1. api-deployment.zip (API dosyaları)" -ForegroundColor White
Write-Host "  2. frontend-deployment.zip (Frontend dosyaları)" -ForegroundColor White
Write-Host "  3. test-cors-on-server.ps1 (Test script'i)" -ForegroundColor White
Write-Host "  4. DEPLOYMENT_INSTRUCTIONS.txt (Detaylı talimatlar)" -ForegroundColor White
Write-Host ""
Write-Host "Sonraki adım:" -ForegroundColor Cyan
Write-Host "  1. Bu dosyaları sunucuya kopyalayın" -ForegroundColor White
Write-Host "  2. DEPLOYMENT_INSTRUCTIONS.txt dosyasındaki adımları takip edin" -ForegroundColor White
Write-Host ""
Write-Host "Detaylı rehber: CORS_SORUNU_COZUMU.md" -ForegroundColor Gray
Write-Host ""

# Temizlik
Remove-Item -Path .\publish-api -Recurse -Force -ErrorAction SilentlyContinue
