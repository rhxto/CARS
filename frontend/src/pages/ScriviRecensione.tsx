import { useState, type FormEvent } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { creaRecensione } from '../api/recensioni'
import { messaggioErrore } from '../api/client'

export function ScriviRecensione() {
  const { id } = useParams()
  const viaggioId = Number(id)
  const navigate = useNavigate()
  const [destinatario, setDestinatario] = useState('')
  const [voto, setVoto] = useState(5)
  const [commento, setCommento] = useState('')
  const [errore, setErrore] = useState<string | null>(null)
  const [ok, setOk] = useState(false)

  const submit = async (e: FormEvent) => {
    e.preventDefault()
    setErrore(null)
    try {
      await creaRecensione({ viaggioId, usernameDestinatario: destinatario, voto, commento: commento || null })
      setOk(true)
      setTimeout(() => navigate(`/utenti/${destinatario}`), 800)
    } catch (err) {
      setErrore(messaggioErrore(err))
    }
  }

  return (
    <>
      <h1>Scrivi una recensione</h1>
      <p className="muted">Per il viaggio #{viaggioId}. Puoi recensire solo chi ha condiviso con te un viaggio completato.</p>
      {ok && <div className="successo">Recensione inviata!</div>}
      {errore && <div className="errore">{errore}</div>}
      <form onSubmit={submit}>
        <label>Username destinatario</label>
        <input value={destinatario} onChange={(e) => setDestinatario(e.target.value)} required />
        <label>Voto</label>
        <select value={voto} onChange={(e) => setVoto(Number(e.target.value))}>
          {[1, 2, 3, 4, 5].map((n) => <option key={n} value={n}>{n} ★</option>)}
        </select>
        <label>Commento</label>
        <textarea value={commento} onChange={(e) => setCommento(e.target.value)} rows={3} />
        <div style={{ marginTop: '0.8rem' }}><button>Invia</button></div>
      </form>
    </>
  )
}
