# Development modda API'yi calistir
Write-Host "=== API Development Modu Baslatiliyor ===" -ForegroundColor Cyan

Write-Host "`nOrtam Bilgileri:" -ForegroundColor Yellow
Write-Host "  Environment: Development" -ForegroundColor Gray
Write-Host "  Database: 45.13.190.241" -ForegroundColor Gray
Write-Host "  Port: 5000 (HTTP), 5001 (HTTPS)" -ForegroundColor Gray

Write-Host "`nAPI baslatiliyor..." -ForegroundColor Yellow
Write-Host "Swagger: http://localhost:5000/swagger" -ForegroundColor Cyan
Write-Host "Health: http://localhost:5000/health" -ForegroundColor Cyan
Write-Host "`nDurdurmak icin Ctrl+C basin" -ForegroundColor Yellow
Write-Host "----------------------------------------`n" -ForegroundColor Gray

# Development modda calistir
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project src/SporSalonuRandevuSistemi.API/SporSalonuRandevuSistemi.API.csproj
