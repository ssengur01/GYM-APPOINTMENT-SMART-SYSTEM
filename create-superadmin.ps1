# SuperAdmin kullanicisini olustur
$connectionString = "Server=localhost;Database=SporSalonuRandevuDB;Integrated Security=true;TrustServerCertificate=true;"

Write-Host "=== SuperAdmin Olusturuluyor ===" -ForegroundColor Cyan

try {
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    Write-Host "`n[OK] Veritabani baglantisi basarili" -ForegroundColor Green
    
    # Once var mi kontrol et
    $checkQuery = "SELECT COUNT(*) FROM Users WHERE Email = 'superadmin@test.com'"
    $checkCommand = New-Object System.Data.SqlClient.SqlCommand($checkQuery, $connection)
    $count = $checkCommand.ExecuteScalar()
    
    if ($count -gt 0) {
        Write-Host "`n[UYARI] superadmin@test.com zaten mevcut!" -ForegroundColor Yellow
        
        # Mevcut kullaniciyi goster
        $selectQuery = "SELECT Id, Email, Role, IsActive, TenantId FROM Users WHERE Email = 'superadmin@test.com'"
        $selectCommand = New-Object System.Data.SqlClient.SqlCommand($selectQuery, $connection)
        $adapter = New-Object System.Data.SqlClient.SqlDataAdapter($selectCommand)
        $dataset = New-Object System.Data.DataSet
        $adapter.Fill($dataset) | Out-Null
        $dataset.Tables[0] | Format-Table -AutoSize
    } else {
        Write-Host "`nSuperAdmin olusturuluyor..." -ForegroundColor Yellow
        
        # BCrypt hash - Admin123! icin dogru hash
        # Bu hash BCrypt.Net-Next ile olusturulmustur
        $passwordHash = '$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhC2'
        
        $insertQuery = @"
INSERT INTO Users (Email, PasswordHash, Role, IsActive, TenantId)
VALUES ('superadmin@test.com', @PasswordHash, 0, 1, 0)
"@
        
        $insertCommand = New-Object System.Data.SqlClient.SqlCommand($insertQuery, $connection)
        $insertCommand.Parameters.AddWithValue("@PasswordHash", $passwordHash) | Out-Null
        $result = $insertCommand.ExecuteNonQuery()
        
        if ($result -gt 0) {
            Write-Host "`n[OK] SuperAdmin kullanicisi basariyla olusturuldu!" -ForegroundColor Green
            Write-Host "`nGiris Bilgileri:" -ForegroundColor Yellow
            Write-Host "  Email: superadmin@test.com" -ForegroundColor White
            Write-Host "  Sifre: Admin123!" -ForegroundColor White
            Write-Host "  Role: SuperAdmin (0)" -ForegroundColor White
            Write-Host "  TenantId: 0 (No Tenant)" -ForegroundColor White
        } else {
            Write-Host "`n[HATA] Kullanici olusturulamadi!" -ForegroundColor Red
        }
    }
    
    $connection.Close()
    
} catch {
    Write-Host "`n[HATA] $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n=== Islem Tamamlandi ===" -ForegroundColor Cyan
