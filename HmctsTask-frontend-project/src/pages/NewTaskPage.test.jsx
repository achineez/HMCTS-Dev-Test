import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router-dom'
import * as tasksApi from '../services/tasks'
import NewTaskPage from './NewTaskPage'

// Mock useNavigate to observe navigation
vi.mock('react-router-dom', async (orig) => {
  const actual = await orig()
  return {
    ...actual,
    useNavigate: () => vi.fn(),
  }
})

vi.mock('../services/tasks', () => ({
  createTask: vi.fn(),
}))

function setup() {
  return render(
    <MemoryRouter initialEntries={["/tasks/new"]}>
      <NewTaskPage />
    </MemoryRouter>
  )
}

describe('NewTaskPage', () => {
  beforeEach(() => vi.clearAllMocks())

  it('submits create form', async () => {
    const user = userEvent.setup()
    tasksApi.createTask.mockResolvedValueOnce({ id: 123 })

    setup()

    const title = screen.getByLabelText(/title/i)
    const desc = screen.getByLabelText(/description/i)
    const due = screen.getByLabelText(/due/i)

    await user.type(title, 'New Task')
    await user.type(desc, 'Some description')
    // due already has a default; keep it

    const save = screen.getByRole('button', { name: /save task/i })
    await user.click(save)

    await waitFor(() => expect(tasksApi.createTask).toHaveBeenCalled())
    const payload = tasksApi.createTask.mock.calls[0][0]
    expect(payload.title).toBe('New Task')
  })
})
