import { beforeEach, describe, expect, it, vi } from 'vitest';
import { apiClient } from '@/api/apiClient';
import { assistantApi } from '@/api/assistantApi';
import { doctorApi } from '@/api/doctorApi';

vi.mock('@/api/apiClient', () => ({
  apiClient: {
    get: vi.fn(),
    post: vi.fn(),
    put: vi.fn(),
  },
}));

describe('Doctor & Assistant API Clients (TASK-116)', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('calls fastSearchPatients with query param', async () => {
    vi.mocked(apiClient.get).mockResolvedValueOnce({
      data: [{ patientId: 'p-1', fullName: 'كريم عبد الله علي' }],
    });

    const res = await assistantApi.fastSearchPatients('كريم');
    expect(apiClient.get).toHaveBeenCalledWith('/api/receptionist/patients/fast-search', {
      params: { query: 'كريم' },
    });
    expect(res).toHaveLength(1);
    expect(res[0].fullName).toBe('كريم عبد الله علي');
  });

  it('calls quickRegisterWalkIn and returns queue token', async () => {
    vi.mocked(apiClient.post).mockResolvedValueOnce({
      data: {
        patientId: 'p-2',
        medicalRecordNumber: 'MRN-2026-009',
        fullName: 'أحمد سامي',
        phoneNumber: '01225107781',
        queueToken: { tokenNumber: 'A-020', sequentialNumber: 20 },
      },
    });

    const res = await assistantApi.quickRegisterWalkIn({
      fullName: 'أحمد سامي',
      phoneNumber: '01225107781',
      gender: 0,
      dateOfBirth: '1993-05-01T00:00:00Z',
    });

    expect(apiClient.post).toHaveBeenCalledWith(
      '/api/receptionist/patients/quick-register',
      expect.objectContaining({ fullName: 'أحمد سامي' })
    );
    expect(res.queueToken?.tokenNumber).toBe('A-020');
  });

  it('calls collectFrontDeskFee with invoice and payment method', async () => {
    vi.mocked(apiClient.post).mockResolvedValueOnce({
      data: {
        paymentId: 'pay-1',
        invoiceId: 'inv-1',
        invoiceNumber: 'INV-2026-100',
        amountPaid: 350,
        paymentMethod: 'Cash',
        remainingBalance: 0,
      },
    });

    const receipt = await assistantApi.collectFrontDeskFee({
      invoiceId: 'inv-1',
      amount: 350,
      paymentMethod: 'Cash',
    });

    expect(apiClient.post).toHaveBeenCalledWith('/api/receptionist/payments/collect-fee', {
      invoiceId: 'inv-1',
      amount: 350,
      paymentMethod: 'Cash',
    });
    expect(receipt.remainingBalance).toBe(0);
  });

  it('calls Doctor Workbench queue actions on correct endpoints', async () => {
    vi.mocked(apiClient.post).mockResolvedValue({ data: { id: 'q-1', status: 'Called' } });

    await doctorApi.callPatient('q-1');
    expect(apiClient.post).toHaveBeenCalledWith('/api/doctor-workbench/queue/q-1/call');

    await doctorApi.startConsultation('q-1');
    expect(apiClient.post).toHaveBeenCalledWith('/api/doctor-workbench/queue/q-1/start');

    await doctorApi.completeConsultation('q-1');
    expect(apiClient.post).toHaveBeenCalledWith('/api/doctor-workbench/queue/q-1/complete');

    await doctorApi.markNoShow('q-1');
    expect(apiClient.post).toHaveBeenCalledWith('/api/doctor-workbench/queue/q-1/no-show');
  });
});
