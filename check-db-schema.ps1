# Veritabani semasini kontrol et
$connectionString = "Server=localhost;Database=SporSalonuRandevuDB;Integrated Security=true;TrustServerCertificate=true;"

Write-Host "=== Veritabani Sema Kontrolu ===" -ForegroundColor Cyan

try {
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    Write-Host "`n[OK] Veritabani baglantisi basarili" -ForegroundColor Green
    
    # Users tablosunun kolonlarini listele
    $query = "SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' ORDER BY ORDINAL_POSITION"
    $command = New-Object System.Data.SqlClient.SqlCommand($query, $connection)
    $adapter = New-Object System.Data.SqlClient.SqlDataAdapter($command)
    $dataset = New-Object System.Data.DataSet
    $adapter.Fill($dataset) | Out-Null
    
    Write-Host "`nUsers Tablosu Kolonlari:" -ForegroundColor Yellow
    $dataset.Tables[0] | Format-Table -AutoSize
    
    # Simdi dogru kolonlarla kullanicilari listele
    $query2 = "SELECT TOP 10 * FROM Users"
    $command2 = New-Object System.Data.SqlClient.SqlCommand($query2, $connection)
    $adapter2 = New-Object System.Data.SqlClient.SqlDataAdapter($command2)
    $dataset2 = New-Object System.Data.DataSet
    $adapter2.Fill($dataset2) | Out-Null
    
    Write-Host "`nKullanicilar:" -ForegroundColor Yellow
    $dataset2.Tables[0] | Format-Table -AutoSize
    
    $connection.Close()
    
} catch {
    Write-Host "`n[HATA] $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n=== Kontrol Tamamlandi ===" -ForegroundColor Cyan
