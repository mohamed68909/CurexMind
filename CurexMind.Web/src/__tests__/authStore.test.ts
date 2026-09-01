import { describe, it, expect, beforeEach } from 'vitest';
import { useAuthStore } from '../store/authStore';

// Create a valid base64-encoded mock JWT token
const createMockJwt = (payloadObj: Record<string, any>) => {
  const header = btoa(JSON.stringify({ alg: 'HS256', typ: 'JWT' }));
  const payload = btoa(JSON.stringify(payloadObj));
  return `${header}.${payload}.signature`;
};

describe('useAuthStore', () => {
  beforeEach(() => {
    localStorage.clear();
    useAuthStore.setState({
      isAuthenticated: false,
      isHydrated: true,
      token: null,
      userId: null,
      email: null,
      fullName: null,
      roles: [],
      patientId: null,
      doctorId: null,
    });
  });

  it('should initialize with default unauthenticated state', () => {
    const state = useAuthStore.getState();
    expect(state.token).toBeNull();
    expect(state.isAuthenticated).toBe(false);
    expect(state.roles).toEqual([]);
  });

  it('should set authentication tokens and update state on login', () => {
    const validToken = createMockJwt({
      sub: 'user-123',
      email: 'doctor@curexmind.com',
      fullName: 'Dr. Ahmed Hassan',
      role: 'Doctor',
      doctorId: 'doc-001',
    });

    useAuthStore.getState().login(validToken, 'mock.refresh.token', 'Dr. Ahmed Hassan');

    const state = useAuthStore.getState();
    expect(state.isAuthenticated).toBe(true);
    expect(state.token).toBe(validToken);
    expect(state.fullName).toBe('Dr. Ahmed Hassan');
    expect(state.roles).toEqual(['Doctor']);
    expect(state.doctorId).toBe('doc-001');
    expect(localStorage.getItem('token')).toBe(validToken);
    expect(localStorage.getItem('refreshToken')).toBe('mock.refresh.token');
  });

  it('should clear authentication state on logout', () => {
    const validToken = createMockJwt({ sub: 'user-1' });
    useAuthStore.getState().login(validToken, 'mock.refresh', 'Admin');
    expect(useAuthStore.getState().isAuthenticated).toBe(true);

    useAuthStore.getState().logout();

    const state = useAuthStore.getState();
    expect(state.token).toBeNull();
    expect(state.isAuthenticated).toBe(false);
    expect(localStorage.getItem('token')).toBeNull();
  });
});
