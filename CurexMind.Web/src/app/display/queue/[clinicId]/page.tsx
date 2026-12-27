'use client';

import React, { use, useCallback, useEffect, useMemo, useState } from 'react';
import { Activity, BellRing, Maximize2, Wifi, WifiOff } from 'lucide-react';
import { doctorApi } from '@/api/doctorApi';
import { queueSignalRClient } from '@/api/signalrClient';
import { QueueAudioVisualCue } from '@/components/display/QueueAudioVisualCue';
import { useQueueStore } from '@/store/queueStore';
import { useSettingsStore } from '@/store/settingsStore';
import { formatTicketCode, normalizeQueueStatus } from '@/types/doctorWorkflow';

interface LiveQueueDisplayPageProps {
  params: Promise<{ clinicId: string }>;
}

export default function LiveQueueDisplayPage({ params }: LiveQueueDisplayPageProps) {
  const { clinicId } = use(params);
  const { language } = useSettingsStore();
  const isRtl = language === 'ar';

  const {
    clinicQueue,
    connectionState,
    lastCalledBroadcast,
    callFlashActive,
    setClinicQueue,
    setConnectionState,
    applyQueueStateChange,
    recordPatientCalled,
    clearCallFlash,
  } = useQueueStore();

  const [nowTime, setNowTime] = useState<string>('');
  const [nowDate, setNowDate] = useState<string>('');

  // Live clock
  useEffect(() => {
    const updateClock = () => {
      const d = new Date();
      setNowTime(d.toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit' }));
      setNowDate(
        d.toLocaleDateString(isRtl ? 'ar-EG' : 'en-US', {
          weekday: 'long',
          day: 'numeric',
          month: 'long',
          year: 'numeric',
        })
      );
    };
    updateClock();
    const timer = setInterval(updateClock, 10000);
    return () => clearInterval(timer);
  }, [isRtl]);

  const loadClinicQueue = useCallback(async () => {
    if (!clinicId || clinicId === 'default-clinic') return;
    try {
      const items = await doctorApi.getClinicDailyQueue(clinicId);
      setClinicQueue(items);
    } catch {
      // Keep existing state on transient network glitch in Kiosk mode
    }
  }, [clinicId, setClinicQueue]);

  useEffect(() => {
    void loadClinicQueue();
    const poll = setInterval(() => void loadClinicQueue(), 30000);
    return () => clearInterval(poll);
  }, [loadClinicQueue]);

  // SignalR subscription for clinic room calls
  useEffect(() => {
    if (!clinicId) return;

    queueSignalRClient.setListeners({
      onConnectionStateChange: setConnectionState,
      onPatientCalled: (payload) => recordPatientCalled(payload),
      onQueueStateChanged: (evt) => {
        applyQueueStateChange(evt);
        void loadClinicQueue();
      },
    });

    void queueSignalRClient.connect().then(() => {
      queueSignalRClient.joinClinicQueue(clinicId);
    });

    return () => {
      queueSignalRClient.leaveClinicQueue(clinicId);
    };
  }, [clinicId, setConnectionState, recordPatientCalled, applyQueueStateChange, loadClinicQueue]);

  const activeCall = useMemo(() => {
    if (lastCalledBroadcast) {
      return {
        ticket: formatTicketCode(lastCalledBroadcast.queueNumber),
        clinicName: lastCalledBroadcast.clinicName,
        doctorName: lastCalledBroadcast.doctorName,
        roomNumber: lastCalledBroadcast.roomNumber || '03',
      };
    }
    const activeItem =
      clinicQueue.find((q) => normalizeQueueStatus(q.status) === 'Called') ||
      clinicQueue.find((q) => normalizeQueueStatus(q.status) === 'InConsultation');

    if (activeItem) {
      return {
        ticket: formatTicketCode(activeItem.queueNumber),
        clinicName: activeItem.clinicName,
        doctorName: activeItem.doctorName,
        roomNumber: '03',
      };
    }

    return null;
  }, [lastCalledBroadcast, clinicQueue]);

  const upcomingQueue = useMemo(() => {
    return clinicQueue
      .filter((q) => normalizeQueueStatus(q.status) === 'Waiting')
      .slice(0, 4);
  }, [clinicQueue]);

  const toggleFullscreen = () => {
    if (typeof document === 'undefined') return;
    if (!document.fullscreenElement) {
      void document.documentElement.requestFullscreen?.();
    } else {
      void document.exitFullscreen?.();
    }
  };

  return (
    <div
      dir={isRtl ? 'rtl' : 'ltr'}
      className="h-screen w-screen overflow-hidden bg-slate-950 text-white flex flex-col select-none"
    >
      {/* Top Kiosk Header */}
      <header className="h-24 px-10 bg-slate-900 border-b border-slate-800 flex items-center justify-between flex-shrink-0">
        <div className="flex items-center gap-4">
          <div className="h-14 w-14 rounded-2xl bg-sky-600 flex items-center justify-center shadow-lg shadow-sky-600/30">
            <Activity className="h-8 w-8 text-white" />
          </div>
          <div>
            <h1 className="text-2xl font-extrabold tracking-tight">
              {isRtl ? 'مركز CurexMind الطبي التخصصي' : 'CurexMind Medical Center'}
            </h1>
            <p className="text-sm text-slate-400 font-semibold">
              {isRtl
                ? 'شاشة نداء الأدوار المباشرة — صالة انتظار العيادات الخارجية'
                : 'Live Outpatient Queue Display'}
            </p>
          </div>
        </div>

        <div className="flex items-center gap-5">
          <QueueAudioVisualCue
            lastCalled={lastCalledBroadcast}
            flashActive={callFlashActive}
            onFlashComplete={clearCallFlash}
            isRtl={isRtl}
          />

          <span
            className={`inline-flex items-center gap-2 px-4 py-2 rounded-full text-sm font-bold ${
              connectionState === 'connected'
                ? 'bg-emerald-500/20 text-emerald-300 border border-emerald-500/40'
                : 'bg-amber-500/20 text-amber-300 border border-amber-500/40'
            }`}
          >
            {connectionState === 'connected' ? <Wifi className="h-4 w-4" /> : <WifiOff className="h-4 w-4" />}
            <span>
              {connectionState === 'connected'
                ? isRtl
                  ? 'اتصال مباشر SignalR'
                  : 'SignalR Live'
                : isRtl
                  ? 'مزامنة تلقائية'
                  : 'Auto Sync'}
            </span>
          </span>

          <div className="text-end" dir="ltr">
            <p className="text-3xl font-extrabold leading-none">{nowTime || '--:--'}</p>
            <p className="text-xs text-slate-400 mt-1" dir={isRtl ? 'rtl' : 'ltr'}>
              {nowDate}
            </p>
          </div>

          <button
            type="button"
            onClick={toggleFullscreen}
            className="h-11 w-11 rounded-xl bg-slate-800 hover:bg-slate-700 border border-slate-700 flex items-center justify-center text-slate-300"
            title={isRtl ? 'ملء الشاشة' : 'Toggle Fullscreen'}
          >
            <Maximize2 className="h-5 w-5" />
          </button>
        </div>
      </header>

      {/* Main Stage (Zero Scroll) */}
      <main className="flex-1 p-8 grid grid-cols-12 gap-8 min-h-0">
        {/* NOW SERVING Hero Card (7 cols) */}
        <section
          className={`col-span-12 lg:col-span-7 rounded-3xl border-4 p-10 flex flex-col items-center justify-center text-center gap-6 transition-all duration-500 ${
            callFlashActive
              ? 'bg-sky-900/60 border-sky-400 shadow-[0_0_80px_rgba(56,189,248,0.55)] scale-[1.01]'
              : 'bg-sky-950/50 border-sky-500/70 shadow-[0_0_40px_rgba(14,165,233,0.2)]'
          }`}
        >
          <div className="inline-flex items-center gap-3 px-7 py-3 rounded-full bg-sky-600 text-white text-xl font-extrabold shadow-lg">
            <BellRing className={`h-6 w-6 ${callFlashActive ? 'animate-bounce' : ''}`} />
            <span>
              {isRtl ? 'جاري النداء الآن — يرجى التوجه للعيادة' : 'NOW SERVING — PLEASE PROCEED'}
            </span>
          </div>

          {/* 10-Meter Readability Ticket Number */}
          <div
            className="text-8xl xl:text-9xl font-black tracking-wider text-white drop-shadow-md leading-none"
            dir="ltr"
          >
            {activeCall ? activeCall.ticket : '---'}
          </div>

          {/* Clinic & Room Strip */}
          <div className="rounded-2xl bg-slate-900/90 border border-slate-700 px-8 py-5 flex flex-wrap items-center justify-center gap-6">
            <div className="text-start">
              <p className="text-3xl font-extrabold text-white">
                {activeCall ? activeCall.clinicName : isRtl ? 'في انتظار النداء التالي' : 'Awaiting Next Call'}
              </p>
              <p className="text-lg text-slate-300 font-semibold mt-1">
                {activeCall ? activeCall.doctorName : isRtl ? 'العيادات الخارجية' : 'Outpatient Clinics'}
              </p>
            </div>
            {activeCall && (
              <span className="px-6 py-3 rounded-xl bg-emerald-500/20 border border-emerald-500/40 text-emerald-300 text-2xl font-extrabold">
                {isRtl ? `غرفة ${activeCall.roomNumber}` : `Room ${activeCall.roomNumber}`}
              </span>
            )}
          </div>
        </section>

        {/* Upcoming Queue Panel (5 cols) */}
        <aside className="col-span-12 lg:col-span-5 rounded-3xl bg-slate-900 border border-slate-800 p-7 flex flex-col gap-5 min-h-0">
          <div className="flex items-center justify-between">
            <h2 className="text-2xl font-extrabold text-white">
              {isRtl ? 'الأدوار القادمة' : 'Upcoming Turns'}
            </h2>
            <span className="px-4 py-1.5 rounded-full bg-amber-500/20 border border-amber-500/40 text-amber-300 text-sm font-bold">
              {upcomingQueue.length} {isRtl ? 'في الانتظار' : 'Waiting'}
            </span>
          </div>

          <div className="flex-1 flex flex-col gap-4 min-h-0">
            {upcomingQueue.length === 0 ? (
              <div className="flex-1 rounded-2xl bg-slate-950/60 border border-slate-800 flex items-center justify-center text-slate-400 text-lg font-semibold">
                {isRtl ? 'لا توجد أدوار أخرى في الانتظار حالياً' : 'No additional waiting turns'}
              </div>
            ) : (
              upcomingQueue.map((item, idx) => (
                <div
                  key={item.id}
                  className={`flex-1 rounded-2xl px-6 py-4 border flex items-center justify-between gap-4 ${
                    idx === 0
                      ? 'bg-sky-950/60 border-sky-500/70'
                      : 'bg-slate-950/80 border-slate-800'
                  }`}
                >
                  <span
                    className={`text-4xl font-black ${idx === 0 ? 'text-sky-400' : 'text-white'}`}
                    dir="ltr"
                  >
                    {formatTicketCode(item.queueNumber)}
                  </span>
                  <div className="flex-1 min-w-0">
                    <p className="text-lg font-bold text-white truncate">{item.clinicName}</p>
                    <p className="text-sm text-slate-400 truncate">{item.doctorName}</p>
                  </div>
                  <span
                    className={`px-3.5 py-1.5 rounded-full text-sm font-bold ${
                      idx === 0
                        ? 'bg-sky-600 text-white'
                        : 'bg-slate-800 text-slate-300'
                    }`}
                  >
                    {idx === 0
                      ? isRtl
                        ? 'التالي مباشرة'
                        : 'Up Next'
                      : `~ ${(idx + 1) * 5} ${isRtl ? 'د' : 'min'}`}
                  </span>
                </div>
              ))
            )}
          </div>
        </aside>
      </main>

      {/* Bottom Medical Instructions Ticker */}
      <footer className="h-16 px-10 bg-slate-900 border-t border-slate-800 flex items-center justify-between flex-shrink-0">
        <p className="text-base font-semibold text-slate-200 truncate">
          {isRtl
            ? 'يرجى تجهيز بطاقة المريض والالتزام بالهدوء داخل صالة الانتظار • للحالات الطارئة يرجى التوجه فوراً لمكتب الترياج والطوارئ'
            : 'Please keep your patient card ready and maintain quiet in the waiting area • For emergencies proceed immediately to Triage'}
        </p>
        <span className="text-xs font-bold text-slate-500 flex-shrink-0 ms-4" dir="ltr">
          CurexMind Smart Queue
        </span>
      </footer>
    </div>
  );
}
