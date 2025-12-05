# Frontend Development Modu
Write-Host "=== Frontend Development Modu Baslatiliyor ===" -ForegroundColor Cyan

Write-Host "`nOrtam Bilgileri:" -ForegroundColor Yellow
Write-Host "  Framework: React + Vite" -ForegroundColor Gray
Write-Host "  API URL: http://localhost:5269/api" -ForegroundColor Gray
Write-Host "  Port: 5173 (varsayilan)" -ForegroundColor Gray

Write-Host "`nFrontend baslatiliyor..." -ForegroundColor Yellow
Write-Host "Tarayici otomatik acilacak" -ForegroundColor Cyan
Write-Host "`nDurdurmak icin Ctrl+C basin" -ForegroundColor Yellow
Write-Host "----------------------------------------`n" -ForegroundColor Gray

# Frontend'i calistir
Set-Location client
npm run dev
