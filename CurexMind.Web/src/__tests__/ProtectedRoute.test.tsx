import { describe, it, expect, vi, beforeEach } from 'vitest';
import React from 'react';
import { render, screen, waitFor } from '@testing-library/react';
import { ProtectedRoute } from '../components/ProtectedRoute';
import { useAuthStore } from '../store/authStore';

const replaceMock = vi.fn();
vi.mock('next/navigation', () => ({
  useRouter: () => ({
    push: vi.fn(),
    replace: replaceMock,
  }),
}));

function createUtf8Jwt(payload: Record<string, unknown>): string {
  const encode = (obj: Record<string, unknown>) =>
    Buffer.from(JSON.stringify(obj), 'utf-8')
      .toString('base64')
      .replace(/=/g, '')
      .replace(/\+/g, '-')
      .replace(/\//g, '_');

  return `${encode({ alg: 'HS256', typ: 'JWT' })}.${encode(payload)}.signature`;
}

describe('ProtectedRoute Component', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    localStorage.clear();
  });

  it('renders children when authenticated with allowed role', () => {
    localStorage.setItem('token', 'mock.token');
    useAuthStore.setState({
      isAuthenticated: true,
      token: 'mock.token',
      roles: ['Admin'],
      isHydrated: true,
    });

    render(
      <ProtectedRoute allowedRoles={['Admin']}>
        <div>Protected Management View</div>
      </ProtectedRoute>
    );

    expect(screen.getByText('Protected Management View')).toBeInTheDocument();
  });

  it('allows Manager role into management routes', () => {
    localStorage.setItem('token', 'mock.token');
    useAuthStore.setState({
      isAuthenticated: true,
      token: 'mock.token',
      roles: ['Manager'],
      isHydrated: true,
    });

    render(
      <ProtectedRoute allowedRoles={['Admin', 'Manager', 'Receptionist', 'Doctor']}>
        <div>Manager Dashboard View</div>
      </ProtectedRoute>
    );

    expect(screen.getByText('Manager Dashboard View')).toBeInTheDocument();
    expect(replaceMock).not.toHaveBeenCalled();
  });

  it('decodes UTF-8 Arabic JWT claims safely without crashing', () => {
    const arabicJwt = createUtf8Jwt({
      fullName: 'أحمد محمود',
      role: 'Manager',
    });
    localStorage.setItem('token', arabicJwt);
    useAuthStore.setState({
      isAuthenticated: true,
      token: arabicJwt,
      roles: [],
      isHydrated: true,
    });

    render(
      <ProtectedRoute allowedRoles={['Admin', 'Manager', 'Receptionist', 'Doctor']}>
        <div>UTF8 Protected Content</div>
      </ProtectedRoute>
    );

    expect(screen.getByText('UTF8 Protected Content')).toBeInTheDocument();
    expect(replaceMock).not.toHaveBeenCalled();
  });

  it('redirects to /login and does NOT render children when not authenticated', async () => {
    useAuthStore.setState({
      isAuthenticated: false,
      token: null,
      roles: [],
      isHydrated: true,
    });

    render(
      <ProtectedRoute>
        <div>Should Not Render</div>
      </ProtectedRoute>
    );

    expect(screen.queryByText('Should Not Render')).not.toBeInTheDocument();
    await waitFor(() => {
      expect(replaceMock).toHaveBeenCalledWith('/login');
    });
  });

  it('redirects to /unauthorized and does NOT render children when user lacks allowed role', async () => {
    localStorage.setItem('token', 'mock.token');
    useAuthStore.setState({
      isAuthenticated: true,
      token: 'mock.token',
      roles: ['Patient'],
      isHydrated: true,
    });

    render(
      <ProtectedRoute allowedRoles={['Admin', 'Manager', 'Receptionist', 'Doctor']}>
        <div>Should Not Render</div>
      </ProtectedRoute>
    );

    expect(screen.queryByText('Should Not Render')).not.toBeInTheDocument();
    await waitFor(() => {
      expect(replaceMock).toHaveBeenCalledWith('/unauthorized');
    });
  });
});
