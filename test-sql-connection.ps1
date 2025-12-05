# SQL Server Baglanti Testi
$serverName = "192.168.10.10"
$database = "SporSalonuRandevuDB"
$username = "sa"
$password = "MrtYkr2656#?"

$connectionString = "Server=$serverName;Database=$database;User Id=$username;Password=$password;TrustServerCertificate=True;Connection Timeout=5"

Write-Host "SQL Server Baglanti Testi" -ForegroundColor Cyan
Write-Host "Server: $serverName"
Write-Host "Database: $database"
Write-Host ""

try {
    $connection = New-Object System.Data.SqlClient.SqlConnection
    $connection.ConnectionString = $connectionString
    
    Write-Host "Baglaniliyor..." -ForegroundColor Yellow
    $connection.Open()
    
    Write-Host "BASARILI! SQL Server'a baglanildi." -ForegroundColor Green
    
    $command = $connection.CreateCommand()
    $command.CommandText = "SELECT @@VERSION"
    $version = $command.ExecuteScalar()
    
    Write-Host ""
    Write-Host "SQL Server Version:"
    Write-Host $version
    
    $connection.Close()
    
} catch {
    Write-Host "HATA! SQL Server'a baglanilamiyor." -ForegroundColor Red
    Write-Host ""
    Write-Host "Hata Mesaji:" -ForegroundColor Yellow
    Write-Host $_.Exception.Message
    Write-Host ""
    Write-Host "Olasi Nedenler:" -ForegroundColor Yellow
    Write-Host "1. SQL Server calismiyordur"
    Write-Host "2. Firewall 1433 portunu engelliyor"
    Write-Host "3. SQL Server uzak baglantilara izin vermiyor"
    Write-Host "4. Kullanici adi veya sifre yanlis"
}
