import { apiClient } from '@/api/apiClient';
import type {
  ClinicAvailabilityOverview,
  CollectFrontDeskFeeRequest,
  FastPatientSearchResult,
  FrontDeskReceiptResponse,
  QueueTokenResponse,
  QuickWalkInPatientRequest,
  QuickWalkInResponse,
} from '@/types/doctorWorkflow';

export const assistantApi = {
  async fastSearchPatients(query: string): Promise<FastPatientSearchResult[]> {
    const { data } = await apiClient.get<FastPatientSearchResult[]>(
      '/api/receptionist/patients/fast-search',
      { params: { query } }
    );
    return data;
  },

  async quickRegisterWalkIn(request: QuickWalkInPatientRequest): Promise<QuickWalkInResponse> {
    const { data } = await apiClient.post<QuickWalkInResponse>(
      '/api/receptionist/patients/quick-register',
      request
    );
    return data;
  },

  async checkInAppointment(appointmentId: string, notes?: string): Promise<QueueTokenResponse> {
    const { data } = await apiClient.post<QueueTokenResponse>(
      `/api/receptionist/appointments/${appointmentId}/check-in`,
      { notes: notes ?? null }
    );
    return data;
  },

  async getDoctorAvailabilityDashboard(): Promise<ClinicAvailabilityOverview[]> {
    const { data } = await apiClient.get<ClinicAvailabilityOverview[]>(
      '/api/receptionist/doctors/availability-dashboard'
    );
    return data;
  },

  async collectFrontDeskFee(
    request: CollectFrontDeskFeeRequest
  ): Promise<FrontDeskReceiptResponse> {
    const { data } = await apiClient.post<FrontDeskReceiptResponse>(
      '/api/receptionist/payments/collect-fee',
      request
    );
    return data;
  },

  async markAppointmentNoShow(appointmentId: string, reason?: string): Promise<void> {
    await apiClient.post(`/api/receptionist/appointments/${appointmentId}/no-show`, null, {
      params: reason ? { reason } : undefined,
    });
  },
};
