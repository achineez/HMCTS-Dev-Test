import { api } from './api'

export async function getAllTasks() {
  const res = await api.get('/api/tasks')
  return res.data
}

export async function getTaskById(id) {
  const res = await api.get(`/api/tasks/${id}`)
  return res.data
}

export async function createTask(payload) {
  const res = await api.post('/api/tasks', payload)
  return res.data
}

export async function updateTaskStatus(id, status) {
  const res = await api.patch(`/api/tasks/${id}/status`, { status })
  return res.data
}

export async function deleteTask(id) {
  await api.delete(`/api/tasks/${id}`)
}
