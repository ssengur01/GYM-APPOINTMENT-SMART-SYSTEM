# 404 Hatasini Duzelt - SPA Routing Icin web.config Ekle
# Bu script web.config dosyasini ekleyip frontend'i yeniden deploy eder

Write-Host "=== 404 Hatasi Duzeltme (SPA Routing) ===" -ForegroundColor Cyan
Write-Host ""

Write-Host "Sorun: React Router route'lari (ornek: /login) icin web sunucusu" -ForegroundColor Yellow
Write-Host "       index.html'e yonlendirme yapmiyor." -ForegroundColor Yellow
Write-Host ""
Write-Host "Cozum: IIS URL Rewrite ile tum route'lari index.html'e yonlendir" -ForegroundColor Green
Write-Host ""

# 1. web.config kontrolu
Write-Host "[1/4] web.config dosyasi kontrol ediliyor..." -ForegroundColor Yellow

$webConfigPath = ".\client\public\web.config"

if (Test-Path $webConfigPath) {
    Write-Host "web.config mevcut" -ForegroundColor Green
}
else {
    Write-Host "HATA: web.config bulunamadi!" -ForegroundColor Red
    Write-Host "Lutfen once web.config dosyasini olusturun" -ForegroundColor Yellow
    exit 1
}

# 2. Frontend'i build et
Write-Host ""
Write-Host "[2/4] Frontend build ediliyor..." -ForegroundColor Yellow
Write-Host "Bu islem birkaç dakika surebilir..." -ForegroundColor Gray

Push-Location client

npm run build

if ($LASTEXITCODE -ne 0) {
    Write-Host "Build hatasi!" -ForegroundColor Red
    Pop-Location
    exit 1
}

Write-Host "Build basarili" -ForegroundColor Green

# 3. web.config'in build'e dahil oldugunu kontrol et
Write-Host ""
Write-Host "[3/4] Build edilen dosyalar kontrol ediliyor..." -ForegroundColor Yellow

if (Test-Path "dist\web.config") {
    Write-Host "web.config build'e dahil edildi" -ForegroundColor Green
}
else {
    Write-Host "UYARI: web.config build'de bulunamadi!" -ForegroundColor Yellow
    Write-Host "Manuel olarak kopyalanacak..." -ForegroundColor Gray
    Copy-Item -Path "public\web.config" -Destination "dist\web.config"
}

# 4. Deploy et
Write-Host ""
Write-Host "[4/4] Frontend deploy ediliyor..." -ForegroundColor Yellow

$deployPath = "C:\cdeploy"

# Deploy klasorunu olustur
if (!(Test-Path $deployPath)) {
    New-Item -ItemType Directory -Path $deployPath -Force | Out-Null
}

# Eski dosyalari yedekle
$backupPath = "$deployPath\backup-$(Get-Date -Format 'yyyyMMdd-HHmmss')"
if (Test-Path "$deployPath\*") {
    Write-Host "  Yedek olusturuluyor..." -ForegroundColor Gray
    New-Item -ItemType Directory -Path $backupPath -Force | Out-Null
    Copy-Item -Path "$deployPath\*" -Destination $backupPath -Recurse -Force -Exclude "backup-*"
}

# Yeni dosyalari kopyala
Write-Host "  Dosyalar kopyalaniyor..." -ForegroundColor Gray
Copy-Item -Path "dist\*" -Destination $deployPath -Recurse -Force

Pop-Location

Write-Host "Frontend deploy edildi" -ForegroundColor Green

# 5. web.config'i dogrula
Write-Host ""
Write-Host "Deploy edilen web.config kontrol ediliyor..." -ForegroundColor Yellow

if (Test-Path "$deployPath\web.config") {
    Write-Host "web.config deploy edildi" -ForegroundColor Green
    
    $webConfigContent = Get-Content "$deployPath\web.config" -Raw
    if ($webConfigContent -match "React Routes") {
        Write-Host "web.config icerigi dogru" -ForegroundColor Green
    }
}
else {
    Write-Host "HATA: web.config deploy edilmedi!" -ForegroundColor Red
    exit 1
}

# Ozet
Write-Host ""
Write-Host "=== Deploy Basarili! ===" -ForegroundColor Green
Write-Host ""
Write-Host "Yapilan degisiklikler:" -ForegroundColor Cyan
Write-Host "- web.config dosyasi eklendi (IIS URL Rewrite)" -ForegroundColor Gray
Write-Host "- Tum route'lar (/login, /dashboard, vb.) index.html'e yonlendirilecek" -ForegroundColor Gray
Write-Host "- React Router artik dogru calisacak" -ForegroundColor Gray
Write-Host ""
Write-Host "Simdi test edin:" -ForegroundColor Yellow
Write-Host "1. Tarayiciyi acin" -ForegroundColor White
Write-Host "2. http://sporsis.kodlatech.com adresine gidin" -ForegroundColor Cyan
Write-Host "3. Cache temizleyin: Ctrl + Shift + Delete" -ForegroundColor White
Write-Host "4. Sayfayi yenileyin: Ctrl + F5" -ForegroundColor White
Write-Host "5. Giris yapin" -ForegroundColor White
Write-Host ""
Write-Host "404 hatasi artik olmamali!" -ForegroundColor Green
Write-Host ""
Write-Host "Yedek klasor: $backupPath" -ForegroundColor Gray
Write-Host ""
