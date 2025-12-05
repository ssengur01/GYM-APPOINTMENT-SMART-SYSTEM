# Mevcut kullanicilari test et
$baseUrl = "http://sporsisapi.kodlatech.com:5269"

Write-Host "=== Mevcut Kullanicilar Test ===" -ForegroundColor Cyan

# Test kullanicilari
$users = @(
    @{ email = "admin@test.com"; password = "Admin123!" },
    @{ email = "superadmin@test.com"; password = "Admin123!" }
)

foreach ($user in $users) {
    Write-Host "`n--- Testing: $($user.email) ---" -ForegroundColor Yellow
    
    $loginData = @{
        email = $user.email
        password = $user.password
    }
    
    $body = $loginData | ConvertTo-Json
    
    try {
        $response = Invoke-RestMethod -Uri "$baseUrl/api/auth/login" `
            -Method Post `
            -Body $body `
            -ContentType "application/json" `
            -ErrorAction Stop
        
        Write-Host "[OK] Login basarili!" -ForegroundColor Green
        Write-Host "Token: $($response.token.Substring(0, 30))..." -ForegroundColor Gray
        Write-Host "User ID: $($response.userId)" -ForegroundColor Gray
        Write-Host "Role: $($response.role)" -ForegroundColor Gray
        Write-Host "TenantId: $($response.tenantId)" -ForegroundColor Gray
        
    } catch {
        Write-Host "[HATA] Login basarisiz!" -ForegroundColor Red
        Write-Host "Status: $($_.Exception.Response.StatusCode.value__)" -ForegroundColor Yellow
        
        if ($_.Exception.Response) {
            $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
            $responseBody = $reader.ReadToEnd()
            Write-Host "Mesaj: $responseBody" -ForegroundColor Red
        }
    }
}

Write-Host "`n=== Test Tamamlandi ===" -ForegroundColor Cyan
