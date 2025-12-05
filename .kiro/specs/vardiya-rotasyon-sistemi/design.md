# Design Document

## Overview

Vardiya rotasyon sistemi, eğitmenlere aylık bazda otomatik vardiya ataması yapan bir özelliktir. Sistem, admin tarafından belirlenen bir başlangıç vardiyasından başlayarak, haftalık olarak vardiyaları döngüsel şekilde değiştirir. Bu sayede eğitmenler farklı vardiyalarda adil bir şekilde çalışabilir ve manuel planlama yükü azalır.

Mevcut sistemde `ShiftRotationService` zaten var ancak rotasyon mantığı implement edilmemiş durumda. Bu tasarım, rotasyon algoritmasını ve ilgili DTO güncellemelerini içerir.

## Architecture

### Katman Yapısı

```
┌─────────────────────────────────────────────┐
│   API Layer                                 │
│   - ShiftController                         │
│   - AssignMonthlyShiftsDto (Updated)       │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│   Application Layer                         │
│   - IShiftAssignmentService                 │
│   - IShiftRotationService                   │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│   Infrastructure Layer                      │
│   - ShiftAssignmentService                  │
│   - ShiftRotationService (Updated)          │
│   - IShiftRepository                        │
│   - IHolidayRepository                      │
└─────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────┐
│   Domain Layer                              │
│   - ShiftAssignment                         │
│   - ShiftDefinition                         │
│   - Holiday                                 │
└─────────────────────────────────────────────┘
```

### Akış Diyagramı

```mermaid
sequenceDiagram
    participant Admin
    participant Controller
    participant AssignmentService
    participant RotationService
    participant ShiftRepo
    participant HolidayRepo
    participant DB

    Admin->>Controller: POST /api/shift/assign-monthly
    Controller->>AssignmentService: AssignMonthlyShiftsAsync(dto)
    
    alt UseRotation = true
        AssignmentService->>RotationService: GenerateMonthlyRotationAsync()
        RotationService->>ShiftRepo: GetAllShiftDefinitionsAsync()
        ShiftRepo->>DB: Query shifts by tenant
        DB-->>ShiftRepo: Shift definitions
        ShiftRepo-->>RotationService: List<ShiftDefinition>
        
        RotationService->>HolidayRepo: GetHolidaysForMonthAsync()
        HolidayRepo->>DB: Query holidays
        DB-->>HolidayRepo: Holidays
        HolidayRepo-->>RotationService: List<Holiday>
        
        RotationService->>RotationService: Calculate weekly rotation
        RotationService->>ShiftRepo: DeleteExistingAssignments()
        ShiftRepo->>DB: Delete old assignments
        
        RotationService->>ShiftRepo: BulkInsertAssignments()
        ShiftRepo->>DB: Insert new assignments
        DB-->>ShiftRepo: Success
        ShiftRepo-->>RotationService: Assignments
        RotationService-->>AssignmentService: List<ShiftAssignment>
    else UseRotation = false
        AssignmentService->>RotationService: GenerateMonthlyRotationAsync()
        Note over RotationService: Use existing logic (no rotation)
    end
    
    AssignmentService-->>Controller: List<ShiftAssignmentDto>
    Controller-->>Admin: 200 OK with assignments
```

## Components and Interfaces

### 1. AssignMonthlyShiftsDto (Updated)

```csharp
public class AssignMonthlyShiftsDto
{
    public int TrainerId { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public bool UseRotation { get; set; }
    public int? StartingShiftId { get; set; }
}
```

**Alanlar:**
- `TrainerId`: Vardiya atanacak eğitmenin ID'si
- `Year`: Atama yapılacak yıl
- `Month`: Atama yapılacak ay (1-12)
- `UseRotation`: Otomatik rotasyon kullanılıp kullanılmayacağı
- `StartingShiftId`: Rotasyon başlangıç vardiyası (UseRotation=true ise zorunlu)

### 2. IShiftRotationService (Updated)

```csharp
public interface IShiftRotationService
{
    Task<IEnumerable<ShiftAssignment>> GenerateMonthlyRotationAsync(
        int trainerId, 
        int year, 
        int month, 
        bool useRotation = false, 
        int? startingShiftId = null);
}
```

### 3. ShiftRotationService (Implementation)

**Sorumluluklar:**
- Aylık vardiya ataması oluşturma
- Haftalık rotasyon mantığını uygulama
- Tatil günlerini filtreleme
- Mevcut atamaları temizleme
- Yeni atamaları veritabanına kaydetme

**Ana Metodlar:**

```csharp
public class ShiftRotationService : IShiftRotationService
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IHolidayRepository _holidayRepository;
    private readonly ITrainerRepository _trainerRepository;

    // Ana rotasyon metodu
    public async Task<IEnumerable<ShiftAssignment>> GenerateMonthlyRotationAsync(
        int trainerId, int year, int month, bool useRotation, int? startingShiftId);

    // Yardımcı metodlar
    private async Task<List<ShiftDefinition>> GetShiftDefinitionsAsync(int tenantId);
    private async Task<HashSet<DateTime>> GetHolidaysAndSundaysAsync(int tenantId, int year, int month);
    private int GetWeekOfMonth(DateTime date);
    private ShiftDefinition GetShiftForWeek(List<ShiftDefinition> shifts, int startingIndex, int weekNumber);
    private async Task DeleteExistingAssignmentsAsync(int trainerId, int year, int month);
}
```

## Data Models

### ShiftAssignment Entity

```csharp
public class ShiftAssignment : BaseEntity
{
    public int TenantId { get; set; }
    public int TrainerId { get; set; }
    public int ShiftDefinitionId { get; set; }
    public DateTime Date { get; set; }
    public bool IsHoliday { get; set; }
    public bool IsOvertimeWork { get; set; }
    
    // Navigation properties
    public Trainer Trainer { get; set; }
    public ShiftDefinition ShiftDefinition { get; set; }
}
```

### ShiftDefinition Entity

```csharp
public class ShiftDefinition : BaseEntity
{
    public int TenantId { get; set; }
    public string Name { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    
    // Navigation properties
    public ICollection<ShiftAssignment> ShiftAssignments { get; set; }
}
```

### Holiday Entity

```csharp
public class Holiday : BaseEntity
{
    public int TenantId { get; set; }
    public string Name { get; set; }
    public DateTime Date { get; set; }
    public bool IsRecurring { get; set; }
}
```

## Correctness Properties

*A property is a characteristic or behavior that should hold true across all valid executions of a system-essentially, a formal statement about what the system should do. Properties serve as the bridge between human-readable specifications and machine-verifiable correctness guarantees.*

### Property Reflection

Prework analizinde birçok testable property tespit edildi. Ancak bazıları birleştirilebilir:

**Birleştirilebilir Propertyler:**
- 3.1, 3.2, 3.3 → Tatil ve Pazar günlerinde atama yapılmaması (tek property)
- 6.2, 6.3 → DTO yapısı kontrolü (tek property)
- 2.2, 7.5 → Hafta değişiminde rotasyon (tek property)
- 9.2, 9.5 → Vardiya sıralaması (tek property)

**Redundant Propertyler:**
- 2.4 → 2.1 ve 2.2 zaten her hafta farklı vardiya kullanımını garanti ediyor
- 4.1 → 4.2 zaten mevcut atamaların kontrolünü ve güncellenmesini içeriyor

### Core Properties

Property 1: Rotasyon ilk hafta başlangıç vardiyası ile başlar
*For any* eğitmen, ay, yıl ve başlangıç vardiyası, rotasyon aktif edildiğinde ilk haftanın tüm çalışma günlerine başlangıç vardiyası atanmalıdır
**Validates: Requirements 2.1**

Property 2: Haftalık rotasyon döngüsel olarak ilerler
*For any* vardiya tanımları listesi ve hafta sayısı, her hafta bir sonraki vardiya tanımı kullanılmalı ve son vardiyadan sonra ilk vardiyaya dönülmelidir
**Validates: Requirements 2.2, 2.3, 7.5**

Property 3: Tatil ve Pazar günlerine vardiya atanmaz
*For any* ay ve tatil günleri seti, sistem tatil günlerine ve Pazar günlerine vardiya ataması yapmamalıdır
**Validates: Requirements 3.1, 3.2, 3.3**

Property 4: Tatil günleri rotasyonu etkilemez
*For any* hafta içindeki tatil günleri, tatil günleri atlanırken haftalık rotasyon sayacı değişmemeli ve aynı hafta içindeki diğer günlere aynı vardiya atanmalıdır
**Validates: Requirements 3.4, 3.5**

Property 5: Mevcut atamalar güncellenir
*For any* eğitmen ve ay, yeni atama yapılırken o eğitmen için o aydaki mevcut tüm atamalar silinmeli ve sadece o eğitmenin atamaları etkilenmelidir
**Validates: Requirements 4.2, 4.3, 4.4**

Property 6: Zorunlu alanlar validasyonu
*For any* atama isteği, TrainerId, Year, Month alanları eksikse veya UseRotation=true iken StartingShiftId eksikse sistem hata fırlatmalıdır
**Validates: Requirements 5.1, 5.3, 1.5**

Property 7: Atama sonuçları tam ve sıralı döner
*For any* başarılı atama, dönen liste tüm oluşturulan atamaları içermeli, her atama için Id, TrainerId, ShiftDefinitionId, Date, ShiftName, StartTime, EndTime bilgileri dolu olmalı ve liste tarih sırasına göre sıralanmış olmalıdır
**Validates: Requirements 6.1, 6.2, 6.3, 6.4**

Property 8: Hafta numarası Pazartesi bazlı hesaplanır
*For any* tarih, hafta numarası hesaplanırken Pazartesi haftanın ilk günü olarak kabul edilmeli ve her ay kendi içinde değerlendirilmelidir
**Validates: Requirements 7.1, 7.2, 7.3, 7.4**

Property 9: Geçersiz referanslar hata fırlatır
*For any* atama isteği, eğitmen bulunamazsa, başlangıç vardiyası bulunamazsa veya tenant bilgisi eksikse sistem anlamlı Türkçe hata mesajı fırlatmalıdır
**Validates: Requirements 8.3, 8.4, 8.5**

Property 10: Vardiya tanımları tenant bazlı ve sıralı gelir
*For any* tenant, vardiya tanımları alınırken sadece o tenant'a ait vardiyalar Id sırasına göre sıralanmış olarak gelmeli ve her vardiya için Name, StartTime, EndTime bilgileri dolu olmalıdır
**Validates: Requirements 9.1, 9.2, 9.4, 9.5**



## Error Handling

### Validation Errors

**DTO Validation:**
- `TrainerId` boş veya sıfır ise: "Eğitmen ID gereklidir"
- `Year` geçersiz ise: "Geçerli bir yıl giriniz"
- `Month` 1-12 aralığında değilse: "Ay 1-12 arasında olmalıdır"
- `UseRotation=true` ve `StartingShiftId=null` ise: "Rotasyon için başlangıç vardiyası seçilmelidir"

**Business Logic Errors:**
- Eğitmen bulunamadı: "Belirtilen eğitmen bulunamadı"
- Başlangıç vardiyası bulunamadı: "Belirtilen vardiya tanımı bulunamadı"
- Tenant bilgisi eksik: "Tenant bilgisi gereklidir"
- Vardiya tanımı yok: "Bu tenant için vardiya tanımı bulunmamaktadır"

### Database Errors

**Transaction Management:**
- Tüm atama işlemleri transaction içinde yapılır
- Hata durumunda rollback yapılır
- Connection timeout: 30 saniye
- Retry policy: 3 deneme

**Error Logging:**
- Tüm hatalar loglama sistemine kaydedilir
- Hata detayları: TrainerId, Year, Month, Exception message
- Log level: Error

## Rotation Algorithm

### Hafta Hesaplama

```csharp
private int GetWeekOfMonth(DateTime date)
{
    // Ayın ilk Pazartesi gününü bul
    var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
    var firstMonday = firstDayOfMonth;
    
    while (firstMonday.DayOfWeek != DayOfWeek.Monday)
    {
        firstMonday = firstMonday.AddDays(1);
    }
    
    // Tarih ile ilk Pazartesi arasındaki gün farkını hesapla
    var daysSinceFirstMonday = (date - firstMonday).Days;
    
    // Hafta numarasını hesapla (0-indexed)
    return daysSinceFirstMonday / 7;
}
```

### Rotasyon Mantığı

```csharp
private ShiftDefinition GetShiftForWeek(
    List<ShiftDefinition> shifts, 
    int startingIndex, 
    int weekNumber)
{
    // Döngüsel rotasyon: (başlangıç + hafta) % toplam vardiya sayısı
    var shiftIndex = (startingIndex + weekNumber) % shifts.Count;
    return shifts[shiftIndex];
}
```

### Ana Algoritma Akışı

```
1. Eğitmen ve tenant bilgisini doğrula
2. Vardiya tanımlarını al (Id sırasına göre)
3. Başlangıç vardiyasının index'ini bul
4. Tatil günlerini ve Pazar günlerini al
5. Mevcut atamaları sil (aynı eğitmen, aynı ay)
6. Ayın her günü için:
   a. Pazar mı? → Atla
   b. Tatil günü mü? → Atla
   c. Hangi hafta? → Hesapla
   d. O hafta için vardiya → Rotasyon ile belirle
   e. Atama oluştur
7. Tüm atamaları veritabanına kaydet
8. Atamaları tarih sırasına göre sırala ve döndür
```

### Örnek Senaryo

**Girdi:**
- Eğitmen: Ahmet Yılmaz (ID: 5)
- Ay: Kasım 2024
- Vardiyalar: [Sabahçı (ID:1), Öğlenci (ID:2), Akşamcı (ID:3)]
- Başlangıç: Sabahçı (ID:1)
- Tatiller: 29 Ekim (Cumhuriyet Bayramı)

**Çıktı:**
```
Hafta 1 (1-3 Kasım):
  - 1 Kasım (Cuma): Sabahçı
  - 2 Kasım (Cumartesi): Sabahçı
  - 3 Kasım (Pazar): ATLANIR

Hafta 2 (4-10 Kasım):
  - 4 Kasım (Pazartesi): Öğlenci
  - 5 Kasım (Salı): Öğlenci
  - ...
  - 10 Kasım (Pazar): ATLANIR

Hafta 3 (11-17 Kasım):
  - 11 Kasım (Pazartesi): Akşamcı
  - ...

Hafta 4 (18-24 Kasım):
  - 18 Kasım (Pazartesi): Sabahçı (döngü başa döndü)
  - ...

Hafta 5 (25-30 Kasım):
  - 25 Kasım (Pazartesi): Öğlenci
  - 29 Kasım (Cuma): ATLANIR (tatil)
  - ...
```

## Testing Strategy

### Unit Testing

**Test Framework:** xUnit
**Mocking Framework:** Moq

**Test Kategorileri:**

1. **DTO Validation Tests**
   - Zorunlu alanların kontrolü
   - UseRotation ve StartingShiftId ilişkisi
   - Geçersiz ay/yıl değerleri

2. **Rotation Algorithm Tests**
   - Hafta hesaplama doğruluğu
   - Döngüsel rotasyon mantığı
   - Başlangıç vardiyası seçimi

3. **Holiday Filtering Tests**
   - Tatil günlerinin atlanması
   - Pazar günlerinin atlanması
   - Tatil günlerinin rotasyonu etkilememesi

4. **Data Isolation Tests**
   - Tenant bazlı veri filtreleme
   - Eğitmen bazlı atama izolasyonu
   - Mevcut atamaların güncellenmesi

### Property-Based Testing

**Test Framework:** FsCheck (C# için)
**Minimum Iterations:** 100

**Property Test Kategorileri:**

1. **Rotasyon Tutarlılığı**
   - Her hafta farklı vardiya
   - Döngüsel ilerleme
   - Başlangıç vardiyası doğruluğu

2. **Tatil Filtreleme**
   - Tatil günlerinde atama yok
   - Pazar günlerinde atama yok
   - Rotasyon sayacı korunumu

3. **Veri Bütünlüğü**
   - Tüm atamalar dolu alanlar içerir
   - Tarih sıralaması korunur
   - Tenant izolasyonu sağlanır

4. **Hata Yönetimi**
   - Geçersiz girdi hata fırlatır
   - Hata mesajları Türkçe
   - Transaction rollback çalışır

### Integration Testing

**Test Veritabanı:** In-Memory SQL Server

**Test Senaryoları:**

1. **End-to-End Atama**
   - Gerçek veritabanı ile tam akış
   - Mevcut atamaların silinmesi
   - Yeni atamaların kaydedilmesi

2. **Concurrent Operations**
   - Aynı anda birden fazla atama
   - Transaction izolasyonu
   - Deadlock kontrolü

3. **Performance Tests**
   - 1 aylık atama süresi < 2 saniye
   - 100 eğitmen için toplu atama < 30 saniye
   - Veritabanı connection pool yönetimi

## Performance Considerations

### Database Optimization

**Indexing:**
```sql
CREATE INDEX IX_ShiftAssignment_TrainerDate 
ON ShiftAssignments(TrainerId, Date);

CREATE INDEX IX_ShiftAssignment_TenantMonth 
ON ShiftAssignments(TenantId, Date);

CREATE INDEX IX_Holiday_TenantDate 
ON Holidays(TenantId, Date);
```

**Bulk Operations:**
- Mevcut atamaları tek sorguda sil
- Yeni atamaları bulk insert ile kaydet
- Transaction scope minimize edilir

### Caching Strategy

**Vardiya Tanımları:**
- Tenant bazlı cache (1 saat)
- Memory cache kullanımı
- Cache invalidation: Vardiya tanımı değiştiğinde

**Tatil Günleri:**
- Aylık cache (24 saat)
- Distributed cache (Redis)
- Cache key: `holidays:{tenantId}:{year}:{month}`

### Scalability

**Horizontal Scaling:**
- Stateless service tasarımı
- Load balancer uyumlu
- Database connection pooling

**Vertical Scaling:**
- Async/await pattern kullanımı
- Parallel processing (birden fazla eğitmen için)
- Memory efficient data structures

## Security Considerations

### Authorization

**Tenant Isolation:**
- Her istek tenant context içerir
- Vardiya tanımları tenant bazlı filtrelenir
- Cross-tenant veri erişimi engellenir

**Role-Based Access:**
- Sadece Admin rolü vardiya ataması yapabilir
- Eğitmen kendi vardiyalarını görüntüleyebilir
- Müşteri vardiya bilgilerine erişemez

### Input Validation

**SQL Injection Prevention:**
- Parameterized queries kullanımı
- Entity Framework ORM güvenliği
- Input sanitization

**Data Validation:**
- DTO validation attributes
- Business rule validation
- Range checks (ay: 1-12, yıl: 2020-2100)

## Deployment Strategy

### Database Migration

```csharp
// Migration: AddRotationFieldsToShiftAssignment
public partial class AddRotationFieldsToShiftAssignment : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // AssignMonthlyShiftsDto için yeni alanlar eklenmeyecek
        // Çünkü DTO veritabanında saklanmıyor
        // Sadece API request/response için kullanılıyor
    }
}
```

### Configuration

**appsettings.json:**
```json
{
  "ShiftRotation": {
    "EnableRotation": true,
    "DefaultRotationEnabled": false,
    "MaxMonthsInFuture": 6,
    "CacheExpirationMinutes": 60
  }
}
```

### Rollback Plan

**Geri Alma Adımları:**
1. Yeni API endpoint'i devre dışı bırak
2. Eski atama mantığına geri dön
3. Cache'i temizle
4. Mevcut atamaları koru (silme)

## Monitoring and Logging

### Metrics

**Key Performance Indicators:**
- Atama işlem süresi (avg, p95, p99)
- Başarılı/başarısız atama oranı
- Eşzamanlı atama sayısı
- Cache hit/miss oranı

### Logging

**Log Levels:**
- **Info:** Atama başladı, tamamlandı
- **Warning:** Tatil günü atlandı, vardiya bulunamadı
- **Error:** Validation hatası, database hatası
- **Debug:** Rotasyon hesaplamaları, hafta numaraları

**Log Format:**
```json
{
  "timestamp": "2024-11-27T10:30:00Z",
  "level": "Info",
  "message": "Monthly shift assignment completed",
  "trainerId": 5,
  "year": 2024,
  "month": 11,
  "assignmentCount": 22,
  "duration": "1.2s"
}
```

## Future Enhancements

### Potential Features

1. **Özel Rotasyon Şablonları**
   - Admin özel rotasyon desenleri tanımlayabilir
   - Örn: 2 hafta sabah, 1 hafta akşam, tekrar

2. **Eğitmen Tercihleri**
   - Eğitmenler tercih ettikleri vardiyaları belirtebilir
   - Sistem tercihleri dikkate alarak atama yapar

3. **Otomatik Bildirimler**
   - Vardiya ataması yapıldığında eğitmene email/SMS
   - Vardiya değişikliği bildirimleri

4. **Vardiya Değişim Talepleri**
   - Eğitmenler aralarında vardiya değişimi yapabilir
   - Admin onayı ile değişim gerçekleşir

5. **Raporlama ve Analitik**
   - Eğitmen bazlı vardiya dağılımı raporları
   - Adalet analizi (her eğitmen eşit vardiya alıyor mu?)
   - Vardiya yoğunluk haritası
