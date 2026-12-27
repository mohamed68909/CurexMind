'use client';

import React, { useEffect, useRef, useState } from 'react';
import { Volume2, VolumeX } from 'lucide-react';
import type { PatientCalledBroadcastDto } from '@/types/doctorWorkflow';

interface QueueAudioVisualCueProps {
  lastCalled: PatientCalledBroadcastDto | null;
  flashActive: boolean;
  onFlashComplete: () => void;
  isRtl?: boolean;
}

/**
 * Plays a pleasant two-tone hospital ding-dong chime using the Web Audio API
 * (zero external audio file dependencies, fails silently if browser blocks autoplay).
 */
export function playHospitalChime(): void {
  if (typeof window === 'undefined') return;
  const AudioCtx = window.AudioContext || (window as unknown as { webkitAudioContext?: typeof AudioContext }).webkitAudioContext;
  if (!AudioCtx) return;

  try {
    const ctx = new AudioCtx();
    const now = ctx.currentTime;

    const playTone = (freq: number, startOffset: number, duration: number) => {
      const osc = ctx.createOscillator();
      const gain = ctx.createGain();
      osc.type = 'sine';
      osc.frequency.setValueAtTime(freq, now + startOffset);
      gain.gain.setValueAtTime(0.001, now + startOffset);
      gain.gain.exponentialRampToValueAtTime(0.22, now + startOffset + 0.04);
      gain.gain.exponentialRampToValueAtTime(0.001, now + startOffset + duration);
      osc.connect(gain);
      gain.connect(ctx.destination);
      osc.start(now + startOffset);
      osc.stop(now + startOffset + duration);
    };

    // Soft hospital chime: E5 -> C5
    playTone(659.25, 0, 0.45);
    playTone(523.25, 0.32, 0.65);

    setTimeout(() => {
      void ctx.close();
    }, 1500);
  } catch {
    // Autoplay blocked or audio unavailable
  }
}

export const QueueAudioVisualCue: React.FC<QueueAudioVisualCueProps> = ({
  lastCalled,
  flashActive,
  onFlashComplete,
  isRtl = true,
}) => {
  const [muted, setMuted] = useState<boolean>(false);
  const lastEventKeyRef = useRef<string | null>(null);

  useEffect(() => {
    if (!lastCalled) return;
    const key = `${lastCalled.queueId}-${lastCalled.calledAt}`;
    if (lastEventKeyRef.current === key) return;
    lastEventKeyRef.current = key;

    if (!muted) {
      playHospitalChime();
    }
  }, [lastCalled, muted]);

  // Auto-clear visual glow after 4 seconds per UI_UX_RULES Section 5
  useEffect(() => {
    if (!flashActive) return;
    const timer = setTimeout(() => {
      onFlashComplete();
    }, 4000);
    return () => clearTimeout(timer);
  }, [flashActive, onFlashComplete]);

  return (
    <button
      type="button"
      onClick={() => setMuted((prev) => !prev)}
      className={`h-11 px-4 rounded-full border text-sm font-bold inline-flex items-center gap-2 transition-colors ${
        muted
          ? 'bg-slate-800 border-slate-700 text-slate-400'
          : 'bg-sky-500/20 border-sky-400/50 text-sky-300'
      }`}
      aria-label={muted ? 'Unmute Chime' : 'Mute Chime'}
    >
      {muted ? <VolumeX className="h-4 w-4" /> : <Volume2 className="h-4 w-4" />}
      <span>
        {muted
          ? isRtl
            ? 'الصوت مكتوم'
            : 'Chime Muted'
          : isRtl
            ? 'التنبيه الصوتي مُفعّل'
            : 'Audio Chime Active'}
      </span>
    </button>
  );
};
