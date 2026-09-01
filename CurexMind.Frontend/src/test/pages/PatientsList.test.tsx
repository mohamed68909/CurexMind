import React from 'react'
import { describe, it, expect, beforeEach, vi } from 'vitest'
import { render, screen, fireEvent, waitFor } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import { PatientsList } from '../../pages/PatientsList'
import { apiClient } from '../../api/apiClient'

vi.mock('../../api/apiClient', () => ({
  apiClient: {
    get: vi.fn(),
    delete: vi.fn(),
  },
}))

vi.mock('sweetalert2', () => ({
  default: {
    fire: vi.fn().mockResolvedValue({ isConfirmed: true }),
  },
}))

describe('PatientsList Page', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  it('renders loading state initially and then displays patient records', async () => {
    const mockData = {
      data: {
        items: [
          {
            id: 'p12345-67890',
            fullName: 'Jane Doe',
            phoneNumber: '01011112222',
            gender: 2,
            age: 28,
            address: '123 Health Ave',
          },
          {
            id: 'p99999-00000',
            fullName: 'John Smith',
            phoneNumber: '01033334444',
            gender: 1,
            age: 45,
            address: '456 Medical Way',
          },
        ],
        totalPages: 1,
        totalCount: 2,
      },
    }
    vi.mocked(apiClient.get).mockResolvedValueOnce(mockData)

    render(
      <MemoryRouter>
        <PatientsList />
      </MemoryRouter>
    )

    expect(screen.getByText(/Loading patients/i)).toBeInTheDocument()

    await waitFor(() => {
      expect(screen.getByText('Jane Doe')).toBeInTheDocument()
      expect(screen.getByText('John Smith')).toBeInTheDocument()
    })

    expect(screen.getAllByText('Female').length).toBeGreaterThanOrEqual(1)
    expect(screen.getAllByText('Male').length).toBeGreaterThanOrEqual(1)
  })

  it('filters patients based on search input', async () => {
    const mockData = {
      data: {
        items: [
          { id: '1', fullName: 'Alice Johnson', phoneNumber: '01011111111', gender: 2, age: 30, address: 'City A' },
          { id: '2', fullName: 'Bob Williams', phoneNumber: '01022222222', gender: 1, age: 40, address: 'City B' },
        ],
        totalPages: 1,
        totalCount: 2,
      },
    }
    vi.mocked(apiClient.get).mockResolvedValueOnce(mockData)

    render(
      <MemoryRouter>
        <PatientsList />
      </MemoryRouter>
    )

    await waitFor(() => {
      expect(screen.getByText('Alice Johnson')).toBeInTheDocument()
      expect(screen.getByText('Bob Williams')).toBeInTheDocument()
    })

    // Type in search box
    fireEvent.change(screen.getByPlaceholderText(/Search by name or phone/i), {
      target: { value: 'Alice' },
    })

    expect(screen.getByText('Alice Johnson')).toBeInTheDocument()
    expect(screen.queryByText('Bob Williams')).not.toBeInTheDocument()
  })

  it('displays error message when API call fails', async () => {
    vi.mocked(apiClient.get).mockRejectedValueOnce(new Error('Network error'))

    render(
      <MemoryRouter>
        <PatientsList />
      </MemoryRouter>
    )

    await waitFor(() => {
      expect(screen.getByText(/Failed to retrieve data/i)).toBeInTheDocument()
    })
  })
})
