# Requirements Document

## Introduction

Bu doküman, spor salonu randevu sistemine otomatik vardiya rotasyon özelliğinin eklenmesi için gereksinimleri tanımlar. Sistem, eğitmenlere aylık bazda otomatik olarak vardiya ataması yapabilecek ve haftalık rotasyon mantığı ile vardiyaları döngüsel olarak atayabilecektir.

## Glossary

- **Vardiya (Shift)**: Eğitmenin çalışma saatlerini tanımlayan zaman dilimi (örn: Sabahçı, Öğlenci, Akşamcı)
- **Vardiya Tanımı (Shift Definition)**: Vardiya adı, başlangıç ve bitiş saatini içeren tanım
- **Vardiya Ataması (Shift Assignment)**: Belirli bir eğitmene, belirli bir tarih için yapılan vardiya ataması
- **Rotasyon (Rotation)**: Vardiyaların haftalık olarak döngüsel şekilde değişmesi
- **Eğitmen (Trainer)**: Sistemde ders veren personel
- **Tatil Günü (Holiday)**: Resmi tatil veya bayram günleri
- **Tenant**: Sistemdeki her bir spor salonu işletmesi
- **Admin**: Stüdyo yöneticisi rolündeki kullanıcı

## Requirements

### Requirement 1

**User Story:** Admin olarak, eğitmenlere aylık vardiya ataması yaparken otomatik rotasyon kullanmak istiyorum, böylece manuel olarak her haftayı ayrı ayrı planlamak zorunda kalmayayım.

#### Acceptance Criteria

1. WHEN admin aylık vardiya ataması yapar ve otomatik rotasyon seçeneğini aktif eder THEN sistem başlangıç vardiyasını seçmesi için bir liste sunmalıdır
2. WHEN admin bir başlangıç vardiyası seçer THEN sistem o ay için tüm vardiya tanımlarını listeden göstermelidir
3. WHEN sistem vardiya listesini gösterir THEN her vardiya için ad, başlangıç saati ve bitiş saati bilgilerini içermelidir
4. WHEN admin otomatik rotasyon seçeneğini deaktif eder THEN sistem başlangıç vardiyası seçim alanını gizlemelidir
5. WHEN admin formu gönderir ve gerekli alanlar eksikse THEN sistem Türkçe hata mesajı göstermelidir

### Requirement 2

**User Story:** Sistem olarak, otomatik vardiya rotasyonu aktif edildiğinde haftalık olarak vardiyaları döngüsel şekilde atamak istiyorum, böylece eğitmenler adil bir şekilde farklı vardiyalarda çalışabilsin.

#### Acceptance Criteria

1. WHEN sistem aylık vardiya ataması yapar ve rotasyon aktifse THEN ilk hafta için seçilen başlangıç vardiyasını atamalıdır
2. WHEN sistem ikinci hafta için vardiya atar THEN bir sonraki vardiya tanımını döngüsel olarak atamalıdır
3. WHEN sistem son vardiya tanımına ulaşır THEN döngü başa dönerek ilk vardiya tanımından devam etmelidir
4. WHEN sistem vardiya ataması yapar THEN her hafta için farklı bir vardiya tanımı kullanmalıdır
5. WHEN ayda 5 hafta varsa ve 3 vardiya tanımı varsa THEN sistem döngüyü devam ettirerek 4. hafta için 1. vardiyayı, 5. hafta için 2. vardiyayı atamalıdır

### Requirement 3

**User Story:** Sistem olarak, vardiya ataması yaparken tatil günlerini atlamak istiyorum, böylece eğitmenlere tatil günlerinde vardiya atanmasın.

#### Acceptance Criteria

1. WHEN sistem bir ay için vardiya ataması yapar THEN o ay içindeki tatil günlerini kontrol etmelidir
2. WHEN sistem tatil günü tespit eder THEN o gün için vardiya ataması yapmamalıdır
3. WHEN sistem Pazar günü tespit eder THEN o gün için vardiya ataması yapmamalıdır
4. WHEN sistem tatil günlerini atlar THEN haftalık rotasyon sayacı etkilenmemelidir
5. WHEN bir hafta içinde tatil günü varsa THEN sistem o haftanın diğer günlerine aynı vardiyayı atamalıdır

### Requirement 4

**User Story:** Sistem olarak, vardiya ataması yapmadan önce mevcut atamaları kontrol etmek istiyorum, böylece çakışma veya tekrar oluşmasın.

#### Acceptance Criteria

1. WHEN sistem vardiya ataması yapar THEN aynı eğitmen için aynı tarihe daha önce atama yapılıp yapılmadığını kontrol etmelidir
2. WHEN aynı tarih için mevcut atama varsa THEN sistem mevcut atamayı silmeli ve yeni atamayı yapmalıdır
3. WHEN sistem mevcut atamaları siler THEN sadece belirtilen ay ve eğitmen için atamaları silmelidir
4. WHEN sistem atamaları siler THEN diğer eğitmenlerin atamalarına dokunmamalıdır
5. WHEN silme işlemi başarısız olursa THEN sistem hata fırlatmalı ve yeni atama yapmamalıdır

### Requirement 5

**User Story:** Admin olarak, vardiya ataması yaparken DTO üzerinden rotasyon ayarlarını göndermek istiyorum, böylece frontend ve backend arasında tutarlı veri iletişimi sağlanabilsin.

#### Acceptance Criteria

1. WHEN admin vardiya ataması yapar THEN sistem TrainerId, Year, Month alanlarını zorunlu olarak almalıdır
2. WHEN rotasyon aktifse THEN sistem UseRotation alanını true olarak almalıdır
3. WHEN rotasyon aktifse THEN sistem StartingShiftId alanını zorunlu olarak almalıdır
4. WHEN rotasyon aktif değilse THEN sistem UseRotation alanını false veya null olarak kabul etmelidir
5. WHEN rotasyon aktif değilse THEN sistem StartingShiftId alanını opsiyonel olarak kabul etmelidir

### Requirement 6

**User Story:** Sistem olarak, vardiya ataması sonucunu admin'e döndürmek istiyorum, böylece hangi günlere hangi vardiyaların atandığını görebilsin.

#### Acceptance Criteria

1. WHEN vardiya ataması tamamlanır THEN sistem oluşturulan tüm atamaları liste olarak döndürmelidir
2. WHEN atama listesi döndürülür THEN her atama için Id, TrainerId, ShiftDefinitionId, Date bilgilerini içermelidir
3. WHEN atama listesi döndürülür THEN her atama için vardiya adı, başlangıç ve bitiş saati bilgilerini içermelidir
4. WHEN atama listesi döndürülür THEN atamalar tarih sırasına göre sıralanmış olmalıdır
5. WHEN hiç atama yapılmadıysa THEN sistem boş liste döndürmelidir

### Requirement 7

**User Story:** Sistem olarak, vardiya rotasyonu hesaplarken hafta numaralarını doğru belirlemek istiyorum, böylece rotasyon mantığı tutarlı çalışsın.

#### Acceptance Criteria

1. WHEN sistem bir ayın ilk gününü işler THEN o günün hangi haftaya ait olduğunu hesaplamalıdır
2. WHEN sistem hafta numarası hesaplar THEN Pazartesi gününü haftanın ilk günü olarak kabul etmelidir
3. WHEN bir ay birden fazla hafta içeriyorsa THEN sistem her haftayı ayrı ayrı tanımlamalıdır
4. WHEN bir hafta iki aya yayılıyorsa THEN sistem her ayı kendi içinde değerlendirmelidir
5. WHEN sistem hafta değişimi tespit eder THEN rotasyon için bir sonraki vardiyaya geçmelidir

### Requirement 8

**User Story:** Sistem olarak, vardiya ataması sırasında hata oluşursa işlemi geri almak istiyorum, böylece veri tutarsızlığı oluşmasın.

#### Acceptance Criteria

1. WHEN vardiya ataması sırasında hata oluşur THEN sistem tüm işlemi geri almalıdır
2. WHEN veritabanı hatası oluşur THEN sistem anlamlı hata mesajı fırlatmalıdır
3. WHEN eğitmen bulunamazsa THEN sistem "Eğitmen bulunamadı" hatası fırlatmalıdır
4. WHEN başlangıç vardiyası bulunamazsa THEN sistem "Vardiya tanımı bulunamadı" hatası fırlatmalıdır
5. WHEN tenant bilgisi eksikse THEN sistem "Tenant bilgisi gerekli" hatası fırlatmalıdır

### Requirement 9

**User Story:** Sistem olarak, vardiya rotasyonu için tüm vardiya tanımlarını tenant bazında almak istiyorum, böylece her işletme kendi vardiya tanımlarını kullanabilsin.

#### Acceptance Criteria

1. WHEN sistem vardiya tanımlarını alır THEN sadece ilgili tenant'a ait vardiyaları getirmelidir
2. WHEN vardiya tanımları alınır THEN liste Id'ye göre sıralanmış olmalıdır
3. WHEN hiç vardiya tanımı yoksa THEN sistem boş liste döndürmelidir
4. WHEN vardiya tanımları alınır THEN her vardiya için Name, StartTime, EndTime bilgileri dolu olmalıdır
5. WHEN rotasyon için vardiya sırası belirlenirken THEN sistem Id sırasını kullanmalıdır
