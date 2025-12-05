# Development API Login Test
$baseUrl = "http://localhost:5269"

Write-Host "=== Development API Login Test ===" -ForegroundColor Cyan

$loginData = @{
    email = "superadmin@test.com"
    password = "Admin123!"
}

$body = $loginData | ConvertTo-Json
Write-Host "`nGonderilen veri:" -ForegroundColor Yellow
Write-Host $body -ForegroundColor Gray

try {
    Write-Host "`nIstek gonderiliyor: $baseUrl/api/auth/login" -ForegroundColor Yellow
    
    $response = Invoke-RestMethod -Uri "$baseUrl/api/auth/login" `
        -Method Post `
        -Body $body `
        -ContentType "application/json" `
        -ErrorAction Stop
    
    Write-Host "`n[OK] Login basarili!" -ForegroundColor Green
    Write-Host "Token: $($response.token.Substring(0, 50))..." -ForegroundColor Gray
    Write-Host "User ID: $($response.userId)" -ForegroundColor Gray
    Write-Host "Email: $($response.email)" -ForegroundColor Gray
    Write-Host "Role: $($response.role)" -ForegroundColor Gray
    Write-Host "TenantId: $($response.tenantId)" -ForegroundColor Gray
    
} catch {
    Write-Host "`n[HATA] Login basarisiz!" -ForegroundColor Red
    Write-Host "Hata: $($_.Exception.Message)" -ForegroundColor Red
    
    if ($_.Exception.Response) {
        $statusCode = $_.Exception.Response.StatusCode.value__
        Write-Host "Status Code: $statusCode" -ForegroundColor Yellow
        
        try {
            $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
            $responseBody = $reader.ReadToEnd()
            Write-Host "Detayli Hata:" -ForegroundColor Yellow
            Write-Host $responseBody -ForegroundColor Red
        } catch {
            Write-Host "Response body okunamadi" -ForegroundColor Red
        }
    }
}

Write-Host "`n=== Test Tamamlandi ===" -ForegroundColor Cyan
