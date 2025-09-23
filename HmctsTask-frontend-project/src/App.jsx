import { NavLink, Route, Routes } from 'react-router-dom'
import TasksPage from './pages/TasksPage'
import NewTaskPage from './pages/NewTaskPage'
import EditTaskPage from './pages/EditTaskPage'
import './styles.css'

export default function App() {
  return (
    <div className="container">
      <header className="header">
        <h1>HMCTS Task Manager</h1>
        <nav>
          <NavLink to="/" end>Tasks</NavLink>
          <NavLink to="/tasks/new">New Task</NavLink>
        </nav>
      </header>
      <main>
        <Routes>
          <Route path="/" element={<TasksPage />} />
          <Route path="/tasks/new" element={<NewTaskPage />} />
          <Route path="/tasks/:id/edit" element={<EditTaskPage />} />
        </Routes>
      </main>
      <footer className="footer">Built with React + Vite</footer>
    </div>
  )
}
