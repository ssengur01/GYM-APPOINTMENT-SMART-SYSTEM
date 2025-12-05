# Backend Deployment Talimatları

## 📦 Deploy Edilen Dosyalar

Backend başarıyla build edildi ve `backend-deploy` klasöründe hazır.

## 🚀 Sunucuya Deployment Adımları

### 1. IIS Application Pool'u Durdur
```powershell
# IIS Manager'dan veya PowerShell ile:
Stop-WebAppPool -Name "SporSalonuAPI"
```

### 2. Dosyaları Kopyala

**Kaynak:** `C:\SporSistemProje\backend-deploy\*`
**Hedef:** `C:\deploy\`

**ÖNEMLİ:** Aşağıdaki dosyaları KORUYUN (üzerine yazmayın):
- `C:\deploy\appsettings.json` (production ayarları)
- `C:\deploy\logs\` klasörü (varsa)

**Kopyalama Komutu:**
```powershell
# Önce eski dosyaları yedekle (opsiyonel)
$backupPath = "C:\deploy-backup-$(Get-Date -Format 'yyyyMMdd-HHmmss')"
New-Item -ItemType Directory -Path $backupPath -Force
Copy-Item -Path "C:\deploy\*" -Destination $backupPath -Recurse -Force

# Yeni dosyaları kopyala (appsettings.json hariç)
Get-ChildItem -Path "C:\SporSistemProje\backend-deploy" -Exclude "appsettings.json" | 
    Copy-Item -Destination "C:\deploy" -Recurse -Force
```

### 3. appsettings.json Kontrolü

`C:\deploy\appsettings.json` dosyasının production ayarlarını kontrol edin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=SporSalonuRandevuDB;Integrated Security=true;TrustServerCertificate=true;"
  },
  "Jwt": {
    "Key": "your-super-secret-key-min-32-characters-long-for-security",
    "Issuer": "SporSalonuAPI",
    "Audience": "SporSalonuClient",
    "ExpirationHours": "24"
  },
  "Cors": {
    "AllowedOrigins": [
      "http://sporsistem.kodlatech.com",
      "http://45.13.190.241"
    ]
  }
}
```

### 4. IIS Application Pool'u Başlat
```powershell
Start-WebAppPool -Name "SporSalonuAPI"
```

### 5. API'yi Test Et

```powershell
# Health check
Invoke-RestMethod -Uri "http://localhost:5000/health"

# veya
Invoke-RestMethod -Uri "http://sporsisapi.kodlatech.com:5269/health"
```

## 🔐 SuperAdmin Kullanıcısı

Uygulama ilk başladığında otomatik olarak SuperAdmin kullanıcısı oluşturulacak:

**Email:** superadmin@test.com
**Şifre:** Admin123!
**Role:** SuperAdmin

Eğer oluşturulmazsa, manuel olarak oluşturmak için:

```powershell
sqlcmd -S localhost -d SporSalonuRandevuDB -E -i create-superadmin-direct.sql
```

## 📋 Deployment Checklist

- [ ] IIS Application Pool durduruldu
- [ ] Eski dosyalar yedeklendi (opsiyonel)
- [ ] Yeni dosyalar C:\deploy\ klasörüne kopyalandı
- [ ] appsettings.json production ayarları kontrol edildi
- [ ] IIS Application Pool başlatıldı
- [ ] Health endpoint test edildi
- [ ] SuperAdmin kullanıcısı ile login test edildi

## 🧪 Test Komutları

```powershell
# Health check
.\test-api.ps1

# Login test
.\test-login.ps1

# Tüm endpoint'leri test et
.\test-api-endpoints.ps1
```

## 🔧 Sorun Giderme

### API Çalışmıyor
1. IIS Application Pool'un çalıştığını kontrol edin
2. Event Viewer'da hataları kontrol edin
3. C:\deploy\logs\ klasöründeki log dosyalarını inceleyin

### Login Çalışmıyor
1. Veritabanı bağlantısını kontrol edin
2. SuperAdmin kullanıcısının oluşturulduğunu kontrol edin:
   ```powershell
   .\check-superadmin.ps1
   ```

### 500 Hatası
1. appsettings.json'daki connection string'i kontrol edin
2. Veritabanının erişilebilir olduğunu kontrol edin
3. IIS Application Pool'un .NET 10.0 kullandığını kontrol edin

## 📞 Destek

Sorun yaşarsanız log dosyalarını kontrol edin:
- IIS Logs: `C:\inetpub\logs\LogFiles\`
- Application Logs: `C:\deploy\logs\`
- Windows Event Viewer: Application logs

---

**Son Güncelleme:** $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')
