'use client';

import React, { useState } from 'react';
import Swal from 'sweetalert2';
import {
  AlertTriangle,
  FlaskConical,
  Loader2,
  Pill,
  Plus,
  Trash2,
} from 'lucide-react';
import { doctorApi } from '@/api/doctorApi';
import type {
  DiagnosticOrderItemRequest,
  DiagnosticOrderPriorityValue,
  DiagnosticOrderResponse,
  DiagnosticOrderTypeValue,
  MedicationFormValue,
  MedicationRouteValue,
  PrescriptionItemRequest,
  PrescriptionResponse,
} from '@/types/doctorWorkflow';
import { extractApiError } from '@/utils/apiError';

interface PrescriptionEditorProps {
  encounterId: string;
  patientId: string;
  doctorId: string;
  isSignedOff: boolean;
  existingPrescriptions: PrescriptionResponse[];
  existingOrders: DiagnosticOrderResponse[];
  onPrescriptionCreated: (rx: PrescriptionResponse) => void;
  onOrderCreated: (order: DiagnosticOrderResponse) => void;
  isRtl?: boolean;
}

const DEFAULT_MED_ITEM: PrescriptionItemRequest = {
  medicationName: '',
  form: 'Tablet',
  strength: '',
  frequency: '',
  route: 'Oral',
  durationDays: 7,
  quantity: 1,
  instructions: '',
};

export const PrescriptionEditor: React.FC<PrescriptionEditorProps> = ({
  encounterId,
  patientId,
  doctorId,
  isSignedOff,
  existingPrescriptions,
  existingOrders,
  onPrescriptionCreated,
  onOrderCreated,
  isRtl = true,
}) => {
  // Prescription draft state
  const [medDraft, setMedDraft] = useState<PrescriptionItemRequest>(DEFAULT_MED_ITEM);
  const [pendingMeds, setPendingMeds] = useState<PrescriptionItemRequest[]>([]);
  const [rxNotes, setRxNotes] = useState<string>('');
  const [submittingRx, setSubmittingRx] = useState<boolean>(false);
  const [rxValidationError, setRxValidationError] = useState<string | null>(null);

  // Diagnostic order draft state
  const [orderType, setOrderType] = useState<DiagnosticOrderTypeValue>('Laboratory');
  const [orderPriority, setOrderPriority] = useState<DiagnosticOrderPriorityValue>('Routine');
  const [testCode, setTestCode] = useState<string>('');
  const [testName, setTestName] = useState<string>('');
  const [clinicalIndication, setClinicalIndication] = useState<string>('');
  const [pendingTests, setPendingTests] = useState<DiagnosticOrderItemRequest[]>([]);
  const [submittingOrder, setSubmittingOrder] = useState<boolean>(false);
  const [orderValidationError, setOrderValidationError] = useState<string | null>(null);

  const handleAddMedicationRow = () => {
    if (!medDraft.medicationName.trim() || !medDraft.strength.trim() || !medDraft.frequency.trim()) {
      setRxValidationError(
        isRtl
          ? 'يرجى إدخال اسم الدواء والتركيز والتكرار قبل الإضافة.'
          : 'Please enter medication name, strength, and frequency.'
      );
      return;
    }
    setRxValidationError(null);
    setPendingMeds((prev) => [...prev, { ...medDraft }]);
    setMedDraft(DEFAULT_MED_ITEM);
  };

  const handleSubmitPrescription = async () => {
    if (pendingMeds.length === 0) {
      setRxValidationError(
        isRtl ? 'أضف دواءً واحداً على الأقل لإصدار الروشتة.' : 'Add at least one medication.'
      );
      return;
    }
    setSubmittingRx(true);
    setRxValidationError(null);
    try {
      const created = await doctorApi.createPrescription({
        patientId,
        doctorId,
        encounterId,
        notes: rxNotes.trim() || null,
        items: pendingMeds,
      });
      onPrescriptionCreated(created);
      setPendingMeds([]);
      setRxNotes('');
      await Swal.fire({
        icon: 'success',
        title: isRtl ? 'تم إصدار الروشتة الإلكترونية' : 'E-Prescription Issued',
        text: `${isRtl ? 'رقم الروشتة:' : 'Rx #'} ${created.prescriptionNumber}`,
        timer: 1800,
        showConfirmButton: false,
      });
    } catch (error: unknown) {
      await Swal.fire({
        icon: 'error',
        title: isRtl ? 'تعذر إصدار الروشتة' : 'Failed to Issue Prescription',
        text: extractApiError(error, isRtl ? 'حدث خطأ أثناء حفظ الروشتة' : 'Could not save prescription'),
      });
    } finally {
      setSubmittingRx(false);
    }
  };

  const handleAddTestRow = () => {
    if (!testCode.trim() || !testName.trim()) {
      setOrderValidationError(
        isRtl ? 'يرجى إدخال كود الفحص واسم الفحص.' : 'Please enter test code and test name.'
      );
      return;
    }
    setOrderValidationError(null);
    setPendingTests((prev) => [...prev, { testCode: testCode.trim(), testName: testName.trim() }]);
    setTestCode('');
    setTestName('');
  };

  const handleSubmitOrder = async () => {
    if (pendingTests.length === 0) {
      setOrderValidationError(
        isRtl ? 'أضف فحصاً واحداً على الأقل قبل الإرسال.' : 'Add at least one diagnostic test.'
      );
      return;
    }
    setSubmittingOrder(true);
    setOrderValidationError(null);
    try {
      const created = await doctorApi.createDiagnosticOrder({
        patientId,
        doctorId,
        encounterId,
        orderType,
        priority: orderPriority,
        clinicalIndication:
          clinicalIndication.trim() || (isRtl ? 'تقييم سريري' : 'Clinical evaluation'),
        items: pendingTests,
      });
      onOrderCreated(created);
      setPendingTests([]);
      setClinicalIndication('');
      await Swal.fire({
        icon: 'success',
        title: isRtl ? 'تم إرسال طلب الفحوصات' : 'Diagnostic Order Sent',
        text: `${isRtl ? 'رقم الطلب:' : 'Order #'} ${created.orderNumber}`,
        timer: 1600,
        showConfirmButton: false,
      });
    } catch (error: unknown) {
      await Swal.fire({
        icon: 'error',
        title: isRtl ? 'تعذر إرسال طلب الفحوصات' : 'Failed to Create Order',
        text: extractApiError(error, isRtl ? 'حدث خطأ أثناء إنشاء الطلب' : 'Could not submit diagnostic order'),
      });
    } finally {
      setSubmittingOrder(false);
    }
  };

  return (
    <div className="space-y-6">
      {/* ==================== E-Prescription Card ==================== */}
      <section className="rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 space-y-4">
        <div className="flex flex-wrap items-center justify-between gap-2">
          <h3 className="text-base font-extrabold text-slate-900 dark:text-white flex items-center gap-2">
            <Pill className="h-5 w-5 text-sky-600" />
            <span>{isRtl ? 'الروشتة الإلكترونية (E-Prescription)' : 'E-Prescription Editor'}</span>
          </h3>
          <span className="text-xs font-semibold px-2.5 py-1 rounded-full bg-emerald-50 dark:bg-emerald-950/40 text-emerald-700 dark:text-emerald-300">
            {isRtl
              ? `${existingPrescriptions.length} روشتة صادرة`
              : `${existingPrescriptions.length} Issued`}
          </span>
        </div>

        {/* Add Medication Form */}
        {!isSignedOff && (
          <div className="rounded-xl bg-slate-50 dark:bg-slate-800/50 border border-slate-200 dark:border-slate-700 p-4 space-y-3">
            <div className="grid grid-cols-1 md:grid-cols-4 gap-3">
              <div className="md:col-span-2">
                <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                  {isRtl ? 'اسم الدواء *' : 'Medication Name *'}
                </label>
                <input
                  type="text"
                  value={medDraft.medicationName}
                  onChange={(e) => setMedDraft({ ...medDraft, medicationName: e.target.value })}
                  placeholder="e.g. Amlodipine"
                  className="w-full h-11 px-3 rounded-xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                  {isRtl ? 'التركيز *' : 'Strength *'}
                </label>
                <input
                  type="text"
                  value={medDraft.strength}
                  onChange={(e) => setMedDraft({ ...medDraft, strength: e.target.value })}
                  placeholder="5 mg"
                  dir="ltr"
                  className="w-full h-11 px-3 rounded-xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                  {isRtl ? 'الشكل الدوائي' : 'Form'}
                </label>
                <select
                  value={String(medDraft.form)}
                  onChange={(e) =>
                    setMedDraft({ ...medDraft, form: e.target.value as MedicationFormValue })
                  }
                  className="w-full h-11 px-3 rounded-xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm"
                >
                  <option value="Tablet">{isRtl ? 'أقراص (Tablet)' : 'Tablet'}</option>
                  <option value="Capsule">{isRtl ? 'كبسولات (Capsule)' : 'Capsule'}</option>
                  <option value="Syrup">{isRtl ? 'شراب (Syrup)' : 'Syrup'}</option>
                  <option value="Injection">{isRtl ? 'حقن (Injection)' : 'Injection'}</option>
                  <option value="Drops">{isRtl ? 'قطرة (Drops)' : 'Drops'}</option>
                  <option value="Ointment">{isRtl ? 'مرهم (Ointment)' : 'Ointment'}</option>
                </select>
              </div>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-4 gap-3">
              <div className="md:col-span-2">
                <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                  {isRtl ? 'التكرار والجرعة *' : 'Frequency *'}
                </label>
                <input
                  type="text"
                  value={medDraft.frequency}
                  onChange={(e) => setMedDraft({ ...medDraft, frequency: e.target.value })}
                  placeholder={isRtl ? 'قرص واحد مساءً يومياً' : '1 tablet once daily'}
                  className="w-full h-11 px-3 rounded-xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                  {isRtl ? 'المدة (أيام)' : 'Duration (Days)'}
                </label>
                <input
                  type="number"
                  min={1}
                  value={medDraft.durationDays}
                  onChange={(e) =>
                    setMedDraft({ ...medDraft, durationDays: Math.max(1, Number(e.target.value) || 1) })
                  }
                  dir="ltr"
                  className="w-full h-11 px-3 rounded-xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                  {isRtl ? 'طريقة الإعطاء' : 'Route'}
                </label>
                <select
                  value={String(medDraft.route)}
                  onChange={(e) =>
                    setMedDraft({ ...medDraft, route: e.target.value as MedicationRouteValue })
                  }
                  className="w-full h-11 px-3 rounded-xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm"
                >
                  <option value="Oral">{isRtl ? 'عن طريق الفم (Oral)' : 'Oral'}</option>
                  <option value="Intravenous">{isRtl ? 'وريدي (IV)' : 'Intravenous'}</option>
                  <option value="Intramuscular">{isRtl ? 'عضلي (IM)' : 'Intramuscular'}</option>
                  <option value="Topical">{isRtl ? 'موضعي (Topical)' : 'Topical'}</option>
                  <option value="Inhalation">{isRtl ? 'استنشاق' : 'Inhalation'}</option>
                </select>
              </div>
            </div>

            <div className="flex flex-wrap items-center justify-between gap-3">
              <input
                type="text"
                value={medDraft.instructions ?? ''}
                onChange={(e) => setMedDraft({ ...medDraft, instructions: e.target.value })}
                placeholder={isRtl ? 'تعليمات إضافية (مثلاً: بعد الأكل)' : 'Additional instructions (e.g. after meal)'}
                className="flex-1 min-w-[220px] h-11 px-3 rounded-xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm"
              />
              <button
                type="button"
                onClick={handleAddMedicationRow}
                className="h-11 px-4 rounded-xl bg-slate-900 dark:bg-sky-600 hover:bg-slate-800 dark:hover:bg-sky-700 text-white text-xs font-bold inline-flex items-center gap-1.5"
              >
                <Plus className="h-4 w-4" />
                <span>{isRtl ? 'إضافة للقائمة' : 'Add to List'}</span>
              </button>
            </div>

            {rxValidationError && (
              <p className="text-xs font-semibold text-rose-600 dark:text-rose-400">
                {rxValidationError}
              </p>
            )}

            {/* Pending Medications to Issue */}
            {pendingMeds.length > 0 && (
              <div className="pt-2 space-y-2 border-t border-slate-200 dark:border-slate-700">
                {pendingMeds.map((med, idx) => (
                  <div
                    key={`${med.medicationName}-${idx}`}
                    className="rounded-xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 px-3.5 py-2.5 flex items-center justify-between gap-3"
                  >
                    <div>
                      <p className="text-sm font-bold text-sky-700 dark:text-sky-400" dir="ltr">
                        {med.medicationName} {med.strength} ({String(med.form)})
                      </p>
                      <p className="text-xs text-slate-600 dark:text-slate-300">
                        {med.frequency} • {med.durationDays} {isRtl ? 'أيام' : 'days'}
                        {med.instructions ? ` • ${med.instructions}` : ''}
                      </p>
                    </div>
                    <button
                      type="button"
                      onClick={() => setPendingMeds((prev) => prev.filter((_, i) => i !== idx))}
                      className="h-9 w-9 rounded-lg bg-rose-50 dark:bg-rose-950/40 text-rose-600 flex items-center justify-center"
                      aria-label="Remove medication"
                    >
                      <Trash2 className="h-4 w-4" />
                    </button>
                  </div>
                ))}

                <div className="flex flex-wrap items-center gap-3 pt-2">
                  <input
                    type="text"
                    value={rxNotes}
                    onChange={(e) => setRxNotes(e.target.value)}
                    placeholder={isRtl ? 'ملاحظات عامة على الروشتة...' : 'Prescription notes...'}
                    className="flex-1 h-11 px-3 rounded-xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm"
                  />
                  <button
                    type="button"
                    disabled={submittingRx}
                    onClick={() => void handleSubmitPrescription()}
                    className="h-11 px-5 rounded-xl bg-sky-600 hover:bg-sky-700 disabled:opacity-60 text-white text-sm font-bold inline-flex items-center gap-2"
                  >
                    {submittingRx && <Loader2 className="h-4 w-4 animate-spin" />}
                    <span>{isRtl ? 'إصدار الروشتة الإلكترونية' : 'Issue E-Prescription'}</span>
                  </button>
                </div>
              </div>
            )}
          </div>
        )}

        {/* Existing Issued Prescriptions */}
        {existingPrescriptions.length > 0 && (
          <div className="space-y-3">
            {existingPrescriptions.map((rx) => (
              <div
                key={rx.id}
                className="rounded-xl bg-slate-50 dark:bg-slate-800/50 border border-slate-200 dark:border-slate-700 p-3.5 space-y-2"
              >
                <div className="flex items-center justify-between text-xs">
                  <span className="font-extrabold text-slate-900 dark:text-white" dir="ltr">
                    {rx.prescriptionNumber}
                  </span>
                  <span className="text-slate-500">
                    {new Date(rx.issueDate).toLocaleDateString()}
                  </span>
                </div>
                <div className="space-y-1.5">
                  {rx.items.map((item) => (
                    <div
                      key={item.id}
                      className="rounded-lg bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 px-3 py-2 flex flex-wrap items-center justify-between gap-2"
                    >
                      <div>
                        <p className="text-xs font-extrabold text-sky-700 dark:text-sky-400" dir="ltr">
                          {item.medicationName} {item.strength}
                        </p>
                        <p className="text-xs text-slate-600 dark:text-slate-300">
                          {item.frequency} • {item.durationDays} {isRtl ? 'يوم' : 'days'}
                        </p>
                      </div>
                      {item.allergyWarning && (
                        <span className="inline-flex items-center gap-1 px-2.5 py-1 rounded-full bg-rose-50 dark:bg-rose-950/50 text-rose-700 dark:text-rose-300 text-[11px] font-bold">
                          <AlertTriangle className="h-3.5 w-3.5" />
                          {item.allergyWarning}
                        </span>
                      )}
                    </div>
                  ))}
                </div>
              </div>
            ))}
          </div>
        )}
      </section>

      {/* ==================== Diagnostic Orders (Lab / Radiology) ==================== */}
      <section className="rounded-2xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 p-5 space-y-4">
        <div className="flex items-center justify-between">
          <h3 className="text-base font-extrabold text-slate-900 dark:text-white flex items-center gap-2">
            <FlaskConical className="h-5 w-5 text-sky-600" />
            <span>{isRtl ? 'طلبات المختبر والأشعة التشخيصية' : 'Lab & Radiology Orders'}</span>
          </h3>
          <span className="text-xs font-semibold text-slate-500">
            {existingOrders.length} {isRtl ? 'طلب' : 'orders'}
          </span>
        </div>

        {!isSignedOff && (
          <div className="rounded-xl bg-slate-50 dark:bg-slate-800/50 border border-slate-200 dark:border-slate-700 p-4 space-y-3">
            <div className="grid grid-cols-1 md:grid-cols-4 gap-3">
              <div>
                <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                  {isRtl ? 'القسم' : 'Order Type'}
                </label>
                <select
                  value={String(orderType)}
                  onChange={(e) => setOrderType(e.target.value as DiagnosticOrderTypeValue)}
                  className="w-full h-11 px-3 rounded-xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm"
                >
                  <option value="Laboratory">{isRtl ? 'المختبر (Lab)' : 'Laboratory'}</option>
                  <option value="Radiology">{isRtl ? 'الأشعة (Radiology)' : 'Radiology'}</option>
                  <option value="Cardiology">{isRtl ? 'القلب (ECG/Echo)' : 'Cardiology'}</option>
                </select>
              </div>
              <div>
                <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                  {isRtl ? 'الأولوية' : 'Priority'}
                </label>
                <select
                  value={String(orderPriority)}
                  onChange={(e) => setOrderPriority(e.target.value as DiagnosticOrderPriorityValue)}
                  className="w-full h-11 px-3 rounded-xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm"
                >
                  <option value="Routine">{isRtl ? 'روتيني (Routine)' : 'Routine'}</option>
                  <option value="Urgent">{isRtl ? 'عاجل (Urgent)' : 'Urgent'}</option>
                  <option value="Stat">{isRtl ? 'فوري حرج (STAT)' : 'STAT'}</option>
                </select>
              </div>
              <div>
                <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                  {isRtl ? 'كود الفحص *' : 'Test Code *'}
                </label>
                <input
                  type="text"
                  value={testCode}
                  onChange={(e) => setTestCode(e.target.value)}
                  placeholder="CBC / HbA1c"
                  dir="ltr"
                  className="w-full h-11 px-3 rounded-xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-bold text-slate-600 dark:text-slate-300 mb-1">
                  {isRtl ? 'اسم الفحص *' : 'Test Name *'}
                </label>
                <input
                  type="text"
                  value={testName}
                  onChange={(e) => setTestName(e.target.value)}
                  placeholder={isRtl ? 'صورة دم كاملة' : 'Complete Blood Count'}
                  className="w-full h-11 px-3 rounded-xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm"
                />
              </div>
            </div>

            <div className="flex flex-wrap items-center gap-3">
              <input
                type="text"
                value={clinicalIndication}
                onChange={(e) => setClinicalIndication(e.target.value)}
                placeholder={isRtl ? 'المبرر السريري للطلب...' : 'Clinical indication...'}
                className="flex-1 min-w-[220px] h-11 px-3 rounded-xl bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-700 text-sm"
              />
              <button
                type="button"
                onClick={handleAddTestRow}
                className="h-11 px-4 rounded-xl bg-slate-900 dark:bg-sky-600 text-white text-xs font-bold inline-flex items-center gap-1.5"
              >
                <Plus className="h-4 w-4" />
                <span>{isRtl ? 'إضافة فحص' : 'Add Test'}</span>
              </button>
            </div>

            {orderValidationError && (
              <p className="text-xs font-semibold text-rose-600 dark:text-rose-400">
                {orderValidationError}
              </p>
            )}

            {pendingTests.length > 0 && (
              <div className="space-y-2 pt-2 border-t border-slate-200 dark:border-slate-700">
                <div className="flex flex-wrap gap-2">
                  {pendingTests.map((t, idx) => (
                    <span
                      key={`${t.testCode}-${idx}`}
                      className="inline-flex items-center gap-2 px-3 py-1.5 rounded-full bg-sky-50 dark:bg-sky-950/40 text-sky-700 dark:text-sky-300 text-xs font-bold"
                    >
                      <span>
                        {t.testCode} — {t.testName}
                      </span>
                      <button
                        type="button"
                        onClick={() => setPendingTests((prev) => prev.filter((_, i) => i !== idx))}
                        className="text-rose-600 hover:text-rose-800"
                      >
                        ×
                      </button>
                    </span>
                  ))}
                </div>
                <button
                  type="button"
                  disabled={submittingOrder}
                  onClick={() => void handleSubmitOrder()}
                  className="h-11 px-5 rounded-xl bg-sky-600 hover:bg-sky-700 disabled:opacity-60 text-white text-sm font-bold inline-flex items-center gap-2"
                >
                  {submittingOrder && <Loader2 className="h-4 w-4 animate-spin" />}
                  <span>{isRtl ? 'إرسال طلب الفحوصات للقسم' : 'Submit Diagnostic Order'}</span>
                </button>
              </div>
            )}
          </div>
        )}

        {existingOrders.length > 0 && (
          <div className="space-y-2">
            {existingOrders.map((order) => (
              <div
                key={order.id}
                className="rounded-xl bg-slate-50 dark:bg-slate-800/50 border border-slate-200 dark:border-slate-700 p-3 flex flex-wrap items-center justify-between gap-2"
              >
                <div>
                  <p className="text-xs font-extrabold text-slate-900 dark:text-white">
                    {order.items.map((i) => `${i.testCode} (${i.testName})`).join(' • ')}
                  </p>
                  <p className="text-[11px] text-slate-500">
                    {order.orderNumber} • {String(order.orderType)}
                  </p>
                </div>
                <span
                  className={`px-2.5 py-1 rounded-full text-[11px] font-bold ${
                    String(order.priority) === 'Stat'
                      ? 'bg-rose-50 dark:bg-rose-950/50 text-rose-700 dark:text-rose-300'
                      : 'bg-slate-200/70 dark:bg-slate-700 text-slate-700 dark:text-slate-200'
                  }`}
                >
                  {String(order.priority)}
                </span>
              </div>
            ))}
          </div>
        )}
      </section>
    </div>
  );
};
