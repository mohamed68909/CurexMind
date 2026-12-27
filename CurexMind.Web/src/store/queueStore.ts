import { create } from 'zustand';
import type {
  DoctorQueueSummaryResponse,
  PatientCalledBroadcastDto,
  PatientQueueResponse,
  QueueStateChangedBroadcastDto,
} from '@/types/doctorWorkflow';
import { normalizeQueueStatus } from '@/types/doctorWorkflow';
import type { SignalRConnectionState } from '@/api/signalrClient';

interface QueueStoreState {
  isHydrated: boolean;
  connectionState: SignalRConnectionState;
  doctorSummary: DoctorQueueSummaryResponse | null;
  clinicQueue: PatientQueueResponse[];
  lastCalledBroadcast: PatientCalledBroadcastDto | null;
  callFlashActive: boolean;
  selectedQueueId: string | null;
  lastUpdatedAt: string | null;

  hydrate: () => void;
  setConnectionState: (state: SignalRConnectionState) => void;
  setDoctorSummary: (summary: DoctorQueueSummaryResponse) => void;
  setClinicQueue: (queue: PatientQueueResponse[]) => void;
  upsertQueueItem: (item: PatientQueueResponse) => void;
  applyQueueStateChange: (event: QueueStateChangedBroadcastDto) => void;
  recordPatientCalled: (payload: PatientCalledBroadcastDto) => void;
  clearCallFlash: () => void;
  setSelectedQueueId: (queueId: string | null) => void;
  reset: () => void;
}

function recomputeSummaryCounts(
  summary: DoctorQueueSummaryResponse,
  updatedQueue: PatientQueueResponse[]
): DoctorQueueSummaryResponse {
  let totalWaiting = 0;
  let totalInConsultation = 0;
  let totalCompleted = 0;
  let totalNoShow = 0;
  let currentPatient: PatientQueueResponse | null = null;

  for (const item of updatedQueue) {
    const st = normalizeQueueStatus(item.status);
    if (st === 'Waiting' || st === 'Called') totalWaiting += 1;
    if (st === 'InConsultation') {
      totalInConsultation += 1;
      currentPatient = item;
    }
    if (st === 'Completed') totalCompleted += 1;
    if (st === 'NoShow') totalNoShow += 1;
  }

  if (!currentPatient) {
    currentPatient =
      updatedQueue.find((q) => normalizeQueueStatus(q.status) === 'Called') ?? null;
  }

  return {
    ...summary,
    totalWaiting,
    totalInConsultation,
    totalCompleted,
    totalNoShow,
    currentPatient,
    queue: updatedQueue,
  };
}

export const useQueueStore = create<QueueStoreState>((set) => ({
  isHydrated: false,
  connectionState: 'disconnected',
  doctorSummary: null,
  clinicQueue: [],
  lastCalledBroadcast: null,
  callFlashActive: false,
  selectedQueueId: null,
  lastUpdatedAt: null,

  hydrate: () => set({ isHydrated: true }),

  setConnectionState: (connectionState) => set({ connectionState }),

  setDoctorSummary: (doctorSummary) =>
    set((state) => ({
      doctorSummary,
      selectedQueueId:
        state.selectedQueueId ??
        doctorSummary.currentPatient?.id ??
        doctorSummary.queue[0]?.id ??
        null,
      lastUpdatedAt: new Date().toISOString(),
    })),

  setClinicQueue: (clinicQueue) =>
    set({
      clinicQueue,
      lastUpdatedAt: new Date().toISOString(),
    }),

  upsertQueueItem: (item) =>
    set((state) => {
      const nextClinicQueue = state.clinicQueue.some((q) => q.id === item.id)
        ? state.clinicQueue.map((q) => (q.id === item.id ? item : q))
        : [...state.clinicQueue, item];

      let nextSummary = state.doctorSummary;
      if (nextSummary) {
        const exists = nextSummary.queue.some((q) => q.id === item.id);
        const nextList = exists
          ? nextSummary.queue.map((q) => (q.id === item.id ? item : q))
          : [...nextSummary.queue, item];
        nextSummary = recomputeSummaryCounts(nextSummary, nextList);
      }

      return {
        clinicQueue: nextClinicQueue,
        doctorSummary: nextSummary,
        lastUpdatedAt: new Date().toISOString(),
      };
    }),

  applyQueueStateChange: (event) =>
    set((state) => {
      const normalizedStatus = normalizeQueueStatus(
        event.status as PatientQueueResponse['status']
      );
      const patchStatus = (list: PatientQueueResponse[]): PatientQueueResponse[] =>
        list.map((q) => (q.id === event.queueId ? { ...q, status: normalizedStatus } : q));

      const nextClinicQueue = patchStatus(state.clinicQueue);
      const nextSummary = state.doctorSummary
        ? recomputeSummaryCounts(state.doctorSummary, patchStatus(state.doctorSummary.queue))
        : null;

      return {
        clinicQueue: nextClinicQueue,
        doctorSummary: nextSummary,
        lastUpdatedAt: event.timestamp || new Date().toISOString(),
      };
    }),

  recordPatientCalled: (payload) =>
    set({
      lastCalledBroadcast: payload,
      callFlashActive: true,
      lastUpdatedAt: payload.calledAt || new Date().toISOString(),
    }),

  clearCallFlash: () => set({ callFlashActive: false }),

  setSelectedQueueId: (selectedQueueId) => set({ selectedQueueId }),

  reset: () =>
    set({
      doctorSummary: null,
      clinicQueue: [],
      lastCalledBroadcast: null,
      callFlashActive: false,
      selectedQueueId: null,
      lastUpdatedAt: null,
    }),
}));
