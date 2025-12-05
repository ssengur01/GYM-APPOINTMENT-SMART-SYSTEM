# Requirements Document

## Introduction

Bu doküman, Spor Salonu Randevu Sistemi'nin production ortamına deployment edilmesi için gerekli tüm gereksinimleri tanımlar. Sistem, Windows Server üzerinde IIS ile host edilecek bir ASP.NET Core Web API ve React tabanlı frontend uygulamasından oluşmaktadır. Multi-tenant mimarisi, SQL Server veritabanı ve JWT tabanlı authentication sistemi bulunmaktadır.

## Glossary

- **System**: Spor Salonu Randevu Sistemi (Backend API + Frontend Client)
- **IIS**: Internet Information Services - Windows Server web hosting platformu
- **Backend API**: ASP.NET Core 10.0 Web API uygulaması
- **Frontend Client**: React 19 tabanlı SPA (Single Page Application)
- **SQL Server**: Microsoft SQL Server veritabanı sistemi
- **Production Environment**: Canlı üretim ortamı (45.13.190.241 sunucusu)
- **Deployment Package**: Yayına hazır derlenmiş uygulama dosyaları
- **Application Pool**: IIS'te uygulamanın çalıştığı izole process ortamı
- **Web.config**: IIS konfigürasyon dosyası
- **HTTPS**: Güvenli HTTP protokolü (SSL/TLS sertifikası ile)
- **Connection String**: Veritabanı bağlantı bilgileri
- **Environment Variables**: Ortam değişkenleri (production ayarları için)
- **Migration**: Veritabanı şema güncellemeleri
- **Reverse Proxy**: Frontend'den API'ye yönlendirme yapan ara katman

## Requirements

### Requirement 1: Sunucu Gereksinimleri

**User Story:** Sistem yöneticisi olarak, uygulamayı çalıştırmak için gerekli sunucu gereksinimlerini bilmek istiyorum, böylece doğru altyapıyı hazırlayabilirim.

#### Acceptance Criteria

1. WHEN sunucu hazırlanırken THEN the System SHALL Windows Server 2016 veya üzeri işletim sistemi gerektirir
2. WHEN runtime kurulumu yapılırken THEN the System SHALL .NET 10.0 Runtime (ASP.NET Core Runtime dahil) gerektirir
3. WHEN web server kurulumu yapılırken THEN the System SHALL IIS 10.0 veya üzeri sürüm gerektirir
4. WHEN veritabanı sunucusu hazırlanırken THEN the System SHALL Microsoft SQL Server 2016 veya üzeri sürüm gerektirir
5. WHEN minimum donanım gereksinimleri kontrol edilirken THEN the System SHALL en az 4 GB RAM, 2 CPU core ve 20 GB disk alanı gerektirir

### Requirement 2: IIS Konfigürasyonu

**User Story:** Sistem yöneticisi olarak, IIS'i doğru şekilde yapılandırmak istiyorum, böylece uygulama güvenli ve performanslı çalışabilir.

#### Acceptance Criteria

1. WHEN IIS kurulumu yapılırken THEN the System SHALL ASP.NET Core Hosting Bundle modülünü gerektirir
2. WHEN Application Pool oluşturulurken THEN the System SHALL "No Managed Code" CLR versiyonu ile yapılandırılmalıdır
3. WHEN Application Pool identity ayarlanırken THEN the System SHALL ApplicationPoolIdentity veya özel bir service account kullanmalıdır
4. WHEN site binding yapılandırılırken THEN the System SHALL HTTP (80) portunu desteklemelidir

### Requirement 3: Backend API Deployment

**User Story:** Geliştirici olarak, Backend API'yi production ortamına deploy etmek istiyorum, böylece canlı ortamda çalışabilir.

#### Acceptance Criteria

1. WHEN API build edilirken THEN the System SHALL Release konfigürasyonu ile publish edilmelidir
2. WHEN publish işlemi yapılırken THEN the System SHALL self-contained veya framework-dependent deployment seçeneği sunmalıdır
3. WHEN deployment dosyaları oluşturulurken THEN the System SHALL tüm bağımlılıkları (dependencies) içermelidir
4. WHEN appsettings yapılandırılırken THEN the System SHALL production connection string ve JWT ayarlarını içermelidir
5. WHEN Web.config oluşturulurken THEN the System SHALL ASP.NET Core Module yapılandırmasını içermelidir

### Requirement 4: Frontend Client Deployment

**User Story:** Geliştirici olarak, Frontend uygulamasını production ortamına deploy etmek istiyorum, böylece kullanıcılar erişebilir.

#### Acceptance Criteria

1. WHEN frontend build edilirken THEN the System SHALL production mode ile optimize edilmiş build oluşturmalıdır
2. WHEN API endpoint yapılandırılırken THEN the System SHALL production API URL'ini kullanmalıdır
3. WHEN static dosyalar deploy edilirken THEN the System SHALL minified ve compressed dosyalar içermelidir
4. WHEN IIS'te host edilirken THEN the System SHALL URL Rewrite modülü ile SPA routing desteği sağlamalıdır
5. WHEN cache ayarları yapılandırılırken THEN the System SHALL static assets için uygun cache headers ayarlamalıdır

### Requirement 5: Veritabanı Konfigürasyonu

**User Story:** Veritabanı yöneticisi olarak, production veritabanını hazırlamak istiyorum, böylece uygulama verilerini güvenli şekilde saklayabilir.

#### Acceptance Criteria

1. WHEN veritabanı oluşturulurken THEN the System SHALL SQL Server'da yeni bir database oluşturmalıdır
2. WHEN database user oluşturulurken THEN the System SHALL uygulamaya özel bir SQL login ve user oluşturmalıdır
3. WHEN permissions ayarlanırken THEN the System SHALL db_datareader, db_datawriter ve db_ddladmin rollerini vermelidir
4. WHEN migrations çalıştırılırken THEN the System SHALL tüm Entity Framework migrations'ları uygulamalıdır
5. WHEN connection string yapılandırılırken THEN the System SHALL encrypted connection string kullanmalıdır

### Requirement 6: Güvenlik Konfigürasyonu

**User Story:** Güvenlik yöneticisi olarak, uygulamayı güvenli hale getirmek istiyorum, böylece yetkisiz erişimleri engelleyebilirim.

#### Acceptance Criteria

1. WHEN JWT ayarları yapılandırılırken THEN the System SHALL güçlü ve benzersiz bir secret key kullanmalıdır
2. WHEN encryption ayarları yapılandırılırken THEN the System SHALL email şifreleri için güçlü encryption key kullanmalıdır
3. WHEN CORS ayarları yapılandırılırken THEN the System SHALL sadece izin verilen origin'leri kabul etmelidir
4. WHEN sensitive data saklanırken THEN the System SHALL appsettings.json'daki hassas bilgileri environment variables ile korumalıdır

### Requirement 7: Monitoring ve Logging

**User Story:** Sistem yöneticisi olarak, uygulamanın durumunu izlemek istiyorum, böylece sorunları hızlıca tespit edebilirim.

#### Acceptance Criteria

1. WHEN logging yapılandırılırken THEN the System SHALL production ortamında uygun log level'ları kullanmalıdır
2. WHEN log dosyaları oluşturulurken THEN the System SHALL log rotation ve retention policy uygulamalıdır
3. WHEN hata oluştuğunda THEN the System SHALL detaylı error logs kaydetmelidir
4. WHEN performance izlenirken THEN the System SHALL IIS ve SQL Server performance counters'ları izlemelidir
5. WHEN health check yapılırken THEN the System SHALL API ve database bağlantısını kontrol eden endpoint sağlamalıdır

### Requirement 8: Backup ve Recovery

**User Story:** Sistem yöneticisi olarak, veri kaybını önlemek istiyorum, böylece felaket durumlarında sistemi geri yükleyebilirim.

#### Acceptance Criteria

1. WHEN backup stratejisi oluşturulurken THEN the System SHALL günlük otomatik database backup'ları almalıdır
2. WHEN backup saklanırken THEN the System SHALL en az 30 günlük backup geçmişi tutmalıdır
3. WHEN application files yedeklenirken THEN the System SHALL deployment öncesi mevcut dosyaları yedeklemelidir
4. WHEN recovery planı hazırlanırken THEN the System SHALL database restore prosedürü dokümante edilmelidir
5. WHEN disaster recovery test edilirken THEN the System SHALL backup'tan restore işlemini doğrulamalıdır

### Requirement 9: Performance Optimization

**User Story:** Geliştirici olarak, uygulamanın performansını optimize etmek istiyorum, böylece kullanıcılar hızlı yanıt alabilir.

#### Acceptance Criteria

1. WHEN response compression aktif edilirken THEN the System SHALL GZIP veya Brotli compression kullanmalıdır
2. WHEN caching yapılandırılırken THEN the System SHALL memory cache ve distributed cache stratejileri uygulamalıdır
3. WHEN database queries optimize edilirken THEN the System SHALL connection pooling ve query optimization kullanmalıdır
4. WHEN static files serve edilirken THEN the System SHALL browser caching headers ayarlamalıdır
5. WHEN CDN kullanılırken THEN the System SHALL static assets'leri CDN üzerinden serve etmelidir

### Requirement 10: Deployment Automation

**User Story:** DevOps mühendisi olarak, deployment sürecini otomatikleştirmek istiyorum, böylece hızlı ve hatasız deployment yapabilirim.

#### Acceptance Criteria

1. WHEN deployment script'leri oluşturulurken THEN the System SHALL PowerShell veya Bash script'leri sağlamalıdır
2. WHEN build automation yapılırken THEN the System SHALL CI/CD pipeline ile entegre edilebilmelidir
3. WHEN deployment adımları tanımlanırken THEN the System SHALL pre-deployment ve post-deployment script'leri desteklemelidir
4. WHEN rollback mekanizması oluşturulurken THEN the System SHALL önceki versiyona geri dönüş imkanı sağlamalıdır
5. WHEN deployment doğrulanırken THEN the System SHALL smoke tests ve health checks çalıştırmalıdır
