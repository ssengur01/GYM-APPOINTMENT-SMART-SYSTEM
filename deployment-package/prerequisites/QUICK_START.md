# Quick Start Guide - Prerequisites

Bu kılavuz, sunucu hazırlığını hızlıca tamamlamak için gereken adımları içerir.

## Hızlı Kurulum (Önerilen)

### 1. Script'i İndir ve Çalıştır

```powershell
# Administrator olarak PowerShell aç
cd deployment-package\prerequisites

# Otomatik kurulum
.\install-prerequisites.ps1

# Doğrulama
.\verify-prerequisites.ps1
```

### 2. Manuel Müdahale Gerekebilecek Adımlar

Script bazı bileşenleri otomatik kuramayabilir. Aşağıdaki adımları manuel yapmanız gerekebilir:

#### .NET 10.0 Hosting Bundle
1. https://dotnet.microsoft.com/download/dotnet/10.0
2. "ASP.NET Core Runtime - Windows Hosting Bundle" indir
3. Kur ve IIS'i yeniden başlat

#### URL Rewrite Module
1. https://www.iis.net/downloads/microsoft/url-rewrite
2. İndir ve kur

#### SQL Server Bağlantısı
Script size SQL Server bilgilerini soracak. Hazır bulundurun:
- Server adresi (örn: localhost veya 45.13.190.241)
- Kullanıcı adı (Windows Auth için boş bırakın)
- Şifre

---

## Kontrol Listesi

Kurulum öncesi bu listeyi kontrol edin:

- [ ] Windows Server 2016+ kurulu
- [ ] Administrator yetkisi var
- [ ] İnternet bağlantısı var (indirmeler için)
- [ ] En az 4 GB RAM
- [ ] En az 2 CPU Core
- [ ] En az 20 GB boş disk alanı
- [ ] SQL Server kurulu veya erişilebilir

---

## Kurulum Süresi

Tahmini süreler:
- **Otomatik Script:** 10-15 dakika
- **Manuel Kurulum:** 30-45 dakika
- **Toplam (manuel müdahale dahil):** 20-30 dakika

---

## Sorun mu Yaşıyorsunuz?

### Hızlı Çözümler

**PowerShell script çalışmıyor:**
```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

**IIS başlamıyor:**
```powershell
net stop was /y
net start w3svc
```

**.NET bulunamıyor:**
- Hosting Bundle'ı manuel kurun
- IIS'i yeniden başlatın
- Sunucuyu yeniden başlatın

**Detaylı sorun giderme için:**
- `MANUAL_INSTALLATION.md` - Adım adım manuel kurulum
- `..\docs\TROUBLESHOOTING.md` - Detaylı sorun giderme

---

## Sonraki Adımlar

Kurulum başarılı olduktan sonra:

```powershell
# Veritabanı kurulumu
cd ..\database\scripts
.\setup-database.ps1

# Veya tüm deployment'ı tek seferde
cd ..\..
.\deploy-all.ps1
```

---

## Destek

Sorun yaşarsanız:
1. `verify-prerequisites.ps1` çalıştırın
2. Log dosyalarını kontrol edin
3. `TROUBLESHOOTING.md` dosyasına bakın
4. Geliştirme ekibi ile iletişime geçin

---

**İpucu:** İlk kez deployment yapıyorsanız, önce test ortamında deneyin!
