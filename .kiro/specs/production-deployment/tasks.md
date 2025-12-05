# Implementation Plan

- [x] 1. Sunucu hazırlık ve prerequisite kurulumları





  - Windows Server'da gerekli tüm yazılımları kur
  - IIS features'ları aktifleştir
  - .NET 10.0 Runtime ve Hosting Bundle kur
  - URL Rewrite Module kur
  - SQL Server bağlantısını doğrula
  - _Requirements: 1.1, 1.2, 1.3, 1.4, 2.1_

- [x] 2. Deployment script'lerini ve klasör yapısını oluştur





  - Deployment package klasör yapısını oluştur (backend, frontend, database, ssl klasörleri)
  - PowerShell deployment script'lerini yaz
  - Configuration template dosyalarını hazırla
  - _Requirements: 10.1, 10.2, 10.3_

- [x] 3. Database setup ve migration






- [x] 3.1 Database ve user oluşturma script'ini yaz

  - SQL script ile database oluştur
  - Application user ve permissions ayarla
  - Connection string'i test et
  - _Requirements: 5.1, 5.2, 5.3_

- [x] 3.2 Migration script'ini oluştur


  - Entity Framework migrations'ları çalıştıran PowerShell script yaz
  - Migration başarı kontrolü ekle
  - Rollback mekanizması ekle
  - _Requirements: 5.4_

- [x] 4. Backend API deployment hazırlığı





- [x] 4.1 Production configuration dosyalarını oluştur


  - appsettings.Production.json template oluştur
  - Environment variables için dokümantasyon hazırla
  - Connection string ve JWT key placeholder'ları ekle
  - _Requirements: 3.4, 6.1, 6.2, 6.5_

- [x] 4.2 Backend build ve publish script'i yaz


  - dotnet publish komutu ile Release build script'i oluştur
  - Output klasörünü temizleme ve hazırlama adımları ekle
  - Build başarı kontrolü ekle
  - _Requirements: 3.1, 3.2, 3.3_

- [x] 4.3 Backend deployment script'i yaz


  - IIS Application Pool oluşturma script'i yaz
  - IIS Site oluşturma ve HTTP binding ayarlama script'i yaz (Port 5000)
  - Dosyaları deployment klasörüne kopyalama script'i yaz
  - Application pool başlatma ve doğrulama ekle
  - _Requirements: 2.2, 2.3, 2.4, 3.5_

- [x] 5. Frontend deployment hazırlığı






- [x] 5.1 Frontend build script'i yaz

  - npm install ve build komutlarını içeren script oluştur
  - Production environment variables ayarla
  - Build output doğrulama ekle
  - _Requirements: 4.1, 4.2, 4.3_


- [x] 5.2 Frontend web.config dosyasını oluştur

  - URL Rewrite rules ekle (SPA routing için)
  - Static content caching headers ayarla
  - Compression ayarları ekle
  - _Requirements: 4.4, 4.5_



- [x] 5.3 Frontend deployment script'i yaz





  - IIS Application Pool oluşturma script'i yaz
  - IIS Site oluşturma ve HTTP binding ayarlama script'i yaz (Port 80)
  - Build dosyalarını deployment klasörüne kopyalama script'i yaz
  - _Requirements: 4.4_



- [x] 6. Security configuration






- [x] 6.1 CORS ve HTTP configuration

  - Program.cs'te production CORS policy ayarla
  - AllowAll yerine specific origin kullan (HTTP için)
  - HTTPS redirect'i kaldır (UseHttpsRedirection)
  - _Requirements: 6.3_


- [x] 6.2 Sensitive data protection dokümantasyonu

  - Environment variables kullanım kılavuzu yaz
  - IIS'te environment variable ayarlama adımlarını dokümante et
  - Güvenli key generation örnekleri ekle
  - _Requirements: 6.1, 6.2, 6.5_

- [x] 7. Logging ve monitoring setup






- [x] 7.1 Production logging configuration

  - appsettings.Production.json'a logging ayarları ekle
  - Log dosyası rotation ayarları yapılandır
  - Log klasörü oluşturma ve permissions ayarlama script'i yaz
  - _Requirements: 7.1, 7.2, 7.3_


- [x] 7.2 Health check endpoint ekle

  - API'ye /health endpoint ekle
  - Database connectivity check ekle
  - Health check response model oluştur
  - _Requirements: 7.5_

- [x] 8. Backup ve recovery script'leri






- [x] 8.1 Database backup script'i

  - SQL Server backup komutu ile otomatik backup script'i yaz
  - Backup retention policy uygula (30 gün)
  - Backup dosya adlandırma (timestamp ile)
  - _Requirements: 8.1, 8.2_


- [x] 8.2 Application files backup script'i

  - Deployment öncesi mevcut dosyaları yedekleme script'i yaz
  - Backup klasör yapısı oluştur
  - Timestamp ile versiyonlama ekle
  - _Requirements: 8.3_

- [x] 8.3 Rollback script'i


  - Önceki versiyona geri dönüş script'i yaz
  - Database restore script'i yaz
  - Application files restore script'i yaz
  - _Requirements: 8.4, 10.4_

- [x] 9. Performance optimization configuration





- [x] 9.1 Response compression ayarları


  - Program.cs'te response compression yapılandır
  - GZIP compression aktifleştir
  - Compression için MIME types belirle
  - _Requirements: 9.1_

- [x] 9.2 Database connection pooling optimization


  - Connection string'de pooling parametrelerini optimize et
  - Min/Max pool size ayarla
  - Connection timeout ayarla
  - _Requirements: 9.3_

- [x] 9.3 Static file caching configuration


  - Frontend web.config'e cache headers ekle
  - Browser caching sürelerini ayarla
  - _Requirements: 9.4_

- [x] 10. Master deployment script





- [x] 10.1 Pre-deployment validation script'i


  - Prerequisites kontrolü (IIS, .NET, SQL Server)
  - Port availability kontrolü
  - Permissions kontrolü
  - Configuration validation
  - _Requirements: 10.5_

- [x] 10.2 Ana deployment orchestration script'i


  - Tüm deployment adımlarını sırayla çalıştıran master script yaz
  - Pre-deployment backup çağır
  - Database migration çağır
  - Backend deployment çağır
  - Frontend deployment çağır
  - Post-deployment validation çağır
  - _Requirements: 10.1, 10.3_

- [x] 10.3 Post-deployment validation script'i


  - Health check endpoint kontrolü
  - API smoke tests
  - Frontend erişilebilirlik kontrolü
  - Database connectivity kontrolü
  - _Requirements: 10.5_

- [x] 11. Deployment dokümantasyonu





  - Adım adım deployment kılavuzu yaz (README.md)
  - Sunucu gereksinimleri listesi
  - Configuration checklist
  - Troubleshooting guide
  - Rollback prosedürü
  - _Requirements: 1.1, 1.2, 1.3, 1.4, 1.5_

- [x] 12. Deployment package oluşturma





  - Tüm script'leri ve dosyaları deployment package klasörüne topla
  - README ve dokümantasyon dosyalarını ekle
  - Package'i zip olarak hazırla
  - _Requirements: 10.1, 10.2_

- [x] 13. Test deployment (staging/test environment)





  - Test sunucusunda deployment script'lerini çalıştır
  - Tüm adımların başarılı olduğunu doğrula
  - Smoke tests çalıştır
  - Rollback script'ini test et
  - _Requirements: 10.5_
