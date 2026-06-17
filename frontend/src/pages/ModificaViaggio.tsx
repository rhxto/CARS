import { useEffect, useState, type FormEvent } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { Calendar, ChevronLeft, Euro } from 'lucide-react'
import { dettaglio, modificaViaggio } from '../api/viaggi'
import { messaggioErrore } from '../api/client'
import { useAuth } from '../auth/AuthContext'
import { euro, perInputDataOra } from '../lib/format'
import { Campo } from '../components/ui'
import { C } from '../lib/tema'

const QUOTA = 1.1 // prezzo finale = prezzo base + 10%

export function ModificaViaggio() {
  const { id } = useParams()
  const viaggioId = Number(id)
  const navigate = useNavigate()
  const { utente } = useAuth()
  const [quando, setQuando] = useState('')
  const [prezzo, setPrezzo] = useState(0)
  const [info, setInfo] = useState('')
  const [stato, setStato] = useState<string | null>(null)
  const [conducente, setConducente] = useState<string | null>(null)
  const [errore, setErrore] = useState<string | null>(null)
  const [invio, setInvio] = useState(false)
  const [caricato, setCaricato] = useState(false)

  useEffect(() => {
    dettaglio(viaggioId).then((v) => {
      setQuando(perInputDataOra(v.dataOraPartenza))
      setPrezzo(Math.round((v.prezzo / QUOTA) * 100) / 100) // mostra il prezzo base
      setInfo(v.informazioniAggiuntive ?? '')
      setStato(v.stato)
      setConducente(v.conducenteUsername)
      setCaricato(true)
    }).catch((e) => { setErrore(messaggioErrore(e)); setCaricato(true) })
  }, [viaggioId])

  const submit = async (e: FormEvent) => {
    e.preventDefault()
    setErrore(null)
    setInvio(true)
    try {
      await modificaViaggio(viaggioId, {
        dataOraPartenza: new Date(quando).toISOString(),
        prezzo,
        informazioniAggiuntive: info || null,
      })
      navigate(`/viaggi/${viaggioId}`)
    } catch (err) {
      setErrore(messaggioErrore(err))
      setInvio(false)
    }
  }

  const modificabile = stato === 'Programmato' && utente?.username === conducente

  return (
    <>
      <div className="testata">
        <div className="titolo-back">
          <button className="tondo" onClick={() => navigate(-1)}><ChevronLeft size={17} color={C.ink} /></button>
          <span className="t">Modifica viaggio</span>
        </div>
      </div>
      <div className="corpo">
        {errore && <div className="errore">{errore}</div>}
        {!caricato && <p className="muted">Caricamento…</p>}
        {caricato && !modificabile && <p className="muted">Solo il conducente può modificare un viaggio programmato.</p>}
        {caricato && modificabile && (
          <form onSubmit={submit} style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
            <Campo icon={<Calendar size={15} />} label="Data e ora" type="datetime-local" value={quando} onChange={(e) => setQuando(e.target.value)} required />
            <Campo icon={<Euro size={15} />} label="Prezzo base" type="number" min={0} step="0.5" value={prezzo} onChange={(e) => setPrezzo(Number(e.target.value))} required />
            <div className="muted" style={{ fontSize: 12 }}>Prezzo finale per i passeggeri (quota +10%): {euro(prezzo * QUOTA)}</div>
            <div>
              <label className="lbl">Informazioni aggiuntive</label>
              <textarea value={info} onChange={(e) => setInfo(e.target.value)} rows={3} />
            </div>
            <button className="btn" disabled={invio}>{invio ? '…' : 'Salva modifiche'}</button>
          </form>
        )}
      </div>
    </>
  )
}
