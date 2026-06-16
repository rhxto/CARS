import { useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { Lock, Mail, User } from 'lucide-react'
import { useAuth } from '../auth/AuthContext'
import { messaggioErrore } from '../api/client'
import { Brand, Campo } from '../components/ui'

export function Registrazione() {
  const { registra } = useAuth()
  const navigate = useNavigate()
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [email, setEmail] = useState('')
  const [nome, setNome] = useState('')
  const [cognome, setCognome] = useState('')
  const [errore, setErrore] = useState<string | null>(null)
  const [invio, setInvio] = useState(false)

  const submit = async (e: FormEvent) => {
    e.preventDefault()
    setErrore(null)
    setInvio(true)
    try {
      await registra({ username, password, email, nome, cognome })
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
      <h1 className="center" style={{ fontSize: 20 }}>Crea il tuo account</h1>
      {errore && <div className="errore">{errore}</div>}
      <form onSubmit={submit} style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
        <Campo icon={<User size={15} />} label="Username" value={username} onChange={(e) => setUsername(e.target.value)} required />
        <Campo icon={<Lock size={15} />} label="Password" type="password" value={password} onChange={(e) => setPassword(e.target.value)} required />
        <Campo icon={<Mail size={15} />} label="E-mail" type="email" value={email} onChange={(e) => setEmail(e.target.value)} required />
        <div className="due">
          <Campo icon={<User size={15} />} label="Nome" value={nome} onChange={(e) => setNome(e.target.value)} required />
          <Campo icon={<User size={15} />} label="Cognome" value={cognome} onChange={(e) => setCognome(e.target.value)} required />
        </div>
        <p className="muted" style={{ fontSize: 12 }}>Password: minimo 8 caratteri, una maiuscola e un carattere speciale.</p>
        <button className="btn" disabled={invio}>{invio ? '…' : 'Registrati'}</button>
      </form>
      <p className="muted center" style={{ fontSize: 13 }}>Hai già un account? <Link to="/login">Accedi</Link></p>
    </div>
  )
}
