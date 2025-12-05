# IIS'teki appsettings.json dosyasini guncelle
$sourceFile = "src\SporSalonuRandevuSistemi.API\appsettings.json"
$targetFile = "C:\inetpub\wwwroot\SporSalonuAPI\appsettings.json"

Write-Host "Appsettings.json guncelleniyor..." -ForegroundColor Cyan
Write-Host "Kaynak: $sourceFile"
Write-Host "Hedef: $targetFile"
Write-Host ""

if (Test-Path $sourceFile) {
    Copy-Item -Path $sourceFile -Destination $targetFile -Force
    Write-Host "BASARILI! Dosya kopyalandi." -ForegroundColor Green
    Write-Host ""
    Write-Host "Simdi API'yi yeniden baslatin:" -ForegroundColor Yellow
    Write-Host "1. Ctrl+C ile mevcut API'yi durdurun"
    Write-Host "2. Tekrar calistirin: .\SporSalonuRandevuSistemi.API.exe"
} else {
    Write-Host "HATA! Kaynak dosya bulunamadi: $sourceFile" -ForegroundColor Red
}
