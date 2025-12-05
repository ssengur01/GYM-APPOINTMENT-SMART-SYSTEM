# IIS Deployment Script
# Bu script API'yi IIS'e deploy eder ve veritabanını günceller

param(
    [string]$SiteName = "SporSalonuAPI",
    [string]$AppPoolName = "SporSalonuAppPool",
    [string]$DeployPath = "C:\inetpub\wwwroot\SporSalonuAPI",
    [string]$Port = "80",
    [switch]$CreateDatabase,
    [switch]$EnableSwagger
)

Write-Host "=== Spor Salonu API Deployment ===" -ForegroundColor Cyan
Write-Host ""

# 1. Uygulamayı Publish Et
Write-Host "[1/7] API publish ediliyor..." -ForegroundColor Yellow
$publishPath = ".\publish"

try {
    dotnet publish .\src\SporSalonuRandevuSistemi.API\SporSalonuRandevuSistemi.API.csproj `
        -c Release `
        -o $publishPath `
        --no-restore
    
    Write-Host "✓ Publish başarılı" -ForegroundColor Green
}
catch {
    Write-Host "✗ Publish hatası: $_" -ForegroundColor Red
    exit 1
}

# 2. IIS Application Pool Oluştur/Güncelle
Write-Host "[2/7] IIS Application Pool yapılandırılıyor..." -ForegroundColor Yellow

Import-Module WebAdministration

# Application Pool var mı kontrol et
if (!(Test-Path "IIS:\AppPools\$AppPoolName")) {
    Write-Host "  Application Pool oluşturuluyor..." -ForegroundColor Gray
    New-WebAppPool -Name $AppPoolName
}

# Application Pool ayarları
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name "managedRuntimeVersion" -Value ""
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name "managedPipelineMode" -Value "Integrated"
Set-ItemProperty "IIS:\AppPools\$AppPoolName" -Name "startMode" -Value "AlwaysRunning"

Write-Host "✓ Application Pool hazır" -ForegroundColor Green

# 3. Application Pool'u Durdur
Write-Host "[3/7] Application Pool durduruluyor..." -ForegroundColor Yellow

try {
    Stop-WebAppPool -Name $AppPoolName -ErrorAction SilentlyContinue
    Start-Sleep -Seconds 2
    Write-Host "✓ Application Pool durduruldu" -ForegroundColor Green
}
catch {
    Write-Host "  Application Pool zaten durdurulmuş" -ForegroundColor Gray
}

# 4. Dosyaları Kopyala
Write-Host "[4/7] Dosyalar kopyalanıyor..." -ForegroundColor Yellow

# Deploy klasörünü oluştur
if (!(Test-Path $DeployPath)) {
    New-Item -ItemType Directory -Path $DeployPath -Force | Out-Null
}

# Eski dosyaları yedekle
$backupPath = "$DeployPath.backup.$(Get-Date -Format 'yyyyMMdd_HHmmss')"
if (Test-Path $DeployPath) {
    Write-Host "  Yedek oluşturuluyor: $backupPath" -ForegroundColor Gray
    Copy-Item -Path $DeployPath -Destination $backupPath -Recurse -Force
}

# Yeni dosyaları kopyala
Copy-Item -Path "$publishPath\*" -Destination $DeployPath -Recurse -Force

Write-Host "✓ Dosyalar kopyalandı" -ForegroundColor Green

# 5. web.config Oluştur
Write-Host "[5/7] web.config oluşturuluyor..." -ForegroundColor Yellow

$webConfigContent = @"
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <location path="." inheritInChildApplications="false">
    <system.webServer>
      <handlers>
        <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
      </handlers>
      <aspNetCore processPath="dotnet" 
                  arguments=".\SporSalonuRandevuSistemi.API.dll" 
                  stdoutLogEnabled="true" 
                  stdoutLogFile=".\logs\stdout" 
                  hostingModel="inprocess">
        <environmentVariables>
          <environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Production" />
        </environmentVariables>
      </aspNetCore>
      <httpCompression>
        <dynamicTypes>
          <add mimeType="application/json" enabled="true" />
          <add mimeType="application/javascript" enabled="true" />
        </dynamicTypes>
      </httpCompression>
      <httpProtocol>
        <customHeaders>
          <remove name="X-Powered-By" />
          <add name="X-Content-Type-Options" value="nosniff" />
          <add name="X-Frame-Options" value="SAMEORIGIN" />
          <add name="X-XSS-Protection" value="1; mode=block" />
        </customHeaders>
      </httpProtocol>
    </system.webServer>
  </location>
</configuration>
"@

$webConfigContent | Out-File -FilePath "$DeployPath\web.config" -Encoding UTF8 -Force

Write-Host "✓ web.config oluşturuldu" -ForegroundColor Green

# 6. Logs Klasörü Oluştur ve İzinleri Ayarla
Write-Host "[6/7] İzinler ayarlanıyor..." -ForegroundColor Yellow

$logsPath = "$DeployPath\logs"
if (!(Test-Path $logsPath)) {
    New-Item -ItemType Directory -Path $logsPath -Force | Out-Null
}

# IIS kullanıcılarına izin ver
icacls $DeployPath /grant "IIS_IUSRS:(OI)(CI)RX" /T | Out-Null
icacls $logsPath /grant "IIS_IUSRS:(OI)(CI)M" /T | Out-Null

Write-Host "✓ İzinler ayarlandı" -ForegroundColor Green

# 7. IIS Site Oluştur/Güncelle
Write-Host "[7/7] IIS Site yapılandırılıyor..." -ForegroundColor Yellow

# Site var mı kontrol et
if (!(Test-Path "IIS:\Sites\$SiteName")) {
    Write-Host "  Site oluşturuluyor..." -ForegroundColor Gray
    New-Website -Name $SiteName `
        -PhysicalPath $DeployPath `
        -ApplicationPool $AppPoolName `
        -Port $Port
}
else {
    # Mevcut site'ı güncelle
    Set-ItemProperty "IIS:\Sites\$SiteName" -Name "physicalPath" -Value $DeployPath
    Set-ItemProperty "IIS:\Sites\$SiteName" -Name "applicationPool" -Value $AppPoolName
}

Write-Host "✓ IIS Site hazır" -ForegroundColor Green

# 8. Veritabanı Migration (opsiyonel)
if ($CreateDatabase) {
    Write-Host ""
    Write-Host "[BONUS] Veritabanı migration çalıştırılıyor..." -ForegroundColor Yellow
    
    try {
        Push-Location $DeployPath
        
        # Migration'ları çalıştır
        dotnet SporSalonuRandevuSistemi.Infrastructure.dll database update
        
        Pop-Location
        Write-Host "✓ Veritabanı güncellendi" -ForegroundColor Green
    }
    catch {
        Pop-Location
        Write-Host "✗ Veritabanı migration hatası: $_" -ForegroundColor Red
        Write-Host "  Manuel olarak migration çalıştırmanız gerekebilir" -ForegroundColor Yellow
    }
}

# 9. Swagger'ı Etkinleştir (opsiyonel)
if ($EnableSwagger) {
    Write-Host ""
    Write-Host "[BONUS] Swagger etkinleştiriliyor..." -ForegroundColor Yellow
    
    $appsettingsPath = "$DeployPath\appsettings.json"
    if (Test-Path $appsettingsPath) {
        $appsettings = Get-Content $appsettingsPath | ConvertFrom-Json
        $appsettings | Add-Member -NotePropertyName "EnableSwagger" -NotePropertyValue $true -Force
        $appsettings | ConvertTo-Json -Depth 10 | Set-Content $appsettingsPath
        
        Write-Host "✓ Swagger etkinleştirildi" -ForegroundColor Green
    }
}

# 10. Application Pool'u Başlat
Write-Host ""
Write-Host "Application Pool başlatılıyor..." -ForegroundColor Yellow

try {
    Start-WebAppPool -Name $AppPoolName
    Start-Sleep -Seconds 3
    Write-Host "✓ Application Pool başlatıldı" -ForegroundColor Green
}
catch {
    Write-Host "✗ Application Pool başlatma hatası: $_" -ForegroundColor Red
}

# 11. Health Check
Write-Host ""
Write-Host "Health check yapılıyor..." -ForegroundColor Yellow

Start-Sleep -Seconds 5

try {
    $healthUrl = "http://localhost:$Port/health"
    $response = Invoke-WebRequest -Uri $healthUrl -UseBasicParsing -TimeoutSec 10
    
    if ($response.StatusCode -eq 200) {
        Write-Host "✓ API çalışıyor!" -ForegroundColor Green
        Write-Host ""
        Write-Host "=== Deployment Başarılı! ===" -ForegroundColor Green
        Write-Host ""
        Write-Host "API URL: http://localhost:$Port" -ForegroundColor Cyan
        Write-Host "Health Check: http://localhost:$Port/health" -ForegroundColor Cyan
        
        if ($EnableSwagger) {
            Write-Host "Swagger UI: http://localhost:$Port/swagger" -ForegroundColor Cyan
        }
        
        Write-Host ""
        Write-Host "Log dosyaları: $logsPath" -ForegroundColor Gray
    }
}
catch {
    Write-Host "✗ Health check başarısız: $_" -ForegroundColor Red
    Write-Host ""
    Write-Host "Sorun giderme için:" -ForegroundColor Yellow
    Write-Host "1. Log dosyalarını kontrol edin: $logsPath" -ForegroundColor Gray
    Write-Host "2. IIS Event Log'larını kontrol edin" -ForegroundColor Gray
    Write-Host "3. Application Pool'un çalıştığını kontrol edin" -ForegroundColor Gray
}

Write-Host ""
Write-Host "Yedek klasör: $backupPath" -ForegroundColor Gray
Write-Host ""

# Temizlik
Remove-Item -Path $publishPath -Recurse -Force -ErrorAction SilentlyContinue
