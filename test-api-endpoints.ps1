# API Endpoint Test Scripti
$baseUrl = "http://sporsisapi.kodlatech.com:5269"

Write-Host "=== API Endpoint Testleri ===" -ForegroundColor Cyan

# 1. Health Check
Write-Host "`n1. Health Check..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "$baseUrl/health" -Method Get -UseBasicParsing
    Write-Host "✓ Health: $($response.StatusCode)" -ForegroundColor Green
    Write-Host "  Response: $($response.Content)" -ForegroundColor Gray
} catch {
    Write-Host "✗ Health: $($_.Exception.Message)" -ForegroundColor Red
}

# 2. Auth - Login
Write-Host "`n2. Auth - Login..." -ForegroundColor Yellow
try {
    $loginBody = @{
        email = "admin@sporsalonu.com"
        password = "Admin123!"
    } | ConvertTo-Json
    
    $response = Invoke-WebRequest -Uri "$baseUrl/api/auth/login" -Method Post -Body $loginBody -ContentType "application/json" -UseBasicParsing
    Write-Host "✓ Login: $($response.StatusCode)" -ForegroundColor Green
    $loginResult = $response.Content | ConvertFrom-Json
    $token = $loginResult.token
    Write-Host "  Token alındı: $($token.Substring(0, 20))..." -ForegroundColor Gray
} catch {
    Write-Host "✗ Login: $($_.Exception.Message)" -ForegroundColor Red
    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $responseBody = $reader.ReadToEnd()
        Write-Host "  Error Details: $responseBody" -ForegroundColor Red
    }
}

# 3. Users - Get All (requires auth)
Write-Host "`n3. Users - Get All..." -ForegroundColor Yellow
if ($token) {
    try {
        $headers = @{
            "Authorization" = "Bearer $token"
        }
        $response = Invoke-WebRequest -Uri "$baseUrl/api/users" -Method Get -Headers $headers -UseBasicParsing
        Write-Host "✓ Users: $($response.StatusCode)" -ForegroundColor Green
        $users = $response.Content | ConvertFrom-Json
        Write-Host "  Kullanıcı sayısı: $($users.Count)" -ForegroundColor Gray
    } catch {
        Write-Host "✗ Users: $($_.Exception.Message)" -ForegroundColor Red
        if ($_.Exception.Response) {
            Write-Host "  Status Code: $($_.Exception.Response.StatusCode.value__)" -ForegroundColor Red
        }
    }
} else {
    Write-Host "⊘ Token yok, test atlanıyor" -ForegroundColor Yellow
}

# 4. Appointments - Get All
Write-Host "`n4. Appointments - Get All..." -ForegroundColor Yellow
if ($token) {
    try {
        $headers = @{
            "Authorization" = "Bearer $token"
        }
        $response = Invoke-WebRequest -Uri "$baseUrl/api/appointments" -Method Get -Headers $headers -UseBasicParsing
        Write-Host "✓ Appointments: $($response.StatusCode)" -ForegroundColor Green
        $appointments = $response.Content | ConvertFrom-Json
        Write-Host "  Randevu sayısı: $($appointments.Count)" -ForegroundColor Gray
    } catch {
        Write-Host "✗ Appointments: $($_.Exception.Message)" -ForegroundColor Red
        if ($_.Exception.Response) {
            Write-Host "  Status Code: $($_.Exception.Response.StatusCode.value__)" -ForegroundColor Red
            $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
            $responseBody = $reader.ReadToEnd()
            Write-Host "  Error Details: $responseBody" -ForegroundColor Red
        }
    }
} else {
    Write-Host "⊘ Token yok, test atlanıyor" -ForegroundColor Yellow
}

# 5. Trainers - Get All
Write-Host "`n5. Trainers - Get All..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "$baseUrl/api/trainers" -Method Get -UseBasicParsing
    Write-Host "✓ Trainers: $($response.StatusCode)" -ForegroundColor Green
    $trainers = $response.Content | ConvertFrom-Json
    Write-Host "  Eğitmen sayısı: $($trainers.Count)" -ForegroundColor Gray
} catch {
    Write-Host "✗ Trainers: $($_.Exception.Message)" -ForegroundColor Red
    if ($_.Exception.Response) {
        Write-Host "  Status Code: $($_.Exception.Response.StatusCode.value__)" -ForegroundColor Red
    }
}

# 6. CORS Test
Write-Host "`n6. CORS Headers..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "$baseUrl/health" -Method Options -Headers @{
        "Origin" = "http://sporsistem.kodlatech.com"
        "Access-Control-Request-Method" = "GET"
    } -UseBasicParsing
    Write-Host "✓ CORS Preflight: $($response.StatusCode)" -ForegroundColor Green
    Write-Host "  Access-Control-Allow-Origin: $($response.Headers['Access-Control-Allow-Origin'])" -ForegroundColor Gray
    Write-Host "  Access-Control-Allow-Methods: $($response.Headers['Access-Control-Allow-Methods'])" -ForegroundColor Gray
} catch {
    Write-Host "✗ CORS: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n=== Test Tamamlandı ===" -ForegroundColor Cyan
