import { useEffect, useState, type ChangeEvent, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { cerca, type FiltriRicerca } from '../api/viaggi'
import { messaggioErrore } from '../api/client'
import type { Tipologia, Viaggio } from '../types'
import { euro, formattaData } from '../lib/format'

export function RicercaViaggi() {
  const [filtri, setFiltri] = useState<FiltriRicerca>({})
  const [risultati, setRisultati] = useState<Viaggio[]>([])
  const [errore, setErrore] = useState<string | null>(null)
  const [caricamento, setCaricamento] = useState(false)

  const carica = async (f: FiltriRicerca) => {
    setCaricamento(true)
    setErrore(null)
    try {
      setRisultati(await cerca(f))
    } catch (e) {
      setErrore(messaggioErrore(e))
    } finally {
      setCaricamento(false)
    }
  }

  useEffect(() => { carica({}) }, [])

  const testo = (k: 'luogoPartenza' | 'luogoArrivo' | 'data') => (e: ChangeEvent<HTMLInputElement>) =>
    setFiltri({ ...filtri, [k]: e.target.value || undefined })
  const numero = (k: 'postiMinimi' | 'prezzoMin' | 'prezzoMax') => (e: ChangeEvent<HTMLInputElement>) =>
    setFiltri({ ...filtri, [k]: e.target.value ? Number(e.target.value) : undefined })

  const submit = (e: FormEvent) => { e.preventDefault(); carica(filtri) }

  return (
    <>
      <h1>Cerca un viaggio</h1>
      <form onSubmit={submit} className="card" style={{ maxWidth: 'none' }}>
        <div className="row">
          <div><label>Partenza</label><input onChange={testo('luogoPartenza')} placeholder="Bologna" /></div>
          <div><label>Arrivo</label><input onChange={testo('luogoArrivo')} placeholder="Firenze" /></div>
          <div><label>Data</label><input type="date" onChange={testo('data')} /></div>
        </div>
        <div className="row">
          <div>
            <label>Tipo vettura</label>
            <select onChange={(e) => setFiltri({ ...filtri, tipoVettura: (e.target.value || undefined) as Tipologia | undefined })}>
              <option value="">Tutte</option>
              <option value="Auto">Auto</option>
              <option value="Furgone">Furgone</option>
              <option value="Moto">Moto</option>
            </select>
          </div>
          <div><label>Posti min</label><input type="number" min={1} onChange={numero('postiMinimi')} /></div>
          <div><label>Prezzo min</label><input type="number" min={0} onChange={numero('prezzoMin')} /></div>
          <div><label>Prezzo max</label><input type="number" min={0} onChange={numero('prezzoMax')} /></div>
        </div>
        <div style={{ marginTop: '0.8rem' }}><button disabled={caricamento}>Cerca</button></div>
      </form>

      {errore && <div className="errore">{errore}</div>}
      {caricamento && <p className="muted">Caricamento…</p>}
      {!caricamento && risultati.length === 0 && <p className="muted">Nessun viaggio trovato.</p>}

      {risultati.map((v) => (
        <div className="card" key={v.id}>
          <div className="row" style={{ alignItems: 'center' }}>
            <div style={{ flex: 2 }}>
              <h3>{v.luogoPartenza} → {v.luogoArrivo}</h3>
              <p className="muted">{formattaData(v.dataOraPartenza)} · {v.postiDisponibili} posti disponibili</p>
              <p className="muted">
                Conducente: <Link to={`/utenti/${v.conducenteUsername}`}>{v.conducenteUsername}</Link> ★ {v.conducenteVoto.toFixed(1)}
              </p>
            </div>
            <div style={{ textAlign: 'right' }}>
              <div className="prezzo">{euro(v.prezzo)}</div>
              <Link className="btn" to={`/viaggi/${v.id}`} style={{ display: 'inline-block', marginTop: '0.4rem' }}>Dettagli</Link>
            </div>
          </div>
        </div>
      ))}
    </>
  )
}
