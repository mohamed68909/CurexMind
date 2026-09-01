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

  it('redirects to /login when not authenticated', async () => {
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

    await waitFor(() => {
      expect(replaceMock).toHaveBeenCalledWith('/login');
    });
  });

  it('redirects to /unauthorized when user does not have allowed role', async () => {
    localStorage.setItem('token', 'mock.token');
    useAuthStore.setState({
      isAuthenticated: true,
      token: 'mock.token',
      roles: ['Patient'],
      isHydrated: true,
    });

    render(
      <ProtectedRoute allowedRoles={['Admin', 'Receptionist']}>
        <div>Should Not Render</div>
      </ProtectedRoute>
    );

    await waitFor(() => {
      expect(replaceMock).toHaveBeenCalledWith('/unauthorized');
    });
  });
});
