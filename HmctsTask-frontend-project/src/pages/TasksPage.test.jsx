import { render, screen, waitFor, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import * as tasksApi from '../services/tasks'
import TasksPage from './TasksPage'

vi.mock('../services/tasks', () => ({
  getAllTasks: vi.fn(),
  deleteTask: vi.fn(),
  updateTaskStatus: vi.fn(),
}))

function setup() {
  return render(
    <MemoryRouter>
      <TasksPage />
    </MemoryRouter>
  )
}

describe('TasksPage', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  it('renders tasks from API', async () => {
    tasksApi.getAllTasks.mockResolvedValueOnce([
      { id: 1, title: 'A', status: 0, dueDateTime: new Date(Date.now()+3600_000).toISOString() },
      { id: 2, title: 'B', status: 2, dueDateTime: new Date(Date.now()+7200_000).toISOString() },
    ])

    setup()

    expect(screen.getByText(/loading/i)).toBeInTheDocument()

    await waitFor(() => {
      expect(screen.getByText('A')).toBeInTheDocument()
      expect(screen.getByText('B')).toBeInTheDocument()
    })
  })

  it('deletes a task when Delete is clicked', async () => {
    const user = userEvent.setup()
    // Mock initial tasks load
    tasksApi.getAllTasks.mockResolvedValueOnce([
      { id: 1, title: 'Task X', status: 0, dueDateTime: new Date().toISOString() },
    ])
    // Mock tasks load after delete
    tasksApi.getAllTasks.mockResolvedValueOnce([])
    tasksApi.deleteTask.mockResolvedValueOnce()

    // Stub confirm to true
    const confirmSpy = vi.spyOn(window, 'confirm').mockReturnValue(true)

    setup()

    await screen.findByText('Task X')

    const row = screen.getByText('Task X').closest('tr')
    const delBtn = within(row).getByRole('button', { name: /delete/i })
    await user.click(delBtn)

    expect(tasksApi.deleteTask).toHaveBeenCalledWith(1)
    
    await waitFor(() => {
      expect(screen.queryByText('Task X')).not.toBeInTheDocument()
    })

    confirmSpy.mockRestore()
  })

  it('advances status when Advance is clicked', async () => {
    const user = userEvent.setup()
    // Mock initial tasks load
    tasksApi.getAllTasks.mockResolvedValueOnce([
      { id: 5, title: 'Adv', status: 0, dueDateTime: new Date().toISOString() },
    ])
    // Mock tasks load after status update
    tasksApi.getAllTasks.mockResolvedValueOnce([
      { id: 5, title: 'Adv', status: 1, dueDateTime: new Date().toISOString() },
    ])
    tasksApi.updateTaskStatus.mockResolvedValueOnce({})

    setup()

    await screen.findByText('Adv')

    const row = screen.getByText('Adv').closest('tr')
    const advBtn = within(row).getByRole('button', { name: /advance/i })
    await user.click(advBtn)

    expect(tasksApi.updateTaskStatus).toHaveBeenCalledWith(5, 1)
    
    await waitFor(() => {
      const badge = screen.getByText('In Progress')
      expect(badge).toBeInTheDocument()
    })
  })
})
