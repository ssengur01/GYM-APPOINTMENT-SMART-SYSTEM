# 500 Hatası Teşhis Scripti

Write-Host "=== 500 Hatası Teşhis Başlıyor ===" -ForegroundColor Cyan

# 1. IIS Loglarını kontrol et
Write-Host "`n1. IIS Loglarını kontrol ediliyor..." -ForegroundColor Yellow
$iisLogPath = "C:\inetpub\logs\LogFiles"
if (Test-Path $iisLogPath) {
    $latestLog = Get-ChildItem -Path $iisLogPath -Recurse -Filter "*.log" | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($latestLog) {
        Write-Host "Son log dosyası: $($latestLog.FullName)" -ForegroundColor Green
        Write-Host "Son 20 satır:" -ForegroundColor Yellow
        Get-Content $latestLog.FullName -Tail 20
    }
}

# 2. Application Event Log'u kontrol et
Write-Host "`n2. Application Event Log kontrol ediliyor..." -ForegroundColor Yellow
Get-EventLog -LogName Application -Source "IIS*" -Newest 10 -ErrorAction SilentlyContinue | 
    Format-Table TimeGenerated, EntryType, Message -AutoSize

# 3. API'nin çalışıp çalışmadığını kontrol et
Write-Host "`n3. API durumu kontrol ediliyor..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "http://localhost:5000/health" -UseBasicParsing -ErrorAction Stop
    Write-Host "API Yanıt Kodu: $($response.StatusCode)" -ForegroundColor Green
    Write-Host "API Yanıtı: $($response.Content)" -ForegroundColor Green
} catch {
    Write-Host "API Hatası: $($_.Exception.Message)" -ForegroundColor Red
    if ($_.Exception.Response) {
        Write-Host "Hata Detayı: $($_.Exception.Response.StatusCode)" -ForegroundColor Red
    }
}

# 4. Veritabanı bağlantısını test et
Write-Host "`n4. Veritabanı bağlantısı test ediliyor..." -ForegroundColor Yellow
try {
    $connectionString = "Server=localhost;Database=SporSalonuRandevuDB;Integrated Security=true;TrustServerCertificate=true;"
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    Write-Host "Veritabanı bağlantısı başarılı!" -ForegroundColor Green
    $connection.Close()
} catch {
    Write-Host "Veritabanı bağlantı hatası: $($_.Exception.Message)" -ForegroundColor Red
}

# 5. API klasöründeki logları kontrol et
Write-Host "`n5. API log dosyaları kontrol ediliyor..." -ForegroundColor Yellow
$apiLogPath = "C:\deploy\logs"
if (Test-Path $apiLogPath) {
    $apiLogs = Get-ChildItem -Path $apiLogPath -Filter "*.log" | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($apiLogs) {
        Write-Host "Son API log dosyası: $($apiLogs.FullName)" -ForegroundColor Green
        Write-Host "Son 30 satır:" -ForegroundColor Yellow
        Get-Content $apiLogs.FullName -Tail 30
    }
} else {
    Write-Host "API log klasörü bulunamadı: $apiLogPath" -ForegroundColor Red
}

# 6. appsettings.json'u kontrol et
Write-Host "`n6. appsettings.json kontrol ediliyor..." -ForegroundColor Yellow
$appsettingsPath = "C:\deploy\appsettings.json"
if (Test-Path $appsettingsPath) {
    Write-Host "appsettings.json bulundu" -ForegroundColor Green
    $appsettings = Get-Content $appsettingsPath | ConvertFrom-Json
    Write-Host "ConnectionString var mı: $($null -ne $appsettings.ConnectionStrings)" -ForegroundColor Cyan
    Write-Host "Logging yapılandırması var mı: $($null -ne $appsettings.Logging)" -ForegroundColor Cyan
} else {
    Write-Host "appsettings.json bulunamadı!" -ForegroundColor Red
}

# 7. IIS Application Pool durumunu kontrol et
Write-Host "`n7. IIS Application Pool durumu..." -ForegroundColor Yellow
Import-Module WebAdministration -ErrorAction SilentlyContinue
if (Get-Module WebAdministration) {
    $appPool = Get-WebAppPoolState -Name "SporSalonuAPI"
    Write-Host "Application Pool Durumu: $($appPool.Value)" -ForegroundColor Cyan
    
    # Son hataları göster
    $appPoolConfig = Get-Item "IIS:\AppPools\SporSalonuAPI"
    Write-Host "Managed Runtime Version: $($appPoolConfig.managedRuntimeVersion)" -ForegroundColor Cyan
    Write-Host "Pipeline Mode: $($appPoolConfig.managedPipelineMode)" -ForegroundColor Cyan
}

Write-Host "`n=== Teşhis Tamamlandı ===" -ForegroundColor Cyan
Write-Host "`nÖneriler:" -ForegroundColor Yellow
Write-Host "1. Yukarıdaki logları inceleyin" -ForegroundColor White
Write-Host "2. Veritabanı bağlantısı başarısızsa connection string'i kontrol edin" -ForegroundColor White
Write-Host "3. API log dosyasında detaylı hata mesajlarını arayın" -ForegroundColor White
Write-Host "4. Application Pool'un çalıştığından emin olun" -ForegroundColor White
