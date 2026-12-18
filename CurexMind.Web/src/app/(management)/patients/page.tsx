'use client';

import React, { useEffect, useState } from 'react';
import Link from 'next/link';
import { apiClient } from '@/api/apiClient';
import {
  Plus,
  Search,
  Loader2,
  AlertCircle,
  Download,
  User,
  Trash2,
  Edit,
} from 'lucide-react';
import Swal from 'sweetalert2';
import { useSettingsStore } from '@/store/settingsStore';

interface Patient {
  id: string;
  patientId?: string;
  fullName: string;
  phoneNumber: string;
  gender: number;
  age: number;
  address: string;
}

export default function PatientsListPage() {
  const [patients, setPatients] = useState<Patient[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [currentPage, setCurrentPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [searchTerm, setSearchTerm] = useState('');
  const [genderFilter, setGenderFilter] = useState('');

  const { language, t } = useSettingsStore();
  const isRtl = language === 'ar';
  const pageSize = 10;

  const fetchPatients = async (page = 1) => {
    try {
      setLoading(true);
      setError(null);

      const response = await apiClient.get('/api/Patients', {
        params: {
          page: page,
          pageSize: pageSize,
        },
      });

      const result = response.data;
      const list = result.items || result.data || (Array.isArray(result) ? result : []);
      setPatients(list);
      setTotalPages(result.totalPages || 1);
      setTotalCount(result.totalCount || list.length);
    } catch (err: any) {
      console.error('Failed to fetch patients:', err);
      setError(
        isRtl
          ? 'تعذر تحميل سجل المرضى من الخادم. يرجى التحقق من اتصالك بالإنترنت.'
          : 'Failed to retrieve patients from server. Please check your connection.'
      );
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchPatients(currentPage);
  }, [currentPage]);

  const handleDelete = (id: string, name: string) => {
    Swal.fire({
      title: isRtl ? 'هل أنت متأكد؟' : 'Are you sure?',
      text: isRtl
        ? `سيتم حذف سجل المريض ${name} بشكل نهائي.`
        : `Patient record for ${name} will be deleted.`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#ef4444',
      cancelButtonColor: '#94a3b8',
      confirmButtonText: isRtl ? 'نعم، احذفه' : 'Yes, delete',
      cancelButtonText: isRtl ? 'إلغاء' : 'Cancel',
    }).then(async (result) => {
      if (result.isConfirmed) {
        try {
          await apiClient.delete(`/api/Patients/${id}`);
          Swal.fire(
            isRtl ? 'تم الحذف!' : 'Deleted!',
            isRtl ? 'تم حذف ملف المريض بنجاح.' : 'Patient record deleted successfully.',
            'success'
          );
          fetchPatients(currentPage);
        } catch (err) {
          console.error('Failed to delete patient:', err);
          Swal.fire(
            isRtl ? 'خطأ!' : 'Error!',
            isRtl ? 'فشلت عملية الحذف، يرجى المحاولة لاحقاً.' : 'Failed to delete record.',
            'error'
          );
        }
      }
    });
  };

  const filteredPatients = patients.filter((patient) => {
    const matchesSearch =
      (patient.fullName &&
        patient.fullName.toLowerCase().includes(searchTerm.toLowerCase())) ||
      (patient.phoneNumber && patient.phoneNumber.includes(searchTerm));

    const matchesGender =
      genderFilter === '' || patient.gender.toString() === genderFilter;

    return matchesSearch && matchesGender;
  });

  return (
    <div className="space-y-6 text-left" dir={isRtl ? 'rtl' : 'ltr'}>
      {/* Page Header */}
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h1 className="text-2xl font-bold text-slate-900 dark:text-white font-cairo">
            {t('patients.title')}
          </h1>
          <p className="text-xs text-slate-500 dark:text-slate-400 font-cairo">
            {isRtl
              ? 'إدارة سجلات العيادة، التاريخ الطبي، وتفاصيل الفواتير'
              : 'Manage clinic records, medical history, and invoicing details'}
          </p>
        </div>
        <div className="flex gap-2 w-full sm:w-auto">
          <button className="flex-1 sm:flex-initial bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-700 dark:text-slate-300 text-xs font-bold px-4 py-2.5 rounded-xl shadow-sm transition-all flex items-center justify-center gap-2">
            <Download className="h-4 w-4" />
            <span>{isRtl ? 'تصدير CSV' : 'Export CSV'}</span>
          </button>
          <Link
            href="/patients/add"
            className="flex-1 sm:flex-initial bg-brand-600 hover:bg-brand-700 text-white text-xs font-bold px-4 py-2.5 rounded-xl shadow-md transition-all flex items-center justify-center gap-2"
          >
            <Plus className="h-4 w-4" />
            <span>{t('patients.addNew')}</span>
          </Link>
        </div>
      </div>

      {/* Filter and Search Bar */}
      <div className="bg-white dark:bg-dark-surface p-5 rounded-2xl border border-slate-200 dark:border-dark-border shadow-sm grid grid-cols-1 sm:grid-cols-3 gap-4 items-end">
        <div className="space-y-1.5">
          <label className="text-xs font-bold text-slate-700 dark:text-slate-300 font-cairo">
            {t('common.search')}
          </label>
          <div className="relative">
            <input
              type="text"
              placeholder={isRtl ? 'بحث بالاسم أو الهاتف...' : 'Search by name or phone...'}
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              className="w-full border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-900 dark:text-white focus:border-brand-500 focus:ring-2 focus:ring-brand-100 rounded-xl p-2.5 text-xs outline-none pl-9 transition-all"
            />
            <Search
              className={`absolute inset-y-0 ${
                isRtl ? 'right-0 pr-3' : 'left-0 pl-3'
              } flex items-center h-full text-slate-400 pointer-events-none`}
              size={16}
            />
          </div>
        </div>

        <div className="space-y-1.5">
          <label className="text-xs font-bold text-slate-700 dark:text-slate-300 font-cairo">
            {t('common.gender')}
          </label>
          <select
            value={genderFilter}
            onChange={(e) => setGenderFilter(e.target.value)}
            className="w-full border border-slate-200 dark:border-dark-border bg-white dark:bg-slate-900 text-slate-900 dark:text-white focus:border-brand-500 focus:ring-2 focus:ring-brand-100 rounded-xl p-2.5 text-xs outline-none transition-all"
          >
            <option value="">{isRtl ? 'جميع الأجناس' : 'All Genders'}</option>
            <option value="1">{t('common.male')}</option>
            <option value="2">{t('common.female')}</option>
          </select>
        </div>

        <button
          onClick={() => {
            setSearchTerm('');
            setGenderFilter('');
          }}
          className="border border-slate-200 dark:border-dark-border hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-500 hover:text-slate-700 dark:text-slate-400 font-bold p-2.5 rounded-xl text-xs transition-colors h-[38px]"
        >
          {isRtl ? 'إعادة تعيين' : 'Clear Filters'}
        </button>
      </div>

      {/* Patients Data Table */}
      {loading ? (
        <div className="flex flex-col items-center justify-center min-h-[300px] gap-3 bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-2xl">
          <Loader2 className="h-8 w-8 text-brand-600 animate-spin" />
          <p className="text-slate-500 dark:text-slate-400 text-xs font-semibold">
            {t('common.loading')}
          </p>
        </div>
      ) : error ? (
        <div className="bg-red-50 dark:bg-red-950/20 border border-red-200 text-red-700 dark:text-red-400 p-6 rounded-2xl flex items-start gap-4 shadow-sm">
          <AlertCircle className="h-6 w-6 flex-shrink-0 mt-0.5" />
          <div>
            <h3 className="font-bold text-sm">{isRtl ? 'خطأ في جلب البيانات' : 'Failed to retrieve data'}</h3>
            <p className="text-xs mt-1">{error}</p>
          </div>
        </div>
      ) : (
        <div className="bg-white dark:bg-dark-surface rounded-2xl border border-slate-200 dark:border-dark-border overflow-hidden shadow-sm">
          <div className="overflow-x-auto">
            <table className="w-full text-sm text-left border-collapse">
              <thead>
                <tr className="bg-blue-50/50 dark:bg-slate-900/60 text-slate-800 dark:text-slate-300 text-xs font-bold border-b border-slate-100 dark:border-dark-border">
                  <th className="p-4 text-left font-semibold">{t('auth.fullName')}</th>
                  <th className="p-4 text-left font-semibold">ID</th>
                  <th className="p-4 text-left font-semibold">{t('common.phone')}</th>
                  <th className="p-4 text-left font-semibold">{t('common.gender')}</th>
                  <th className="p-4 text-left font-semibold">{t('common.age')}</th>
                  <th className="p-4 text-left font-semibold">{t('common.address')}</th>
                  <th className="p-4 text-right font-semibold">{t('common.actions')}</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100 dark:divide-slate-800 text-slate-700 dark:text-slate-300">
                {filteredPatients.length === 0 ? (
                  <tr>
                    <td colSpan={7} className="text-center py-8 text-slate-400">
                      {t('patients.noPatients')}
                    </td>
                  </tr>
                ) : (
                  filteredPatients.map((patient) => {
                    const pid = patient.patientId ?? patient.id ?? '';
                    return (
                    <tr
                      key={pid}
                      className="hover:bg-slate-50/50 dark:hover:bg-slate-900/30 transition-colors"
                    >
                      <td className="p-4">
                        <div className="flex items-center gap-3">
                          <div className="h-8 w-8 bg-brand-50 dark:bg-brand-950/40 border border-brand-100/30 rounded-full flex items-center justify-center text-brand-600 dark:text-brand-400">
                            <User className="h-4 w-4" />
                          </div>
                          <Link
                            href={`/patients/${pid}`}
                            className="font-bold text-slate-900 dark:text-white capitalize hover:text-brand-600 transition-colors"
                          >
                            {patient.fullName}
                          </Link>
                        </div>
                      </td>
                      <td className="p-4 font-mono text-xs text-slate-400">
                        #{pid.substring(0, 5)}
                      </td>
                      <td className="p-4 text-slate-600 dark:text-slate-400 font-sans">
                        {patient.phoneNumber || 'N/A'}
                      </td>
                      <td className="p-4">
                        <span
                          className={`px-2 py-0.5 rounded text-[10px] font-bold border ${
                            patient.gender === 1
                              ? 'bg-sky-50 text-sky-700 dark:bg-sky-950/30 dark:text-sky-400 border-sky-100/30'
                              : 'bg-rose-50 text-rose-700 dark:bg-rose-950/30 dark:text-rose-400 border-rose-100/30'
                          }`}
                        >
                          {patient.gender === 1 ? t('common.male') : t('common.female')}
                        </span>
                      </td>
                      <td className="p-4 font-medium">{patient.age} y/o</td>
                      <td className="p-4 text-slate-500 dark:text-slate-400 truncate max-w-[150px]">
                        {patient.address || 'N/A'}
                      </td>
                      <td className="p-4 text-right">
                        <div className="flex items-center justify-end gap-2">
                          <Link
                            href={`/patients/edit/${pid}`}
                            className="p-1.5 text-slate-400 hover:text-brand-600 rounded-lg hover:bg-slate-50 dark:hover:bg-slate-800 transition-colors"
                            title="Edit"
                          >
                            <Edit className="h-4 w-4" />
                          </Link>
                          <button
                            onClick={() => handleDelete(pid, patient.fullName)}
                            className="p-1.5 text-slate-400 hover:text-red-600 rounded-lg hover:bg-slate-50 dark:hover:bg-slate-800 transition-colors cursor-pointer"
                            title="Delete"
                          >
                            <Trash2 className="h-4 w-4" />
                          </button>
                        </div>
                      </td>
                    </tr>
                    );
                  })
                )}
              </tbody>
            </table>
          </div>

          {/* Pagination Footer */}
          <div className="bg-slate-50 dark:bg-slate-900 border-t border-slate-100 dark:border-dark-border p-4 flex flex-col sm:flex-row justify-between items-center gap-4 text-xs font-semibold text-slate-500 dark:text-slate-400">
            <span>
              {isRtl
                ? `عرض ${filteredPatients.length} من إجمالي ${totalCount} مريض`
                : `Showing ${filteredPatients.length} of ${totalCount} patients`}
            </span>
            <div className="flex gap-2">
              <button
                onClick={() => setCurrentPage((prev) => Math.max(prev - 1, 1))}
                disabled={currentPage === 1 || loading}
                className="px-3 py-1.5 bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-lg hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-700 dark:text-slate-300 disabled:opacity-50 disabled:cursor-not-allowed"
              >
                {isRtl ? 'السابق' : 'Previous'}
              </button>
              <span className="px-3 py-1.5 bg-brand-50 dark:bg-brand-950/40 border border-brand-100/30 rounded-lg text-brand-600 dark:text-brand-400 font-bold">
                {isRtl
                  ? `صفحة ${currentPage} من ${totalPages}`
                  : `Page ${currentPage} of ${totalPages}`}
              </span>
              <button
                onClick={() => setCurrentPage((prev) => Math.min(prev + 1, totalPages))}
                disabled={currentPage === totalPages || loading}
                className="px-3 py-1.5 bg-white dark:bg-dark-surface border border-slate-200 dark:border-dark-border rounded-lg hover:bg-slate-50 dark:hover:bg-slate-800 text-slate-700 dark:text-slate-300 disabled:opacity-50 disabled:cursor-not-allowed"
              >
                {isRtl ? 'التالي' : 'Next'}
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
