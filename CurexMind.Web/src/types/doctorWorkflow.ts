// Strict TypeScript contracts aligned with CurexMind.API Contracts/DoctorWorkflow & ReceptionistWorkflow

export type QueueStatusValue =
  | 'Waiting'
  | 'Called'
  | 'InConsultation'
  | 'Completed'
  | 'NoShow'
  | 'Cancelled'
  | number;

export type EncounterStatusValue = 'InProgress' | 'SignedOff' | 'Cancelled' | number;

export type MedicationFormValue =
  | 'Tablet'
  | 'Capsule'
  | 'Syrup'
  | 'Injection'
  | 'Ointment'
  | 'Drops'
  | 'Inhaler'
  | 'Suppository'
  | 'Patch'
  | 'Other'
  | number;

export type MedicationRouteValue =
  | 'Oral'
  | 'Intravenous'
  | 'Intramuscular'
  | 'Subcutaneous'
  | 'Topical'
  | 'Inhalation'
  | 'Ophthalmic'
  | 'Otic'
  | 'Rectal'
  | 'Sublingual'
  | number;

export type DiagnosticOrderTypeValue = 'Laboratory' | 'Radiology' | 'Cardiology' | 'Pathology' | 'Other' | number;
export type DiagnosticOrderPriorityValue = 'Routine' | 'Urgent' | 'Stat' | number;
export type DiagnosticOrderStatusValue = 'Pending' | 'InProgress' | 'Completed' | 'Cancelled' | number;
export type PaymentMethodValue = 'Cash' | 'Card' | 'Insurance' | 'BankTransfer' | 'Online' | number;

export interface CheckInPatientQueueRequest {
  patientId: string;
  doctorId: string;
  clinicId: string;
  appointmentId?: string | null;
  notes?: string | null;
}

export interface PatientQueueResponse {
  id: string;
  patientId: string;
  patientName: string;
  medicalRecordNumber: string;
  doctorId: string;
  doctorName: string;
  clinicId: string;
  clinicName: string;
  appointmentId?: string | null;
  queueNumber: number;
  status: QueueStatusValue;
  queueDate: string;
  checkInTime: string;
  calledTime?: string | null;
  consultationStartTime?: string | null;
  consultationEndTime?: string | null;
  notes?: string | null;
}

export interface DoctorQueueSummaryResponse {
  doctorId: string;
  doctorName: string;
  date: string;
  totalWaiting: number;
  totalInConsultation: number;
  totalCompleted: number;
  totalNoShow: number;
  currentPatient: PatientQueueResponse | null;
  queue: PatientQueueResponse[];
}

export interface PatientCalledBroadcastDto {
  queueId: string;
  queueNumber: number;
  patientName: string;
  medicalRecordNumber: string;
  doctorId: string;
  doctorName: string;
  clinicId: string;
  clinicName: string;
  roomNumber: string;
  calledAt: string;
  chimeAudioAlert: string;
}

export interface QueueStateChangedBroadcastDto {
  eventType: 'CheckedIn' | 'Called' | 'ConsultationStarted' | 'ConsultationCompleted' | 'NoShow' | string;
  queueId: string;
  doctorId: string;
  clinicId: string;
  queueNumber: number;
  status: string;
  timestamp: string;
}

export interface SoapNoteDto {
  subjective: string;
  objective: string;
  assessment: string;
  plan: string;
}

export interface CreateClinicalEncounterRequest {
  patientId: string;
  doctorId: string;
  clinicId: string;
  appointmentId?: string | null;
  chiefComplaint: string;
  historyOfPresentIllness?: string | null;
  physicalExamination?: string | null;
  diagnosisNotes?: string | null;
  primaryDiagnosisCode?: string | null;
  primaryDiagnosisName?: string | null;
  soapNote?: SoapNoteDto | null;
  followUpDate?: string | null;
  followUpInstructions?: string | null;
}

export interface UpdateClinicalEncounterRequest {
  chiefComplaint: string;
  historyOfPresentIllness?: string | null;
  physicalExamination?: string | null;
  diagnosisNotes?: string | null;
  primaryDiagnosisCode?: string | null;
  primaryDiagnosisName?: string | null;
  soapNote?: SoapNoteDto | null;
  followUpDate?: string | null;
  followUpInstructions?: string | null;
}

export interface SignOffEncounterRequest {
  finalNotes?: string | null;
}

export interface CreateEncounterAddendumRequest {
  note: string;
}

export interface EncounterAddendumResponse {
  id: string;
  encounterId: string;
  doctorId: string;
  doctorName?: string | null;
  note: string;
  addedAt: string;
}

export interface PrescriptionItemRequest {
  medicationName: string;
  form: MedicationFormValue;
  strength: string;
  frequency: string;
  route: MedicationRouteValue;
  durationDays: number;
  quantity: number;
  instructions?: string | null;
}

export interface CreatePrescriptionRequest {
  patientId: string;
  doctorId: string;
  encounterId?: string | null;
  notes?: string | null;
  items: PrescriptionItemRequest[];
}

export interface PrescriptionItemResponse {
  id: string;
  medicationName: string;
  form: MedicationFormValue;
  strength: string;
  frequency: string;
  route: MedicationRouteValue;
  durationDays: number;
  quantity: number;
  instructions?: string | null;
  allergyWarning?: string | null;
}

export interface PrescriptionResponse {
  id: string;
  prescriptionNumber: string;
  patientId: string;
  patientName?: string | null;
  doctorId: string;
  doctorName?: string | null;
  encounterId?: string | null;
  issueDate: string;
  notes?: string | null;
  isCancelled: boolean;
  items: PrescriptionItemResponse[];
}

export interface DiagnosticOrderItemRequest {
  testCode: string;
  testName: string;
  notes?: string | null;
}

export interface CreateDiagnosticOrderRequest {
  patientId: string;
  doctorId: string;
  encounterId?: string | null;
  orderType: DiagnosticOrderTypeValue;
  priority: DiagnosticOrderPriorityValue;
  clinicalIndication: string;
  notes?: string | null;
  items: DiagnosticOrderItemRequest[];
}

export interface DiagnosticOrderItemResponse {
  id: string;
  testCode: string;
  testName: string;
  status: DiagnosticOrderStatusValue;
  resultSummary?: string | null;
  notes?: string | null;
}

export interface DiagnosticOrderResponse {
  id: string;
  orderNumber: string;
  patientId: string;
  patientName?: string | null;
  doctorId: string;
  doctorName?: string | null;
  encounterId?: string | null;
  orderType: DiagnosticOrderTypeValue;
  priority: DiagnosticOrderPriorityValue;
  status: DiagnosticOrderStatusValue;
  clinicalIndication: string;
  orderedDate: string;
  notes?: string | null;
  items: DiagnosticOrderItemResponse[];
}

export interface ClinicalEncounterResponse {
  id: string;
  patientId: string;
  patientName: string;
  medicalRecordNumber: string;
  doctorId: string;
  doctorName: string;
  clinicId: string;
  clinicName: string;
  appointmentId?: string | null;
  encounterDate: string;
  status: EncounterStatusValue;
  chiefComplaint: string;
  historyOfPresentIllness?: string | null;
  physicalExamination?: string | null;
  diagnosisNotes?: string | null;
  primaryDiagnosisCode?: string | null;
  primaryDiagnosisName?: string | null;
  soapNote?: SoapNoteDto | null;
  followUpDate?: string | null;
  followUpInstructions?: string | null;
  isSignedOff: boolean;
  signedOffAt?: string | null;
  signedOffByDoctorName?: string | null;
  addendums: EncounterAddendumResponse[];
  prescriptions: PrescriptionResponse[];
  diagnosticOrders: DiagnosticOrderResponse[];
}

export interface EncounterTimelineItemResponse {
  encounterId: string;
  encounterDate: string;
  doctorName: string;
  clinicName: string;
  chiefComplaint: string;
  primaryDiagnosisCode?: string | null;
  primaryDiagnosisName?: string | null;
  isSignedOff: boolean;
  prescriptionCount: number;
  diagnosticOrderCount: number;
}

export interface ClinicalOrderSetItemResponse {
  id: string;
  medicationName: string;
  form: MedicationFormValue;
  strength: string;
  frequency: string;
  route: MedicationRouteValue;
  durationDays: number;
  quantity: number;
  instructionsArabic?: string | null;
  instructionsEnglish?: string | null;
  clinicalNotes?: string | null;
}

export interface ClinicalOrderSetResponse {
  id: string;
  title: string;
  specialty: string;
  description?: string | null;
  diagnosisIcd10Code?: string | null;
  diagnosisName?: string | null;
  createdByDoctorId?: string | null;
  createdByDoctorName?: string | null;
  isGlobalTemplate: boolean;
  isActive: boolean;
  items: ClinicalOrderSetItemResponse[];
}

export interface ApplyOrderSetResponse {
  encounterId: string;
  orderSetId: string;
  orderSetTitle: string;
  generatedPrescriptionId: string;
  prescriptionNumber: string;
  itemsCount: number;
  appliedAt: string;
}

// ==================== Receptionist / Doctor Assistant Contracts ====================

export interface FastPatientSearchResult {
  patientId: string;
  medicalRecordNumber: string;
  fullName: string;
  phoneNumber: string;
  nationalId?: string | null;
  passportNumber?: string | null;
  gender: string | number;
  age: number;
  bloodType: string | number;
  outstandingBalance: number;
  nextAppointmentDate?: string | null;
  nextDoctorName?: string | null;
  profileImageUrl?: string | null;
  matchScore: number;
  matchType: string;
}

export interface QuickWalkInPatientRequest {
  fullName: string;
  phoneNumber: string;
  gender: number;
  dateOfBirth: string;
  nationalId?: string | null;
  passportNumber?: string | null;
  bloodType?: number;
  targetClinicId?: string | null;
  targetDoctorId?: string | null;
  reasonForVisit?: string | null;
}

export interface QueueTokenResponse {
  id: string;
  tokenNumber: string;
  sequentialNumber: number;
  patientId: string;
  patientName: string;
  medicalRecordNumber: string;
  doctorId: string;
  doctorName: string;
  clinicId: string;
  clinicName: string;
  issuedAt: string;
  estimatedWaitMinutes: number;
  barcode?: string | null;
  printableSlip: string;
}

export interface QuickWalkInResponse {
  patientId: string;
  medicalRecordNumber: string;
  fullName: string;
  phoneNumber: string;
  queueToken?: QueueTokenResponse | null;
  consultationInvoiceId?: string | null;
}

export interface CollectFrontDeskFeeRequest {
  invoiceId: string;
  amount: number;
  paymentMethod: PaymentMethodValue;
  transactionReference?: string | null;
  notes?: string | null;
}

export interface FrontDeskReceiptResponse {
  paymentId: string;
  invoiceId: string;
  invoiceNumber: string;
  patientName: string;
  medicalRecordNumber: string;
  amountPaid: number;
  paymentMethod: PaymentMethodValue;
  remainingBalance: number;
  paidAt: string;
  cashierName: string;
  printableReceipt: string;
}

export interface DoctorAvailabilityStatus {
  doctorId: string;
  doctorName: string;
  specialization: string;
  clinicId: string;
  clinicName: string;
  isOnDutyToday: boolean;
  isCurrentlyAvailable: boolean;
  shiftHours: string;
  patientsWaiting: number;
  patientsInConsultation: number;
  patientsCompleted: number;
  estimatedWaitTimeMinutes: number;
  consultationFee: number;
}

export interface ClinicAvailabilityOverview {
  clinicId: string;
  clinicName: string;
  totalDoctorsOnDuty: number;
  totalPatientsWaiting: number;
  doctors: DoctorAvailabilityStatus[];
}

// Pre-Visit Triage Vitals Handoff (Assistant -> Doctor)
export interface PreVisitTriageRecord {
  queueId: string;
  patientId: string;
  patientName: string;
  queueNumber: number;
  systolicBp: number;
  diastolicBp: number;
  heartRate: number;
  temperatureC: number;
  spO2: number;
  weightKg: number;
  heightCm: number;
  bmi: number;
  esiLevel: 1 | 2 | 3 | 4 | 5;
  allergies: string[];
  chiefComplaint: string;
  recordedAt: string;
  recordedBy: string;
  readyForDoctor: boolean;
}

export function normalizeQueueStatus(status: QueueStatusValue): 'Waiting' | 'Called' | 'InConsultation' | 'Completed' | 'NoShow' | 'Cancelled' {
  if (typeof status === 'string') {
    if (status === 'Waiting' || status === 'Called' || status === 'InConsultation' || status === 'Completed' || status === 'NoShow' || status === 'Cancelled') {
      return status;
    }
    return 'Waiting';
  }
  switch (status) {
    case 0:
      return 'Waiting';
    case 1:
      return 'Called';
    case 2:
      return 'InConsultation';
    case 3:
      return 'Completed';
    case 4:
      return 'NoShow';
    case 5:
      return 'Cancelled';
    default:
      return 'Waiting';
  }
}

export function formatTicketCode(queueNumber: number, prefix = 'A'): string {
  return `${prefix}-${String(queueNumber).padStart(3, '0')}`;
}
