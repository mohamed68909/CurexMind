import React from 'react'
import { describe, it, expect, beforeEach, vi } from 'vitest'
import { render, screen, waitFor } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import { InvoicesList } from '../../pages/InvoicesList'
import { apiClient } from '../../api/apiClient'

vi.mock('../../api/apiClient', () => ({
  apiClient: {
    get: vi.fn(),
  },
}))

describe('InvoicesList Page', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  it('renders loading state and then populates invoices list', async () => {
    const mockInvoices = {
      data: [
        {
          id: 'inv-12345678-abc',
          patientName: 'Kareem Tarek',
          doctorName: 'Dr. Mona',
          amountEGP: 750,
          invoiceDate: '2026-08-20T12:00:00Z',
          status: 'Paid',
        },
        {
          id: 'inv-87654321-xyz',
          patientName: 'Salma Hassan',
          doctorName: 'Dr. Youssef',
          amountEGP: 1200,
          invoiceDate: '2026-08-22T15:00:00Z',
          status: 'Unpaid',
        },
      ],
    }
    vi.mocked(apiClient.get).mockResolvedValueOnce(mockInvoices)

    render(
      <MemoryRouter>
        <InvoicesList />
      </MemoryRouter>
    )

    expect(screen.getByText(/Loading billing registry/i)).toBeInTheDocument()

    await waitFor(() => {
      expect(screen.getByText('Kareem Tarek')).toBeInTheDocument()
      expect(screen.getByText('Salma Hassan')).toBeInTheDocument()
      expect(screen.getByText('750 EGP')).toBeInTheDocument()
      expect(screen.getByText('1,200 EGP')).toBeInTheDocument()
    })

    expect(screen.getByText('Paid')).toBeInTheDocument()
    expect(screen.getByText('Unpaid')).toBeInTheDocument()
  })

  it('renders notice when invoices list is empty', async () => {
    vi.mocked(apiClient.get).mockResolvedValueOnce({ data: [] })

    render(
      <MemoryRouter>
        <InvoicesList />
      </MemoryRouter>
    )

    await waitFor(() => {
      expect(screen.getByText(/No invoices issued yet/i)).toBeInTheDocument()
    })
  })
})
