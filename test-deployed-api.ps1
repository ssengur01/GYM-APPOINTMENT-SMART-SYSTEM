# Deployed API Test Script

Write-Host ""
Write-Host "========================================"
Write-Host "  DEPLOYED API TEST"
Write-Host "========================================"
Write-Host ""

Write-Host "Not: API'nin calisiyor olmasi gerekiyor!" -ForegroundColor Yellow
Write-Host "Eger API calismiyor ise:" -ForegroundColor Yellow
Write-Host "  cd C:\deploy\backend" -ForegroundColor Gray
Write-Host "  .\run-api.ps1" -ForegroundColor Gray
Write-Host ""

Start-Sleep -Seconds 2

# Health Check
Write-Host "=== HEALTH CHECK ===" -ForegroundColor Cyan
try {
    $health = Invoke-RestMethod -Uri "http://localhost:5000/health" -Method GET
    Write-Host "Status: $($health.status)" -ForegroundColor Green
    Write-Host "Database: $($health.database)" -ForegroundColor Green
    Write-Host "Timestamp: $($health.timestamp)" -ForegroundColor Gray
} catch {
    Write-Host "HATA: API'ye ulasilamiyor!" -ForegroundColor Red
    Write-Host "Hata: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host ""
    Write-Host "Lutfen API'yi baslatin:" -ForegroundColor Yellow
    Write-Host "  cd C:\deploy\backend" -ForegroundColor White
    Write-Host "  .\run-api.ps1" -ForegroundColor White
    exit
}

Write-Host ""
Write-Host "=== API BILGILERI ===" -ForegroundColor Cyan
Write-Host "API URL: http://localhost:5000" -ForegroundColor Green
Write-Host "Swagger: http://localhost:5000/swagger" -ForegroundColor Green
Write-Host "Health: http://localhost:5000/health" -ForegroundColor Green

Write-Host ""
Write-Host "=== ENDPOINT'LER ===" -ForegroundColor Cyan
Write-Host "Auth:" -ForegroundColor White
Write-Host "  POST /api/auth/login" -ForegroundColor Gray
Write-Host "  POST /api/auth/refresh" -ForegroundColor Gray
Write-Host ""
Write-Host "Resources:" -ForegroundColor White
Write-Host "  GET /api/tenant" -ForegroundColor Gray
Write-Host "  GET /api/trainer" -ForegroundColor Gray
Write-Host "  GET /api/customer" -ForegroundColor Gray
Write-Host "  GET /api/appointment" -ForegroundColor Gray
Write-Host "  GET /api/holiday" -ForegroundColor Gray
Write-Host "  GET /api/room" -ForegroundColor Gray
Write-Host "  GET /api/educationpackage" -ForegroundColor Gray

Write-Host ""
Write-Host "========================================"
Write-Host "  TEST TAMAMLANDI"
Write-Host "========================================"
Write-Host ""
