import { useState } from 'react'

export default function TaskForm({ onSubmit, initial }) {
  const [title, setTitle] = useState(initial?.title ?? '')
  const [description, setDescription] = useState(initial?.description ?? '')
  const [dueDateTime, setDueDateTime] = useState(
    initial?.dueDateTime ?? new Date(Date.now() + 3600_000).toISOString().slice(0, 16)
  )
  const [submitting, setSubmitting] = useState(false)
  const [error, setError] = useState(null)

  const handleSubmit = async (e) => {
    e.preventDefault()
    setSubmitting(true)
    setError(null)
    try {
      await onSubmit({
        title,
        description,
        dueDateTime: new Date(dueDateTime).toISOString(),
      })
    } catch (err) {
      setError(err?.message || 'Failed to save task')
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <form onSubmit={handleSubmit} className="card">
      <label>
        <span>Title</span>
        <input value={title} onChange={(e) => setTitle(e.target.value)} required maxLength={200} />
      </label>
      <label>
        <span>Description</span>
        <textarea value={description} onChange={(e) => setDescription(e.target.value)} maxLength={1000} />
      </label>
      <label>
        <span>Due</span>
        <input type="datetime-local" value={dueDateTime} onChange={(e) => setDueDateTime(e.target.value)} required />
      </label>
      {error && <p className="error">{error}</p>}
      <button type="submit" disabled={submitting}>{submitting ? 'Saving…' : 'Save Task'}</button>
    </form>
  )
}
