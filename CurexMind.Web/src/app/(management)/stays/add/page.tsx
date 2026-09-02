'use client';

import React, { useEffect, useState, Suspense } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import Swal from 'sweetalert2';
import { apiClient } from '@/api/apiClient';
import { Bed, User, ArrowLeft, Save, Loader2 } from 'lucide-react';

interface Patient {
  patientId?: string;
  id?: string;
  fullName: string;
  phoneNumber: string;
}

interface PatientDetails {
  gender: number;
  nationalId: string;
  phoneNumber: string;
  dateOfBirth: string;
}

const HOSPITAL_STRUCTURE: Record<string, Record<string, string[]>> = {
  Cardiology: { 'Room 101': ['Bed A', 'Bed B'], 'Room 102': ['Bed A'] },
  Orthopedics: {
    'Room 201': ['Bed A', 'Bed B', 'Bed C'],
    'Room 202': ['Bed A', 'Bed B'],
  },
  'General Surgery': { 'Room 301': ['Bed A'], 'Room 302': ['Bed A', 'Bed B'] },
  ICU: { 'ICU-01': ['Bed 1'], 'ICU-02': ['Bed 2'], 'ICU-03': ['Bed 3'] },
  Pediatrics: { 'Room 401': ['Crib A', 'Crib B'], 'Room 402': ['Bed A'] },
};

function AddStayContent() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const initialPatientId = searchParams.get('patientId') || '';

  const [patients, setPatients] = useState<Patient[]>([]);
  const [selectedPatientDetails, setSelectedPatientDetails] =
    useState<PatientDetails | null>(null);

  const [loadingPatients, setLoadingPatients] = useState(true);
  const [loadingDetails, setLoadingDetails] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const [form, setForm] = useState({
    patientId: initialPatientId,
    department: '',
    roomNumber: '',
    bedNumber: '',
    stayType: '0',
    startDate: '',
    endDate: '',
    notes: '',
  });

  useEffect(() => {
    const now = new Date();
    now.setMinutes(now.getMinutes() - now.getTimezoneOffset());
    setForm((prev) => ({ ...prev, startDate: now.toISOString().slice(0, 16) }));
  }, []);

  const [availableRooms, setAvailableRooms] = useState<any[]>([]);

  useEffect(() => {
    const loadData = async () => {
      try {
        setLoadingPatients(true);
        const res = await apiClient.get('/api/Patients?page=1&pageSize=100');
        const data = res.data?.items ?? res.data?.data ?? res.data ?? [];
        setPatients(data);

        const roomRes = await apiClient.get('/api/Rooms?page=1&pageSize=100').catch(() => null);
        if (roomRes) {
          const rData = roomRes.data?.items ?? roomRes.data?.data ?? roomRes.data ?? [];
          setAvailableRooms(rData);
        }
      } catch (err) {
        console.error('Failed to load patients list:', err);
        Swal.fire({
          title: 'Error loading data',
          text: 'Failed to load patients list.',
          icon: 'error',
        });
      } finally {
        setLoadingPatients(false);
      }
    };
    loadData();
  }, []);

  useEffect(() => {
    if (!form.patientId) {
      setSelectedPatientDetails(null);
      return;
    }

    const loadPatientDetails = async () => {
      try {
        setLoadingDetails(true);
        const res = await apiClient.get(`/api/Patients/${form.patientId}`);
        setSelectedPatientDetails(res.data);
      } catch (err) {
        console.error('Failed to load patient details:', err);
        setSelectedPatientDetails(null);
      } finally {
        setLoadingDetails(false);
      }
    };
    loadPatientDetails();
  }, [form.patientId]);

  const handleDepartmentChange = (e: React.ChangeEvent<HTMLSelectElement>) => {
    const dept = e.target.value;
    setForm((prev) => ({
      ...prev,
      department: dept,
      roomNumber: '',
      bedNumber: '',
    }));
  };

  const handleRoomChange = (e: React.ChangeEvent<HTMLSelectElement>) => {
    const room = e.target.value;
    setForm((prev) => ({
      ...prev,
      roomNumber: room,
      bedNumber: '',
    }));
  };

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>
  ) => {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: value }));
  };

  const calculateDuration = () => {
    if (form.startDate && form.endDate) {
      const start = new Date(form.startDate);
      const end = new Date(form.endDate);
      if (end < start) return 'Invalid dates (End is before Start)';
      const diffTime = Math.abs(end.getTime() - start.getTime());
      const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));
      return `${diffDays} Day${diffDays > 1 ? 's' : ''}`;
    }
    return 'Auto-calculated';
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!form.patientId || !form.department || !form.roomNumber || !form.bedNumber) {
      Swal.fire('Warning', 'Please complete all required fields.', 'warning');
      return;
    }

    const start = new Date(form.startDate);
    const end = new Date(form.endDate);

    if (form.endDate && end <= start) {
      Swal.fire(
        'Invalid End Date',
        'Discharge date must be after admission date.',
        'warning'
      );
      return;
    }

    try {
      setIsSubmitting(true);
      const payload = {
        patientId: form.patientId,
        department: form.department,
        roomNumber: form.roomNumber,
        bedNumber: form.bedNumber,
        stayType: parseInt(form.stayType),
        startDate: start.toISOString(),
        endDate: form.endDate ? end.toISOString() : null,
        notes: form.notes || 'No notes',
      };

      await apiClient.post('/api/Stay', payload);

      Swal.fire({
        title: 'Success!',
        text: 'Bed allocated and stay registered successfully.',
        icon: 'success',
        confirmButtonText: 'Go to Stays',
      }).then(() => {
        router.push('/stays');
      });
    } catch (err: any) {
      console.error('Failed to create stay:', err);
      let errorMsg = 'Failed to allocate bed for patient.';
      const serverMsg = err.response?.data?.errors?.[0]?.message;
      if (serverMsg) {
        errorMsg = serverMsg;
      } else if (err.response?.data?.title) {
        errorMsg = err.response.data.title;
      }

      Swal.fire({
        title: 'Error',
        html: errorMsg,
        icon: 'error',
      });
    } finally {
      setIsSubmitting(false);
    }
  };

  const rooms = form.department
    ? Object.keys(HOSPITAL_STRUCTURE[form.department] || {})
    : [];
  const beds =
    form.department && form.roomNumber
      ? HOSPITAL_STRUCTURE[form.department][form.roomNumber] || []
      : [];

  return (
    <div className="space-y-6 text-left" dir="ltr">
      <div className="flex items-center gap-4">
        <button
          onClick={() => router.push('/stays')}
          className="p-2 bg-white dark:bg-dark-surface hover:bg-slate-50 dark:hover:bg-slate-800 border border-slate-200 dark:border-dark-border rounded-xl transition-colors text-slate-600 dark:text-slate-300 shadow-sm"
        >
          <ArrowLeft className="h-5 w-5" />
        </button>
        <div>
          <h1 className="text-2xl font-bold text-slate-900 dark:text-white font-cairo">
            Allocate Bed &amp; Stay
          </h1>
          <p className="text-xs text-slate-500 dark:text-slate-400 font-cairo">
            Register a new patient stay admission and allocate a ward bed
          </p>
        </div>
      </div>

      {loadingPatients ? (
        <div className="flex flex-col items-center justify-center min-h-[300px] gap-3 bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl">
          <Loader2 className="h-8 w-8 text-brand-600 animate-spin" />
          <p className="text-slate-500 text-xs font-semibold">Loading patient list...</p>
        </div>
      ) : (
        <form onSubmit={handleSubmit} className="space-y-6 max-w-5xl">
          <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border overflow-hidden shadow-sm">
            <div className="bg-slate-50 dark:bg-slate-900 px-6 py-4 border-b border-slate-200 dark:border-dark-border flex items-center justify-between">
              <div className="flex items-center gap-2">
                <User className="h-5 w-5 text-brand-600" />
                <h3 className="font-bold text-slate-800 dark:text-white text-sm">
                  Patient Selection
                </h3>
              </div>
              <button
                type="button"
                onClick={() => router.push('/patients/add')}
                className="text-xs font-bold text-brand-600 hover:text-brand-700 bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border px-3 py-1.5 rounded-xl transition-colors shadow-sm"
              >
                + Add New Patient
              </button>
            </div>

            <div className="p-6 space-y-5">
              <div>
                <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                  Select Patient *
                </label>
                <select
                  name="patientId"
                  value={form.patientId}
                  onChange={handleChange}
                  className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100"
                  required
                >
                  <option value="" disabled>
                    Search and select patient...
                  </option>
                  {patients.map((p) => {
                    const pId = p.patientId || p.id || '';
                    return (
                      <option key={pId} value={pId}>
                        {p.fullName} ({p.phoneNumber})
                      </option>
                    );
                  })}
                </select>
              </div>

              {selectedPatientDetails && (
                <div className="grid grid-cols-2 md:grid-cols-4 gap-4 p-4 bg-slate-50 dark:bg-slate-900 rounded-xl border border-slate-100 dark:border-dark-border text-xs">
                  <div>
                    <span className="text-slate-400 block mb-0.5">Gender</span>
                    <span className="font-bold text-slate-800 dark:text-slate-200">
                      {selectedPatientDetails.gender === 1
                        ? 'Male'
                        : selectedPatientDetails.gender === 2
                        ? 'Female'
                        : 'Not Specified'}
                    </span>
                  </div>
                  <div>
                    <span className="text-slate-400 block mb-0.5">National ID</span>
                    <span className="font-bold text-slate-800 dark:text-slate-200">
                      {selectedPatientDetails.nationalId || 'N/A'}
                    </span>
                  </div>
                  <div>
                    <span className="text-slate-400 block mb-0.5">Phone Number</span>
                    <span className="font-bold text-slate-800 dark:text-slate-200">
                      {selectedPatientDetails.phoneNumber || 'N/A'}
                    </span>
                  </div>
                  <div>
                    <span className="text-slate-400 block mb-0.5">Birthdate</span>
                    <span className="font-bold text-slate-800 dark:text-slate-200">
                      {selectedPatientDetails.dateOfBirth
                        ? new Date(selectedPatientDetails.dateOfBirth).toLocaleDateString(
                            'en-GB'
                          )
                        : 'N/A'}
                    </span>
                  </div>
                </div>
              )}

              {loadingDetails && (
                <div className="flex items-center gap-2 text-xs text-slate-500">
                  <Loader2 className="h-4 w-4 animate-spin text-brand-600" />
                  <span>Loading patient profile...</span>
                </div>
              )}
            </div>
          </div>

          <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border overflow-hidden shadow-sm">
            <div className="bg-slate-50 dark:bg-slate-900 px-6 py-4 border-b border-slate-200 dark:border-dark-border flex items-center gap-2">
              <Bed className="h-5 w-5 text-emerald-600" />
              <h3 className="font-bold text-slate-800 dark:text-white text-sm">
                Stay Details
              </h3>
            </div>

            <div className="p-6 space-y-4">
              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    Department *
                  </label>
                  <select
                    name="department"
                    value={form.department}
                    onChange={handleDepartmentChange}
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100"
                    required
                  >
                    <option value="" disabled>
                      Select department...
                    </option>
                    {Object.keys(HOSPITAL_STRUCTURE).map((d) => (
                      <option key={d} value={d}>
                        {d}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    Room Number *
                  </label>
                  <select
                    name="roomNumber"
                    value={form.roomNumber}
                    onChange={handleRoomChange}
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100 disabled:opacity-50 disabled:cursor-not-allowed"
                    disabled={!form.department}
                    required
                  >
                    <option value="" disabled>
                      {form.department ? 'Select room...' : 'Select department first'}
                    </option>
                    {rooms.map((r) => (
                      <option key={r} value={r}>
                        {r}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    Bed Number *
                  </label>
                  <select
                    name="bedNumber"
                    value={form.bedNumber}
                    onChange={handleChange}
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100 disabled:opacity-50 disabled:cursor-not-allowed"
                    disabled={!form.roomNumber}
                    required
                  >
                    <option value="" disabled>
                      {form.roomNumber ? 'Select bed...' : 'Select room first'}
                    </option>
                    {beds.map((b) => (
                      <option key={b} value={b}>
                        {b}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    Stay Type *
                  </label>
                  <select
                    name="stayType"
                    value={form.stayType}
                    onChange={handleChange}
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100"
                    required
                  >
                    <option value="0">General Admission</option>
                    <option value="1">Surgery</option>
                    <option value="2">Observation</option>
                    <option value="3">Emergency</option>
                  </select>
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    Start Date *
                  </label>
                  <input
                    type="datetime-local"
                    name="startDate"
                    value={form.startDate}
                    onChange={handleChange}
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100"
                    required
                  />
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    End Date (Expected)
                  </label>
                  <input
                    type="datetime-local"
                    name="endDate"
                    value={form.endDate}
                    onChange={handleChange}
                    className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100"
                  />
                </div>

                <div>
                  <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                    Estimated Duration
                  </label>
                  <div className="w-full px-3.5 py-2.5 bg-slate-50 dark:bg-slate-900 border border-slate-200 dark:border-dark-border rounded-xl text-sm font-semibold text-slate-600 dark:text-slate-400">
                    {calculateDuration()}
                  </div>
                </div>
              </div>

              <div className="pt-2">
                <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
                  Notes
                </label>
                <textarea
                  name="notes"
                  value={form.notes}
                  onChange={handleChange}
                  placeholder="Write stay admission description, symptoms, doctor directives or room requirements..."
                  className="w-full px-3.5 py-2.5 border border-slate-200 dark:border-dark-border rounded-xl text-sm bg-white dark:bg-slate-900 text-slate-800 dark:text-white focus:outline-none focus:ring-2 focus:ring-brand-100 h-24 resize-none"
                />
              </div>
            </div>
          </div>

          <div className="flex justify-end gap-3 pt-3">
            <button
              type="button"
              onClick={() => router.push('/stays')}
              className="px-5 py-2.5 bg-white dark:bg-dark-surface border border-slate-300 dark:border-dark-border text-slate-700 dark:text-slate-300 text-sm font-semibold rounded-xl hover:bg-slate-50 dark:hover:bg-slate-800 transition-colors shadow-sm"
            >
              Cancel
            </button>
            <button
              type="submit"
              disabled={isSubmitting}
              className="px-6 py-2.5 bg-brand-600 text-white text-sm font-bold rounded-xl hover:bg-brand-700 transition-colors shadow-md disabled:opacity-50 flex items-center gap-2"
            >
              {isSubmitting ? (
                <>
                  <Loader2 className="h-4 w-4 animate-spin" />
                  <span>Saving...</span>
                </>
              ) : (
                <>
                  <Save className="h-4 w-4" />
                  <span>Save Stay Admission</span>
                </>
              )}
            </button>
          </div>
        </form>
      )}
    </div>
  );
}

export default function AddStayPage() {
  return (
    <Suspense
      fallback={
        <div className="flex justify-center p-12">
          <Loader2 className="h-8 w-8 text-brand-600 animate-spin" />
        </div>
      }
    >
      <AddStayContent />
    </Suspense>
  );
}
