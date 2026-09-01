import React from 'react'
import { describe, it, expect, beforeEach } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter, Routes, Route } from 'react-router-dom'
import { ProtectedRoute } from '../../components/ProtectedRoute'
import { useAuthStore } from '../../store/authStore'

describe('ProtectedRoute', () => {
  beforeEach(() => {
    localStorage.clear()
    useAuthStore.setState({
      isAuthenticated: false,
      token: null,
      roles: [],
      userId: null,
    })
  })

  it('redirects unauthenticated user to /login', () => {
    render(
      <MemoryRouter initialEntries={['/protected']}>
        <Routes>
          <Route path="/login" element={<div>Login Page</div>} />
          <Route element={<ProtectedRoute />}>
            <Route path="/protected" element={<div>Protected Content</div>} />
          </Route>
        </Routes>
      </MemoryRouter>
    )

    expect(screen.getByText('Login Page')).toBeInTheDocument()
    expect(screen.queryByText('Protected Content')).not.toBeInTheDocument()
  })

  it('renders protected content when user is authenticated with no role restrictions', () => {
    useAuthStore.setState({
      isAuthenticated: true,
      token: 'valid-token',
      roles: ['Patient'],
    })

    render(
      <MemoryRouter initialEntries={['/protected']}>
        <Routes>
          <Route path="/login" element={<div>Login Page</div>} />
          <Route element={<ProtectedRoute />}>
            <Route path="/protected" element={<div>Protected Content</div>} />
          </Route>
        </Routes>
      </MemoryRouter>
    )

    expect(screen.getByText('Protected Content')).toBeInTheDocument()
  })

  it('redirects to /unauthorized when user does not have the required role', () => {
    useAuthStore.setState({
      isAuthenticated: true,
      token: 'valid-token',
      roles: ['Patient'],
    })

    render(
      <MemoryRouter initialEntries={['/admin-only']}>
        <Routes>
          <Route path="/unauthorized" element={<div>Unauthorized Page</div>} />
          <Route element={<ProtectedRoute allowedRoles={['Admin', 'Doctor']} />}>
            <Route path="/admin-only" element={<div>Admin Content</div>} />
          </Route>
        </Routes>
      </MemoryRouter>
    )

    expect(screen.getByText('Unauthorized Page')).toBeInTheDocument()
    expect(screen.queryByText('Admin Content')).not.toBeInTheDocument()
  })

  it('allows access when user possesses at least one of the allowed roles', () => {
    useAuthStore.setState({
      isAuthenticated: true,
      token: 'valid-token',
      roles: ['Doctor'],
    })

    render(
      <MemoryRouter initialEntries={['/management']}>
        <Routes>
          <Route path="/unauthorized" element={<div>Unauthorized Page</div>} />
          <Route element={<ProtectedRoute allowedRoles={['Admin', 'Doctor', 'Receptionist']} />}>
            <Route path="/management" element={<div>Management Content</div>} />
          </Route>
        </Routes>
      </MemoryRouter>
    )

    expect(screen.getByText('Management Content')).toBeInTheDocument()
  })
})
