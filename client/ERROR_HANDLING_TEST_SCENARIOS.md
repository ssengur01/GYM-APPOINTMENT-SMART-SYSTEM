# Error Handling Test Scenarios

This document outlines the error handling test scenarios for the appointment cancellation and compensation system.

## Test Scenarios

### 1. Network Failure Tests

#### 1.1 Complete Network Disconnection
**Steps:**
1. Disconnect from network
2. Try to cancel an appointment
3. Try to create a compensation appointment
4. Try to load compensation credits

**Expected Behavior:**
- Error message: "Sunucuya bağlanılamadı. Lütfen internet bağlantınızı kontrol edin."
- Automatic retry (up to 3 times with exponential backoff)
- After retries exhausted, show error with "Tekrar Dene" button
- Loading spinner should be visible during operation
- UI should remain responsive

#### 1.2 Intermittent Network Issues
**Steps:**
1. Simulate slow/unstable network (throttle to 3G)
2. Perform various operations

**Expected Behavior:**
- Loading spinners should be visible
- Operations should complete (may take longer)
- If timeout occurs: "İstek zaman aşımına uğradı. Lütfen tekrar deneyin."

### 2. Server Error Tests

#### 2.1 500 Internal Server Error
**Steps:**
1. Trigger a server error (e.g., invalid data that causes backend exception)
2. Observe error handling

**Expected Behavior:**
- Error message: "Sunucu hatası oluştu. Lütfen daha sonra tekrar deneyin."
- Automatic retry (up to 3 times)
- Error logged to console
- UI remains stable

#### 2.2 503 Service Unavailable
**Steps:**
1. Stop backend server
2. Try to perform operations

**Expected Behavior:**
- Error message: "Servis şu anda kullanılamıyor. Lütfen daha sonra tekrar deneyin."
- Automatic retry with exponential backoff
- Clear error message to user

#### 2.3 504 Gateway Timeout
**Steps:**
1. Simulate slow backend response (>30 seconds)

**Expected Behavior:**
- Request times out after 30 seconds
- Error message: "Sunucu zaman aşımına uğradı. Lütfen tekrar deneyin."
- Automatic retry

### 3. Validation Error Tests

#### 3.1 Appointment Cancellation Validation
**Steps:**
1. Try to cancel an already cancelled appointment
2. Try to cancel a completed appointment
3. Try to cancel a non-existent appointment

**Expected Behavior:**
- "Bu randevu zaten iptal edilmiş."
- "Tamamlanmış randevu iptal edilemez."
- "Randevu bulunamadı. Sayfa yenilenecek."
- No retry attempts (validation errors are not retryable)

#### 3.2 Compensation Credit Validation
**Steps:**
1. Try to use an expired compensation credit
2. Try to use an already used credit
3. Try to create appointment when max hours exceeded

**Expected Behavior:**
- "Seçilen telafi kredisinin süresi dolmuş."
- "Bu telafi kredisi daha önce kullanılmış."
- "Maksimum telafi saati limitine ulaşıldı. Yeni telafi kredisi oluşturulamaz."

#### 3.3 Form Validation
**Steps:**
1. Try to submit appointment form with missing fields
2. Try to submit with invalid date/time

**Expected Behavior:**
- "Lütfen tüm gerekli alanları doldurun."
- Form fields highlighted
- No API call made

### 4. Authorization Error Tests

#### 4.1 Unauthorized Access
**Steps:**
1. Try to access admin-only features as customer
2. Try to cancel appointment without permission

**Expected Behavior:**
- Error message: "Bu işlem için yetkiniz bulunmamaktadır."
- HTTP 403 response
- No retry attempts

#### 4.2 Session Expiration
**Steps:**
1. Let session expire (or manually remove token)
2. Try to perform any operation

**Expected Behavior:**
- Automatic redirect to login page
- Token removed from localStorage
- Error message: "Oturumunuzun süresi doldu. Lütfen tekrar giriş yapın."

### 5. Component Error Tests

#### 5.1 Component Crash
**Steps:**
1. Trigger a JavaScript error in a component (e.g., null reference)

**Expected Behavior:**
- ErrorBoundary catches the error
- Fallback UI displayed with Turkish message
- "Bir Hata Oluştu" heading
- "Sayfayı Yenile" and "Tekrar Dene" buttons
- Error details shown in development mode
- Rest of application continues to work

#### 5.2 Nested Component Error
**Steps:**
1. Trigger error in deeply nested component

**Expected Behavior:**
- Nearest ErrorBoundary catches error
- Only affected section shows error UI
- Other parts of page remain functional

### 6. Loading State Tests

#### 6.1 Appointment Cancellation Loading
**Steps:**
1. Click "İptal Et" button
2. Observe loading state

**Expected Behavior:**
- Loading spinner overlay appears
- "Randevu iptal ediliyor..." message
- Cancel button disabled
- Modal close button disabled
- UI remains responsive after completion

#### 6.2 Compensation Credits Loading
**Steps:**
1. Select a customer
2. Observe compensation credits loading

**Expected Behavior:**
- Loading spinner with "Telafi kredileri yükleniyor..." message
- Smooth transition to content
- Error state with retry button if fails

#### 6.3 Initial Data Loading
**Steps:**
1. Open AppointmentModal
2. Observe initial data loading

**Expected Behavior:**
- Loading spinner with "Yükleniyor..." message
- All dropdowns populated after loading
- Error message with retry button if fails

### 7. Retry Logic Tests

#### 7.1 Successful Retry
**Steps:**
1. Simulate temporary network issue
2. Observe automatic retry

**Expected Behavior:**
- First attempt fails
- Automatic retry after 1 second
- Second retry after 2 seconds (exponential backoff)
- Third retry after 4 seconds
- Success message if any retry succeeds
- Console logs show retry attempts

#### 7.2 Exhausted Retries
**Steps:**
1. Simulate persistent network issue
2. Let all retries exhaust

**Expected Behavior:**
- 3 retry attempts made
- Final error message shown
- "Tekrar Dene" button available
- No infinite retry loop

### 8. Error Message Localization Tests

#### 8.1 All Error Messages in Turkish
**Steps:**
1. Trigger each type of error
2. Verify message language

**Expected Behavior:**
- All error messages displayed in Turkish
- No English error messages visible to user
- Technical details (if any) in console only

#### 8.2 Backend Error Message Pass-through
**Steps:**
1. Trigger backend validation error with Turkish message
2. Observe error display

**Expected Behavior:**
- Backend Turkish message displayed as-is
- No translation or modification
- Message clearly visible to user

## Manual Testing Checklist

- [ ] Network disconnection handled gracefully
- [ ] Server errors show appropriate messages
- [ ] Validation errors prevent invalid operations
- [ ] Authorization errors handled correctly
- [ ] Session expiration redirects to login
- [ ] Component errors caught by ErrorBoundary
- [ ] Loading spinners visible during operations
- [ ] Retry logic works with exponential backoff
- [ ] All error messages in Turkish
- [ ] Error states have retry buttons
- [ ] UI remains responsive during errors
- [ ] Console logs errors for debugging
- [ ] No infinite loops or crashes
- [ ] Error boundaries isolate failures
- [ ] Toast notifications appear for all errors

## Testing Tools

### Browser DevTools
- **Network Tab**: Throttle network, simulate offline
- **Console**: Monitor error logs and retry attempts
- **Application Tab**: Inspect localStorage for token

### Manual Network Simulation
```bash
# Disconnect network
# Or use browser DevTools -> Network -> Offline

# Throttle to 3G
# Browser DevTools -> Network -> Slow 3G
```

### Backend Simulation
```bash
# Stop backend to simulate 503
# Delay responses to simulate timeout
```

## Success Criteria

✅ All error scenarios handled gracefully
✅ No unhandled promise rejections
✅ No console errors (except logged errors)
✅ All error messages in Turkish
✅ Loading states visible for all async operations
✅ Retry logic works correctly
✅ ErrorBoundary catches component errors
✅ UI remains responsive during errors
✅ Users can recover from errors without page refresh
