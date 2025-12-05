# API Test Script
# API: http://localhost:5000

Write-Host ""
Write-Host "========================================"
Write-Host "  SPOR SALONU API TEST"
Write-Host "========================================"
Write-Host ""

# 1. Health Check
Write-Host "=== 1. HEALTH CHECK ==="
try {
    $health = Invoke-RestMethod -Uri "http://localhost:5000/health" -Method GET
    Write-Host "Status: $($health.status)" -ForegroundColor Green
    Write-Host "Database: $($health.database)"
} catch {
    Write-Host "Health Check Hatasi: $($_.Exception.Message)" -ForegroundColor Red
    exit
}

# 2. Login
Write-Host ""
Write-Host "=== 2. LOGIN ==="
try {
    $loginBody = @{
        email = "admin@example.com"
        password = "Admin123!"
    } | ConvertTo-Json

    $response = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/login" -Method POST -Body $loginBody -ContentType "application/json"
    $token = $response.token
    Write-Host "Login basarili!" -ForegroundColor Green
    Write-Host "User ID: $($response.user.id)"
    Write-Host "Email: $($response.user.email)"
    Write-Host "Role: $($response.user.role)"
} catch {
    Write-Host "Login Hatasi: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "Not: Kullanici adi veya sifre yanlis olabilir" -ForegroundColor Yellow
    exit
}

# Headers hazirla
$headers = @{
    "Authorization" = "Bearer $token"
}

# 3. Tenants
Write-Host ""
Write-Host "=== 3. TENANTS ==="
try {
    $tenants = Invoke-RestMethod -Uri "http://localhost:5000/api/tenant" -Method GET -Headers $headers
    Write-Host "Tenant sayisi: $($tenants.Count)" -ForegroundColor Green
} catch {
    Write-Host "Hata: $($_.Exception.Message)" -ForegroundColor Red
}

# 4. Trainers
Write-Host ""
Write-Host "=== 4. TRAINERS ==="
try {
    $trainers = Invoke-RestMethod -Uri "http://localhost:5000/api/trainer" -Method GET -Headers $headers
    Write-Host "Trainer sayisi: $($trainers.Count)" -ForegroundColor Green
} catch {
    Write-Host "Hata: $($_.Exception.Message)" -ForegroundColor Red
}

# 5. Customers
Write-Host ""
Write-Host "=== 5. CUSTOMERS ==="
try {
    $customers = Invoke-RestMethod -Uri "http://localhost:5000/api/customer" -Method GET -Headers $headers
    Write-Host "Customer sayisi: $($customers.Count)" -ForegroundColor Green
} catch {
    Write-Host "Hata: $($_.Exception.Message)" -ForegroundColor Red
}

# 6. Appointments
Write-Host ""
Write-Host "=== 6. APPOINTMENTS ==="
try {
    $appointments = Invoke-RestMethod -Uri "http://localhost:5000/api/appointment" -Method GET -Headers $headers
    Write-Host "Appointment sayisi: $($appointments.Count)" -ForegroundColor Green
} catch {
    Write-Host "Hata: $($_.Exception.Message)" -ForegroundColor Red
}

# 7. Holidays
Write-Host ""
Write-Host "=== 7. HOLIDAYS ==="
try {
    $holidays = Invoke-RestMethod -Uri "http://localhost:5000/api/holiday" -Method GET -Headers $headers
    Write-Host "Holiday sayisi: $($holidays.Count)" -ForegroundColor Green
} catch {
    Write-Host "Hata: $($_.Exception.Message)" -ForegroundColor Red
}

# 8. Rooms
Write-Host ""
Write-Host "=== 8. ROOMS ==="
try {
    $rooms = Invoke-RestMethod -Uri "http://localhost:5000/api/room" -Method GET -Headers $headers
    Write-Host "Room sayisi: $($rooms.Count)" -ForegroundColor Green
} catch {
    Write-Host "Hata: $($_.Exception.Message)" -ForegroundColor Red
}

# 9. Education Packages
Write-Host ""
Write-Host "=== 9. EDUCATION PACKAGES ==="
try {
    $packages = Invoke-RestMethod -Uri "http://localhost:5000/api/educationpackage" -Method GET -Headers $headers
    Write-Host "Package sayisi: $($packages.Count)" -ForegroundColor Green
} catch {
    Write-Host "Hata: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Write-Host "========================================"
Write-Host "  TEST TAMAMLANDI"
Write-Host "========================================"
Write-Host ""
