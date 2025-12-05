# Implementation Plan

- [x] 1. AssignMonthlyShiftsDto'yu güncelle




  - UseRotation (bool) alanı ekle
  - StartingShiftId (int?) alanı ekle
  - Validation attribute'ları ekle
  - _Requirements: 5.1, 5.2, 5.3, 5.4, 5.5_

- [ ]* 1.1 DTO validasyon için unit test yaz
  - Zorunlu alanların kontrolü
  - UseRotation=true iken StartingShiftId zorunluluğu
  - Geçersiz ay/yıl değerleri
  - _Requirements: 5.1, 5.3, 1.5_

- [x] 2. IShiftRotationService interface'ini güncelle





  - GenerateMonthlyRotationAsync metoduna useRotation parametresi ekle
  - GenerateMonthlyRotationAsync metoduna startingShiftId parametresi ekle
  - Method signature'ı güncelle
  - _Requirements: 2.1, 2.2_

- [x] 3. ShiftRotationService'de rotasyon algoritmasını implement et





  - GetWeekOfMonth helper metodunu yaz (Pazartesi bazlı hafta hesaplama)
  - GetShiftForWeek helper metodunu yaz (döngüsel rotasyon)
  - GetHolidaysAndSundaysAsync helper metodunu yaz
  - DeleteExistingAssignmentsAsync helper metodunu yaz
  - Ana GenerateMonthlyRotationAsync metodunu güncelle
  - _Requirements: 2.1, 2.2, 2.3, 3.1, 3.2, 3.3, 4.2, 4.3, 7.1, 7.2, 7.3, 7.4_

- [ ]* 3.1 Hafta hesaplama için property test yaz
  - **Property 8: Hafta numarası Pazartesi bazlı hesaplanır**
  - **Validates: Requirements 7.1, 7.2, 7.3, 7.4**

- [ ]* 3.2 Rotasyon algoritması için property test yaz
  - **Property 1: Rotasyon ilk hafta başlangıç vardiyası ile başlar**
  - **Validates: Requirements 2.1**

- [ ]* 3.3 Döngüsel rotasyon için property test yaz
  - **Property 2: Haftalık rotasyon döngüsel olarak ilerler**
  - **Validates: Requirements 2.2, 2.3, 7.5**

- [ ]* 3.4 Tatil filtreleme için property test yaz
  - **Property 3: Tatil ve Pazar günlerine vardiya atanmaz**
  - **Validates: Requirements 3.1, 3.2, 3.3**

- [ ]* 3.5 Tatil günlerinin rotasyonu etkilememesi için property test yaz
  - **Property 4: Tatil günleri rotasyonu etkilemez**
  - **Validates: Requirements 3.4, 3.5**

- [x] 4. ShiftAssignmentService'i güncelle





  - AssignMonthlyShiftsAsync metodunu güncelle (DTO'dan useRotation ve startingShiftId al)
  - ShiftRotationService'e yeni parametreleri geç
  - Hata yönetimi ekle
  - _Requirements: 5.1, 5.2, 5.3, 8.1, 8.2_

- [ ]* 4.1 Mevcut atamaların güncellenmesi için property test yaz
  - **Property 5: Mevcut atamalar güncellenir**
  - **Validates: Requirements 4.2, 4.3, 4.4**

- [x] 5. ShiftController'ı güncelle





  - AssignMonthlyShifts endpoint'ini güncelle (yeni DTO alanlarını kabul et)
  - Swagger documentation güncelle
  - Hata response'larını Türkçeleştir
  - _Requirements: 1.1, 1.5, 8.2_

- [ ]* 5.1 Controller validasyon için unit test yaz
  - **Property 6: Zorunlu alanlar validasyonu**
  - **Validates: Requirements 5.1, 5.3, 1.5**

- [x] 6. Repository metodlarını implement et





  - IShiftRepository'ye GetAllShiftDefinitionsAsync ekle (tenant bazlı, Id sıralı)
  - IShiftRepository'ye DeleteMonthlyAssignmentsAsync ekle
  - IShiftRepository'ye BulkInsertAssignmentsAsync ekle
  - IHolidayRepository'ye GetHolidaysForMonthAsync ekle
  - _Requirements: 4.1, 4.2, 4.3, 9.1, 9.2_

- [ ]* 6.1 Vardiya tanımları için property test yaz
  - **Property 10: Vardiya tanımları tenant bazlı ve sıralı gelir**
  - **Validates: Requirements 9.1, 9.2, 9.4, 9.5**

- [x] 7. Validasyon ve hata yönetimi ekle





  - Eğitmen varlık kontrolü ekle
  - Başlangıç vardiyası varlık kontrolü ekle
  - Tenant bilgisi kontrolü ekle
  - Türkçe hata mesajları tanımla
  - _Requirements: 8.3, 8.4, 8.5_

- [ ]* 7.1 Hata yönetimi için property test yaz
  - **Property 9: Geçersiz referanslar hata fırlatır**
  - **Validates: Requirements 8.3, 8.4, 8.5**

- [x] 8. Response DTO'sunu doğrula





  - ShiftAssignmentDto'nun tüm gerekli alanları içerdiğini doğrula
  - Tarih sıralamasının yapıldığını doğrula
  - Navigation property'lerin yüklendiğini doğrula
  - _Requirements: 6.1, 6.2, 6.3, 6.4_

- [ ]* 8.1 Response DTO için property test yaz
  - **Property 7: Atama sonuçları tam ve sıralı döner**
  - **Validates: Requirements 6.1, 6.2, 6.3, 6.4**

- [x] 9. Checkpoint - Tüm testlerin geçtiğinden emin ol




  - Ensure all tests pass, ask the user if questions arise.

- [ ]* 10. Integration test yaz
  - End-to-end atama akışı testi
  - Mevcut atamaların silinmesi ve yenilerinin eklenmesi
  - Transaction rollback testi
  - _Requirements: 8.1_

- [ ]* 11. Performance test yaz
  - 1 aylık atama süresi < 2 saniye
  - Bulk insert performansı
  - Cache kullanımı
  - _Requirements: Performance Considerations_

- [x] 12. Database index'lerini ekle





  - IX_ShiftAssignment_TrainerDate index'i ekle
  - IX_ShiftAssignment_TenantMonth index'i ekle
  - IX_Holiday_TenantDate index'i ekle
  - Migration oluştur
  - _Requirements: Performance Considerations_

- [x] 13. Logging ekle




  - Atama başlangıç/bitiş logları
  - Hata logları
  - Performance metrics
  - _Requirements: Monitoring and Logging_

- [x] 14. API documentation güncelle




  - Swagger annotations ekle
  - Request/response örnekleri ekle
  - Hata kodları dokümante et
  - _Requirements: 1.1, 1.2, 1.3_

- [x] 15. Final Checkpoint - Tüm testlerin geçtiğinden emin ol





  - Ensure all tests pass, ask the user if questions arise.
