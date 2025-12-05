# Login Test
$baseUrl = "http://sporsisapi.kodlatech.com:5269"

Write-Host "=== Login Test ===" -ForegroundColor Cyan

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
    Write-Host "User: $($response.user.email)" -ForegroundColor Gray
    Write-Host "Role: $($response.user.role)" -ForegroundColor Gray
    
} catch {
    Write-Host "`n[HATA] Login basarisiz!" -ForegroundColor Red
    Write-Host "Hata: $($_.Exception.Message)" -ForegroundColor Red
    
    if ($_.Exception.Response) {
        $statusCode = $_.Exception.Response.StatusCode.value__
        Write-Host "Status Code: $statusCode" -ForegroundColor Yellow
        
        try {
            $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
            $responseBody = $reader.ReadToEnd()
            Write-Host "`nDetayli Hata:" -ForegroundColor Yellow
            Write-Host $responseBody -ForegroundColor Red
            
            # JSON parse etmeyi dene
            try {
                $errorJson = $responseBody | ConvertFrom-Json
                Write-Host "`nParse edilmis hata:" -ForegroundColor Yellow
                $errorJson | Format-List
            } catch {
                # JSON degilse oldugu gibi goster
            }
        } catch {
            Write-Host "Response body okunamadi" -ForegroundColor Red
        }
    }
}

Write-Host "`n=== Test Tamamlandi ===" -ForegroundColor Cyan
