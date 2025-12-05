# Tatil Takvimi Kullanım Kılavuzu

## İçindekiler
1. [Genel Bakış](#genel-bakış)
2. [Tatil Takvimi Görünümü](#tatil-takvimi-görünümü)
3. [Tatil Günü Ekleme ve Yönetme](#tatil-günü-ekleme-ve-yönetme)
4. [Resmi Tatilde Randevu Oluşturma](#resmi-tatilde-randevu-oluşturma)
5. [Filtreleme ve Navigasyon](#filtreleme-ve-navigasyon)
6. [Prim Hesaplama Değişiklikleri](#prim-hesaplama-değişiklikleri)

---

## Genel Bakış

Tatil Takvimi özelliği, stüdyo yöneticilerinin tatil günlerini görsel olarak yönetmesini sağlar. Bu özellik ile:

- Tatil günlerini aylık takvim görünümünde görebilirsiniz
- Sağ tık menüsü ile hızlıca tatil günü ekleyebilirsiniz
- Normal tatil ve resmi tatil günlerini ayırt edebilirsiniz
- Resmi tatil günlerinde randevu oluşturabilirsiniz
- Tatil türlerine göre filtreleme yapabilirsiniz

### Tatil Türleri

**Normal Tatil (Kırmızı)**: Stüdyonun kapalı olduğu günler. Bu günlerde hiçbir işlem yapılamaz.

**Resmi Tatil (Turuncu/Sarı)**: Resmi tatil ve dini bayram günleri. Bu günlerde randevu verilebilir ancak vardiya ataması yapılamaz. Resmi tatilde çalışan eğitmenler fazla mesai ücreti alır.

---

## Tatil Takvimi Görünümü

### Takvime Erişim

1. Sol menüden **"Tatil Günleri"** sekmesine tıklayın
2. Aylık takvim görünümü otomatik olarak açılır
3. Mevcut ay ve tatil günleri görüntülenir

### Takvim Özellikleri

#### Renk Kodlaması
- **Beyaz**: Normal iş günü
- **Kırmızı**: Normal tatil günü (stüdyo kapalı)
- **Turuncu/Sarı**: Resmi tatil günü (randevu verilebilir)
- **Mavi Çerçeve**: Bugünün tarihi

#### Görsel İpuçları
- Tatil günlerinin üzerine mouse ile geldiğinizde (hover) tatil açıklaması görünür
- Tooltip'te tatil adı ve türü (Tatil/Resmi Tatil) gösterilir
- Bugünün tarihi mavi çerçeve ile vurgulanır

---

## Tatil Günü Ekleme ve Yönetme

### Tatil Günü Ekleme

#### Yöntem 1: Sağ Tık Menüsü (Önerilen)

1. Takvimde tatil olarak işaretlemek istediğiniz güne **sağ tıklayın**
2. Açılan menüden bir seçenek seçin:
   - **"Tatil Günü Olarak İşaretle"**: Normal tatil ekler (kırmızı)
   - **"Resmi Tatil Olarak İşaretle"**: Resmi tatil ekler (turuncu)
3. Tatil açıklaması girin (örn: "Ramazan Bayramı", "Yılbaşı")
4. Onaylayın

#### Yöntem 2: Manuel Ekleme

1. Takvim üstündeki **"Tatil Ekle"** butonuna tıklayın
2. Tarih seçin
3. Tatil açıklaması girin
4. Tatil türünü seçin (Normal/Resmi)
5. Kaydedin

### Tatil Günü Güncelleme

1. Mevcut tatil gününe **sağ tıklayın**
2. **"Tatil İşaretini Kaldır"** seçeneğini seçin
3. Yeni tatil türü ile tekrar işaretleyin

### Tatil Günü Silme

1. Silmek istediğiniz tatil gününe **sağ tıklayın**
2. **"Tatil İşaretini Kaldır"** seçeneğini seçin
3. Onaylayın

---

## Resmi Tatilde Randevu Oluşturma

### Önemli Bilgi

Resmi tatil günlerinde (turuncu/sarı renkli günler) randevu oluşturabilirsiniz. Bu günlerde çalışan eğitmenler **fazla mesai ücreti** alır.

### Randevu Oluşturma Adımları

1. Takvimde **resmi tatil günü** (turuncu/sarı) üzerine **sol tıklayın**
2. Randevu oluşturma modal penceresi açılır
3. Seçilen tarih otomatik olarak doldurulur
4. Randevu detaylarını girin:
   - Müşteri seçin
   - Eğitmen seçin
   - Saat seçin
   - Oda seçin
5. **"Randevu Oluştur"** butonuna tıklayın

### Önemli Notlar

- **Normal tatil günlerine** (kırmızı) tıkladığınızda randevu modal'ı açılmaz
- Sadece **resmi tatil günlerine** (turuncu) tıkladığınızda randevu oluşturabilirsiniz
- Resmi tatilde oluşturulan randevular otomatik olarak "Resmi Tatil Randevusu" olarak işaretlenir
- Bu randevular prim raporlarında **fazla mesai** olarak görünür

### Resmi Tatil Randevusu Özellikleri

- Randevu normal şekilde kaydedilir
- Sistem otomatik olarak `IsOfficialHolidayAppointment = true` olarak işaretler
- Eğitmen için fazla mesai primi hesaplanır
- Randevu iptal edilirse fazla mesai hesaplaması güncellenir

---

## Filtreleme ve Navigasyon

### Tatil Filtreleme

Takvim üstündeki filtre çubuğunu kullanarak tatilleri filtreleyebilirsiniz:

1. **"Tüm Tatiller"**: Hem normal hem resmi tatilleri gösterir (varsayılan)
2. **"Sadece Tatil Günleri"**: Sadece normal tatilleri (kırmızı) gösterir
3. **"Sadece Resmi Tatiller"**: Sadece resmi tatilleri (turuncu) gösterir

Her filtre seçeneğinin yanında o türden kaç tatil olduğu gösterilir.

### Ay Navigasyonu

Takvim üstündeki navigasyon butonlarını kullanarak aylar arasında gezinebilirsiniz:

- **◀ Önceki Ay**: Bir önceki aya geçer
- **Bugün**: Mevcut aya döner
- **Sonraki Ay ▶**: Bir sonraki aya geçer

Ay değiştirildiğinde, o ayın tatil günleri otomatik olarak yüklenir.

---

## Prim Hesaplama Değişiklikleri

### Resmi Tatil Fazla Mesai Sistemi

Resmi tatil günlerinde oluşturulan randevular, eğitmenler için **fazla mesai** olarak hesaplanır ve ek prim kazandırır.

### Nasıl Çalışır?

1. **Randevu Oluşturma**: Resmi tatil gününde randevu oluşturulduğunda, sistem otomatik olarak bu randevuyu "Resmi Tatil Randevusu" olarak işaretler

2. **Prim Hesaplama**: Prim hesaplama servisi, `IsOfficialHolidayAppointment = true` olan randevuları fazla mesai olarak değerlendirir

3. **Raporlama**: Prim raporlarında resmi tatil çalışma günleri ayrı bir bölümde gösterilir

### Prim Raporlarında Görünüm

#### Prim Raporu Bölümleri

**Normal Çalışma Günleri**
- Hafta içi randevular
- Normal prim hesaplaması

**Resmi Tatil Çalışma Günleri** (YENİ)
- Resmi tatilde verilen randevular
- Fazla mesai primi ile hesaplanır
- Ayrı bir satırda gösterilir

**Toplam Prim**
- Normal prim + Resmi tatil primi

### Örnek Senaryo

**Durum**: Ramazan Bayramı'nın 1. günü (Resmi Tatil)

1. Eğitmen Ali, bayramın 1. gününde 3 randevu verir
2. Her randevu otomatik olarak "Resmi Tatil Randevusu" olarak işaretlenir
3. Prim raporunda:
   - Normal çalışma günleri: 20 randevu → 2000 TL
   - Resmi tatil çalışma günleri: 3 randevu → 450 TL (fazla mesai)
   - **Toplam Prim: 2450 TL**

### Randevu İptali

Resmi tatil randevusu iptal edildiğinde:
- Randevu durumu "İptal Edildi" olarak güncellenir
- Fazla mesai hesaplaması otomatik olarak güncellenir
- Prim raporları yeni durumu yansıtır

### Prim Hesaplama Formülü

```
Normal Randevu Primi = Randevu Sayısı × Birim Prim
Resmi Tatil Primi = Resmi Tatil Randevu Sayısı × Birim Prim × Fazla Mesai Katsayısı
Toplam Prim = Normal Randevu Primi + Resmi Tatil Primi
```

**Not**: Fazla mesai katsayısı tenant ayarlarından yapılandırılabilir.

---

## Sık Sorulan Sorular

### S: Normal tatil gününde randevu oluşturabilir miyim?
**C**: Hayır. Normal tatil günlerinde (kırmızı) randevu oluşturamazsınız. Sadece resmi tatil günlerinde (turuncu) randevu oluşturabilirsiniz.

### S: Resmi tatil randevusu için ek ücret alınır mı?
**C**: Müşteriden ek ücret alınmaz. Ancak eğitmen fazla mesai primi alır.

### S: Bir günü hem normal tatil hem resmi tatil olarak işaretleyebilir miyim?
**C**: Hayır. Bir gün ya normal tatil ya da resmi tatil olabilir. Tatil türünü değiştirmek için önce mevcut tatili kaldırıp yeni türde tekrar eklemeniz gerekir.

### S: Geçmiş tarihlere tatil ekleyebilir miyim?
**C**: Evet. Geçmiş tarihlere tatil ekleyebilirsiniz. Ancak bu, geçmişteki randevuları etkilemez.

### S: Resmi tatil randevusu iptal edilirse prim ne olur?
**C**: Randevu iptal edildiğinde, fazla mesai hesaplaması otomatik olarak güncellenir ve prim raporlarına yansır.

### S: Prim raporlarını nereden görebilirim?
**C**: Sol menüden "Prim Raporları" sekmesine tıklayarak detaylı prim raporlarını görebilirsiniz.

---

## Teknik Notlar

### Veritabanı Değişiklikleri

Bu özellik ile birlikte veritabanına iki yeni kolon eklenmiştir:

1. **Holidays.IsOfficial**: Tatil türünü belirler (false = Normal Tatil, true = Resmi Tatil)
2. **Appointments.IsOfficialHolidayAppointment**: Randevunun resmi tatilde oluşturulup oluşturulmadığını belirler

### API Değişiklikleri

- `HolidayDto`, `CreateHolidayDto`, `UpdateHolidayDto` → `IsOfficial` property eklendi
- `AppointmentDto` → `IsOfficialHolidayAppointment` property eklendi (sadece görüntüleme)

---

## Destek

Herhangi bir sorun yaşarsanız veya öneriniz varsa lütfen sistem yöneticinizle iletişime geçin.

**Versiyon**: 1.0  
**Son Güncelleme**: Kasım 2025
