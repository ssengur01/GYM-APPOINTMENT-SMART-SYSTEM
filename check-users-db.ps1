# Veritabanindaki kullanicilari kontrol et
$connectionString = "Server=localhost;Database=SporSalonuRandevuDB;Integrated Security=true;TrustServerCertificate=true;"

Write-Host "=== Veritabani Kullanici Kontrolu ===" -ForegroundColor Cyan

try {
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    Write-Host "`n[OK] Veritabani baglantisi basarili" -ForegroundColor Green
    
    # Tum kullanicilari listele
    $query = "SELECT Id, Email, FirstName, LastName, Role, IsActive FROM Users"
    $command = New-Object System.Data.SqlClient.SqlCommand($query, $connection)
    $adapter = New-Object System.Data.SqlClient.SqlDataAdapter($command)
    $dataset = New-Object System.Data.DataSet
    $adapter.Fill($dataset) | Out-Null
    
    Write-Host "`nKullanicilar:" -ForegroundColor Yellow
    $dataset.Tables[0] | Format-Table -AutoSize
    
    # superadmin@test.com var mi kontrol et
    $query2 = "SELECT * FROM Users WHERE Email = 'superadmin@test.com'"
    $command2 = New-Object System.Data.SqlClient.SqlCommand($query2, $connection)
    $adapter2 = New-Object System.Data.SqlClient.SqlDataAdapter($command2)
    $dataset2 = New-Object System.Data.DataSet
    $adapter2.Fill($dataset2) | Out-Null
    
    if ($dataset2.Tables[0].Rows.Count -gt 0) {
        Write-Host "`n[OK] superadmin@test.com kullanicisi bulundu" -ForegroundColor Green
        $user = $dataset2.Tables[0].Rows[0]
        Write-Host "Email: $($user.Email)" -ForegroundColor Gray
        Write-Host "Role: $($user.Role)" -ForegroundColor Gray
        Write-Host "IsActive: $($user.IsActive)" -ForegroundColor Gray
        Write-Host "PasswordHash uzunlugu: $($user.PasswordHash.Length)" -ForegroundColor Gray
    } else {
        Write-Host "`n[UYARI] superadmin@test.com kullanicisi bulunamadi!" -ForegroundColor Red
        Write-Host "Bu kullaniciyi olusturmak icin create-test-user.sql scriptini calistirin" -ForegroundColor Yellow
    }
    
    $connection.Close()
    
} catch {
    Write-Host "`n[HATA] Veritabani baglanti hatasi: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n=== Kontrol Tamamlandi ===" -ForegroundColor Cyan
