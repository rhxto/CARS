import { useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import { messaggioErrore } from '../api/client'

export function Login() {
  const { login } = useAuth()
  const navigate = useNavigate()
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [errore, setErrore] = useState<string | null>(null)
  const [invio, setInvio] = useState(false)

  const submit = async (e: FormEvent) => {
    e.preventDefault()
    setErrore(null)
    setInvio(true)
    try {
      await login(username, password)
      navigate('/')
    } catch (err) {
      setErrore(messaggioErrore(err))
    } finally {
      setInvio(false)
    }
  }

  return (
    <>
      <h1>Accedi</h1>
      {errore && <div className="errore">{errore}</div>}
      <form onSubmit={submit}>
        <label>Username</label>
        <input value={username} onChange={(e) => setUsername(e.target.value)} required />
        <label>Password</label>
        <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} required />
        <div style={{ marginTop: '1rem' }}>
          <button disabled={invio}>{invio ? '…' : 'Accedi'}</button>
        </div>
      </form>
      <p className="muted">Non hai un account? <Link to="/registrazione">Registrati</Link></p>
    </>
  )
}
