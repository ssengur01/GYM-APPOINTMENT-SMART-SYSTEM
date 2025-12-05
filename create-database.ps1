# Veritabanı Oluşturma ve Migration Script
# Bu script veritabanını oluşturur ve migration'ları çalıştırır

param(
    [string]$Server = "45.13.190.241",
    [string]$Database = "SporSalonuRandevuDB",
    [string]$Username = "sa",
    [string]$Password = "#Kodla1308?",
    [switch]$DropExisting,
    [switch]$SeedData
)

Write-Host "=== Veritabanı Oluşturma ===" -ForegroundColor Cyan
Write-Host ""

# Connection string oluştur
$connectionString = "Server=$Server;Database=master;User Id=$Username;Password=$Password;TrustServerCertificate=True"

# 1. SQL Server Bağlantısını Test Et
Write-Host "[1/5] SQL Server bağlantısı test ediliyor..." -ForegroundColor Yellow

try {
    $testConnection = "Server=$Server;Database=master;User Id=$Username;Password=$Password;TrustServerCertificate=True;Connection Timeout=5"
    $sqlConnection = New-Object System.Data.SqlClient.SqlConnection($testConnection)
    $sqlConnection.Open()
    $sqlConnection.Close()
    
    Write-Host "✓ SQL Server'a bağlantı başarılı" -ForegroundColor Green
}
catch {
    Write-Host "✗ SQL Server'a bağlanılamadı: $_" -ForegroundColor Red
    Write-Host ""
    Write-Host "Kontrol edilecekler:" -ForegroundColor Yellow
    Write-Host "1. SQL Server çalışıyor mu?" -ForegroundColor Gray
    Write-Host "2. Firewall port 1433'ü açık mı?" -ForegroundColor Gray
    Write-Host "3. Kullanıcı adı ve şifre doğru mu?" -ForegroundColor Gray
    exit 1
}

# 2. Veritabanı Var mı Kontrol Et
Write-Host "[2/5] Veritabanı kontrol ediliyor..." -ForegroundColor Yellow

$checkDbQuery = @"
SELECT COUNT(*) as DbExists 
FROM sys.databases 
WHERE name = '$Database'
"@

try {
    $sqlConnection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $sqlConnection.Open()
    
    $command = $sqlConnection.CreateCommand()
    $command.CommandText = $checkDbQuery
    $dbExists = $command.ExecuteScalar()
    
    $sqlConnection.Close()
    
    if ($dbExists -gt 0) {
        Write-Host "  Veritabanı mevcut: $Database" -ForegroundColor Gray
        
        if ($DropExisting) {
            Write-Host "  Mevcut veritabanı siliniyor..." -ForegroundColor Yellow
            
            $dropDbQuery = @"
ALTER DATABASE [$Database] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
DROP DATABASE [$Database];
"@
            
            $sqlConnection.Open()
            $command = $sqlConnection.CreateCommand()
            $command.CommandText = $dropDbQuery
            $command.ExecuteNonQuery() | Out-Null
            $sqlConnection.Close()
            
            Write-Host "✓ Eski veritabanı silindi" -ForegroundColor Green
            $dbExists = 0
        }
    }
    else {
        Write-Host "  Veritabanı mevcut değil" -ForegroundColor Gray
    }
}
catch {
    Write-Host "✗ Veritabanı kontrolü hatası: $_" -ForegroundColor Red
    exit 1
}

# 3. Veritabanını Oluştur (gerekirse)
if ($dbExists -eq 0) {
    Write-Host "[3/5] Veritabanı oluşturuluyor..." -ForegroundColor Yellow
    
    $createDbQuery = @"
CREATE DATABASE [$Database]
COLLATE Turkish_CI_AS;
"@
    
    try {
        $sqlConnection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
        $sqlConnection.Open()
        
        $command = $sqlConnection.CreateCommand()
        $command.CommandText = $createDbQuery
        $command.ExecuteNonQuery() | Out-Null
        
        $sqlConnection.Close()
        
        Write-Host "✓ Veritabanı oluşturuldu" -ForegroundColor Green
    }
    catch {
        Write-Host "✗ Veritabanı oluşturma hatası: $_" -ForegroundColor Red
        exit 1
    }
}
else {
    Write-Host "[3/5] Veritabanı zaten mevcut, atlanıyor..." -ForegroundColor Gray
}

# 4. Migration'ları Çalıştır
Write-Host "[4/5] Entity Framework migration'ları çalıştırılıyor..." -ForegroundColor Yellow

try {
    # Infrastructure projesine git
    $infraProject = ".\src\SporSalonuRandevuSistemi.Infrastructure\SporSalonuRandevuSistemi.Infrastructure.csproj"
    
    if (!(Test-Path $infraProject)) {
        Write-Host "✗ Infrastructure projesi bulunamadı: $infraProject" -ForegroundColor Red
        exit 1
    }
    
    # Migration'ları çalıştır
    $env:ASPNETCORE_ENVIRONMENT = "Production"
    
    dotnet ef database update `
        --project $infraProject `
        --startup-project ".\src\SporSalonuRandevuSistemi.API\SporSalonuRandevuSistemi.API.csproj" `
        --verbose
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✓ Migration'lar başarıyla çalıştırıldı" -ForegroundColor Green
    }
    else {
        Write-Host "✗ Migration hatası" -ForegroundColor Red
        exit 1
    }
}
catch {
    Write-Host "✗ Migration çalıştırma hatası: $_" -ForegroundColor Red
    Write-Host ""
    Write-Host "Alternatif yöntem:" -ForegroundColor Yellow
    Write-Host "1. Migration script'ini oluşturun:" -ForegroundColor Gray
    Write-Host "   dotnet ef migrations script --output migration.sql --idempotent" -ForegroundColor Gray
    Write-Host "2. SQL Server Management Studio'da çalıştırın" -ForegroundColor Gray
    exit 1
}

# 5. Seed Data (opsiyonel)
if ($SeedData) {
    Write-Host "[5/5] Seed data ekleniyor..." -ForegroundColor Yellow
    
    # Seed data SQL dosyalarını çalıştır
    $seedFiles = @(
        ".\seed-users.sql",
        ".\create-test-user.sql"
    )
    
    foreach ($seedFile in $seedFiles) {
        if (Test-Path $seedFile) {
            Write-Host "  $seedFile çalıştırılıyor..." -ForegroundColor Gray
            
            try {
                $dbConnectionString = "Server=$Server;Database=$Database;User Id=$Username;Password=$Password;TrustServerCertificate=True"
                $sqlConnection = New-Object System.Data.SqlClient.SqlConnection($dbConnectionString)
                $sqlConnection.Open()
                
                $sqlContent = Get-Content $seedFile -Raw
                $command = $sqlConnection.CreateCommand()
                $command.CommandText = $sqlContent
                $command.ExecuteNonQuery() | Out-Null
                
                $sqlConnection.Close()
                
                Write-Host "  ✓ $seedFile başarılı" -ForegroundColor Green
            }
            catch {
                Write-Host "  ✗ $seedFile hatası: $_" -ForegroundColor Red
            }
        }
    }
    
    Write-Host "✓ Seed data eklendi" -ForegroundColor Green
}
else {
    Write-Host "[5/5] Seed data atlanıyor (kullanmak için -SeedData parametresini ekleyin)" -ForegroundColor Gray
}

# 6. Veritabanı Bilgilerini Göster
Write-Host ""
Write-Host "=== Veritabanı Hazır! ===" -ForegroundColor Green
Write-Host ""
Write-Host "Server: $Server" -ForegroundColor Cyan
Write-Host "Database: $Database" -ForegroundColor Cyan
Write-Host "Connection String:" -ForegroundColor Cyan
Write-Host "Server=$Server;Database=$Database;User Id=$Username;Password=***;TrustServerCertificate=True" -ForegroundColor Gray
Write-Host ""

# 7. Tablo Sayısını Göster
try {
    $dbConnectionString = "Server=$Server;Database=$Database;User Id=$Username;Password=$Password;TrustServerCertificate=True"
    $sqlConnection = New-Object System.Data.SqlClient.SqlConnection($dbConnectionString)
    $sqlConnection.Open()
    
    $command = $sqlConnection.CreateCommand()
    $command.CommandText = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'"
    $tableCount = $command.ExecuteScalar()
    
    $sqlConnection.Close()
    
    Write-Host "Toplam tablo sayısı: $tableCount" -ForegroundColor Cyan
    Write-Host ""
}
catch {
    Write-Host "Tablo sayısı alınamadı" -ForegroundColor Yellow
}

Write-Host "Veritabanı işlemleri tamamlandı!" -ForegroundColor Green
Write-Host ""
