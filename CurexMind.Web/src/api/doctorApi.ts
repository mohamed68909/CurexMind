import { apiClient } from '@/api/apiClient';
import type {
  ApplyOrderSetResponse,
  CheckInPatientQueueRequest,
  ClinicalEncounterResponse,
  ClinicalOrderSetResponse,
  CreateClinicalEncounterRequest,
  CreateDiagnosticOrderRequest,
  CreateEncounterAddendumRequest,
  CreatePrescriptionRequest,
  DiagnosticOrderResponse,
  DoctorQueueSummaryResponse,
  EncounterAddendumResponse,
  EncounterTimelineItemResponse,
  PatientQueueResponse,
  PrescriptionResponse,
  SignOffEncounterRequest,
  UpdateClinicalEncounterRequest,
} from '@/types/doctorWorkflow';

export const doctorApi = {
  // ==================== Doctor Workbench Queue ====================
  async getDoctorDailyQueue(doctorId: string, date?: string): Promise<DoctorQueueSummaryResponse> {
    const { data } = await apiClient.get<DoctorQueueSummaryResponse>(
      `/api/doctor-workbench/doctors/${doctorId}/daily-queue`,
      { params: date ? { date } : undefined }
    );
    return data;
  },

  async getClinicDailyQueue(clinicId: string, date?: string): Promise<PatientQueueResponse[]> {
    const { data } = await apiClient.get<PatientQueueResponse[]>(
      `/api/doctor-workbench/clinics/${clinicId}/daily-queue`,
      { params: date ? { date } : undefined }
    );
    return data;
  },

  async checkInPatient(request: CheckInPatientQueueRequest): Promise<PatientQueueResponse> {
    const { data } = await apiClient.post<PatientQueueResponse>(
      '/api/doctor-workbench/queue/check-in',
      request
    );
    return data;
  },

  async callPatient(queueId: string): Promise<PatientQueueResponse> {
    const { data } = await apiClient.post<PatientQueueResponse>(
      `/api/doctor-workbench/queue/${queueId}/call`
    );
    return data;
  },

  async startConsultation(queueId: string): Promise<PatientQueueResponse> {
    const { data } = await apiClient.post<PatientQueueResponse>(
      `/api/doctor-workbench/queue/${queueId}/start`
    );
    return data;
  },

  async completeConsultation(queueId: string): Promise<PatientQueueResponse> {
    const { data } = await apiClient.post<PatientQueueResponse>(
      `/api/doctor-workbench/queue/${queueId}/complete`
    );
    return data;
  },

  async markNoShow(queueId: string): Promise<PatientQueueResponse> {
    const { data } = await apiClient.post<PatientQueueResponse>(
      `/api/doctor-workbench/queue/${queueId}/no-show`
    );
    return data;
  },

  // ==================== 1-Click Clinical Order Sets ====================
  async getOrderSets(specialty?: string, doctorId?: string): Promise<ClinicalOrderSetResponse[]> {
    const { data } = await apiClient.get<ClinicalOrderSetResponse[]>(
      '/api/doctor-workbench/order-sets',
      { params: { specialty, doctorId } }
    );
    return data;
  },

  async applyOrderSet(encounterId: string, orderSetId: string): Promise<ApplyOrderSetResponse> {
    const { data } = await apiClient.post<ApplyOrderSetResponse>(
      `/api/doctor-workbench/encounters/${encounterId}/apply-order-set/${orderSetId}`
    );
    return data;
  },

  // ==================== Clinical Encounters & SOAP ====================
  async createEncounter(request: CreateClinicalEncounterRequest): Promise<ClinicalEncounterResponse> {
    const { data } = await apiClient.post<ClinicalEncounterResponse>(
      '/api/clinical-encounters',
      request
    );
    return data;
  },

  async getEncounterById(id: string): Promise<ClinicalEncounterResponse> {
    const { data } = await apiClient.get<ClinicalEncounterResponse>(
      `/api/clinical-encounters/${id}`
    );
    return data;
  },

  async updateEncounter(
    id: string,
    request: UpdateClinicalEncounterRequest
  ): Promise<ClinicalEncounterResponse> {
    const { data } = await apiClient.put<ClinicalEncounterResponse>(
      `/api/clinical-encounters/${id}`,
      request
    );
    return data;
  },

  async signOffEncounter(
    id: string,
    request: SignOffEncounterRequest = {}
  ): Promise<ClinicalEncounterResponse> {
    const { data } = await apiClient.post<ClinicalEncounterResponse>(
      `/api/clinical-encounters/${id}/sign-off`,
      request
    );
    return data;
  },

  async addAddendum(
    id: string,
    request: CreateEncounterAddendumRequest
  ): Promise<EncounterAddendumResponse> {
    const { data } = await apiClient.post<EncounterAddendumResponse>(
      `/api/clinical-encounters/${id}/addendums`,
      request
    );
    return data;
  },

  async downloadEncounterPdf(id: string): Promise<Blob> {
    const { data } = await apiClient.get<Blob>(`/api/clinical-encounters/${id}/pdf`, {
      responseType: 'blob',
    });
    return data;
  },

  // ==================== E-Prescriptions ====================
  async createPrescription(request: CreatePrescriptionRequest): Promise<PrescriptionResponse> {
    const { data } = await apiClient.post<PrescriptionResponse>('/api/prescriptions', request);
    return data;
  },

  async downloadPrescriptionPdf(id: string): Promise<Blob> {
    const { data } = await apiClient.get<Blob>(`/api/prescriptions/${id}/pdf`, {
      responseType: 'blob',
    });
    return data;
  },

  // ==================== Diagnostic Orders ====================
  async createDiagnosticOrder(
    request: CreateDiagnosticOrderRequest
  ): Promise<DiagnosticOrderResponse> {
    const { data } = await apiClient.post<DiagnosticOrderResponse>(
      '/api/diagnostic-orders',
      request
    );
    return data;
  },

  async getPatientEncounterTimeline(patientId: string): Promise<EncounterTimelineItemResponse[]> {
    const { data } = await apiClient.get<EncounterTimelineItemResponse[]>(
      `/api/patients/${patientId}/encounters/timeline`
    );
    return data;
  },
};
