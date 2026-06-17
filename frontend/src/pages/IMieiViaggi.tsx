import { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { ArrowRight, ChevronLeft } from 'lucide-react'
import { annullaViaggio, mieiViaggi } from '../api/viaggi'
import { miePrenotazioni } from '../api/prenotazioni'
import { messaggioErrore } from '../api/client'
import type { Prenotazione, Viaggio } from '../types'
import { euro, formattaData } from '../lib/format'
import { C } from '../lib/tema'

export function IMieiViaggi() {
  const navigate = useNavigate()
  const [pubblicati, setPubblicati] = useState<Viaggio[]>([])
  const [prenotazioni, setPrenotazioni] = useState<Prenotazione[]>([])
  const [errore, setErrore] = useState<string | null>(null)

  const carica = async () => {
    setErrore(null)
    try {
      const [v, p] = await Promise.all([mieiViaggi(), miePrenotazioni()])
      setPubblicati(v)
      setPrenotazioni(p)
    } catch (e) {
      setErrore(messaggioErrore(e))
    }
  }
  useEffect(() => { carica() }, [])

  const annulla = async (id: number) => {
    if (!window.confirm('Annullare il viaggio? I passeggeri verranno rimborsati.')) return
    try { await annullaViaggio(id); await carica() } catch (e) { setErrore(messaggioErrore(e)) }
  }

  return (
    <>
      <div className="testata">
        <div className="titolo-back">
          <button className="tondo" onClick={() => navigate(-1)}><ChevronLeft size={17} color={C.ink} /></button>
          <span className="t">I miei viaggi</span>
        </div>
      </div>
      <div className="corpo">
        {errore && <div className="errore">{errore}</div>}

        <div className="sezione-tit">Viaggi pubblicati</div>
        {pubblicati.length === 0 && <p className="muted">Nessun viaggio pubblicato.</p>}
        {pubblicati.map((v) => (
          <div key={v.id} className="card">
            <div className="riga">
              <Link to={`/viaggi/${v.id}`} style={{ color: C.ink, fontWeight: 900, display: 'flex', alignItems: 'center', gap: 6 }}>
                {v.luogoPartenza} <ArrowRight size={13} color={C.mute} /> {v.luogoArrivo}
              </Link>
              <span className="badge">{v.stato}</span>
            </div>
            <div className="muted" style={{ fontSize: 12, marginTop: 3 }}>{formattaData(v.dataOraPartenza)} · {v.postiDisponibili}/{v.postiTotali} posti · {euro(v.prezzo)}</div>
            {(v.stato === 'Programmato' || v.stato === 'Completato') && (
              <div style={{ marginTop: 10, display: 'flex', gap: 8 }}>
                {v.stato === 'Programmato' && <Link className="btn piccolo ghost" to={`/viaggi/${v.id}/modifica`}>Modifica</Link>}
                {v.stato === 'Programmato' && <button className="btn pericolo piccolo" onClick={() => annulla(v.id)}>Annulla</button>}
                {v.stato === 'Completato' && <Link className="btn piccolo" to={`/viaggi/${v.id}/recensione`}>Recensisci</Link>}
              </div>
            )}
          </div>
        ))}

        <div className="sezione-tit" style={{ marginTop: 8 }}>Le mie prenotazioni</div>
        {prenotazioni.length === 0 && <p className="muted">Nessuna prenotazione.</p>}
        {prenotazioni.map((p) => (
          <div key={p.id} className="card">
            <div className="riga">
              <Link to={`/viaggi/${p.viaggioId}`} style={{ color: C.ink, fontWeight: 900 }}>Viaggio #{p.viaggioId}</Link>
              <span className="prezzo">{euro(p.importoPagato)}</span>
            </div>
            <div className="muted" style={{ fontSize: 12, marginTop: 3 }}>{p.postiPrenotati} posti · prenotato il {formattaData(p.dataPrenotazione)}</div>
            <div style={{ marginTop: 10 }}>
              <Link className="btn piccolo ghost" to={`/viaggi/${p.viaggioId}/recensione`}>Recensisci</Link>
            </div>
          </div>
        ))}
      </div>
    </>
  )
}
