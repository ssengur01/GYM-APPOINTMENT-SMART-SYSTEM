# Veritabani Kurulum Script
# Bu script veritabanini olusturur ve migration'lari uygular

Write-Host ""
Write-Host "========================================"
Write-Host "  VERITABANI KURULUM"
Write-Host "========================================"
Write-Host ""

$serverName = "192.168.10.10"
$database = "SporSalonuRandevuDB"
$username = "sa"
$password = "MrtYkr2656#?"

# 1. SQL Server baglantisini test et
Write-Host "1. SQL Server baglantisi test ediliyor..." -ForegroundColor Cyan
$masterConnectionString = "Server=$serverName;Database=master;User Id=$username;Password=$password;TrustServerCertificate=True;Connection Timeout=10"

try {
    $connection = New-Object System.Data.SqlClient.SqlConnection
    $connection.ConnectionString = $masterConnectionString
    $connection.Open()
    Write-Host "   SQL Server'a baglanildi." -ForegroundColor Green
    
    # 2. Veritabani var mi kontrol et
    Write-Host ""
    Write-Host "2. Veritabani kontrol ediliyor..." -ForegroundColor Cyan
    $command = $connection.CreateCommand()
    $command.CommandText = "SELECT COUNT(*) FROM sys.databases WHERE name = '$database'"
    $dbExists = $command.ExecuteScalar()
    
    if ($dbExists -eq 0) {
        Write-Host "   Veritabani bulunamadi. Olusturuluyor..." -ForegroundColor Yellow
        
        # Veritabani olustur
        $command.CommandText = "CREATE DATABASE [$database]"
        $command.ExecuteNonQuery() | Out-Null
        
        Write-Host "   Veritabani olusturuldu: $database" -ForegroundColor Green
    } else {
        Write-Host "   Veritabani zaten mevcut: $database" -ForegroundColor Green
    }
    
    $connection.Close()
    
    # 3. Migration'lari uygula
    Write-Host ""
    Write-Host "3. Migration'lar uygulanacak..." -ForegroundColor Cyan
    Write-Host "   Lutfen bekleyin..." -ForegroundColor Yellow
    Write-Host ""
    
    # API projesine git
    Push-Location "src\SporSalonuRandevuSistemi.API"
    
    # Migration'lari uygula
    $output = dotnet ef database update --verbose 2>&1
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "   Migration'lar basariyla uygulandi!" -ForegroundColor Green
    } else {
        Write-Host "   Migration uygulanirken hata olustu:" -ForegroundColor Red
        Write-Host $output
    }
    
    Pop-Location
    
    Write-Host ""
    Write-Host "========================================"
    Write-Host "  KURULUM TAMAMLANDI"
    Write-Host "========================================"
    Write-Host ""
    
} catch {
    Write-Host "   HATA! SQL Server'a baglanilamiyor." -ForegroundColor Red
    Write-Host ""
    Write-Host "Hata Detayi:" -ForegroundColor Yellow
    Write-Host $_.Exception.Message
    Write-Host ""
    Write-Host "Kontrol Edilecekler:" -ForegroundColor Yellow
    Write-Host "1. SQL Server calisiyor mu?"
    Write-Host "2. Server adresi dogru mu? ($serverName)"
    Write-Host "3. Kullanici adi ve sifre dogru mu?"
    Write-Host "4. Firewall 1433 portunu engelliyor mu?"
}
