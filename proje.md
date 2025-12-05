# RANDEVU TAKİP SİSTEMİ - PROJE GEREKSİNİMLERİ

***

## GİRİŞ
Bu sistem, çok kiracılı (multi-tenant) bir spor salonu randevu takip sistemi yönetimi platformudur.Sistem tamamen Türkçe dilinde olacak.Profesyonel bir görünüme sahip arayüz sunacaktır.


## GENEL BİLGİLER

### Teknoloji Stack
- **Backend Framework:** C# .NET Core
- **Veritabanı:** Microsoft SQL Server (MSSQL)
- **Uygulama Tipi:** Randevu Takip Sistemi
- **İş Modeli:** Multi-Tenant SaaS: Her stüdyo (kiracı), kendi verisini izole olarak tutar.
- **Frontend:** React JS (Profesyonel Tasarım ve Görünüm) Web ortamında çalışacaktır.

### Mimari Yaklaşım

**Proje aşağıdaki mimari prensiplere göre geliştirilecektir:**

#### 🏗️ Clean Architecture (Temiz Mimari)

**Katman Yapısı:**

```
┌─────────────────────────────────────────────┐
│   Presentation Layer (API / UI)             │
│   - Controllers                             │
│   - ViewModels / DTOs                       │
│   - Middleware                              │
├─────────────────────────────────────────────┤
│   Application Layer (Use Cases)            │
│   - Services                                │
│   - Interfaces                              │
│   - Business Logic                          │
│   - Validators                              │
├─────────────────────────────────────────────┤
│   Domain Layer (Core Business)             │
│   - Entities                                │
│   - Value Objects                           │
│   - Domain Events                           │
│   - Aggregates                              │
├─────────────────────────────────────────────┤
│   Infrastructure Layer (External)          │
│   - Data Access (EF Core)                   │
│   - External Services                       │
│   - File System                             │
│   - Email / SMS Services                    │
└─────────────────────────────────────────────┘
```

**Clean Architecture Prensipleri:**
- ✅ Bağımlılıklar içe doğru akar (Dependency Rule)
- ✅ Domain katmanı hiçbir katmana bağımlı değil
- ✅ Infrastructure katmanı Domain'e bağımlı
- ✅ Test edilebilirlik maksimum seviyede
- ✅ Framework bağımsızlığı

#### 🎯 Domain-Driven Design (DDD)

**DDD Yapı Taşları:**

**1. Entities (Varlıklar):**
```
- Trainer (Eğitmen)
- Customer (Müşteri)
- Appointment (Randevu)
- Shift (Vardiya)
- Room (Salon)
- EducationPackage (Eğitim Paketi)
- Tenant (Kiracı/Stüdyo)
```

**2. Value Objects (Değer Nesneleri):**
```
- TimeSlot (Zaman Dilimi)
- DateRange (Tarih Aralığı)
- Money (Para)
- Email
- PhoneNumber
- Address
```

**3. Aggregates (Toplamlar):**
```
- Appointment Aggregate
  └── Root: Appointment
      ├── Customer
      ├── Trainer
      └── Room

- Tenant Aggregate
  └── Root: Tenant
      ├── Trainers
      ├── Customers
      └── Rooms
```

**4. Domain Events (Alan Olayları):**
```
- AppointmentCreated
- AppointmentCancelled
- ShiftAssigned
- PackageAssignedToCustomer
- CompensationCreditCreated
- TrainerBonusCalculated
```

**5. Repositories (Depolar):**
```
- IAppointmentRepository
- ITrainerRepository
- ICustomerRepository
- ITenantRepository
- IShiftRepository
```

**6. Domain Services (Alan Servisleri):**
```
- AppointmentValidationService
- ShiftRotationService
- CompensationService
- BonusCalculationService
```

**DDD Prensipleri:**
- ✅ Ubiquitous Language (Ortak Dil) kullanımı
- ✅ Bounded Context (Sınırlı Bağlam) ayrımı
- ✅ Aggregate Root pattern
- ✅ Domain Events ile gevşek bağlılık
- ✅ Rich Domain Model (Zengin Alan Modeli)

***

## SİSTEM MODÜLLERI

### TANIMLAR Menüsü

Sistemde aşağıdaki tanımlar bulunacak:

1. **Eğitmen Tanımları**
2. **Müşteri Tanımları**
3. **Vardiya Tanımları**
4. **Tatil Günleri Tanımları**
5. **Salon Tanımları**
6. **Salon Kapasitesi Tanımları**
7. **Eğitim Paketi Tanımları**

***

### KULLANICI GİRİŞ

**User Story:** Kullanıcı olarak, e-posta ve şifre ile sisteme giriş yapabilmek istiyorum, böylece güvenli bir şekilde kimlik doğrulaması yapabileyim.

#### Acceptance Criteria

1. Kullanıcı geçerli e-posta ve şifre girer Sistem JWT token oluşturmalıdır
2. Kullanıcı geçersiz kimlik bilgileri girer Sistem girişi reddetmeli ve Türkçe hata mesajı göstermelidir
3. JWT token oluşturulur Sistem token içinde kullanıcının TenantId bilgisini saklamalıdır
4. Kullanıcı korumalı bir endpoint'e erişir Sistem JWT token'ı doğrulamalıdır


## RANDEVU OLUŞTURMA SÜRECİ

### Temel İşleyiş

Takvimden müşteri için bir eğitmen ataması seçilerek randevu oluşturulacak.

### Randevu Oluşturma Kontrolleri

Randevu oluşturulabilmesi için aşağıdaki kontroller yapılacak:

1. **Eğitmen Vardiya Kontrolü**
   - Eğitmenin seçilen tarihte vardiyası olmalı

2. **Eğitmen Müsaitlik Kontrolü**
   - Eğitmenin o tarih ve saat diliminde salon kapasitesini aşamaz.Mkasimumu randevu salon kapasitesi kadardır.

3. **Tatil Günü Kontrolü**
   - Seçilen tarih tatil günü olmamalı,yönetici tatil gününe randevu oluşturabilir.Eğitmen fazla mesai olarak ayrıca kaydedilir.

4. **Müşteri Paket Kontrolü**
   - Müşteriye zorunlu olarak bir eğitim paketi atanmış olmalı

***

## EĞİTİM PAKETİ SİSTEMİ

### Paket Kuralları

- Bir müşteri **sadece bir paketten** yararlanabilir
- Haftada kaç ders işleyeceği **paket tanımı içerisinde** belirtilecek
- Dersler saatlik ücreti içerir.

### Haftalık Ders Sayısı Kontrolü

Müşteri randevu oluşturulurken:
- Eğitim paketi içerisindeki **"Haftada Kaç Ders"** seçeneği kontrol edilecek
- Randevu haftasında **en fazla kaç ders** alabileceği kontrol edilecek



### Haftalık Ders Günleri Dağılımı

Haftanın günleri sistemde tanımlı olacak:

**Örnek Senaryolar:**

- **Haftada 3 Gün Ders:**
  - Pazartesi derse gelen → PAZARTESİ - ÇARŞAMBA - CUMA

- **Haftada 2 Gün Ders:**
  - Pazartesi derse gelen → PAZARTESİ - PERŞEMBE

***

## VARDİYA SİSTEMİ

### Vardiya Tanımları

Sistemde örnek vardiyalar:
- **Sabah Vardiyası** (Başlangıç ve bitiş saati ile)
- **Öğlen Vardiyası** (Başlangıç ve bitiş saati ile)
- **Akşam Vardiyası** (Başlangıç ve bitiş saati ile)

### Otomatik Vardiya Atama Sistemi

**Aylık Vardiya Rotasyonu:**

Eğitmen vardiya ataması aylık olarak yapılacak ve otomatik rotasyon şu şekilde olacak:

1. **İlk Hafta:** Sabah Vardiyası
2. **İkinci Hafta:** Akşam Vardiyası
3. **Üçüncü Hafta:** Sabah Vardiyası
4. **Dördüncü Hafta:** Öğlen Vardiyası
5. **Döngü devam eder...** 1 Aylık tanım yapılır.Her ay tanım yapılması gerekir.

### Vardiya Atama Kuralları

- **Tatil günlerine vardiya yazılmayacak**
- Sistem otomatik olarak vardiya rotasyonunu yapacak

***

## 📋 ANA ÖZELLIKLER

### 📆 TAKVİM GÖRÜNÜMÜ

#### Görünüm Modları
- **Günlük Görünüm:** Tek bir günün tüm salonları ve saat dilimleri
- **Haftalık Görünüm:** Bir haftanın tüm günleri, salonları ve saat dilimleri
- **Aylık Görünüm:** Bir ayın tüm günleri özet halinde

#### Takvim Yapısı
```
┌─────────────┬──────────┬──────────┬──────────┬──────────┐
│ Saat/Salon  │ Yoga     │ Pilates  │ Fitness  │ Spinning │
├─────────────┼──────────┼──────────┼──────────┼──────────┤
│ 09:00-10:00 │ 12/15    │ 8/12     │ 15/20    │ 10/18    │
│             │ Dolu: 12 │ Dolu: 8  │ Dolu: 15 │ Dolu: 10 │
│             │ Boş: 3   │ Boş: 4   │ Boş: 5   │ Boş: 8   │
├─────────────┼──────────┼──────────┼──────────┼──────────┤
│ 10:00-11:00 │ 10/15    │ 12/12    │ 18/20    │ 15/18    │
│             │ Dolu: 10 │ DOLU ❌  │ Dolu: 18 │ Dolu: 15 │
│             │ Boş: 5   │ Boş: 0   │ Boş: 2   │ Boş: 3   │
└─────────────┴──────────┴──────────┴──────────┴──────────┘
```

#### Hücre Bilgileri
Her hücrede gösterilecek bilgiler:
- ✅ **Salon Kapasitesi:** Örn: 15 kişi
- ✅ **Dolu Ders Sayısı:** Örn: 12 kişi
- ✅ **Boş Yer Sayısı:** Örn: 3 kişi
- ✅ **Görsel Durum:** Renk kodlaması (Yeşil: Boş, Sarı: Dolmak üzere, Kırmızı: Dolu)


### 🖱️ RANDEVU OLUŞTURMA (SAĞ TIK)

#### 3.1 Kullanıcı Akışı
1. **Sağ Tık:** Kullanıcı takvimde bir hücreye sağ tıklar
2. **Modal Açılır:** Randevu oluşturma formu modal olarak açılır
3. **Otomatik Doldurma:**
   - Salon: Tıklanan hücrenin salonu
   - Tarih: Tıklanan hücrenin tarihi
   - Saat: Tıklanan hücrenin saati

#### Modal Form Alanları
```
┌─────────────────────────────────────────────┐
│  📅 Randevu Oluştur                         │
├─────────────────────────────────────────────┤
│                                             │
│  👤 Müşteri: [Arama Kutusu ▼]              │
│     Örn: "Ahmet" yazınca liste gelsin      │
│                                             │
│  👨‍🏫 Eğitmen: [Dropdown Liste ▼]            │
│     - Kemal Çelik (Müsait: 3/5)            │
│     - Ayşe Demir (Müsait: 1/5)             │
│     - Mehmet Kaya (DOLU ❌)                 │
│                                             │
│  🏢 Salon: [Yoga Salonu] (Otomatik)        │
│     Kapasite: 15, Dolu: 12, Boş: 3         │
│                                             │
│  📅 Tarih: [21.11.2024] (Değiştirilebilir) │
│                                             │
│  🕐 Saat: [10:00] (Değiştirilebilir)       │
│                                             │
│  ⏱️ Süre: [60 dakika]                       │
│                                             │
│  ✅ [Kaydet]  ❌ [İptal]                    │
│                                             │
└─────────────────────────────────────────────┘
```

## TATİL GÜNÜ ÖZEL DURUMU

### Tatil Günü Randevu Kuralı

**Önemli Not:**

Eğer eğitmene **tatil günü** bir randevu ayarlandıysa:
- Bu randevudaki saatler **mesai saati olarak** kabul edilecek
- Raporlarda **ayrıca gösterilecek**
- Normal vardiya sisteminden bağımsız olarak işlenecek

***

## TELAFİ SİSTEMİ

### Telafi Kuralları

**Temel Kural:**
- Paket bitiş tarihini geçmemek kuralı ile dersin erteleneceği ilgili saat ileri bir tarih ve saate ertelenebilir.
- Bu telafi hakkı sistem parametrelerinde tanımlı olmalıdır.
- Telafi hakkı tanımındaki ertelenecek ders saatine göre erteleme hakkı vardır.
- Randevu verme kurallarının tümü telafi içinde geçerlidir.

### Telafi Randevu Oluşturma

Müşteri bir dersi kaçırdığında veya iptal ettiğinde:
- Telafi randevusu oluşturulabilir
- Telafi randevusu **paket bitiş tarihini geçemez**
- Sistem otomatik olarak uygun saat önerecek

***

## VARDİYA ATAMA SİSTEMİ - DETAYLI

### Vardiya Tanımı Yapısı

Her vardiya için aşağıdaki bilgiler tanımlanacak:
- **Vardiya Adı**
- **Başlangıç Saati**
- **Bitiş Saati**

**Örnek Vardiya Tanımı:**

```
Vardiya Adı      : Sabah Vardiyası
Başlangıç Saati  : 09:00
Bitiş Saati      : 17:00
```

### Eğitmene Vardiya Atama Kuralları

**Aylık Atama Sistemi:**
- Vardiya ataması **aylık** olarak yapılır (Ekim Ayı, Kasım Ayı gibi)
- **Pazar günleri** vardiya olmadığından atama yapılmaz
- **Resmi tatil ve bayramlarda** vardiya ataması yapılmaz

### Resmi Tatil ve Bayram Özel Durumu

**Önemli Kural:**

Resmi tatil ve bayramlarda:
- ❌ Vardiya ataması yapılmaz
- ✅ Ancak eğitim randevusu verilebilir
- 📊 Eğer eğitim randevusu verilmiş ise:
  - Raporlamada personelin çalışma mesaileri haricinde
  - **Fazla mesai** olarak gösterilir
  - **Resmi tatil çalışma günü ve saati** olarak işaretlenir

***

## DERS GÜNLERİ OTOMATİK ATAMA SİSTEMİ

### Haftalık Ders Günleri Dağılım Tablosu

Sistem, ilk başlangıç gününe göre otomatik olarak diğer ders günlerini belirler:

### Haftada 2 Gün Ders Paketi

| İlk Ders Günü | İkinci Ders Günü | Ders Günleri Kombinasyonu |
|---------------|------------------|---------------------------|
| Pazartesi     | Perşembe         | Pazartesi - Perşembe      |
| Salı          | Cuma             | Salı - Cuma               |
| Çarşamba      | Cumartesi        | Çarşamba - Cumartesi      |

### Haftada 3 Gün Ders Paketi

| İlk Ders Günü | Diğer Ders Günleri | Ders Günleri Kombinasyonu      |
|---------------|-------------------|--------------------------------|
| Pazartesi     | Çarşamba, Cuma    | Pazartesi - Çarşamba - Cuma    |
| Salı          | Perşembe, Cumartesi| Salı - Perşembe - Cumartesi   |

### Otomatik Ders Günü Atama Algoritması

**Çalışma Mantığı:**

1. Müşteri ilk ders tarihini seçer (örn: Pazartesi)
2. Sistem, paket tanımındaki haftalık ders sayısına bakar
3. Tanımlarda o gün için belirlenen kombinasyonu bulur
4. Otomatik olarak diğer ders günlerini atar
5. Sistem, boş saatlere ders yazar

**Örnek Senaryo:**

```
Paket: Haftada 2 gün ders
İlk Ders: Pazartesi
Sistem Ataması: Pazartesi - Perşembe
```

***

## MÜŞTERİ SEVİYE SİSTEMİ

### Seviye Tanımları

Sistemde müşteri seviyeleri tanımlanacak:

1. **BAŞLANGIÇ**
   - Yeni başlayan müşteriler
   - Temel seviye eğitim

2. **ORTA**
   - Orta seviye bilgiye sahip müşteriler
   - İleri seviye eğitim

3. **GELİŞMİŞ**
   - İleri seviye müşteriler
   - Uzman seviye eğitim

### Seviye Kullanım Alanları

- Eğitmen atama önceliklendirmesi
- Uygun eğitim içeriği seçimi
- Raporlama ve analiz
- Müşteri gelişim takibi

***

## KULLANICI ROLLERİ VE YÖNETİM

### Rol Tabanlı Erişim Kontrolü

Sistemde 4 farklı kullanıcı rolü bulunacak:

### Rol Yetkileri Tablosu

| Rol Adı | Randevu / Vardiya Görünürlüğü | Atama Yetkisi |
|---------|-------------------------------|---------------|
| **Super Admin** | Yok (Sadece SaaS Yönetimi) | Yok |
| **Stüdyo Yöneticisi (Admin)** | Tüm Randevular ve Vardiyalar | Tüm Vardiya Tanımlamaları ve Tüm Randevu Atamaları |
| **Eğitmen** | Sadece Kendisine Atanan Randevular ve Vardiyalar | Yok |
| **Müşteri** | Sadece Kendisine Atanan Randevular | Yok |

### Rol Detayları

#### 1. Super Admin
- **Görev:** SaaS platformu yönetimi
- **Yetkiler:**
  - Yeni stüdyo (tenant) oluşturma
  - Stüdyo yöneticisi atama
  - Sistem geneli ayarlar
  - Platform düzeyinde raporlama
- **Kısıtlamalar:**
  - Stüdyo içi randevu/vardiya işlemlerine erişim yok

#### 2. Stüdyo Yöneticisi (Admin)
- **Görev:** Stüdyo operasyonlarının yönetimi
- **Yetkiler:**
  - Tüm randevuları görüntüleme ve düzenleme
  - Tüm vardiyaları görüntüleme ve düzenleme
  - Eğitmen, müşteri, salon tanımları
  - Vardiya atamaları yapma
  - Randevu atamaları yapma
  - Telafi randevusu oluşturma
  - Raporlama ve analiz

#### 3. Eğitmen
- **Görev:** Atanan dersleri gerçekleştirme
- **Yetkiler:**
  - Sadece kendi randevularını görüntüleme
  - Sadece kendi vardiyalarını görüntüleme
- **Kısıtlamalar:**
  - Randevu/vardiya atama yetkisi yok
  - Diğer eğitmenlerin bilgilerine erişim yok

#### 4. Müşteri
- **Görev:** Eğitim almak
- **Yetkiler:**
  - Sadece kendi randevularını görüntüleme
  - Kendi paket bilgilerini görüntüleme
  - Telafi talebi oluşturma (onay için)
- **Kısıtlamalar:**
  - Randevu oluşturma yetkisi yok (sadece admin)
  - Diğer müşterilerin bilgilerine erişim yok

***

## TELAFİ SİSTEMİ - DETAYLI

### Telafi Kredi Sistemi

#### Kredi Oluşturma

**Otomatik Kredi Oluşturma:**
- Müşterinin gelmediği ders hakkı otomatik olarak **Telafi Kredisi** olarak kaydedilir.Bu kredi tanımlarda belirtilmiş maksimum telafi ders saatini aşamaz.
- Sistem, dersin gerçekleşmediğini tespit ettiğinde krediyi oluşturur
- Her kredi, bir ders hakkını temsil eder

#### Telafi Süresi Kuralı

**Kullanım Süresi:**
- Kredi, stüdyo kuralına göre belirli bir süre içinde kullanılmalı
- **Seçenekler:**
  - O ayın içinde kullanılmalı
  - O haftanın içinde kullanılmalı
- Süre dolduğunda kredi geçersiz olur
- Parametrik yapıda tanımlanabilir

#### Telafi Atama Süreci

**Telafi Randevu Oluşturma:**

1. Müşteri telafi talebi oluşturur
2. Admin sistemdeki boş saatleri kontrol eder
3. **Önemli:** Haftalık ders limitine (örn: 2 ders) **takılmadan** randevu atar
4. Telafi randevusu normal randevulardan ayrı sayılır
5. Sistem otomatik olarak uygun saatleri önerir

**Telafi Randevu Özellikleri:**
- Normal haftalık ders kotasına dahil değil
- Paket bitiş tarihini geçemez
- Eğitmen müsaitliği kontrol edilir
- Salon kapasitesi kontrol edilir
- Validasyon kurallarının hepsi telafi randevusu içinde geçerlidir.

***

## EĞİTMEN PRİM HESAPLAMA SİSTEMİ

### Prim Kuralı Tanımı

**Admin Tarafından Tanımlanır:**

Prim hesaplama için iki yöntem:
1. **Prim Yüzdesi:** Ders ücretinin belirli bir yüzdesi
2. **Sabit Tutar:** Her ders için sabit bir miktar

**Parametrik Yapı:**
- Ders tipine göre farklı prim oranları
- Pakete göre farklı prim oranları
- Eğitmen seviyesine göre farklı prim oranları

**Örnek Prim Kuralları:**

```
Ders Tipi: Bireysel Ders
Paket: Premium
Prim Yüzdesi: %40

Ders Tipi: Grup Dersi
Paket: Standart
Sabit Tutar: 50 TL
```

### Hesaplama Tetikleyicisi

**Prim Hesaplama Koşulları:**

Prim hesaplanması için aşağıdaki koşullar sağlanmalı:

1. **Ders Süresi:** 45 dakikalık süre dolmalı
2. **Yoklama Onayı:** Eğitmen veya admin tarafından yoklama ile dersin gerçekleştiği onaylanmalı
3. **Ders Durumu:** Ders "Tamamlandı" statüsünde olmalı

**Hesaplama Formülü:**

```
Yüzde Bazlı:
Prim = Ders Ücreti × (Prim Yüzdesi / 100)

Sabit Tutar Bazlı:
Prim = Sabit Tutar
```

### Prim Raporlama

**Payment/Billing Service:**

- Biriken prim tutarlarını eğitmen bazında raporlar
- Aylık prim özetleri
- Ders bazında prim detayları
- Ödeme geçmişi
- Bekleyen ödemeler

**Rapor İçeriği:**
- Eğitmen adı
- Ders tarihi ve saati
- Ders tipi
- Paket bilgisi
- Hesaplanan prim tutarı
- Ödeme durumu
- Toplam kazanç

***