import { create } from 'zustand';
import type { PreVisitTriageRecord, SoapNoteDto } from '@/types/doctorWorkflow';

export interface EncounterDraft {
  encounterId: string;
  chiefComplaint: string;
  primaryDiagnosisCode: string;
  primaryDiagnosisName: string;
  soapNote: SoapNoteDto;
  followUpInstructions: string;
  updatedAt: string;
}

interface EncounterStoreState {
  isHydrated: boolean;
  drafts: Record<string, EncounterDraft>;
  triageRecords: Record<string, PreVisitTriageRecord>;

  hydrate: () => void;
  saveDraft: (draft: EncounterDraft) => void;
  clearDraft: (encounterId: string) => void;
  saveTriageRecord: (record: PreVisitTriageRecord) => void;
  getTriageForPatient: (patientId: string) => PreVisitTriageRecord | undefined;
}

const DRAFTS_STORAGE_KEY = 'curexmind_encounter_drafts_v1';
const TRIAGE_STORAGE_KEY = 'curexmind_triage_records_v1';

export const useEncounterStore = create<EncounterStoreState>((set, get) => ({
  isHydrated: false,
  drafts: {},
  triageRecords: {},

  hydrate: () => {
    if (typeof window === 'undefined') {
      set({ isHydrated: true });
      return;
    }
    try {
      const rawDrafts = localStorage.getItem(DRAFTS_STORAGE_KEY);
      const rawTriage = localStorage.getItem(TRIAGE_STORAGE_KEY);
      set({
        isHydrated: true,
        drafts: rawDrafts ? (JSON.parse(rawDrafts) as Record<string, EncounterDraft>) : {},
        triageRecords: rawTriage
          ? (JSON.parse(rawTriage) as Record<string, PreVisitTriageRecord>)
          : {},
      });
    } catch {
      set({ isHydrated: true });
    }
  },

  saveDraft: (draft) =>
    set((state) => {
      const nextDrafts = { ...state.drafts, [draft.encounterId]: draft };
      if (typeof window !== 'undefined') {
        try {
          localStorage.setItem(DRAFTS_STORAGE_KEY, JSON.stringify(nextDrafts));
        } catch {
          // Ignore storage quota errors
        }
      }
      return { drafts: nextDrafts };
    }),

  clearDraft: (encounterId) =>
    set((state) => {
      const nextDrafts = { ...state.drafts };
      delete nextDrafts[encounterId];
      if (typeof window !== 'undefined') {
        try {
          localStorage.setItem(DRAFTS_STORAGE_KEY, JSON.stringify(nextDrafts));
        } catch {
          // Ignore storage quota errors
        }
      }
      return { drafts: nextDrafts };
    }),

  saveTriageRecord: (record) =>
    set((state) => {
      const nextTriage = { ...state.triageRecords, [record.patientId]: record };
      if (typeof window !== 'undefined') {
        try {
          localStorage.setItem(TRIAGE_STORAGE_KEY, JSON.stringify(nextTriage));
        } catch {
          // Ignore storage quota errors
        }
      }
      return { triageRecords: nextTriage };
    }),

  getTriageForPatient: (patientId) => get().triageRecords[patientId],
}));
