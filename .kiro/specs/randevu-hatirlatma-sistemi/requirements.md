# Requirements Document

## Introduction

Bu doküman, spor salonu randevu sistemine entegre edilecek otomatik email hatırlatma özelliğinin gereksinimlerini tanımlar. Sistem, randevusu olan müşterilere randevu saatinden 24 saat önce otomatik hatırlatma maili gönderecektir. Mailler, stüdyo yöneticisinin (tenant) email hesabından gönderilecektir.

## Glossary

- **System**: Spor salonu randevu yönetim sistemi
- **Tenant**: Stüdyo yöneticisi/işletme sahibi
- **Customer**: Randevu alan müşteri
- **Appointment**: Müşteri randevusu
- **Reminder Email**: Randevu hatırlatma maili
- **Background Service**: Arka planda çalışan zamanlanmış servis
- **Email Service**: Email gönderim servisi
- **SMTP**: Email gönderimi için kullanılan protokol

## Requirements

### Requirement 1

**User Story:** Bir stüdyo yöneticisi olarak, müşterilerime randevularından 24 saat önce otomatik hatırlatma maili gönderilmesini istiyorum, böylece müşteriler randevularını unutmaz ve iptal oranları azalır.

#### Acceptance Criteria

1. WHEN bir randevu oluşturulduğunda THEN the System SHALL randevu bilgilerini email hatırlatma kuyruğuna eklemek
2. WHEN randevu saatine 24 saat kaldığında THEN the System SHALL müşteriye hatırlatma maili göndermek
3. WHEN hatırlatma maili gönderildiğinde THEN the System SHALL mailin gönderim durumunu kaydetmek
4. WHEN hatırlatma maili gönderildiğinde THEN the System SHALL stüdyo yöneticisinin email hesabını gönderici olarak kullanmak
5. WHEN bir randevu iptal edildiğinde THEN the System SHALL ilgili hatırlatma mailini kuyruktan kaldırmak

### Requirement 2

**User Story:** Bir stüdyo yöneticisi olarak, email gönderim ayarlarımı (SMTP bilgileri) yapılandırabilmek istiyorum, böylece sistemin kendi email hesabımdan mail göndermesini sağlayabilirim.

#### Acceptance Criteria

1. WHEN stüdyo yöneticisi email ayarlarını girdiğinde THEN the System SHALL SMTP sunucu bilgilerini güvenli şekilde saklamak
2. WHEN stüdyo yöneticisi email ayarlarını girdiğinde THEN the System SHALL email ve şifre bilgilerini şifreleyerek saklamak
3. WHEN stüdyo yöneticisi email ayarlarını test etmek istediğinde THEN the System SHALL test maili göndererek bağlantıyı doğrulamak
4. WHEN email ayarları eksik veya hatalı olduğunda THEN the System SHALL hatırlatma maillerini göndermeyi denemeden hata kaydı oluşturmak

### Requirement 3

**User Story:** Bir müşteri olarak, randevumdan 24 saat önce hatırlatma maili almak istiyorum, böylece randevumu unutmam ve gerekirse önceden planlama yapabilirim.

#### Acceptance Criteria

1. WHEN hatırlatma maili gönderildiğinde THEN the System SHALL mailin içeriğinde randevu tarih ve saatini göstermek
2. WHEN hatırlatma maili gönderildiğinde THEN the System SHALL mailin içeriğinde eğitmen adını göstermek
3. WHEN hatırlatma maili gönderildiğinde THEN the System SHALL mailin içeriğinde salon/oda bilgisini göstermek
4. WHEN hatırlatma maili gönderildiğinde THEN the System SHALL mailin içeriğinde stüdyo iletişim bilgilerini göstermek
5. WHEN hatırlatma maili gönderildiğinde THEN the System SHALL mailin konusunu açıklayıcı şekilde belirlemek

### Requirement 4

**User Story:** Bir sistem yöneticisi olarak, email gönderim işlemlerinin arka planda otomatik çalışmasını istiyorum, böylece sistem performansı etkilenmez ve hatırlatmalar zamanında gönderilir.

#### Acceptance Criteria

1. WHEN sistem başlatıldığında THEN the System SHALL arka plan email servisini otomatik olarak başlatmak
2. WHILE arka plan servisi çalışırken THEN the System SHALL her 5 dakikada bir gönderilmesi gereken mailleri kontrol etmek
3. WHEN email gönderimi başarısız olduğunda THEN the System SHALL en fazla 3 kez yeniden deneme yapmak
4. WHEN email gönderimi kalıcı olarak başarısız olduğunda THEN the System SHALL hata kaydı oluşturmak ve yöneticiyi bilgilendirmek
5. WHEN arka plan servisi çalışırken THEN the System SHALL sistem kaynaklarını verimli kullanmak

### Requirement 5

**User Story:** Bir stüdyo yöneticisi olarak, gönderilen hatırlatma maillerinin geçmişini görmek istiyorum, böylece hangi müşterilere mail gönderildiğini takip edebilirim.

#### Acceptance Criteria

1. WHEN bir hatırlatma maili gönderildiğinde THEN the System SHALL gönderim kaydını veritabanında saklamak
2. WHEN stüdyo yöneticisi email geçmişini görüntülediğinde THEN the System SHALL gönderilen maillerin listesini göstermek
3. WHEN email geçmişi görüntülendiğinde THEN the System SHALL her mail için müşteri adı, randevu tarihi ve gönderim durumunu göstermek
4. WHEN email geçmişi görüntülendiğinde THEN the System SHALL başarısız gönderim denemelerini ayrı olarak işaretlemek

### Requirement 6

**User Story:** Bir stüdyo yöneticisi olarak, hatırlatma maili şablonunu özelleştirebilmek istiyorum, böylece maillerim stüdyomun kimliğini yansıtır.

#### Acceptance Criteria

1. WHEN stüdyo yöneticisi mail şablonunu düzenlediğinde THEN the System SHALL özel mesaj metnini saklamak
2. WHEN mail şablonu düzenlendiğinde THEN the System SHALL randevu bilgileri için yer tutucuları (placeholder) desteklemek
3. WHEN hatırlatma maili oluşturulduğunda THEN the System SHALL şablondaki yer tutucuları gerçek randevu bilgileriyle değiştirmek
4. WHERE stüdyo yöneticisi özel şablon tanımlamadıysa THEN the System SHALL varsayılan mail şablonunu kullanmak
