import { Link, Outlet, useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'

export function Layout() {
  const { utente, logout } = useAuth()
  const navigate = useNavigate()

  const esci = () => {
    logout()
    navigate('/login')
  }

  return (
    <>
      <nav className="navbar">
        <Link to="/" className="brand">CARS</Link>
        <div className="nav-links">
          <Link to="/">Cerca</Link>
          {utente && <Link to="/crea-viaggio">Pubblica</Link>}
          {utente && <Link to="/i-miei-viaggi">I miei viaggi</Link>}
          {utente && <Link to="/profilo">Profilo</Link>}
          {utente
            ? <button className="link-btn" onClick={esci}>Esci ({utente.username})</button>
            : <Link to="/login">Accedi</Link>}
        </div>
      </nav>
      <main className="container">
        <Outlet />
      </main>
    </>
  )
}
