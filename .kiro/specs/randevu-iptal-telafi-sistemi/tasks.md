# Implementation Plan

- [x] 1. Backend: Enhance CompensationService with validation and expiration logic





  - Implement `CanCreateCompensationCreditAsync()` method to validate max hours limit
  - Implement `CalculateExpirationDate()` method with weekly/monthly logic
  - Add validation to ensure expiration date doesn't exceed package end date
  - Update `CreateCompensationCreditAsync()` to use new validation and expiration logic
  - _Requirements: 2.5, 3.1, 3.2, 3.3, 6.1, 6.2, 6.3, 6.4_

- [ ]* 1.1 Write property test for max compensation hours enforcement
  - **Property 5: Maximum compensation hours enforcement**
  - **Validates: Requirements 3.1, 3.2, 3.3**

- [ ]* 1.2 Write property test for expiration date calculation
  - **Property 4: Compensation credit expiration calculation**
  - **Validates: Requirements 2.5, 6.2, 6.3, 6.4**

- [x] 2. Backend: Update AppointmentService cancel logic





  - Modify `CancelAppointmentAsync()` to call CompensationService after status update
  - Add validation to prevent cancelling already cancelled or completed appointments
  - Ensure cancellation creates compensation credit with proper error handling
  - Add transaction support to ensure atomicity (cancel + create credit)
  - _Requirements: 2.1, 2.2, 2.3, 2.4_

- [ ]* 2.1 Write property test for cancellation creates credit
  - **Property 2: Appointment cancellation creates compensation credit**
  - **Validates: Requirements 2.2, 2.3**

- [ ]* 2.2 Write property test for credit contains source reference
  - **Property 3: Compensation credit contains source appointment reference**
  - **Validates: Requirements 2.4**

- [x] 3. Backend: Implement compensation appointment creation with weekly limit bypass





  - Create `CreateCompensationAppointmentAsync()` method in AppointmentService
  - Modify AppointmentValidationService to accept `bypassWeeklyLimit` parameter
  - Ensure all other validations (trainer availability, room capacity, package end date) still apply
  - Mark appointment with `IsCompensation = true` and link to compensation credit
  - Call `UseCompensationCreditAsync()` after successful appointment creation
  - _Requirements: 5.1, 5.2, 5.3, 5.5_

- [ ]* 3.1 Write property test for weekly limit bypass
  - **Property 8: Compensation appointment bypasses weekly limit**
  - **Validates: Requirements 5.1, 5.3**

- [ ]* 3.2 Write property test for compensation appointment flagging
  - **Property 9: Compensation appointment flagging**
  - **Validates: Requirements 5.2**

- [ ]* 3.3 Write property test for credit usage marking
  - **Property 7: Credit usage marks as used and links appointment**
  - **Validates: Requirements 4.4, 5.5**

- [x] 4. Backend: Add API endpoints for cancellation and compensation




  - Add `POST /api/appointment/{id}/cancel` endpoint in AppointmentController
  - Add `POST /api/appointment/compensation` endpoint in AppointmentController
  - Add `GET /api/compensation/customer/{customerId}` endpoint for active credits
  - Implement proper authorization (Admin only) using TenantAuthorize attribute
  - Add error handling and return appropriate HTTP status codes with Turkish messages
  - _Requirements: 1.1, 2.1, 4.1_

- [x] 5. Backend: Add system parameters for compensation settings





  - Add `MaxCompensationHours` property to TenantSettings (default: 10 hours)
  - Add `CompensationExpirationType` property to TenantSettings (default: "Monthly")
  - Update tenant configuration to include these settings
  - Ensure settings are cached for performance
  - _Requirements: 3.2, 6.1_

- [x] 6. Frontend: Add cancel button to CalendarCellDetailsModal





  - Add "İptal Et" button to each appointment card in the modal
  - Show button only for appointments with status "Scheduled"
  - Disable or hide button for cancelled/completed appointments
  - Add visual styling for the cancel button (red/warning color)
  - _Requirements: 1.2, 1.3, 1.4_

- [x] 7. Frontend: Implement cancel confirmation dialog




  - Create ConfirmDialog component (or use existing if available)
  - Show confirmation dialog when "İptal Et" button is clicked
  - Display appointment details in confirmation message
  - Include warning about compensation credit creation
  - Handle user confirmation/cancellation
  - _Requirements: 2.1_

- [x] 8. Frontend: Implement cancel API call and UI update





  - Call `POST /api/appointment/{id}/cancel` API endpoint
  - Show loading state during API call
  - Display success toast message with compensation credit info
  - Display error toast message on failure with Turkish error messages
  - Refresh appointment list after successful cancellation
  - Update modal to show new appointment status
  - _Requirements: 2.2, 2.3_

- [x] 9. Frontend: Create CompensationCreditsDisplay component




  - Create new component to display customer's compensation credits
  - Show list of active, used, and expired credits
  - Display credit details (created date, expiration date, source appointment, status)
  - Add visual indicators for credit status (active: green, used: blue, expired: gray)
  - Add "Randevu Oluştur" button for active credits
  - _Requirements: 4.1, 4.2, 4.3_

- [x] 10. Frontend: Integrate CompensationCreditsDisplay into CustomerPackagesView




  - Add CompensationCreditsDisplay component to customer detail page
  - Fetch compensation credits when customer is selected
  - Handle loading and error states
  - Ensure proper layout and responsive design
  - _Requirements: 4.1_

- [x] 11. Frontend: Implement compensation appointment creation flow





  - Add "Randevu Oluştur" button click handler in CompensationCreditsDisplay
  - Open AppointmentModal with pre-filled compensation credit ID
  - Modify AppointmentModal to handle compensation appointment creation
  - Call `POST /api/appointment/compensation` API endpoint
  - Show success message and refresh credits list
  - Handle errors (expired credit, no availability, etc.)
  - _Requirements: 5.1, 5.2, 5.3, 5.5_

- [x] 12. Backend: Add compensation reports and statistics





  - Add method to get cancelled appointments report with compensation credit status
  - Add method to get compensation credits grouped by status (active, used, expired)
  - Add method to calculate compensation credit statistics (total created, used, expired)
  - Create DTOs for report data
  - _Requirements: 7.1, 7.2, 7.3, 7.4_

- [ ]* 12.1 Write property test for active credits filtering
  - **Property 6: Active credits filtering**
  - **Validates: Requirements 4.1, 4.3**

- [ ]* 12.2 Write property test for cancelled appointments report
  - **Property 11: Cancelled appointments report filtering**
  - **Validates: Requirements 7.1, 7.2**

- [ ]* 12.3 Write property test for compensation credits grouping
  - **Property 12: Compensation credits report grouping**
  - **Validates: Requirements 7.3, 7.4**

- [x] 13. Frontend: Add compensation reports to Reports page





  - Add "İptal Edilen Randevular" section to Reports page
  - Add "Telafi Kredileri" section to Reports page
  - Display cancelled appointments with filters (date range, customer, trainer)
  - Display compensation credits statistics and grouped lists
  - Add export functionality for reports
  - _Requirements: 7.1, 7.2, 7.3, 7.4_

- [x] 14. Checkpoint - Ensure all tests pass





  - Ensure all tests pass, ask the user if questions arise.

- [x] 15. Backend: Add database indexes for performance




  - Add index on `CompensationCredits(CustomerId, IsUsed, ExpiresAt)`
  - Add index on `CompensationCredits(TenantId)`
  - Add index on `Appointments(Status, DateTime)` for cancellation reports
  - Test query performance with indexes
  - _Performance optimization_

- [x] 16. Frontend: Add loading states and error handling





  - Add loading spinners for all API calls
  - Implement error boundaries for component errors
  - Add retry logic for failed API calls
  - Ensure all error messages are in Turkish
  - Test error scenarios (network failure, server error, validation error)
  - _Error handling and UX improvement_

- [x] 17. Frontend: Add responsive design for mobile devices





  - Ensure CalendarCellDetailsModal is mobile-friendly
  - Ensure CompensationCreditsDisplay is mobile-friendly
  - Test on various screen sizes (mobile, tablet, desktop)
  - Adjust button sizes and spacing for touch interfaces
  - _Responsive design_

- [x] 18. Final Checkpoint - Ensure all tests pass





  - Ensure all tests pass, ask the user if questions arise.
