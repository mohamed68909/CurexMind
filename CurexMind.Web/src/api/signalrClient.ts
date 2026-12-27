import type {
  DoctorQueueSummaryResponse,
  PatientCalledBroadcastDto,
  QueueStateChangedBroadcastDto,
} from '@/types/doctorWorkflow';

const RECORD_SEPARATOR = '\x1e';

export type SignalRConnectionState = 'disconnected' | 'connecting' | 'connected' | 'reconnecting';

export interface QueueHubListeners {
  onPatientCalled?: (payload: PatientCalledBroadcastDto) => void;
  onQueueStateChanged?: (payload: QueueStateChangedBroadcastDto) => void;
  onDoctorQueueUpdated?: (summary: DoctorQueueSummaryResponse) => void;
  onConnectionStateChange?: (state: SignalRConnectionState) => void;
}

interface SignalRInvocationMessage {
  type: number;
  target?: string;
  arguments?: unknown[];
  error?: string;
}

function resolveHubWebSocketUrl(hubPath: string): string {
  const apiUrl = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5252';
  const normalizedBase = apiUrl.replace(/\/+$/, '');
  const wsBase = normalizedBase.replace(/^http/i, 'ws');
  const token = typeof window !== 'undefined' ? localStorage.getItem('token') : null;
  const query = token ? `?access_token=${encodeURIComponent(token)}` : '';
  return `${wsBase}${hubPath}${query}`;
}

/**
 * Lightweight, zero-dependency ASP.NET Core SignalR JSON Hub Protocol client
 * for `/hubs/live-queue` (QueueDisplayHub) with automatic reconnect & group rejoin.
 */
export class LiveQueueSignalRClient {
  private ws: WebSocket | null = null;
  private state: SignalRConnectionState = 'disconnected';
  private listeners: QueueHubListeners = {};
  private joinedClinicIds = new Set<string>();
  private joinedDoctorIds = new Set<string>();
  private handshakeCompleted = false;
  private shouldReconnect = false;
  private reconnectAttempts = 0;
  private reconnectTimer: ReturnType<typeof setTimeout> | null = null;
  private pingTimer: ReturnType<typeof setInterval> | null = null;
  private readonly hubPath: string;

  constructor(hubPath = '/hubs/live-queue') {
    this.hubPath = hubPath;
  }

  public getState(): SignalRConnectionState {
    return this.state;
  }

  public setListeners(listeners: QueueHubListeners): void {
    this.listeners = listeners;
  }

  public async connect(): Promise<void> {
    if (typeof window === 'undefined' || typeof WebSocket === 'undefined') {
      return;
    }

    if (this.ws && (this.ws.readyState === WebSocket.OPEN || this.ws.readyState === WebSocket.CONNECTING)) {
      return;
    }

    this.shouldReconnect = true;
    this.updateState(this.reconnectAttempts > 0 ? 'reconnecting' : 'connecting');

    return new Promise<void>((resolve) => {
      try {
        const wsUrl = resolveHubWebSocketUrl(this.hubPath);
        const socket = new WebSocket(wsUrl);
        this.ws = socket;
        this.handshakeCompleted = false;

        socket.onopen = () => {
          // Send ASP.NET Core SignalR JSON protocol handshake
          const handshake = JSON.stringify({ protocol: 'json', version: 1 }) + RECORD_SEPARATOR;
          socket.send(handshake);
        };

        socket.onmessage = (event: MessageEvent) => {
          const raw = typeof event.data === 'string' ? event.data : '';
          const frames = raw.split(RECORD_SEPARATOR).filter(Boolean);

          for (const frame of frames) {
            this.handleFrame(frame, resolve);
          }
        };

        socket.onerror = () => {
          resolve();
        };

        socket.onclose = () => {
          this.stopPing();
          this.handshakeCompleted = false;
          this.ws = null;
          if (this.shouldReconnect) {
            this.scheduleReconnect();
          } else {
            this.updateState('disconnected');
          }
          resolve();
        };
      } catch {
        this.updateState('disconnected');
        resolve();
      }
    });
  }

  public disconnect(): void {
    this.shouldReconnect = false;
    this.reconnectAttempts = 0;
    if (this.reconnectTimer) {
      clearTimeout(this.reconnectTimer);
      this.reconnectTimer = null;
    }
    this.stopPing();
    if (this.ws) {
      this.ws.close();
      this.ws = null;
    }
    this.handshakeCompleted = false;
    this.updateState('disconnected');
  }

  public joinClinicQueue(clinicId: string): void {
    if (!clinicId) return;
    this.joinedClinicIds.add(clinicId);
    this.invoke('JoinClinicQueue', [clinicId]);
  }

  public leaveClinicQueue(clinicId: string): void {
    if (!clinicId) return;
    this.joinedClinicIds.delete(clinicId);
    this.invoke('LeaveClinicQueue', [clinicId]);
  }

  public joinDoctorQueue(doctorId: string): void {
    if (!doctorId) return;
    this.joinedDoctorIds.add(doctorId);
    this.invoke('JoinDoctorQueue', [doctorId]);
  }

  public leaveDoctorQueue(doctorId: string): void {
    if (!doctorId) return;
    this.joinedDoctorIds.delete(doctorId);
    this.invoke('LeaveDoctorQueue', [doctorId]);
  }

  private invoke(target: string, args: unknown[]): void {
    if (!this.ws || this.ws.readyState !== WebSocket.OPEN || !this.handshakeCompleted) {
      return;
    }
    const payload = JSON.stringify({ type: 1, target, arguments: args }) + RECORD_SEPARATOR;
    this.ws.send(payload);
  }

  private handleFrame(frame: string, onReady: () => void): void {
    let parsed: SignalRInvocationMessage;
    try {
      parsed = JSON.parse(frame) as SignalRInvocationMessage;
    } catch {
      return;
    }

    // First empty JSON object {} acknowledges SignalR handshake
    if (!this.handshakeCompleted && parsed.type === undefined) {
      if (parsed.error) {
        this.disconnect();
        onReady();
        return;
      }
      this.handshakeCompleted = true;
      this.reconnectAttempts = 0;
      this.updateState('connected');
      this.startPing();
      this.rejoinGroups();
      onReady();
      return;
    }

    // Type 1 = Invocation from server
    if (parsed.type === 1 && parsed.target && Array.isArray(parsed.arguments)) {
      const firstArg = parsed.arguments[0];
      switch (parsed.target) {
        case 'PatientCalled':
          if (firstArg && this.listeners.onPatientCalled) {
            this.listeners.onPatientCalled(firstArg as PatientCalledBroadcastDto);
          }
          break;
        case 'QueueStateChanged':
          if (firstArg && this.listeners.onQueueStateChanged) {
            this.listeners.onQueueStateChanged(firstArg as QueueStateChangedBroadcastDto);
          }
          break;
        case 'DoctorQueueUpdated':
          if (firstArg && this.listeners.onDoctorQueueUpdated) {
            this.listeners.onDoctorQueueUpdated(firstArg as DoctorQueueSummaryResponse);
          }
          break;
        default:
          break;
      }
    }
  }

  private rejoinGroups(): void {
    this.joinedClinicIds.forEach((clinicId) => {
      this.invoke('JoinClinicQueue', [clinicId]);
    });
    this.joinedDoctorIds.forEach((doctorId) => {
      this.invoke('JoinDoctorQueue', [doctorId]);
    });
  }

  private startPing(): void {
    this.stopPing();
    this.pingTimer = setInterval(() => {
      if (this.ws && this.ws.readyState === WebSocket.OPEN) {
        this.ws.send(JSON.stringify({ type: 6 }) + RECORD_SEPARATOR);
      }
    }, 15000);
  }

  private stopPing(): void {
    if (this.pingTimer) {
      clearInterval(this.pingTimer);
      this.pingTimer = null;
    }
  }

  private scheduleReconnect(): void {
    if (this.reconnectTimer) return;
    this.reconnectAttempts += 1;
    this.updateState('reconnecting');
    const delayMs = Math.min(1000 * Math.pow(2, this.reconnectAttempts - 1), 15000);
    this.reconnectTimer = setTimeout(() => {
      this.reconnectTimer = null;
      if (this.shouldReconnect) {
        void this.connect();
      }
    }, delayMs);
  }

  private updateState(next: SignalRConnectionState): void {
    this.state = next;
    this.listeners.onConnectionStateChange?.(next);
  }
}

export const queueSignalRClient = new LiveQueueSignalRClient('/hubs/live-queue');
