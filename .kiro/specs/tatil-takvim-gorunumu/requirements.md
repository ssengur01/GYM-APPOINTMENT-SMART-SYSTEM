# Requirements Document

## Introduction

Bu doküman, Tatil Günleri sayfasının aylık takvim görünümüne dönüştürülmesi ve resmi tatil günlerinde randevu oluşturma özelliğinin gereksinimlerini tanımlar. Sistem, stüdyo yöneticisinin tatil günlerini görsel olarak yönetmesini ve resmi tatil günlerinde randevu oluşturabilmesini sağlayacaktır.

## Glossary

- **System**: Spor salonu randevu yönetim sistemi
- **StudioAdmin**: Stüdyo yöneticisi
- **Holiday**: Tatil günü (normal tatil - hiçbir işlem yapılamaz)
- **Official Holiday**: Resmi tatil/dini bayram (randevu verilebilir, vardiya atanamaz)
- **Calendar View**: Aylık takvim görünümü
- **Context Menu**: Sağ tık menüsü
- **Appointment**: Eğitim randevusu

## Requirements

### Requirement 1

**User Story:** Bir stüdyo yöneticisi olarak, tatil günlerini aylık takvim görünümünde görmek istiyorum, böylece tatilleri daha kolay yönetebilirim ve görsel olarak takip edebilirim.

#### Acceptance Criteria

1. WHEN stüdyo yöneticisi Tatil Günleri sayfasını açtığında THEN the System SHALL aylık takvim görünümünü göstermek
2. WHEN takvim görüntülendiğinde THEN the System SHALL mevcut ayın tüm günlerini göstermek
3. WHEN takvimde tatil günleri gösterildiğinde THEN the System SHALL normal tatil günlerini kırmızı renkte göstermek
4. WHEN takvimde resmi tatil günleri gösterildiğinde THEN the System SHALL resmi tatil günlerini turuncu/sarı renkte göstermek
5. WHEN kullanıcı ay değiştirdiğinde THEN the System SHALL seçilen ayın tatil günlerini yüklemek

### Requirement 2

**User Story:** Bir stüdyo yöneticisi olarak, takvim üzerinden sağ tık ile tatil günü eklemek istiyorum, böylece hızlı ve kolay şekilde tatil günlerini işaretleyebilirim.

#### Acceptance Criteria

1. WHEN kullanıcı takvimde bir güne sağ tıkladığında THEN the System SHALL context menu göstermek
2. WHEN context menu gösterildiğinde THEN the System SHALL "Tatil Günü Olarak İşaretle" seçeneğini göstermek
3. WHEN context menu gösterildiğinde THEN the System SHALL "Resmi Tatil Olarak İşaretle" seçeneğini göstermek
4. WHEN gün zaten tatil olarak işaretli ise THEN the System SHALL "Tatil İşaretini Kaldır" seçeneğini göstermek
5. WHEN kullanıcı bir seçenek seçtiğinde THEN the System SHALL tatil kaydını oluşturmak veya güncellemek

### Requirement 3

**User Story:** Bir stüdyo yöneticisi olarak, takvim üstünde tatil türlerine göre filtreleme yapmak istiyorum, böylece sadece istediğim tatil türlerini görebilirim.

#### Acceptance Criteria

1. WHEN takvim görüntülendiğinde THEN the System SHALL takvim üstünde filtre listesi göstermek
2. WHEN filtre listesi gösterildiğinde THEN the System SHALL "Tüm Tatiller" seçeneğini göstermek
3. WHEN filtre listesi gösterildiğinde THEN the System SHALL "Sadece Tatil Günleri" seçeneğini göstermek
4. WHEN filtre listesi gösterildiğinde THEN the System SHALL "Sadece Resmi Tatiller" seçeneğini göstermek
5. WHEN kullanıcı bir filtre seçtiğinde THEN the System SHALL takvimde sadece seçilen tatil türlerini göstermek

### Requirement 4

**User Story:** Bir stüdyo yöneticisi olarak, resmi tatil günlerinde randevu oluşturmak istiyorum, böylece müşterilerime bayram günlerinde de hizmet verebilirim.

#### Acceptance Criteria

1. WHEN kullanıcı resmi tatil gününe tıkladığında THEN the System SHALL randevu oluşturma modal'ını açmak
2. WHEN randevu oluşturma modal'ı açıldığında THEN the System SHALL seçilen tarihi otomatik doldurmak
3. WHEN kullanıcı normal tatil gününe tıkladığında THEN the System SHALL randevu oluşturma modal'ını açmamak
4. WHEN resmi tatilde randevu oluşturulduğunda THEN the System SHALL randevuyu normal şekilde kaydetmek
5. WHEN resmi tatilde randevu oluşturulduğunda THEN the System SHALL randevuyu "resmi tatil randevusu" olarak işaretlemek

### Requirement 5

**User Story:** Bir stüdyo yöneticisi olarak, takvimde bugünün tarihini vurgulanmış görmek istiyorum, böylece hangi günde olduğumu kolayca anlayabilirim.

#### Acceptance Criteria

1. WHEN takvim görüntülendiğinde THEN the System SHALL bugünün tarihini farklı bir renk veya border ile vurgulamak
2. WHEN ay değiştirildiğinde THEN the System SHALL bugünün tarihini içeren ayda vurgulamayı göstermek
3. WHEN bugünün tarihi görünür değilse THEN the System SHALL vurgulamayı göstermemek

### Requirement 6

**User Story:** Bir stüdyo yöneticisi olarak, tatil günlerinin açıklamalarını görmek istiyorum, böylece hangi tatil olduğunu anlayabilirim.

#### Acceptance Criteria

1. WHEN kullanıcı takvimde tatil gününün üzerine geldiğinde (hover) THEN the System SHALL tatil açıklamasını tooltip olarak göstermek
2. WHEN tooltip gösterildiğinde THEN the System SHALL tatil adını göstermek
3. WHEN tooltip gösterildiğinde THEN the System SHALL tatil türünü (Tatil/Resmi Tatil) göstermek
4. WHEN kullanıcı mouse'u çektiğinde THEN the System SHALL tooltip'i gizlemek

### Requirement 7

**User Story:** Bir stüdyo yöneticisi olarak, takvimde ay ve yıl değiştirmek istiyorum, böylece gelecek veya geçmiş tatilleri görebilirim.

#### Acceptance Criteria

1. WHEN takvim görüntülendiğinde THEN the System SHALL ay ve yıl seçici göstermek
2. WHEN kullanıcı önceki ay butonuna tıkladığında THEN the System SHALL bir önceki ayı göstermek
3. WHEN kullanıcı sonraki ay butonuna tıkladığında THEN the System SHALL bir sonraki ayı göstermek
4. WHEN kullanıcı bugüne dön butonuna tıkladığında THEN the System SHALL mevcut ayı göstermek
5. WHEN ay değiştirildiğinde THEN the System SHALL o ayın tatil günlerini yüklemek

### Requirement 8

**User Story:** Bir stüdyo yöneticisi olarak, resmi tatil günlerinde oluşturulan randevuların raporlarda fazla mesai olarak gösterilmesini istiyorum, böylece eğitmenlerin fazla mesai ücretlerini doğru hesaplayabilirim.

#### Acceptance Criteria

1. WHEN resmi tatilde randevu oluşturulduğunda THEN the System SHALL randevuyu "IsOfficialHolidayAppointment" olarak işaretlemek
2. WHEN prim raporları oluşturulduğunda THEN the System SHALL resmi tatil randevularını fazla mesai olarak hesaplamak
3. WHEN prim raporları görüntülendiğinde THEN the System SHALL resmi tatil çalışma günlerini ayrı göstermek
4. WHEN resmi tatil randevusu iptal edildiğinde THEN the System SHALL fazla mesai hesaplamasını güncellemek

