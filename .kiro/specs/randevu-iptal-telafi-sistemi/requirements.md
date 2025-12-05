# Requirements Document

## Introduction

Bu özellik, stüdyo yöneticilerinin takvim görünümündeki modal pencereden randevuları iptal edebilmesini ve iptal edilen randevular için otomatik telafi kredisi oluşturulmasını sağlar. Telafi kredisi sistemi, müşterilerin kaçırdıkları dersleri belirli kurallar dahilinde telafi edebilmelerini mümkün kılar.

## Glossary

- **Randevu (Appointment)**: Müşteri, eğitmen ve salon için belirli bir tarih ve saatte oluşturulan eğitim seansı
- **Telafi Kredisi (Compensation Credit)**: İptal edilen veya gerçekleşmeyen bir ders için müşteriye tanınan yeniden randevu alma hakkı
- **Modal Pencere (Modal Window)**: Takvim hücresine tıklandığında açılan ve randevu detaylarını gösteren popup pencere
- **Stüdyo Yöneticisi (Studio Manager)**: Admin rolüne sahip, tüm randevu ve vardiya işlemlerini yönetme yetkisine sahip kullanıcı
- **Paket Bitiş Tarihi (Package End Date)**: Müşterinin eğitim paketinin geçerlilik süresinin son günü
- **Maksimum Telafi Saati (Maximum Compensation Hours)**: Sistem parametrelerinde tanımlı, bir müşterinin alabileceği maksimum telafi ders saati

## Requirements

### Requirement 1

**User Story:** Stüdyo yöneticisi olarak, takvim modal penceresinde görüntülenen her randevu için iptal butonu görmek istiyorum, böylece gerektiğinde randevuları hızlıca iptal edebilirim.

#### Acceptance Criteria

1. WHEN stüdyo yöneticisi takvim hücresine sol tık yapar THEN sistem modal pencereyi açmalı ve randevular bölümünü göstermelidir
2. WHEN modal pencerede randevular listelenir THEN sistem her randevu için "İptal Et" butonunu görünür hale getirmelidir
3. WHEN randevu durumu "İptal Edildi" ise THEN sistem "İptal Et" butonunu devre dışı bırakmalı veya gizlemelidir
4. WHEN modal pencere açıldığında THEN sistem randevu bilgilerini (müşteri adı, eğitmen adı, saat, durum) net bir şekilde göstermelidir

### Requirement 2

**User Story:** Stüdyo yöneticisi olarak, bir randevuyu iptal ettiğimde sistem otomatik olarak telafi kredisi oluşturmalı, böylece müşteri kaçırdığı dersi telafi edebilsin.

#### Acceptance Criteria

1. WHEN stüdyo yöneticisi "İptal Et" butonuna tıklar THEN sistem onay dialogu göstermelidir
2. WHEN yönetici iptal işlemini onaylar THEN sistem randevu durumunu "İptal Edildi" olarak güncellemelidir
3. WHEN randevu iptal edilir THEN sistem müşteri için otomatik olarak bir telafi kredisi oluşturmalıdır
4. WHEN telafi kredisi oluşturulur THEN sistem kredi kaydına randevu bilgilerini (tarih, saat, eğitmen, salon) referans olarak eklemelidir
5. WHEN telafi kredisi oluşturulur THEN sistem kredinin geçerlilik süresini sistem parametrelerine göre hesaplamalıdır

### Requirement 3

**User Story:** Sistem olarak, telafi kredisi oluştururken maksimum telafi saati limitini kontrol etmek istiyorum, böylece müşteriler belirlenen limiti aşamaz.

#### Acceptance Criteria

1. WHEN sistem telafi kredisi oluşturur THEN müşterinin mevcut toplam telafi kredisi saatini hesaplamalıdır
2. WHEN toplam telafi kredisi hesaplanır THEN sistem maksimum telafi saati parametresini kontrol etmelidir
3. IF müşterinin toplam telafi kredisi maksimum limiti aşıyorsa THEN sistem yeni kredi oluşturmamalı ve uyarı mesajı göstermelidir
4. WHEN maksimum limit aşılmaz THEN sistem telafi kredisini başarıyla oluşturmalı ve onay mesajı göstermelidir

### Requirement 4

**User Story:** Stüdyo yöneticisi olarak, telafi kredilerini görüntüleyebilmek ve yönetebilmek istiyorum, böylece müşterilerin telafi haklarını takip edebilirim.

#### Acceptance Criteria

1. WHEN yönetici müşteri detay sayfasını açar THEN sistem müşterinin aktif telafi kredilerini listelemelidir
2. WHEN telafi kredileri listelenir THEN sistem her kredi için (oluşturulma tarihi, geçerlilik süresi, kaynak randevu bilgisi, kullanım durumu) bilgilerini göstermelidir
3. WHEN bir telafi kredisinin geçerlilik süresi dolmuşsa THEN sistem krediyi "Süresi Dolmuş" olarak işaretlemelidir
4. WHEN telafi kredisi kullanılarak yeni randevu oluşturulur THEN sistem krediyi "Kullanıldı" olarak işaretlemeli ve ilgili randevuya bağlamalıdır

### Requirement 5

**User Story:** Stüdyo yöneticisi olarak, telafi kredisi kullanarak randevu oluştururken haftalık ders limitine takılmadan randevu verebilmek istiyorum, böylece müşteri telafi hakkını kullanabilsin.

#### Acceptance Criteria

1. WHEN yönetici telafi kredisi ile randevu oluşturur THEN sistem haftalık ders limiti kontrolünü atlayarak randevu oluşturmalıdır
2. WHEN telafi randevusu oluşturulur THEN sistem randevuyu "Telafi Randevusu" olarak işaretlemelidir
3. WHEN telafi randevusu oluşturulur THEN sistem tüm diğer validasyon kurallarını (eğitmen müsaitliği, salon kapasitesi, paket bitiş tarihi) kontrol etmelidir
4. WHEN telafi randevusu için uygun saat bulunamaz THEN sistem alternatif saat önerileri sunmalıdır
5. WHEN telafi randevusu başarıyla oluşturulur THEN sistem ilgili telafi kredisini "Kullanıldı" olarak işaretlemelidir

### Requirement 6

**User Story:** Sistem olarak, telafi kredisi geçerlilik süresini sistem parametrelerine göre hesaplamak istiyorum, böylece stüdyo kurallarına uygun şekilde çalışabileyim.

#### Acceptance Criteria

1. WHEN sistem telafi kredisi oluşturur THEN sistem parametrelerinden geçerlilik süresi tipini (haftalık/aylık) okumalıdır
2. IF geçerlilik süresi tipi "haftalık" ise THEN sistem kredi geçerlilik tarihini iptal edilen randevunun haftasının son günü olarak ayarlamalıdır
3. IF geçerlilik süresi tipi "aylık" ise THEN sistem kredi geçerlilik tarihini iptal edilen randevunun ayının son günü olarak ayarlamalıdır
4. WHEN kredi geçerlilik tarihi hesaplanır THEN sistem paket bitiş tarihini de kontrol etmeli ve geçerlilik tarihini paket bitiş tarihini aşmayacak şekilde ayarlamalıdır

### Requirement 7

**User Story:** Stüdyo yöneticisi olarak, iptal edilen randevuları ve oluşturulan telafi kredilerini raporlarda görmek istiyorum, böylece iptal ve telafi işlemlerini takip edebilirim.

#### Acceptance Criteria

1. WHEN yönetici randevu raporunu görüntüler THEN sistem iptal edilen randevuları ayrı bir bölümde listelemelidir
2. WHEN iptal raporu görüntülenir THEN sistem her iptal için (iptal tarihi, iptal eden kullanıcı, müşteri, eğitmen, telafi kredisi durumu) bilgilerini göstermelidir
3. WHEN yönetici telafi kredisi raporunu görüntüler THEN sistem tüm telafi kredilerini (aktif, kullanılmış, süresi dolmuş) durumlarına göre gruplandırmalıdır
4. WHEN telafi raporu görüntülenir THEN sistem toplam telafi kredisi istatistiklerini (oluşturulan, kullanılan, süresi dolan) göstermelidir
