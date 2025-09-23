import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import * as tasksApi from '../services/tasks'
import EditTaskPage from './EditTaskPage'

// Mock navigate so we don't actually change location
vi.mock('react-router-dom', async (orig) => {
  const actual = await orig()
  return {
    ...actual,
    useNavigate: () => vi.fn(),
  }
})

vi.mock('../services/tasks', () => ({
  getTaskById: vi.fn(),
  updateTaskStatus: vi.fn(),
}))

function setup({ id = '7' } = {}) {
  return render(
    <MemoryRouter initialEntries={[`/tasks/${id}/edit`] }>
      <Routes>
        <Route path="/tasks/:id/edit" element={<EditTaskPage />} />
      </Routes>
    </MemoryRouter>
  )
}

describe('EditTaskPage', () => {
  beforeEach(() => vi.clearAllMocks())

  it('loads task and allows status change', async () => {
    tasksApi.getTaskById.mockResolvedValueOnce({
      id: 7,
      title: 'Sample',
      status: 0,
      dueDateTime: new Date().toISOString(),
    })
    tasksApi.updateTaskStatus.mockResolvedValueOnce({})

    setup({ id: '7' })

    // Wait for task to load
    await screen.findByDisplayValue('Sample')

    const select = screen.getByLabelText(/status/i)
    await userEvent.selectOptions(select, '1') // In Progress

    const save = screen.getByRole('button', { name: /save/i })
    await userEvent.click(save)

    await waitFor(() => expect(tasksApi.updateTaskStatus).toHaveBeenCalledWith(7, 1))
  })
})
