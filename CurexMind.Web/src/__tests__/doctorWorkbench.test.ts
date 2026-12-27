import { beforeEach, describe, expect, it } from 'vitest';
import { LiveQueueSignalRClient } from '@/api/signalrClient';
import { useEncounterStore } from '@/store/encounterStore';
import { useQueueStore } from '@/store/queueStore';
import {
  formatTicketCode,
  normalizeQueueStatus,
  type DoctorQueueSummaryResponse,
  type PatientQueueResponse,
} from '@/types/doctorWorkflow';

function makeQueueItem(overrides: Partial<PatientQueueResponse> = {}): PatientQueueResponse {
  return {
    id: 'q-1',
    patientId: 'p-1',
    patientName: 'سارة محمود حسن',
    medicalRecordNumber: 'PAT-4821',
    doctorId: 'd-1',
    doctorName: 'د. أحمد منصور',
    clinicId: 'c-1',
    clinicName: 'عيادة أمراض الباطنة',
    queueNumber: 14,
    status: 'Waiting',
    queueDate: '2026-12-26T00:00:00Z',
    checkInTime: '2026-12-26T09:00:00Z',
    ...overrides,
  };
}

describe('Doctor Workbench & Queue Store (TASK-101, TASK-110)', () => {
  beforeEach(() => {
    useQueueStore.getState().reset();
    localStorage.clear();
  });

  it('formats ticket codes and normalizes numeric/string queue statuses', () => {
    expect(formatTicketCode(14)).toBe('A-014');
    expect(formatTicketCode(5, 'B')).toBe('B-005');
    expect(normalizeQueueStatus(0)).toBe('Waiting');
    expect(normalizeQueueStatus(1)).toBe('Called');
    expect(normalizeQueueStatus(2)).toBe('InConsultation');
    expect(normalizeQueueStatus(3)).toBe('Completed');
    expect(normalizeQueueStatus(4)).toBe('NoShow');
    expect(normalizeQueueStatus('InConsultation')).toBe('InConsultation');
  });

  it('recomputes doctor summary counts when queue item status updates', () => {
    const q1 = makeQueueItem({ id: 'q-1', queueNumber: 14, status: 'Waiting' });
    const q2 = makeQueueItem({ id: 'q-2', queueNumber: 15, status: 'Waiting', patientId: 'p-2' });

    const summary: DoctorQueueSummaryResponse = {
      doctorId: 'd-1',
      doctorName: 'د. أحمد منصور',
      date: '2026-12-26',
      totalWaiting: 2,
      totalInConsultation: 0,
      totalCompleted: 0,
      totalNoShow: 0,
      currentPatient: null,
      queue: [q1, q2],
    };

    useQueueStore.getState().setDoctorSummary(summary);
    useQueueStore.getState().upsertQueueItem({ ...q1, status: 'InConsultation' });

    const next = useQueueStore.getState().doctorSummary;
    expect(next?.totalWaiting).toBe(1);
    expect(next?.totalInConsultation).toBe(1);
    expect(next?.currentPatient?.id).toBe('q-1');

    useQueueStore.getState().applyQueueStateChange({
      eventType: 'ConsultationCompleted',
      queueId: 'q-1',
      doctorId: 'd-1',
      clinicId: 'c-1',
      queueNumber: 14,
      status: 'Completed',
      timestamp: '2026-12-26T09:40:00Z',
    });

    const completed = useQueueStore.getState().doctorSummary;
    expect(completed?.totalCompleted).toBe(1);
    expect(completed?.totalInConsultation).toBe(0);
  });

  it('records PatientCalled broadcast and toggles callFlashActive for Live TV Display', () => {
    useQueueStore.getState().recordPatientCalled({
      queueId: 'q-1',
      queueNumber: 14,
      patientName: 'سارة محمود حسن',
      medicalRecordNumber: 'PAT-4821',
      doctorId: 'd-1',
      doctorName: 'د. أحمد منصور',
      clinicId: 'c-1',
      clinicName: 'عيادة الباطنة',
      roomNumber: '03',
      calledAt: '2026-12-26T09:30:00Z',
      chimeAudioAlert: 'ding-dong-call',
    });

    expect(useQueueStore.getState().callFlashActive).toBe(true);
    expect(useQueueStore.getState().lastCalledBroadcast?.queueNumber).toBe(14);

    useQueueStore.getState().clearCallFlash();
    expect(useQueueStore.getState().callFlashActive).toBe(false);
  });

  it('persists encounter SOAP drafts and pre-visit triage handoff in encounterStore', () => {
    useEncounterStore.getState().saveDraft({
      encounterId: 'enc-101',
      chiefComplaint: 'صداع نصفي متكرر',
      primaryDiagnosisCode: 'G43.9',
      primaryDiagnosisName: 'صداع نصفي',
      soapNote: {
        subjective: 'ألم بالجهة اليمنى',
        objective: 'BP 138/88',
        assessment: 'Migraine',
        plan: 'Sumatriptan 50mg',
      },
      followUpInstructions: 'المتابعة بعد أسبوعين',
      updatedAt: '09:35',
    });

    useEncounterStore.getState().saveTriageRecord({
      queueId: 'q-1',
      patientId: 'p-1',
      patientName: 'سارة محمود حسن',
      queueNumber: 14,
      systolicBp: 138,
      diastolicBp: 88,
      heartRate: 84,
      temperatureC: 37.1,
      spO2: 98,
      weightKg: 68,
      heightCm: 165,
      bmi: 25.0,
      esiLevel: 4,
      allergies: ['Penicillin', 'Sulfa'],
      chiefComplaint: 'صداع نصفي متكرر',
      recordedAt: '2026-12-26T09:15:00Z',
      recordedBy: 'أ. ندى سمير',
      readyForDoctor: true,
    });

    const triage = useEncounterStore.getState().getTriageForPatient('p-1');
    expect(triage?.allergies).toEqual(['Penicillin', 'Sulfa']);
    expect(triage?.readyForDoctor).toBe(true);
    expect(useEncounterStore.getState().drafts['enc-101']?.primaryDiagnosisCode).toBe('G43.9');

    useEncounterStore.getState().clearDraft('enc-101');
    expect(useEncounterStore.getState().drafts['enc-101']).toBeUndefined();
  });

  it('initializes LiveQueueSignalRClient cleanly in disconnected state', () => {
    const client = new LiveQueueSignalRClient('/hubs/live-queue');
    expect(client.getState()).toBe('disconnected');
    client.disconnect();
    expect(client.getState()).toBe('disconnected');
  });
});
