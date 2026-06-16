import { useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { Lock, User } from 'lucide-react'
import { useAuth } from '../auth/AuthContext'
import { messaggioErrore } from '../api/client'
import { Brand, Campo } from '../components/ui'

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
    <div className="corpo">
      <div className="center" style={{ margin: '12px 0 2px' }}><Brand size={28} /></div>
      <h1 className="center" style={{ fontSize: 20 }}>Bentornato</h1>
      {errore && <div className="errore">{errore}</div>}
      <form onSubmit={submit} style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
        <Campo icon={<User size={15} />} label="Username" value={username} onChange={(e) => setUsername(e.target.value)} required />
        <Campo icon={<Lock size={15} />} label="Password" type="password" value={password} onChange={(e) => setPassword(e.target.value)} required />
        <button className="btn" disabled={invio}>{invio ? '…' : 'Accedi'}</button>
      </form>
      <p className="muted center" style={{ fontSize: 13 }}>Non hai un account? <Link to="/registrazione">Registrati</Link></p>
    </div>
  )
}
