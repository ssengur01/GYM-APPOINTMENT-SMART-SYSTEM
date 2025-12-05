# Sunucu Hazırlık Kontrol Listesi

Bu doküman, sunucu hazırlığı için tüm gereksinimlerin kontrol listesidir.

## Kurulum Öncesi Kontroller

### Sistem Gereksinimleri

- [ ] **İşletim Sistemi:** Windows Server 2016 veya üzeri
- [ ] **RAM:** Minimum 4 GB (Önerilen: 8 GB+)
- [ ] **CPU:** Minimum 2 Core (Önerilen: 4 Core+)
- [ ] **Disk Alanı:** Minimum 20 GB boş alan
- [ ] **İnternet Bağlantısı:** İndirmeler için gerekli

### Erişim ve Yetkiler

- [ ] **Administrator Yetkisi:** PowerShell ve kurulumlar için
- [ ] **Firewall Erişimi:** Port 80, 5000, 1433 için
- [ ] **SQL Server Erişimi:** Database oluşturma yetkisi
- [ ] **IIS Yönetim Yetkisi:** Site ve Application Pool oluşturma

### Ağ Gereksinimleri

- [ ] **Port 80:** HTTP için kullanılabilir
- [ ] **Port 5000:** Backend API için kullanılabilir
- [ ] **Port 1433:** SQL Server için erişilebilir (eğer remote ise)
- [ ] **DNS/IP Yapılandırması:** Domain veya IP adresi hazır

---

## IIS Kurulum Kontrolleri

### IIS Temel Bileşenler

- [ ] Web Server (IIS) role kurulu
- [ ] IIS Management Console kurulu
- [ ] IIS Management Scripts and Tools kurulu

### IIS Features - Common HTTP Features

- [ ] Default Document
- [ ] Directory Browsing
- [ ] HTTP Errors
- [ ] Static Content
- [ ] HTTP Redirection

### IIS Features - Health and Diagnostics

- [ ] HTTP Logging
- [ ] Custom Logging
- [ ] Logging Tools
- [ ] Request Monitor
- [ ] Tracing

### IIS Features - Performance

- [ ] Static Content Compression
- [ ] Dynamic Content Compression

### IIS Features - Security

- [ ] Request Filtering
- [ ] Basic Authentication
- [ ] Windows Authentication

### IIS Features - Application Development

- [ ] .NET Extensibility 4.8
- [ ] ASP.NET 4.8
- [ ] ISAPI Extensions
- [ ] ISAPI Filters
- [ ] WebSocket Protocol

### IIS Servis Durumu

- [ ] W3SVC (World Wide Web Publishing Service) çalışıyor
- [ ] WAS (Windows Process Activation Service) çalışıyor
- [ ] IIS Admin Service çalışıyor

---

## .NET Runtime Kontrolleri

### .NET 10.0 Runtime

- [ ] .NET 10.0 Runtime kurulu
- [ ] ASP.NET Core 10.0 Runtime kurulu
- [ ] `dotnet --version` komutu çalışıyor
- [ ] `dotnet --list-runtimes` çıktısında 10.0.x görünüyor

### ASP.NET Core Hosting Bundle

- [ ] Hosting Bundle kurulu
- [ ] ASP.NET Core Module V2 IIS'te aktif
- [ ] `Get-WebGlobalModule -Name "AspNetCoreModuleV2"` çalışıyor

### Kurulum Sonrası

- [ ] IIS yeniden başlatıldı
- [ ] Sunucu yeniden başlatıldı (gerekirse)

---

## URL Rewrite Module Kontrolleri

- [ ] URL Rewrite Module 2.1 kurulu
- [ ] `C:\Program Files\IIS\Microsoft URL Rewrite` klasörü var
- [ ] IIS Manager'da URL Rewrite ikonu görünüyor
- [ ] Rewrite rules test edilebiliyor

---

## SQL Server Kontrolleri

### SQL Server Kurulum

- [ ] SQL Server 2016 veya üzeri kurulu
- [ ] SQL Server servisi çalışıyor
- [ ] SQL Server Browser servisi çalışıyor (remote bağlantı için)

### SQL Server Konfigürasyon

- [ ] TCP/IP protokolü aktif
- [ ] SQL Server Authentication aktif (SQL Auth kullanılacaksa)
- [ ] Firewall kuralı eklendi (remote bağlantı için)
- [ ] Port 1433 açık (remote bağlantı için)

### SQL Server Bağlantı Testi

- [ ] Localhost bağlantısı test edildi
- [ ] Remote bağlantı test edildi (gerekirse)
- [ ] Windows Authentication çalışıyor
- [ ] SQL Authentication çalışıyor (kullanılacaksa)
- [ ] Connection string hazır

---

## Güvenlik Kontrolleri

### Firewall Kuralları

- [ ] Port 80 için inbound rule eklendi
- [ ] Port 5000 için inbound rule eklendi (gerekirse)
- [ ] Port 1433 için inbound rule eklendi (remote SQL için)

### SSL/TLS (Gelecek için)

- [ ] SSL sertifikası hazır (HTTPS için)
- [ ] Sertifika IIS'e import edildi
- [ ] HTTPS binding yapılandırıldı

### Kullanıcı ve Yetkiler

- [ ] IIS Application Pool identity belirlendi
- [ ] SQL Server login oluşturuldu
- [ ] Gerekli klasör izinleri verildi

---

## Opsiyonel Bileşenler

### Geliştirme Araçları

- [ ] SQL Server Management Studio (SSMS) kurulu
- [ ] Visual Studio Code kurulu
- [ ] Git for Windows kurulu

### Monitoring Araçları

- [ ] Performance Monitor yapılandırıldı
- [ ] Event Viewer kontrol edildi
- [ ] IIS logları aktif

---

## Doğrulama Adımları

### Otomatik Doğrulama

```powershell
cd deployment-package\prerequisites
.\verify-prerequisites.ps1
```

- [ ] Tüm kontroller başarılı
- [ ] Hiçbir kritik hata yok
- [ ] Uyarılar gözden geçirildi

### Manuel Doğrulama

- [ ] IIS varsayılan sayfası açılıyor (http://localhost)
- [ ] `dotnet --version` doğru versiyonu gösteriyor
- [ ] SQL Server'a bağlanılabiliyor
- [ ] Event Viewer'da kritik hata yok

---

## Deployment Hazırlığı

### Klasör Yapısı

- [ ] `C:\inetpub\wwwroot\` erişilebilir
- [ ] `C:\inetpub\api\` klasörü oluşturuldu
- [ ] Backup klasörü oluşturuldu
- [ ] Log klasörü oluşturuldu

### Konfigürasyon Dosyaları

- [ ] Connection string hazır
- [ ] JWT secret key oluşturuldu
- [ ] Encryption key oluşturuldu
- [ ] CORS origins belirlendi

### Backup Stratejisi

- [ ] Backup script'leri hazır
- [ ] Backup lokasyonu belirlendi
- [ ] Retention policy belirlendi
- [ ] Restore prosedürü test edildi

---

## Son Kontroller

### Dokümantasyon

- [ ] Tüm şifreler güvenli yerde saklandı
- [ ] Connection string'ler dokümante edildi
- [ ] Sunucu bilgileri kaydedildi
- [ ] Deployment planı gözden geçirildi

### Ekip Hazırlığı

- [ ] Deployment ekibi bilgilendirildi
- [ ] Rollback planı hazır
- [ ] Destek ekibi hazır
- [ ] Kullanıcılar bilgilendirildi (maintenance window)

### Test Ortamı

- [ ] Test ortamında deployment test edildi
- [ ] Tüm script'ler çalıştırıldı
- [ ] Sorunlar dokümante edildi
- [ ] Çözümler test edildi

---

## İmza ve Onay

**Hazırlayan:**
- İsim: _______________
- Tarih: _______________
- İmza: _______________

**Onaylayan:**
- İsim: _______________
- Tarih: _______________
- İmza: _______________

---

## Notlar

Özel notlar ve gözlemler:

```
[Buraya deployment sırasında karşılaşılan özel durumları yazın]
```

---

**Sonraki Adım:** Veritabanı Kurulumu

```powershell
cd ..\database\scripts
.\setup-database.ps1
```

---

**Son Güncelleme:** 2025-11-28
