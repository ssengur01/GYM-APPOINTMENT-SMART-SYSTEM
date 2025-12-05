/**
 * Shared types for Compensation Credit system
 * Matches backend CompensationCreditDto
 */

/**
 * CompensationCredit interface matching backend CompensationCreditDto
 * Requirements 4.2: Display credit details (created date, expiration date, source appointment, status)
 */
export interface CompensationCredit {
  id: number;
  customerId: number;
  customerName: string;
  missedAppointmentId: number;
  missedAppointmentDate: string;
  missedAppointmentTrainer: string;
  missedAppointmentRoom: string;
  durationMinutes: number;
  createdAt: string;
  expiresAt: string;
  isUsed: boolean;
  usedInAppointmentId?: number;
  usedAt?: string;
  isExpired: boolean;
  isActive: boolean;
}
