import { useEffect, useMemo, useState } from 'react'
import { Link } from 'react-router-dom'
import { getAllTasks, deleteTask, updateTaskStatus } from '../services/tasks'

const statusLabel = {
  0: 'Pending',
  1: 'In Progress',
  2: 'Completed',
  3: 'Cancelled',
}

export default function TasksPage() {
  const [tasks, setTasks] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)

  async function load() {
    setLoading(true)
    setError(null)
    try {
      const data = await getAllTasks()
      setTasks(data)
    } catch (e) {
      setError('Failed to load tasks')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { load() }, [])

  async function onDelete(id) {
    if (!confirm('Delete this task?')) return
    await deleteTask(id)
    await load()
  }

  async function onAdvance(id, current) {
    const next = Math.min(3, current + 1)
    await updateTaskStatus(id, next)
    await load()
  }

  if (loading) return <p>Loading…</p>
  if (error) return <p className="error">{error}</p>

  return (
    <div className="card">
      <div className="list-header">
        <h2>Tasks</h2>
        <Link className="btn" to="/tasks/new">+ New Task</Link>
      </div>
      {tasks.length === 0 ? (
        <p>No tasks yet.</p>
      ) : (
        <table className="table">
          <thead>
            <tr>
              <th>Title</th>
              <th>Status</th>
              <th>Due</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {tasks.map(t => (
              <tr key={t.id}>
                <td>{t.title}</td>
                <td><span className={`badge status-${t.status}`}>{statusLabel[t.status]}</span></td>
                <td>{new Date(t.dueDateTime).toLocaleString()}</td>
                <td className="row-actions">
                  <Link className="btn" to={`/tasks/${t.id}/edit`}>Edit</Link>
                  <button className="btn danger" onClick={() => onDelete(t.id)}>Delete</button>
                  <button className="btn" disabled={t.status >= 2} onClick={() => onAdvance(t.id, t.status)}>Advance</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  )
}
