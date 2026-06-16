import { useState, type ChangeEvent, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import { messaggioErrore } from '../api/client'

export function Registrazione() {
  const { registra } = useAuth()
  const navigate = useNavigate()
  const [f, setF] = useState({ username: '', password: '', email: '', nome: '', cognome: '' })
  const [errore, setErrore] = useState<string | null>(null)
  const [invio, setInvio] = useState(false)

  const set = (k: keyof typeof f) => (e: ChangeEvent<HTMLInputElement>) => setF({ ...f, [k]: e.target.value })

  const submit = async (e: FormEvent) => {
    e.preventDefault()
    setErrore(null)
    setInvio(true)
    try {
      await registra(f)
      navigate('/')
    } catch (err) {
      setErrore(messaggioErrore(err))
    } finally {
      setInvio(false)
    }
  }

  return (
    <>
      <h1>Registrati</h1>
      {errore && <div className="errore">{errore}</div>}
      <form onSubmit={submit}>
        <label>Username</label>
        <input value={f.username} onChange={set('username')} required />
        <label>Password</label>
        <input type="password" value={f.password} onChange={set('password')} required />
        <label>Email</label>
        <input type="email" value={f.email} onChange={set('email')} required />
        <div className="row">
          <div><label>Nome</label><input value={f.nome} onChange={set('nome')} required /></div>
          <div><label>Cognome</label><input value={f.cognome} onChange={set('cognome')} required /></div>
        </div>
        <p className="muted">Password: minimo 8 caratteri, una maiuscola e un carattere speciale.</p>
        <button disabled={invio}>{invio ? '…' : 'Registrati'}</button>
      </form>
      <p className="muted">Hai già un account? <Link to="/login">Accedi</Link></p>
    </>
  )
}
