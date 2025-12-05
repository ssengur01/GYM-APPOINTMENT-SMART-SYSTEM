# Requirements Document

## Introduction

Bu sistem, çok kiracılı (multi-tenant) bir spor salonu randevu takip ve yönetim platformudur. Sistem, stüdyoların eğitmen-müşteri randevularını yönetmesini, vardiya planlaması yapmasını, eğitim paketleri oluşturmasını ve prim hesaplamalarını otomatikleştirmesini sağlar. Her stüdyo (kiracı), kendi verisini izole olarak tutar ve sistem tamamen Türkçe dilinde çalışır.

## Glossary

- **System**: Spor Salonu Randevu Takip Sistemi
- **Tenant**: Sistemde kayıtlı bir spor salonu/stüdyo (kiracı)
- **Super Admin**: SaaS platformunu yöneten kullanıcı
- **Stüdyo Yöneticisi**: Bir tenant'ın operasyonlarını yöneten kullanıcı (Admin)
- **Eğitmen**: Dersleri veren kullanıcı (Trainer)
- **Müşteri**: Derslere katılan kullanıcı (Customer)
- **Randevu**: Belirli bir tarih, saat ve salonda eğitmen-müşteri eğitim seansı (Appointment)
- **Vardiya**: Eğitmenin çalışma saatlerini tanımlayan zaman dilimi (Shift)
- **Salon**: Derslerin yapıldığı fiziksel mekan (Room)
- **Eğitim Paketi**: Müşterinin satın aldığı ders hakkı paketi (Education Package)
- **Telafi Kredisi**: Kaçırılan dersin yerine kullanılabilecek ders hakkı (Compensation Credit)
- **Tatil Günü**: Resmi tatil veya bayram günleri
- **Fazla Mesai**: Tatil günlerinde yapılan çalışma saatleri
- **Prim**: Eğitmenin tamamlanan derslerden kazandığı ek ücret (Bonus)
- **JWT Token**: Kullanıcı kimlik doğrulama için kullanılan güvenlik token'ı
- **Müşteri Seviyesi**: Müşterinin eğitim seviyesi (Başlangıç, Orta, Gelişmiş)

## Requirements

### Requirement 1: Kullanıcı Kimlik Doğrulama

**User Story:** Kullanıcı olarak, e-posta ve şifre ile sisteme güvenli giriş yapabilmek istiyorum, böylece kimliğim doğrulanmış şekilde sistemi kullanabileyim.

#### Acceptance Criteria

1. WHEN a user provides valid email and password THEN the System SHALL generate a JWT token containing the user's TenantId
2. WHEN a user provides invalid credentials THEN the System SHALL reject the login attempt and display an error message in Turkish
3. WHEN a user accesses a protected endpoint THEN the System SHALL validate the JWT token before granting access
4. WHEN a JWT token is expired THEN the System SHALL reject the request and require re-authentication

### Requirement 2: Tenant Yönetimi

**User Story:** Super Admin olarak, yeni stüdyolar oluşturabilmek ve yönetebilmek istiyorum, böylece platformda çok kiracılı yapıyı sağlayabileyim.

#### Acceptance Criteria

1. WHEN a Super Admin creates a new tenant THEN the System SHALL create an isolated data space for that tenant
2. WHEN a Super Admin assigns a Stüdyo Yöneticisi to a tenant THEN the System SHALL grant admin privileges scoped to that tenant only
3. WHEN a user from one tenant attempts to access another tenant's data THEN the System SHALL deny access and return an authorization error
4. WHEN a tenant is created THEN the System SHALL initialize default settings and configurations for that tenant

### Requirement 3: Eğitmen Tanımları

**User Story:** Stüdyo Yöneticisi olarak, eğitmenleri sisteme tanımlayabilmek istiyorum, böylece randevu ve vardiya atamaları yapabileyim.

#### Acceptance Criteria

1. WHEN a Stüdyo Yöneticisi creates an eğitmen record THEN the System SHALL store the eğitmen's personal information within the tenant's data space
2. WHEN an eğitmen is created THEN the System SHALL assign a unique identifier to that eğitmen within the tenant
3. WHEN a Stüdyo Yöneticisi updates eğitmen information THEN the System SHALL validate and save the changes
4. WHEN an eğitmen is deleted THEN the System SHALL check for existing randevular and prevent deletion if active randevular exist

### Requirement 4: Müşteri Tanımları

**User Story:** Stüdyo Yöneticisi olarak, müşterileri sisteme tanımlayabilmek istiyorum, böylece onlara randevu ve paket atayabileyim.

#### Acceptance Criteria

1. WHEN a Stüdyo Yöneticisi creates a müşteri record THEN the System SHALL store the müşteri's personal information and assign a seviye (Başlangıç, Orta, Gelişmiş)
2. WHEN a müşteri is created THEN the System SHALL require an eğitim paketi assignment before allowing randevu creation
3. WHEN a Stüdyo Yöneticisi updates müşteri information THEN the System SHALL validate and save the changes including seviye updates
4. WHEN a müşteri is deleted THEN the System SHALL check for active randevular and prevent deletion if active randevular exist

### Requirement 5: Salon Tanımları ve Kapasite Yönetimi

**User Story:** Stüdyo Yöneticisi olarak, salonları ve kapasitelerini tanımlayabilmek istiyorum, böylece randevu oluştururken kapasite kontrolü yapabileyim.

#### Acceptance Criteria

1. WHEN a Stüdyo Yöneticisi creates a salon THEN the System SHALL store the salon name and maximum capacity
2. WHEN a randevu is created for a salon THEN the System SHALL check the current occupancy and prevent creation if capacity is reached
3. WHEN displaying salon availability THEN the System SHALL show dolu (occupied), boş (available), and toplam kapasite (total capacity) counts
4. WHEN a Stüdyo Yöneticisi updates salon capacity THEN the System SHALL validate that the new capacity is not less than current occupancy

### Requirement 6: Vardiya Tanımları

**User Story:** Stüdyo Yöneticisi olarak, vardiya tanımları oluşturabilmek istiyorum, böylece eğitmenlere çalışma saatlerini atayabileyim.

#### Acceptance Criteria

1. WHEN a Stüdyo Yöneticisi creates a vardiya THEN the System SHALL store the vardiya name, başlangıç saati, and bitiş saati
2. WHEN a vardiya başlangıç saati is after bitiş saati THEN the System SHALL reject the vardiya creation and display a validation error
3. WHEN vardiya definitions are created THEN the System SHALL make them available for eğitmen assignments
4. WHEN a Stüdyo Yöneticisi deletes a vardiya THEN the System SHALL check for existing assignments and prevent deletion if active assignments exist

### Requirement 7: Tatil Günleri Tanımları

**User Story:** Stüdyo Yöneticisi olarak, tatil günlerini sisteme tanımlayabilmek istiyorum, böylece vardiya ataması ve randevu kontrollerinde kullanabileyim.

#### Acceptance Criteria

1. WHEN a Stüdyo Yöneticisi defines a tatil günü THEN the System SHALL store the date and prevent automatic vardiya assignments for that date
2. WHEN a Stüdyo Yöneticisi creates a randevu on a tatil günü THEN the System SHALL allow creation and mark the eğitmen's hours as fazla mesai
3. WHEN displaying vardiya schedules THEN the System SHALL exclude tatil günleri from automatic rotation
4. WHEN calculating eğitmen prim THEN the System SHALL separately track fazla mesai hours on tatil günleri

### Requirement 8: Eğitim Paketi Tanımları

**User Story:** Stüdyo Yöneticisi olarak, eğitim paketleri oluşturabilmek istiyorum, böylece müşterilere haftalık ders sayısı ve ücretlendirme tanımlayabileyim.

#### Acceptance Criteria

1. WHEN a Stüdyo Yöneticisi creates an eğitim paketi THEN the System SHALL store the paket name, haftalık ders sayısı, ders saatlik ücreti, and paket süresi
2. WHEN a müşteri is assigned an eğitim paketi THEN the System SHALL enforce that the müşteri can have only one active paket at a time
3. WHEN a paket defines haftalık ders sayısı THEN the System SHALL use this value to control randevu creation frequency
4. WHEN a paket has a bitiş tarihi THEN the System SHALL prevent randevu creation beyond that date

### Requirement 9: Otomatik Vardiya Atama Sistemi

**User Story:** Stüdyo Yöneticisi olarak, eğitmenlere aylık vardiya rotasyonu otomatik atanabilmesini istiyorum, böylece manuel atama yükünü azaltabileyim.

#### Acceptance Criteria

1. WHEN a Stüdyo Yöneticisi initiates monthly vardiya assignment for an eğitmen THEN the System SHALL automatically assign vardiyalar in rotation pattern (Sabah, Akşam, Sabah, Öğlen)
2. WHEN assigning vardiyalar THEN the System SHALL skip Pazar günleri and tatil günleri
3. WHEN a month has four weeks THEN the System SHALL cycle through the rotation pattern (Week 1: Sabah, Week 2: Akşam, Week 3: Sabah, Week 4: Öğlen)
4. WHEN displaying eğitmen schedules THEN the System SHALL show the assigned vardiya for each working day of the month

### Requirement 10: Randevu Oluşturma ve Validasyon

**User Story:** Stüdyo Yöneticisi olarak, takvimden randevu oluşturabilmek istiyorum, böylece müşterilere eğitmen ve salon atayabileyim.

#### Acceptance Criteria

1. WHEN a Stüdyo Yöneticisi creates a randevu THEN the System SHALL validate that the eğitmen has an assigned vardiya for the selected date and time
2. WHEN a randevu is created THEN the System SHALL validate that the salon capacity is not exceeded for that time slot
3. WHEN a randevu is created THEN the System SHALL validate that the müşteri has an active eğitim paketi assigned
4. WHEN a randevu is created on a tatil günü THEN the System SHALL allow creation for Stüdyo Yöneticisi and record it as fazla mesai for the eğitmen
5. WHEN a randevu is created THEN the System SHALL validate that the müşteri's haftalık ders sayısı limit is not exceeded

### Requirement 11: Haftalık Ders Sayısı Kontrolü

**User Story:** Sistem olarak, müşterinin paket kurallarına göre haftalık ders sayısını kontrol edebilmek istiyorum, böylece paket limitlerini aşmasını engelleyebileyim.

#### Acceptance Criteria

1. WHEN a randevu is being created THEN the System SHALL count the müşteri's existing randevular for the current week
2. WHEN the müşteri's weekly randevu count equals the paket's haftalık ders sayısı THEN the System SHALL prevent additional randevu creation for that week
3. WHEN calculating weekly randevu count THEN the System SHALL use Monday as the start of the week
4. WHEN displaying randevu creation form THEN the System SHALL show the müşteri's remaining ders hakkı for the current week

### Requirement 12: Otomatik Ders Günleri Dağılımı

**User Story:** Sistem olarak, müşterinin ilk ders gününe göre diğer ders günlerini otomatik belirleyebilmek istiyorum, böylece dengeli bir haftalık program oluşturabileyim.

#### Acceptance Criteria

1. WHEN a müşteri's first randevu is created on Pazartesi with a 2-day paket THEN the System SHALL automatically schedule the second ders on Perşembe
2. WHEN a müşteri's first randevu is created on Pazartesi with a 3-day paket THEN the System SHALL automatically schedule additional dersler on Çarşamba and Cuma
3. WHEN suggesting ders günleri THEN the System SHALL follow the predefined distribution table based on the starting day
4. WHEN a müşteri's paket defines haftalık ders sayısı THEN the System SHALL apply the corresponding distribution pattern

### Requirement 13: Takvim Görünümü

**User Story:** Kullanıcı olarak, randevuları günlük, haftalık ve aylık görünümlerde görebilmek istiyorum, böylece salon doluluk durumunu takip edebileyim.

#### Acceptance Criteria

1. WHEN a user selects günlük görünüm THEN the System SHALL display all salonlar with hourly time slots and occupancy information
2. WHEN a user selects haftalık görünüm THEN the System SHALL display seven days with all salonlar and their occupancy status
3. WHEN a user selects aylık görünüm THEN the System SHALL display a monthly calendar with daily occupancy summaries
4. WHEN displaying a takvim cell THEN the System SHALL show dolu sayısı, boş sayısı, and toplam kapasite with color coding (Yeşil: Boş, Sarı: Dolmak üzere, Kırmızı: Dolu)

### Requirement 14: Randevu Oluşturma Modal

**User Story:** Stüdyo Yöneticisi olarak, takvim hücresine sağ tıklayarak randevu oluşturabilmek istiyorum, böylece hızlı ve kolay randevu atayabileyim.

#### Acceptance Criteria

1. WHEN a Stüdyo Yöneticisi right-clicks on a takvim cell THEN the System SHALL open a randevu creation modal with salon, tarih, and saat pre-filled
2. WHEN the modal opens THEN the System SHALL provide a searchable müşteri dropdown and an eğitmen dropdown showing availability
3. WHEN displaying eğitmen options THEN the System SHALL show each eğitmen's current occupancy count and availability status
4. WHEN a Stüdyo Yöneticisi submits the form THEN the System SHALL validate all randevu rules before creating the randevu

### Requirement 15: Telafi Kredi Sistemi

**User Story:** Sistem olarak, müşterinin kaçırdığı dersleri telafi kredisi olarak kaydedebilmek istiyorum, böylece müşteri bu dersleri daha sonra kullanabilsin.

#### Acceptance Criteria

1. WHEN a müşteri misses a scheduled randevu THEN the System SHALL automatically create a telafi kredisi for that müşteri
2. WHEN a telafi kredisi is created THEN the System SHALL enforce that total telafi credits do not exceed the maksimum telafi ders saati defined in settings
3. WHEN a telafi kredisi is created THEN the System SHALL set an expiration date based on stüdyo rules (same week or same month)
4. WHEN a telafi kredisi expires THEN the System SHALL mark it as invalid and prevent its use

### Requirement 16: Telafi Randevu Oluşturma

**User Story:** Stüdyo Yöneticisi olarak, müşterinin telafi kredisini kullanarak randevu oluşturabilmek istiyorum, böylece kaçırılan dersleri telafi edebilsin.

#### Acceptance Criteria

1. WHEN a Stüdyo Yöneticisi creates a telafi randevu THEN the System SHALL not count it against the müşteri's haftalık ders sayısı limit
2. WHEN creating a telafi randevu THEN the System SHALL validate that the müşteri has available telafi kredisi
3. WHEN a telafi randevu is created THEN the System SHALL enforce that the randevu date does not exceed the paket bitiş tarihi
4. WHEN a telafi randevu is created THEN the System SHALL apply all standard randevu validation rules (eğitmen vardiya, salon capacity)

### Requirement 17: Eğitmen Prim Hesaplama

**User Story:** Sistem olarak, eğitmenlerin tamamlanan derslerden prim kazanmasını hesaplayabilmek istiyorum, böylece ödeme raporları oluşturabileyim.

#### Acceptance Criteria

1. WHEN a ders is completed and marked with yoklama onayı THEN the System SHALL calculate the eğitmen's prim based on the defined prim kuralı
2. WHEN calculating prim with yüzde bazlı kural THEN the System SHALL multiply ders ücreti by the prim yüzdesi
3. WHEN calculating prim with sabit tutar kural THEN the System SHALL use the fixed prim amount
4. WHEN a ders duration reaches 45 minutes and yoklama is confirmed THEN the System SHALL trigger prim calculation
5. WHEN prim is calculated THEN the System SHALL store the prim record with eğitmen, ders, and tutar information

### Requirement 18: Rol Tabanlı Erişim Kontrolü

**User Story:** Sistem olarak, kullanıcıların rollerine göre farklı yetkilere sahip olmasını sağlamak istiyorum, böylece veri güvenliği ve iş akışı kontrolü sağlayabileyim.

#### Acceptance Criteria

1. WHEN a Super Admin accesses the system THEN the System SHALL grant access only to tenant management and platform-level settings
2. WHEN a Stüdyo Yöneticisi accesses the system THEN the System SHALL grant access to all randevular, vardiyalar, and tanımlar within their tenant
3. WHEN an Eğitmen accesses the system THEN the System SHALL display only randevular and vardiyalar assigned to that eğitmen
4. WHEN a Müşteri accesses the system THEN the System SHALL display only randevular and paket information for that müşteri
5. WHEN a user attempts to access resources outside their role permissions THEN the System SHALL deny access and return an authorization error

### Requirement 19: Prim Raporlama

**User Story:** Stüdyo Yöneticisi olarak, eğitmenlerin prim raporlarını görüntüleyebilmek istiyorum, böylece ödeme süreçlerini yönetebileyim.

#### Acceptance Criteria

1. WHEN a Stüdyo Yöneticisi requests a prim report THEN the System SHALL display eğitmen-based prim summaries with ders detayları
2. WHEN displaying prim reports THEN the System SHALL show ders tarihi, ders tipi, paket bilgisi, hesaplanan prim tutarı, and ödeme durumu
3. WHEN generating monthly prim reports THEN the System SHALL aggregate all completed dersler for each eğitmen
4. WHEN a prim is marked as paid THEN the System SHALL update the ödeme durumu and record the payment date

### Requirement 20: Müşteri Seviye Yönetimi

**User Story:** Stüdyo Yöneticisi olarak, müşterilere seviye atayabilmek istiyorum, böylece eğitim içeriğini ve eğitmen atamasını optimize edebileyim.

#### Acceptance Criteria

1. WHEN a müşteri is created THEN the System SHALL require a seviye assignment (Başlangıç, Orta, Gelişmiş)
2. WHEN a Stüdyo Yöneticisi updates a müşteri's seviye THEN the System SHALL save the change and make it available for reporting
3. WHEN displaying müşteri lists THEN the System SHALL show the seviye information for filtering and sorting
4. WHEN generating reports THEN the System SHALL include seviye-based analytics and grouping options
