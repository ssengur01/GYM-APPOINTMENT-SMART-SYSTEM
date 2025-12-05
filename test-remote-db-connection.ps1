# Uzak sunucu veritabani baglantisi testi
$connectionString = "Server=45.13.190.241;Database=SporSalonuRandevuDB;User Id=sa;Password=#Kodla1308?;TrustServerCertificate=True;Connection Timeout=30"

Write-Host "=== Uzak Sunucu Veritabani Baglanti Testi ===" -ForegroundColor Cyan
Write-Host "Sunucu: 45.13.190.241" -ForegroundColor Yellow
Write-Host "Veritabani: SporSalonuRandevuDB" -ForegroundColor Yellow
Write-Host "Kullanici: sa" -ForegroundColor Yellow

try {
    Write-Host "`nBaglanti test ediliyor..." -ForegroundColor Yellow
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    
    Write-Host "[OK] Veritabani baglantisi basarili!" -ForegroundColor Green
    
    # Veritabani bilgilerini al
    $query = "SELECT @@VERSION AS Version, DB_NAME() AS DatabaseName, GETDATE() AS ServerTime"
    $command = New-Object System.Data.SqlClient.SqlCommand($query, $connection)
    $adapter = New-Object System.Data.SqlClient.SqlDataAdapter($command)
    $dataset = New-Object System.Data.DataSet
    $adapter.Fill($dataset) | Out-Null
    
    Write-Host "`nSunucu Bilgileri:" -ForegroundColor Yellow
    Write-Host "Database: $($dataset.Tables[0].Rows[0].DatabaseName)" -ForegroundColor Gray
    Write-Host "Server Time: $($dataset.Tables[0].Rows[0].ServerTime)" -ForegroundColor Gray
    
    # Tablolari listele
    $tablesQuery = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' ORDER BY TABLE_NAME"
    $tablesCommand = New-Object System.Data.SqlClient.SqlCommand($tablesQuery, $connection)
    $tablesAdapter = New-Object System.Data.SqlClient.SqlDataAdapter($tablesCommand)
    $tablesDataset = New-Object System.Data.DataSet
    $tablesAdapter.Fill($tablesDataset) | Out-Null
    
    Write-Host "`nTablolar ($($tablesDataset.Tables[0].Rows.Count) adet):" -ForegroundColor Yellow
    $tablesDataset.Tables[0] | Format-Table -AutoSize
    
    $connection.Close()
    
    Write-Host "[OK] Veritabani hazir!" -ForegroundColor Green
    
} catch {
    Write-Host "[HATA] Baglanti basarisiz!" -ForegroundColor Red
    Write-Host "Hata: $($_.Exception.Message)" -ForegroundColor Red
    
    Write-Host "`nOlasiliklar:" -ForegroundColor Yellow
    Write-Host "1. Sunucu firewall'u 1433 portunu engelliyor olabilir" -ForegroundColor White
    Write-Host "2. SQL Server uzak baglantilara izin vermiyor olabilir" -ForegroundColor White
    Write-Host "3. Kullanici adi veya sifre yanlis olabilir" -ForegroundColor White
}

Write-Host "`n=== Test Tamamlandi ===" -ForegroundColor Cyan
