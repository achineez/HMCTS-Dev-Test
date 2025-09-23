import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { getTaskById, updateTaskStatus } from '../services/tasks'

const statusOptions = [
  { value: 0, label: 'Pending' },
  { value: 1, label: 'In Progress' },
  { value: 2, label: 'Completed' },
  { value: 3, label: 'Cancelled' },
]

export default function EditTaskPage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const [task, setTask] = useState(null)
  const [status, setStatus] = useState(0)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)

  useEffect(() => {
    async function load() {
      try {
        const data = await getTaskById(Number(id))
        setTask(data)
        setStatus(data.status)
      } catch (e) {
        setError('Failed to load task')
      } finally {
        setLoading(false)
      }
    }
    load()
  }, [id])

  async function handleSave(e) {
    e.preventDefault()
    try {
      await updateTaskStatus(Number(id), Number(status))
      navigate('/')
    } catch (e) {
      setError('Failed to update task')
    }
  }

  if (loading) return <p>Loading…</p>
  if (error) return <p className="error">{error}</p>
  if (!task) return <p>Task not found</p>

  return (
    <div>
      <h2>Edit Task Status</h2>
      <form onSubmit={handleSave} className="card">
        <div className="field">
          <label htmlFor="task-title">Title</label>
          <input id="task-title" value={task.title} disabled />
        </div>
        <div className="field">
          <label htmlFor="task-status">Status</label>
          <select id="task-status" value={status} onChange={(e) => setStatus(e.target.value)}>
            {statusOptions.map(o => (
              <option key={o.value} value={o.value}>{o.label}</option>
            ))}
          </select>
        </div>
        <div className="row-actions">
          <button className="btn" type="submit">Save</button>
          <button className="btn" type="button" onClick={() => navigate(-1)}>Cancel</button>
        </div>
      </form>
    </div>
  )
}
