import { Link, Outlet, useNavigate } from 'react-router-dom'
import { Car, LogOut, Plus, User } from 'lucide-react'
import { useAuth } from '../auth/AuthContext'
import { Brand } from './ui'

export function Layout() {
  const { utente, logout } = useAuth()
  const navigate = useNavigate()

  const esci = () => {
    logout()
    navigate('/login')
  }

  return (
    <div className="app">
      <header className="appbar">
        <Link to="/"><Brand size={20} /></Link>
        <div className="appbar-links">
          {utente ? (
            <>
              <Link to="/crea-viaggio" className="appbar-ic" title="Pubblica un viaggio"><Plus size={20} /></Link>
              <Link to="/i-miei-viaggi" className="appbar-ic" title="I miei viaggi"><Car size={20} /></Link>
              <Link to="/profilo" className="avatar" title="Profilo"><User size={17} color="#fff" /></Link>
              <button className="link-btn" onClick={esci} title="Esci"><LogOut size={18} /></button>
            </>
          ) : (
            <Link to="/login">Accedi</Link>
          )}
        </div>
      </header>
      <main className="contenuto">
        <Outlet />
      </main>
    </div>
  )
}
