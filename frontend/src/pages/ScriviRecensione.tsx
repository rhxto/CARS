import { useState, type FormEvent } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { ChevronLeft, Star, User } from 'lucide-react'
import { creaRecensione } from '../api/recensioni'
import { messaggioErrore } from '../api/client'
import { Campo } from '../components/ui'
import { C } from '../lib/tema'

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
      <div className="testata">
        <div className="titolo-back">
          <button className="tondo" onClick={() => navigate(-1)}><ChevronLeft size={17} color={C.ink} /></button>
          <span className="t">Scrivi una recensione</span>
        </div>
      </div>
      <div className="corpo">
        <p className="muted" style={{ fontSize: 12 }}>Per il viaggio #{viaggioId}. Puoi recensire solo chi ha condiviso con te un viaggio completato.</p>
        {ok && <div className="successo">Recensione inviata!</div>}
        {errore && <div className="errore">{errore}</div>}
        <form onSubmit={submit} style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
          <Campo icon={<User size={15} />} label="Username destinatario" value={destinatario} onChange={(e) => setDestinatario(e.target.value)} required />
          <div>
            <label className="lbl">Voto</label>
            <div style={{ display: 'flex', gap: 6 }}>
              {[1, 2, 3, 4, 5].map((n) => (
                <button key={n} type="button" onClick={() => setVoto(n)} className="link-btn" aria-label={`${n} stelle`}>
                  <Star size={28} fill={n <= voto ? C.gold : 'none'} color={n <= voto ? C.gold : C.line} />
                </button>
              ))}
            </div>
          </div>
          <div>
            <label className="lbl">Commento</label>
            <textarea value={commento} onChange={(e) => setCommento(e.target.value)} rows={3} />
          </div>
          <button className="btn">Invia recensione</button>
        </form>
      </div>
    </>
  )
}
