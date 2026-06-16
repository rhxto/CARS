import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { annullaViaggio, mieiViaggi } from '../api/viaggi'
import { miePrenotazioni } from '../api/prenotazioni'
import { messaggioErrore } from '../api/client'
import type { Prenotazione, Viaggio } from '../types'
import { euro, formattaData } from '../lib/format'

export function IMieiViaggi() {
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
    try {
      await annullaViaggio(id)
      await carica()
    } catch (e) {
      setErrore(messaggioErrore(e))
    }
  }

  return (
    <>
      <h1>I miei viaggi</h1>
      {errore && <div className="errore">{errore}</div>}

      <h3>Viaggi pubblicati</h3>
      {pubblicati.length === 0 && <p className="muted">Nessun viaggio pubblicato.</p>}
      {pubblicati.map((v) => (
        <div className="card" key={v.id}>
          <div className="row" style={{ alignItems: 'center' }}>
            <div style={{ flex: 2 }}>
              <h3><Link to={`/viaggi/${v.id}`}>{v.luogoPartenza} → {v.luogoArrivo}</Link> <span className="badge">{v.stato}</span></h3>
              <p className="muted">{formattaData(v.dataOraPartenza)} · {v.postiDisponibili}/{v.postiTotali} posti · {euro(v.prezzo)}</p>
            </div>
            <div style={{ textAlign: 'right' }}>
              {v.stato === 'Programmato' && <button className="pericolo" onClick={() => annulla(v.id)}>Annulla</button>}
              {v.stato === 'Completato' && <Link className="btn" to={`/viaggi/${v.id}/recensione`}>Recensisci</Link>}
            </div>
          </div>
        </div>
      ))}

      <h3 style={{ marginTop: '1.5rem' }}>Le mie prenotazioni</h3>
      {prenotazioni.length === 0 && <p className="muted">Nessuna prenotazione.</p>}
      {prenotazioni.map((p) => (
        <div className="card" key={p.id}>
          <p>
            <Link to={`/viaggi/${p.viaggioId}`}>Viaggio #{p.viaggioId}</Link> · {p.postiPrenotati} posti · {euro(p.importoPagato)}
          </p>
          <p className="muted">
            Prenotato il {formattaData(p.dataPrenotazione)} · <Link to={`/viaggi/${p.viaggioId}/recensione`}>Recensisci</Link>
          </p>
        </div>
      ))}
    </>
  )
}
