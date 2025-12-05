# Frontend Deployment Script
# Frontend'i build edip C:\deploy\frontend klasorune deploy eder

Write-Host ""
Write-Host "========================================"
Write-Host "  FRONTEND DEPLOYMENT - C:\deploy"
Write-Host "========================================"
Write-Host ""

$deployPath = "C:\deploy\frontend"
$clientPath = ".\client"

# 1. Node modules kontrol
Write-Host "[1/5] Dependencies kontrol ediliyor..." -ForegroundColor Cyan

Push-Location $clientPath

if (!(Test-Path "node_modules")) {
    Write-Host "   Node modules yukleniyor..." -ForegroundColor Yellow
    npm install
    if ($LASTEXITCODE -ne 0) {
        Write-Host "   npm install hatasi!" -ForegroundColor Red
        Pop-Location
        exit 1
    }
}

Write-Host "   Dependencies hazir!" -ForegroundColor Green

# 2. Frontend Build
Write-Host ""
Write-Host "[2/5] Frontend build ediliyor..." -ForegroundColor Cyan
Write-Host "   API URL: http://sporsisapi.kodlatech.com:5269/api" -ForegroundColor Gray

npm run build

if ($LASTEXITCODE -ne 0) {
    Write-Host "   Build hatasi!" -ForegroundColor Red
    Pop-Location
    exit 1
}

Write-Host "   Build basarili!" -ForegroundColor Green

Pop-Location

# 3. Deploy Klasorunu Hazirla
Write-Host ""
Write-Host "[3/5] Deploy klasoru hazirlaniyor..." -ForegroundColor Cyan

# C:\deploy klasoru var mi?
if (!(Test-Path "C:\deploy")) {
    Write-Host "   C:\deploy klasoru olusturuluyor..." -ForegroundColor Yellow
    New-Item -ItemType Directory -Path "C:\deploy" -Force | Out-Null
}

# Eski frontend'i yedekle
if (Test-Path $deployPath) {
    $backupPath = "C:\deploy\frontend.backup.$(Get-Date -Format 'yyyyMMdd_HHmmss')"
    Write-Host "   Mevcut frontend yedekleniyor: $backupPath" -ForegroundColor Yellow
    Move-Item -Path $deployPath -Destination $backupPath -Force
}

# Yeni klasor olustur
New-Item -ItemType Directory -Path $deployPath -Force | Out-Null
Write-Host "   Deploy klasoru hazir: $deployPath" -ForegroundColor Green

# 4. Dosyalari Kopyala
Write-Host ""
Write-Host "[4/5] Dosyalar kopyalaniyor..." -ForegroundColor Cyan

Copy-Item -Path "$clientPath\dist\*" -Destination $deployPath -Recurse -Force
Write-Host "   Dosyalar kopyalandi!" -ForegroundColor Green

# 5. README Olustur
Write-Host ""
Write-Host "[5/5] README olusturuluyor..." -ForegroundColor Cyan

$readmeContent = @"
# Spor Salonu - Frontend

## Kurulum Tamamlandi!

Frontend basariyla C:\deploy\frontend klasorune deploy edildi.

## API Baglantisi

Frontend su API'ye baglanacak:
- **API URL:** http://sporsisapi.kodlatech.com:5269/api

## Dosya Yapisi

``````
C:\deploy\
├── frontend\
│   ├── index.html
│   ├── assets\
│   │   ├── index-[hash].js
│   │   └── index-[hash].css
│   └── README.md
``````

## Frontend'i Calistirma

### Yontem 1: IIS ile Serve Et
1. IIS Manager'i acin
2. Yeni bir site olusturun
3. Physical path: C:\deploy\frontend
4. Port: 80 veya 3000

### Yontem 2: HTTP Server ile
``````powershell
cd C:\deploy\frontend
npx http-server -p 3000
``````

### Yontem 3: Python HTTP Server
``````powershell
cd C:\deploy\frontend
python -m http.server 3000
``````

## Onemli Notlar

1. **API Baglantisi:** Frontend http://sporsisapi.kodlatech.com:5269/api adresine istek yapar
2. **CORS:** Backend'in CORS ayarlarinda frontend domain'i olmali
3. **Production Build:** Bu bir production build'dir (minified ve optimized)

## Test

Frontend'i test etmek icin:
1. Frontend'i bir web server ile serve edin
2. Tarayicida acin
3. Login sayfasinda giris yapin
4. Developer Console'da network isteklerini kontrol edin

## Guncelleme

Frontend'i guncellemek icin proje klasorunde:
``````powershell
.\deploy-frontend.ps1
``````

## Environment Variables

Build sirasinda kullanilan environment variables:
- **VITE_API_BASE_URL:** http://sporsisapi.kodlatech.com:5269/api

---
Deploy Tarihi: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')
API URL: http://sporsisapi.kodlatech.com:5269/api
"@

$readmeContent | Out-File -FilePath "$deployPath\README.md" -Encoding UTF8 -Force

Write-Host "   README olusturuldu!" -ForegroundColor Green

# Ozet
Write-Host ""
Write-Host "========================================"
Write-Host "  DEPLOYMENT BASARILI!"
Write-Host "========================================"
Write-Host ""
Write-Host "Frontend Konumu:" -ForegroundColor Cyan
Write-Host "  C:\deploy\frontend" -ForegroundColor White
Write-Host ""
Write-Host "API Baglantisi:" -ForegroundColor Cyan
Write-Host "  http://sporsisapi.kodlatech.com:5269/api" -ForegroundColor White
Write-Host ""
Write-Host "Frontend'i Calistirmak icin:" -ForegroundColor Cyan
Write-Host "  cd C:\deploy\frontend" -ForegroundColor White
Write-Host "  npx http-server -p 3000" -ForegroundColor White
Write-Host ""
Write-Host "veya IIS ile serve edin" -ForegroundColor Gray
Write-Host ""
