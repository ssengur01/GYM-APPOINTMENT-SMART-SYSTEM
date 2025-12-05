# SuperAdmin kullanicisini kontrol et
$connectionString = "Server=localhost;Database=SporSalonuRandevuDB;Integrated Security=true;TrustServerCertificate=true;"

Write-Host "=== SuperAdmin Kontrolu ===" -ForegroundColor Cyan

try {
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    Write-Host "`n[OK] Veritabani baglantisi basarili" -ForegroundColor Green
    
    # superadmin@test.com var mi kontrol et
    $query = "SELECT Id, Email, Role, IsActive, TenantId, LEN(PasswordHash) as PasswordHashLength FROM Users WHERE Email = 'superadmin@test.com'"
    $command = New-Object System.Data.SqlClient.SqlCommand($query, $connection)
    $adapter = New-Object System.Data.SqlClient.SqlDataAdapter($command)
    $dataset = New-Object System.Data.DataSet
    $adapter.Fill($dataset) | Out-Null
    
    if ($dataset.Tables[0].Rows.Count -gt 0) {
        Write-Host "`n[OK] superadmin@test.com kullanicisi bulundu!" -ForegroundColor Green
        $user = $dataset.Tables[0].Rows[0]
        Write-Host "ID: $($user.Id)" -ForegroundColor Gray
        Write-Host "Email: $($user.Email)" -ForegroundColor Gray
        Write-Host "Role: $($user.Role)" -ForegroundColor Gray
        Write-Host "IsActive: $($user.IsActive)" -ForegroundColor Gray
        Write-Host "TenantId: $($user.TenantId)" -ForegroundColor Gray
        Write-Host "PasswordHash Length: $($user.PasswordHashLength)" -ForegroundColor Gray
    } else {
        Write-Host "`n[UYARI] superadmin@test.com kullanicisi bulunamadi!" -ForegroundColor Red
        Write-Host "Seed data calismamis olabilir." -ForegroundColor Yellow
        Write-Host "`nManuel olarak olusturmak ister misiniz? (E/H)" -ForegroundColor Yellow
        $response = Read-Host
        
        if ($response -eq "E" -or $response -eq "e") {
            Write-Host "`nSuperAdmin olusturuluyor..." -ForegroundColor Yellow
            
            # BCrypt hash olustur (Admin123!)
            $passwordHash = '$2a$11$' + 'N9qo8uLOickgx2ZMRZoMye' + 'IjZAgcfl7p92ldGxad68LJZdL17lhC2'
            
            $insertQuery = @"
INSERT INTO Users (Email, PasswordHash, Role, IsActive, TenantId)
VALUES ('superadmin@test.com', @PasswordHash, 0, 1, 0)
"@
            
            $insertCommand = New-Object System.Data.SqlClient.SqlCommand($insertQuery, $connection)
            $insertCommand.Parameters.AddWithValue("@PasswordHash", $passwordHash) | Out-Null
            $insertCommand.ExecuteNonQuery() | Out-Null
            
            Write-Host "[OK] SuperAdmin kullanicisi olusturuldu!" -ForegroundColor Green
            Write-Host "Email: superadmin@test.com" -ForegroundColor Gray
            Write-Host "Sifre: Admin123!" -ForegroundColor Gray
        }
    }
    
    # Tum kullanicilari listele
    Write-Host "`n--- Tum Kullanicilar ---" -ForegroundColor Yellow
    $allUsersQuery = "SELECT Id, Email, Role, IsActive, TenantId FROM Users"
    $allUsersCommand = New-Object System.Data.SqlClient.SqlCommand($allUsersQuery, $connection)
    $allUsersAdapter = New-Object System.Data.SqlClient.SqlDataAdapter($allUsersCommand)
    $allUsersDataset = New-Object System.Data.DataSet
    $allUsersAdapter.Fill($allUsersDataset) | Out-Null
    
    $allUsersDataset.Tables[0] | Format-Table -AutoSize
    
    $connection.Close()
    
} catch {
    Write-Host "`n[HATA] $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n=== Kontrol Tamamlandi ===" -ForegroundColor Cyan
