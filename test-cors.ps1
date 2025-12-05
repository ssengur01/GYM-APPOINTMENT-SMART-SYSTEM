# CORS Ayarlarini Test Et
# Bu script CORS ayarlarinin dogru calistigini test eder

Write-Host "=== CORS Test ===" -ForegroundColor Cyan
Write-Host ""

$apiUrl = "http://sporsisapi.kodlatech.com:5269"
$origin = "http://sporsis.kodlatech.com"

Write-Host "API URL: $apiUrl" -ForegroundColor Gray
Write-Host "Origin: $origin" -ForegroundColor Gray
Write-Host ""

# 1. Health Check
Write-Host "[1/3] Health check..." -ForegroundColor Yellow

try {
    $response = Invoke-WebRequest -Uri "$apiUrl/health" -UseBasicParsing -TimeoutSec 10
    Write-Host "API calisiyor (Status: $($response.StatusCode))" -ForegroundColor Green
}
catch {
    Write-Host "HATA: API calismiyor!" -ForegroundColor Red
    Write-Host "Hata: $_" -ForegroundColor Red
    exit 1
}

# 2. Preflight Request (OPTIONS)
Write-Host ""
Write-Host "[2/3] CORS Preflight testi (OPTIONS request)..." -ForegroundColor Yellow

try {
    $headers = @{
        "Origin" = $origin
        "Access-Control-Request-Method" = "POST"
        "Access-Control-Request-Headers" = "content-type"
    }
    
    $response = Invoke-WebRequest `
        -Uri "$apiUrl/api/auth/login" `
        -Method OPTIONS `
        -Headers $headers `
        -UseBasicParsing `
        -TimeoutSec 10
    
    Write-Host "Preflight Response Headers:" -ForegroundColor Gray
    
    $corsHeaders = @(
        "Access-Control-Allow-Origin",
        "Access-Control-Allow-Methods",
        "Access-Control-Allow-Headers",
        "Access-Control-Allow-Credentials"
    )
    
    $allHeadersPresent = $true
    foreach ($header in $corsHeaders) {
        if ($response.Headers[$header]) {
            Write-Host "  $header : $($response.Headers[$header])" -ForegroundColor Green
        }
        else {
            Write-Host "  $header : EKSIK!" -ForegroundColor Red
            $allHeadersPresent = $false
        }
    }
    
    if ($allHeadersPresent) {
        Write-Host ""
        Write-Host "CORS preflight BASARILI!" -ForegroundColor Green
    }
    else {
        Write-Host ""
        Write-Host "UYARI: Bazi CORS header'lari eksik" -ForegroundColor Yellow
    }
}
catch {
    Write-Host "HATA: Preflight request basarisiz!" -ForegroundColor Red
    Write-Host "Hata: $_" -ForegroundColor Red
    Write-Host ""
    Write-Host "Bu, CORS ayarlarinin dogru yapilmadigini gosterir." -ForegroundColor Yellow
}

# 3. Swagger kontrolu
Write-Host ""
Write-Host "[3/3] Swagger erisimi..." -ForegroundColor Yellow

try {
    $response = Invoke-WebRequest -Uri "$apiUrl/swagger/index.html" -UseBasicParsing -TimeoutSec 10
    Write-Host "Swagger erislebilir: $apiUrl/swagger/index.html" -ForegroundColor Green
}
catch {
    Write-Host "UYARI: Swagger erisilemedi" -ForegroundColor Yellow
}

# Ozet
Write-Host ""
Write-Host "=== Test Ozeti ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "API Durumu: Calisyor" -ForegroundColor Green
Write-Host "API URL: $apiUrl" -ForegroundColor Gray
Write-Host "Frontend URL: $origin" -ForegroundColor Gray
Write-Host ""
Write-Host "Eger CORS hatalari devam ediyorsa:" -ForegroundColor Yellow
Write-Host "1. .\update-cors-on-server.ps1 scriptini calistirin" -ForegroundColor Gray
Write-Host "2. API'yi yeniden baslatin" -ForegroundColor Gray
Write-Host "3. Tarayiciyi yenileyin (Ctrl+F5)" -ForegroundColor Gray
Write-Host ""
