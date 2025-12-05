# Implementation Plan

- [x] 1. Database schema güncellemeleri



  - Holiday tablosuna IsOfficial kolonu ekle
  - Appointment tablosuna IsOfficialHolidayAppointment kolonu ekle
  - Gerekli indexleri oluştur
  - Migration oluştur ve uygula
  - _Requirements: 1.3, 1.4, 4.5, 8.1_

- [x] 2. Backend DTO güncellemeleri





  - HolidayDto'ya IsOfficial property ekle
  - CreateHolidayDto'ya IsOfficial property ekle
  - UpdateHolidayDto'ya IsOfficial property ekle
  - AppointmentDto'ya IsOfficialHolidayAppointment property ekle (sadece görüntüleme için)
  - _Requirements: 2.5, 4.5_

- [x] 3. Holiday Service güncellemeleri





  - CreateHolidayAsync metodunu IsOfficial desteği ile güncelle
  - UpdateHolidayAsync metodunu IsOfficial desteği ile güncelle
  - GetByDateAsync metodunu IsOfficial bilgisi ile güncelle
  - Duplicate holiday kontrolü ekle
  - _Requirements: 2.5_

- [x] 4. Appointment Service güncellemeleri





  - CreateAppointmentAsync metodunda resmi tatil kontrolü ekle
  - Resmi tatilde oluşturulan randevuları IsOfficialHolidayAppointment=true olarak işaretle
  - Randevu oluşturma validasyonunu güncelle (resmi tatilde randevu verilebilir)
  - _Requirements: 4.4, 4.5, 8.1_

- [x] 5. Bonus Calculation Service güncellemeleri





  - IsOfficialHolidayAppointment kontrolü ekle
  - Resmi tatil randevularını fazla mesai olarak hesapla
  - Prim hesaplama formülünü güncelle
  - _Requirements: 8.2_

- [x] 6. Prim Reporting Service güncellemeleri




  - Resmi tatil çalışma günlerini ayrı göster
  - Fazla mesai raporlarına resmi tatil bilgisi ekle
  - Rapor DTO'larını güncelle
  - _Requirements: 8.3_

- [x] 7. Calendar grid utility fonksiyonları oluştur





  - generateCalendarGrid fonksiyonu (ay için grid oluşturma)
  - isToday fonksiyonu (bugün kontrolü)
  - isSameDay fonksiyonu (tarih karşılaştırma)
  - formatMonthYear fonksiyonu (ay/yıl formatla)
  - getMonthDays fonksiyonu (ayın günlerini al)
  - _Requirements: 1.1, 1.2, 5.1_

- [x] 8. HolidayCalendarView component oluştur





  - Aylık takvim grid yapısını render et
  - Her günü CalendarDay component olarak göster
  - Tatil günlerini renk kodlaması ile göster (kırmızı/turuncu)
  - Bugünün tarihini vurgula
  - Hover tooltip desteği ekle
  - _Requirements: 1.1, 1.2, 1.3, 1.4, 5.1, 6.1_

- [x] 9. CalendarDay component oluştur





  - Gün numarasını göster
  - Tatil varsa tatil tipine göre stil uygula
  - Click event handler ekle
  - Right-click event handler ekle
  - Hover tooltip göster
  - _Requirements: 1.3, 1.4, 2.1, 4.1, 6.1_

- [x] 10. HolidayContextMenu component oluştur





  - Sağ tık menüsünü render et
  - "Tatil Günü Olarak İşaretle" seçeneği
  - "Resmi Tatil Olarak İşaretle" seçeneği
  - "Tatil İşaretini Kaldır" seçeneği (varsa)
  - Menü pozisyonunu ekran sınırlarına göre ayarla
  - Click outside ile menüyü kapat
  - _Requirements: 2.1, 2.2, 2.3, 2.4_

- [x] 11. HolidayFilterBar component oluştur





  - "Tüm Tatiller" filtre seçeneği
  - "Sadece Tatil Günleri" filtre seçeneği
  - "Sadece Resmi Tatiller" filtre seçeneği
  - Aktif filtreyi vurgula
  - Tatil sayılarını göster
  - _Requirements: 3.1, 3.2, 3.3, 3.4_

- [x] 12. MonthNavigator component oluştur





  - Önceki ay butonu
  - Sonraki ay butonu
  - Bugüne dön butonu
  - Ay/yıl gösterimi
  - Ay değiştirme event'leri
  - _Requirements: 7.1, 7.2, 7.3, 7.4_

- [x] 13. Holidays.tsx sayfasını yeniden tasarla





  - Mevcut liste görünümünü kaldır
  - HolidayCalendarView component'ini ekle
  - HolidayFilterBar component'ini ekle
  - MonthNavigator component'ini ekle
  - State management ekle (currentDate, holidays, filterType, contextMenu, appointmentModal)
  - API çağrılarını güncelle (IsOfficial desteği)
  - _Requirements: 1.1, 3.1, 7.1_

- [x] 14. Context menu işlevselliğini entegre et





  - Sağ tık event handler ekle
  - Context menu açma/kapama logic
  - Tatil oluşturma API çağrısı
  - Tatil silme API çağrısı
  - Başarı/hata toast mesajları
  - _Requirements: 2.1, 2.5_

- [x] 15. Filtreleme işlevselliğini entegre et





  - Filter state yönetimi
  - Tatilleri filtre tipine göre filtrele
  - Filtrelenmiş tatilleri takvimde göster
  - Filtre değişikliğinde takvimi güncelle
  - _Requirements: 3.5_

- [x] 16. Randevu oluşturma işlevselliğini entegre et





  - Resmi tatil gününe tıklama event handler
  - Mevcut AppointmentModal'ı kullan
  - Seçilen tarihi modal'a geç
  - Modal'dan dönen randevuyu kaydet
  - Başarı/hata toast mesajları
  - _Requirements: 4.1, 4.2, 4.3_

- [x] 17. Ay navigasyonu işlevselliğini entegre et





  - Ay değiştirme event handler
  - Yeni ay için tatilleri API'den çek
  - Loading state yönetimi
  - Takvimi yeni ay ile güncelle
  - _Requirements: 7.2, 7.3, 7.4, 7.5_

- [x] 18. Tooltip işlevselliğini ekle





  - Hover event handler
  - Tooltip component veya library kullan
  - Tatil adı ve türünü göster
  - Mouse leave ile tooltip'i gizle
  - _Requirements: 6.1, 6.2, 6.3, 6.4_

- [x] 19. CSS stillendirme





  - Calendar grid layout (7 gün x 4-6 hafta)
  - Tatil renk kodlaması (kırmızı/turuncu)
  - Bugün vurgulama (mavi border)
  - Hover efektleri
  - Context menu stilleri
  - Responsive tasarım (mobil uyumluluk)
  - _Requirements: 1.3, 1.4, 5.1_

- [x] 20. API endpoint testleri





  - Holiday CRUD işlemleri test et
  - IsOfficial flag'inin doğru kaydedildiğini test et
  - Appointment oluşturma test et
  - IsOfficialHolidayAppointment flag'inin doğru set edildiğini test et
  - _Requirements: 2.5, 4.5_

- [x] 21. Frontend entegrasyon testleri





  - Takvim render testi
  - Sağ tık menü testi
  - Filtreleme testi
  - Randevu oluşturma flow testi
  - Ay navigasyonu testi
  - _Requirements: 1.1, 2.1, 3.5, 4.1, 7.5_

- [x] 22. Prim hesaplama testleri





  - Resmi tatil randevularının fazla mesai olarak hesaplandığını test et
  - Prim raporlarında resmi tatil bilgisinin gösterildiğini test et
  - _Requirements: 8.2, 8.3_

- [x] 23. Checkpoint - Tüm testlerin geçtiğinden emin ol





  - Ensure all tests pass, ask the user if questions arise.

- [x] 24. Kullanıcı dokümantasyonu





  - Tatil takvimi kullanım kılavuzu
  - Resmi tatilde randevu oluşturma açıklaması
  - Prim hesaplama değişiklikleri dokümantasyonu
  - _Requirements: All_

