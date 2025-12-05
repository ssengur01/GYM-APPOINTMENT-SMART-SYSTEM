# Backend API Configuration Guide

Bu doküman, Backend API'nin production ortamında yapılandırılması için gerekli tüm bilgileri içerir.

## Configuration Dosyaları

### appsettings.Production.json

Production ortamı için ana konfigürasyon dosyası. Template dosyasından kopyalayarak oluşturun:

```powershell
Copy-Item appsettings.Production.json.template appsettings.Production.json
```

⚠️ **ÖNEMLİ:** Bu dosyayı source control'e (Git) eklemeyin! `.gitignore` dosyasına eklendiğinden emin olun.

## Yapılandırma Parametreleri

### 1. Connection String (Veritabanı Bağlantısı)

**Parametre:** `ConnectionStrings:DefaultConnection`

**Format:**
```
Server=YOUR_SQL_SERVER_ADDRESS;Database=SporSalonuRandevuDB;User Id=YOUR_SQL_USERNAME;Password=YOUR_SQL_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true;Min Pool Size=5;Max Pool Size=100;Pooling=true;Connection Timeout=30
```

**Değiştirilecek Değerler:**
- `YOUR_SQL_SERVER_ADDRESS`: SQL Server adresi (örn: `45.13.190.241` veya `localhost`)
- `YOUR_SQL_USERNAME`: SQL Server kullanıcı adı (örn: `sporsalonu_app`)
- `YOUR_SQL_PASSWORD`: SQL Server şifresi (güçlü bir şifre kullanın)

**Connection Pooling Parametreleri:**
- `Min Pool Size=5`: Minimum bağlantı havuzu boyutu (başlangıçta 5 bağlantı açık tutulur)
- `Max Pool Size=100`: Maksimum bağlantı havuzu boyutu (en fazla 100 eşzamanlı bağlantı)
- `Pooling=true`: Bağlantı havuzu aktif (performans için önemli)
- `Connection Timeout=30`: Bağlantı zaman aşımı (30 saniye)
- `MultipleActiveResultSets=true`: Tek bağlantıda birden fazla aktif sorgu

**Performance Optimization:**
Bu parametreler production ortamı için optimize edilmiştir:
- Düşük trafik: Min Pool Size=5 ile gereksiz bağlantı açılmaz
- Yüksek trafik: Max Pool Size=100 ile yeterli kapasite sağlanır
- Connection pooling ile her istekte yeni bağlantı açılmaz (performans artışı)

**Örnek:**
```
Server=45.13.190.241;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=MyStr0ng!P@ssw0rd;TrustServerCertificate=True;MultipleActiveResultSets=true;Min Pool Size=5;Max Pool Size=100;Pooling=true;Connection Timeout=30
```

### 2. JWT (Authentication) Ayarları

**Parametre:** `Jwt:Key`

**Gereksinimler:**
- Minimum 32 karakter uzunluğunda
- Güçlü, rastgele karakterler içermeli
- Benzersiz olmalı (her ortam için farklı)

**Key Oluşturma:**

PowerShell ile güvenli key oluşturma:
```powershell
# Yöntem 1: Base64 encoded random bytes
$bytes = New-Object byte[] 32
[Security.Cryptography.RNGCryptoServiceProvider]::Create().GetBytes($bytes)
$key = [Convert]::ToBase64String($bytes)
Write-Host "JWT Key: $key"
```

```powershell
# Yöntem 2: GUID tabanlı
$guid1 = [guid]::NewGuid().ToString("N")
$guid2 = [guid]::NewGuid().ToString("N")
$key = $guid1 + $guid2
Write-Host "JWT Key: $key"
```

**Diğer JWT Parametreleri:**
- `Jwt:Issuer`: "SporSalonuRandevuSistemi" (değiştirmeyin)
- `Jwt:Audience`: "SporSalonuRandevuSistemiUsers" (değiştirmeyin)
- `Jwt:ExpirationHours`: Token geçerlilik süresi (varsayılan: 24 saat)

### 3. Encryption Key (Şifreleme Anahtarı)

**Parametre:** `Encryption:Key`

**Kullanım Amacı:** Email şifrelerinin veritabanında şifreli saklanması için kullanılır.

**Gereksinimler:**
- Minimum 32 karakter uzunluğunda
- Güçlü, rastgele karakterler içermeli
- JWT Key'den farklı olmalı

**Key Oluşturma:**
```powershell
# PowerShell ile güvenli encryption key oluşturma
$bytes = New-Object byte[] 32
[Security.Cryptography.RNGCryptoServiceProvider]::Create().GetBytes($bytes)
$key = [Convert]::ToBase64String($bytes)
Write-Host "Encryption Key: $key"
```

### 4. Logging Ayarları

**Parametreler:**
```json
"Logging": {
  "LogLevel": {
    "Default": "Warning",
    "Microsoft.AspNetCore": "Warning",
    "Microsoft.EntityFrameworkCore": "Error"
  }
}
```

**Log Seviyeleri:**
- `Trace`: En detaylı, her şeyi loglar (production'da kullanmayın)
- `Debug`: Debug bilgileri (production'da kullanmayın)
- `Information`: Genel bilgi mesajları
- `Warning`: Uyarılar (önerilen production seviyesi)
- `Error`: Sadece hatalar
- `Critical`: Kritik hatalar
- `None`: Loglama yok

**Production Önerileri:**
- `Default`: Warning veya Information
- `Microsoft.AspNetCore`: Warning
- `Microsoft.EntityFrameworkCore`: Error (SQL query'leri loglanmaz)

### 5. Email Reminder Ayarları

**Parametreler:**
```json
"EmailReminder": {
  "CheckIntervalMinutes": 5,
  "HoursBeforeAppointment": 24,
  "MaxRetryCount": 3,
  "BatchSize": 50
}
```

**Açıklamalar:**
- `CheckIntervalMinutes`: Email kontrolü yapma sıklığı (dakika)
- `HoursBeforeAppointment`: Randevudan kaç saat önce email gönderilsin
- `MaxRetryCount`: Başarısız email için maksimum deneme sayısı
- `BatchSize`: Tek seferde işlenecek maksimum email sayısı

## Environment Variables (Önerilen Yöntem)

Hassas bilgileri (connection string, JWT key, encryption key) dosyada saklamak yerine environment variables kullanmak daha güvenlidir.

### IIS'te Environment Variables Ayarlama

1. **IIS Manager'ı açın**

2. **Application Pools'a gidin**

3. **SporSalonuAPIPool'u seçin**

4. **Advanced Settings'e tıklayın**

5. **Environment Variables'a tıklayın**

6. **Aşağıdaki değişkenleri ekleyin:**

```
ConnectionStrings__DefaultConnection = Server=45.13.190.241;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=MyStr0ng!P@ssw0rd;TrustServerCertificate=True;MultipleActiveResultSets=true;Min Pool Size=5;Max Pool Size=100;Pooling=true;Connection Timeout=30

Jwt__Key = YOUR_GENERATED_JWT_KEY_HERE

Encryption__Key = YOUR_GENERATED_ENCRYPTION_KEY_HERE
```

**Not:** Environment variable isimlendirmesinde `:` yerine `__` (çift alt çizgi) kullanılır.

### PowerShell ile Environment Variables Ayarlama

```powershell
# Application Pool'a environment variable ekleme
Import-Module WebAdministration

$appPoolName = "SporSalonuAPIPool"
$envVars = @{
    "ConnectionStrings__DefaultConnection" = "Server=45.13.190.241;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=MyStr0ng!P@ssw0rd;TrustServerCertificate=True;MultipleActiveResultSets=true"
    "Jwt__Key" = "YOUR_JWT_KEY_HERE"
    "Encryption__Key" = "YOUR_ENCRYPTION_KEY_HERE"
}

foreach ($key in $envVars.Keys) {
    $envVar = @{
        name = $key
        value = $envVars[$key]
    }
    
    # Add or update environment variable
    $existingVars = Get-ItemProperty "IIS:\AppPools\$appPoolName" -Name environmentVariables
    $existingVars.Add($envVar)
    Set-ItemProperty "IIS:\AppPools\$appPoolName" -Name environmentVariables -Value $existingVars
}

# Restart application pool
Restart-WebAppPool -Name $appPoolName
```

## Configuration Öncelik Sırası

ASP.NET Core, configuration'ı şu sırayla okur (sonraki öncekinin üzerine yazar):

1. `appsettings.json`
2. `appsettings.{Environment}.json` (örn: `appsettings.Production.json`)
3. Environment Variables
4. Command-line arguments

**Öneri:** Hassas bilgileri Environment Variables'da saklayın, diğer ayarları `appsettings.Production.json`'da tutun.

## Güvenlik En İyi Uygulamaları

### ✅ Yapılması Gerekenler

1. **Güçlü Key'ler Kullanın:**
   - Minimum 32 karakter
   - Rastgele karakterler
   - Büyük/küçük harf, rakam, özel karakter karışımı

2. **Environment Variables Kullanın:**
   - Connection string'i environment variable'da saklayın
   - JWT ve Encryption key'lerini environment variable'da saklayın

3. **Dosya İzinlerini Kontrol Edin:**
   - `appsettings.Production.json` sadece IIS Application Pool identity tarafından okunabilir olmalı
   - Gereksiz kullanıcılara erişim vermeyin

4. **Key'leri Düzenli Değiştirin:**
   - JWT key'i periyodik olarak değiştirin
   - Eski token'ları geçersiz kılmak için strateji belirleyin

5. **Backup'ları Güvenli Saklayın:**
   - Configuration backup'larını şifreli saklayın
   - Erişimi sınırlayın

### ❌ Yapılmaması Gerekenler

1. **Source Control'e Eklemeyin:**
   - `appsettings.Production.json` dosyasını Git'e eklemeyin
   - `.gitignore` dosyasına ekleyin

2. **Zayıf Key'ler Kullanmayın:**
   - "password123" gibi basit key'ler kullanmayın
   - Tahmin edilebilir pattern'ler kullanmayın

3. **Key'leri Paylaşmayın:**
   - Email, Slack, Teams gibi platformlarda key paylaşmayın
   - Güvenli key management sistemleri kullanın

4. **Production Key'lerini Development'ta Kullanmayın:**
   - Her ortam için farklı key'ler kullanın

## Configuration Doğrulama

Deployment sonrası configuration'ı doğrulamak için:

### 1. Health Check

```powershell
$response = Invoke-WebRequest -Uri "http://localhost:5000/health"
$response.StatusCode  # 200 olmalı
```

### 2. Log Kontrolü

```powershell
# Startup loglarını kontrol et
Get-Content "C:\inetpub\api\sporsalonu-api\logs\stdout_*.log" -Tail 50
```

**Aranacak Hatalar:**
- "Connection string is not configured"
- "JWT key is too short"
- "Failed to connect to database"

### 3. Database Bağlantısı

```powershell
# SQL Server'a bağlantıyı test et
$connectionString = "Server=45.13.190.241;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=YOUR_PASSWORD;TrustServerCertificate=True"
$connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
try {
    $connection.Open()
    Write-Host "Database connection successful!" -ForegroundColor Green
    $connection.Close()
} catch {
    Write-Host "Database connection failed: $_" -ForegroundColor Red
}
```

## Sorun Giderme

### "JWT key is too short" Hatası

**Çözüm:** JWT key en az 32 karakter olmalı. Yeni bir key oluşturun:
```powershell
$bytes = New-Object byte[] 32
[Security.Cryptography.RNGCryptoServiceProvider]::Create().GetBytes($bytes)
[Convert]::ToBase64String($bytes)
```

### "Failed to connect to database" Hatası

**Kontrol Edilecekler:**
1. SQL Server çalışıyor mu?
2. Connection string doğru mu?
3. Firewall SQL Server portunu (1433) engelliyor mu?
4. SQL Server authentication mode "Mixed Mode" mu?

### "Configuration file not found" Hatası

**Çözüm:** `appsettings.Production.json` dosyasının deployment klasöründe olduğundan emin olun:
```powershell
Test-Path "C:\inetpub\api\sporsalonu-api\appsettings.Production.json"
```

## Örnek Tam Configuration

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=45.13.190.241;Database=SporSalonuRandevuDB;User Id=sporsalonu_app;Password=MyStr0ng!P@ssw0rd;TrustServerCertificate=True;MultipleActiveResultSets=true;Min Pool Size=5;Max Pool Size=100;Pooling=true;Connection Timeout=30"
  },
  "Jwt": {
    "Key": "aB3dE6fG9hJ2kL5mN8pQ1rS4tU7vW0xY3zA6bC9dE2fG5hJ8kL1mN4pQ7rS0tU3vW",
    "Issuer": "SporSalonuRandevuSistemi",
    "Audience": "SporSalonuRandevuSistemiUsers",
    "ExpirationHours": "24"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Error"
    }
  },
  "AllowedHosts": "*",
  "EmailReminder": {
    "CheckIntervalMinutes": 5,
    "HoursBeforeAppointment": 24,
    "MaxRetryCount": 3,
    "BatchSize": 50
  },
  "Encryption": {
    "Key": "xY9zA2bC5dE8fG1hJ4kL7mN0pQ3rS6tU9vW2xY5zA8bC1dE4fG7hJ0kL3mN6pQ9rS"
  }
}
```

## Ek Kaynaklar

- [ASP.NET Core Configuration](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/configuration/)
- [IIS Environment Variables](https://docs.microsoft.com/en-us/iis/configuration/system.applicationhost/applicationpools/add/environmentvariables/)
- [Connection String Security](https://docs.microsoft.com/en-us/sql/connect/ado-net/connection-string-syntax)

