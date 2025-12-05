# Frontend API URL Duzeltme ve Yeniden Deploy
# Bu script frontend'i dogru API URL ile yeniden build edip deploy eder

Write-Host "=== Frontend API URL Duzeltme ===" -ForegroundColor Cyan
Write-Host ""

# 1. Environment dosyasini kontrol et
Write-Host "[1/5] Environment dosyasi kontrol ediliyor..." -ForegroundColor Yellow

$envFile = ".\client\.env.production"
$envContent = Get-Content $envFile -Raw

Write-Host "Mevcut .env.production:" -ForegroundColor Gray
Write-Host $envContent -ForegroundColor Gray

if ($envContent -match "sporsisapi\.kodlatech\.com:5269") {
    Write-Host "API URL dogru: sporsisapi.kodlatech.com:5269" -ForegroundColor Green
}
else {
    Write-Host "UYARI: API URL yanlis gorunuyor!" -ForegroundColor Yellow
}

# 2. Node modules kontrolu
Write-Host ""
Write-Host "[2/5] Node modules kontrol ediliyor..." -ForegroundColor Yellow

Push-Location client

if (!(Test-Path "node_modules")) {
    Write-Host "Node modules bulunamadi, yukleniyor..." -ForegroundColor Yellow
    npm install
}
else {
    Write-Host "Node modules mevcut" -ForegroundColor Green
}

# 3. Frontend'i build et
Write-Host ""
Write-Host "[3/5] Frontend build ediliyor..." -ForegroundColor Yellow
Write-Host "Bu islem birkaç dakika surebilir..." -ForegroundColor Gray

npm run build

if ($LASTEXITCODE -ne 0) {
    Write-Host "Build hatasi!" -ForegroundColor Red
    Pop-Location
    exit 1
}

Write-Host "Build basarili" -ForegroundColor Green

# 4. Build edilen dosyalarda API URL'i kontrol et
Write-Host ""
Write-Host "[4/5] Build edilen dosyalarda API URL kontrol ediliyor..." -ForegroundColor Yellow

$distFiles = Get-ChildItem -Path "dist\assets\*.js" -File

$wrongUrlFound = $false
$correctUrlFound = $false

foreach ($file in $distFiles) {
    $content = Get-Content $file.FullName -Raw
    
    if ($content -match "sporsis\.kodlatech\.com:5269") {
        Write-Host "UYARI: Yanlis URL bulundu: $($file.Name)" -ForegroundColor Red
        $wrongUrlFound = $true
    }
    
    if ($content -match "sporsisapi\.kodlatech\.com:5269") {
        Write-Host "Dogru URL bulundu: $($file.Name)" -ForegroundColor Green
        $correctUrlFound = $true
    }
}

if ($wrongUrlFound) {
    Write-Host ""
    Write-Host "HATA: Build edilen dosyalarda yanlis URL var!" -ForegroundColor Red
    Write-Host "Lutfen .env.production dosyasini kontrol edin" -ForegroundColor Yellow
    Pop-Location
    exit 1
}

if ($correctUrlFound) {
    Write-Host ""
    Write-Host "API URL dogru: sporsisapi.kodlatech.com:5269" -ForegroundColor Green
}

# 5. Deploy et
Write-Host ""
Write-Host "[5/5] Frontend deploy ediliyor..." -ForegroundColor Yellow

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

# 6. Test
Write-Host ""
Write-Host "=== Deploy Basarili! ===" -ForegroundColor Green
Write-Host ""
Write-Host "Frontend URL: http://sporsis.kodlatech.com" -ForegroundColor Cyan
Write-Host "API URL: http://sporsisapi.kodlatech.com:5269" -ForegroundColor Cyan
Write-Host ""
Write-Host "Simdi tarayiciyi acip test edin:" -ForegroundColor Yellow
Write-Host "1. http://sporsis.kodlatech.com adresine gidin" -ForegroundColor Gray
Write-Host "2. Tarayici cache'ini temizleyin (Ctrl+Shift+Delete)" -ForegroundColor Gray
Write-Host "3. Sayfayi yenileyin (Ctrl+F5)" -ForegroundColor Gray
Write-Host "4. Giris yapin" -ForegroundColor Gray
Write-Host ""
Write-Host "Developer Tools (F12) -> Network sekmesinde istekleri kontrol edin" -ForegroundColor Gray
Write-Host "API istekleri sporsisapi.kodlatech.com:5269 adresine gitmeli" -ForegroundColor Gray
Write-Host ""
Write-Host "Yedek klasor: $backupPath" -ForegroundColor Gray
Write-Host ""
