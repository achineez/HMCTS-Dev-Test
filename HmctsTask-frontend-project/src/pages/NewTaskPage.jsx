import { useNavigate } from 'react-router-dom'
import TaskForm from '../components/TaskForm'
import { createTask } from '../services/tasks'

export default function NewTaskPage() {
  const navigate = useNavigate()

  async function handleCreate(payload) {
    await createTask(payload)
    navigate('/')
  }

  return (
    <div>
      <h2>Create Task</h2>
      <TaskForm onSubmit={handleCreate} />
    </div>
  )
}
