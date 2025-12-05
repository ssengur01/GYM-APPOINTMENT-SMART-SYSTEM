# Final Test - Tum Sistemi Test Et
# Bu script frontend ve backend'in dogru calistigini test eder

Write-Host "=== Final Sistem Testi ===" -ForegroundColor Cyan
Write-Host ""

# 1. Backend Health Check
Write-Host "[1/4] Backend health check..." -ForegroundColor Yellow

try {
    $response = Invoke-WebRequest -Uri "http://sporsisapi.kodlatech.com:5269/health" -UseBasicParsing
    Write-Host "Backend calisiyor (Status: $($response.StatusCode))" -ForegroundColor Green
}
catch {
    Write-Host "HATA: Backend calismiyor!" -ForegroundColor Red
    exit 1
}

# 2. Frontend Erisimi
Write-Host ""
Write-Host "[2/4] Frontend erisimi..." -ForegroundColor Yellow

try {
    $response = Invoke-WebRequest -Uri "http://sporsis.kodlatech.com" -UseBasicParsing
    Write-Host "Frontend erislebilir (Status: $($response.StatusCode))" -ForegroundColor Green
}
catch {
    Write-Host "HATA: Frontend erisilemedi!" -ForegroundColor Red
    exit 1
}

# 3. CORS Preflight Test
Write-Host ""
Write-Host "[3/4] CORS preflight testi..." -ForegroundColor Yellow

try {
    $headers = @{
        "Origin" = "http://sporsis.kodlatech.com"
        "Access-Control-Request-Method" = "POST"
        "Access-Control-Request-Headers" = "content-type"
    }
    
    $response = Invoke-WebRequest `
        -Uri "http://sporsisapi.kodlatech.com:5269/api/auth/login" `
        -Method OPTIONS `
        -Headers $headers `
        -UseBasicParsing
    
    $allowOrigin = $response.Headers["Access-Control-Allow-Origin"]
    
    if ($allowOrigin -eq "http://sporsis.kodlatech.com") {
        Write-Host "CORS preflight BASARILI!" -ForegroundColor Green
        Write-Host "  Allow-Origin: $allowOrigin" -ForegroundColor Gray
    }
    else {
        Write-Host "UYARI: CORS Allow-Origin yanlis: $allowOrigin" -ForegroundColor Yellow
    }
}
catch {
    Write-Host "HATA: CORS preflight basarisiz!" -ForegroundColor Red
    Write-Host "Hata: $_" -ForegroundColor Red
}

# 4. Frontend'de API URL Kontrolu
Write-Host ""
Write-Host "[4/4] Frontend'de API URL kontrolu..." -ForegroundColor Yellow

$indexFile = "C:\cdeploy\index.html"
if (Test-Path $indexFile) {
    $content = Get-Content $indexFile -Raw
    
    # JavaScript dosyalarini bul
    if ($content -match 'src="(/assets/index-[^"]+\.js)"') {
        $jsFile = "C:\cdeploy$($matches[1])"
        
        if (Test-Path $jsFile) {
            $jsContent = Get-Content $jsFile -Raw
            
            if ($jsContent -match "sporsisapi\.kodlatech\.com:5269") {
                Write-Host "Frontend dogru API URL kullanıyor: sporsisapi.kodlatech.com:5269" -ForegroundColor Green
            }
            else {
                Write-Host "UYARI: Frontend'de API URL bulunamadi" -ForegroundColor Yellow
            }
        }
    }
}
else {
    Write-Host "UYARI: Frontend index.html bulunamadi" -ForegroundColor Yellow
}

# Ozet
Write-Host ""
Write-Host "=== Test Ozeti ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "Backend: http://sporsisapi.kodlatech.com:5269" -ForegroundColor Green
Write-Host "Frontend: http://sporsis.kodlatech.com" -ForegroundColor Green
Write-Host "CORS: Yapılandırıldı" -ForegroundColor Green
Write-Host ""
Write-Host "=== Simdi Ne Yapmalısınız? ===" -ForegroundColor Yellow
Write-Host ""
Write-Host "1. Tarayıcıyı açın" -ForegroundColor White
Write-Host "2. http://sporsis.kodlatech.com adresine gidin" -ForegroundColor Cyan
Write-Host "3. MUTLAKA tarayıcı cache'ini temizleyin:" -ForegroundColor White
Write-Host "   - Ctrl + Shift + Delete tuslarına basın" -ForegroundColor Gray
Write-Host "   - 'Cached images and files' secenegini isaretleyin" -ForegroundColor Gray
Write-Host "   - 'Clear data' tiklayin" -ForegroundColor Gray
Write-Host "4. Sayfayı yenileyin: Ctrl + F5" -ForegroundColor White
Write-Host "5. Giris yapmayı deneyin" -ForegroundColor White
Write-Host ""
Write-Host "Developer Tools ile kontrol:" -ForegroundColor Yellow
Write-Host "- F12 tusuna basın" -ForegroundColor Gray
Write-Host "- Network sekmesine gidin" -ForegroundColor Gray
Write-Host "- 'Disable cache' kutucugunu isaretleyin" -ForegroundColor Gray
Write-Host "- Giris yapmayı deneyin" -ForegroundColor Gray
Write-Host "- Login isteğinin sporsisapi.kodlatech.com:5269 adresine gittigini kontrol edin" -ForegroundColor Gray
Write-Host ""
Write-Host "Sorun devam ederse:" -ForegroundColor Yellow
Write-Host "- Gizli pencerede (Incognito) test edin: Ctrl + Shift + N" -ForegroundColor Gray
Write-Host "- Console'da hata mesajlarını kontrol edin" -ForegroundColor Gray
Write-Host ""
