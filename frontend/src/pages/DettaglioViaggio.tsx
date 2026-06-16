import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { dettaglio } from '../api/viaggi'
import { prenota } from '../api/prenotazioni'
import { messaggioErrore } from '../api/client'
import { useAuth } from '../auth/AuthContext'
import type { Viaggio } from '../types'
import { euro, formattaData } from '../lib/format'

export function DettaglioViaggio() {
  const { id } = useParams()
  const viaggioId = Number(id)
  const { utente } = useAuth()
  const [viaggio, setViaggio] = useState<Viaggio | null>(null)
  const [posti, setPosti] = useState(1)
  const [errore, setErrore] = useState<string | null>(null)
  const [esito, setEsito] = useState<string | null>(null)
  const [invio, setInvio] = useState(false)

  useEffect(() => {
    dettaglio(viaggioId).then(setViaggio).catch((e) => setErrore(messaggioErrore(e)))
  }, [viaggioId])

  const prenotaOra = async () => {
    setErrore(null)
    setEsito(null)
    setInvio(true)
    try {
      const p = await prenota(viaggioId, posti)
      setEsito(`Prenotazione confermata! Transazione ${p.idTransazione}, totale ${euro(p.importoPagato)}.`)
      setViaggio(await dettaglio(viaggioId))
    } catch (e) {
      setErrore(messaggioErrore(e))
    } finally {
      setInvio(false)
    }
  }

  if (errore && !viaggio) return <div className="errore">{errore}</div>
  if (!viaggio) return <p className="muted">Caricamento…</p>

  const proprio = utente?.username === viaggio.conducenteUsername
  const prenotabile = viaggio.stato === 'Programmato' && viaggio.postiDisponibili > 0

  return (
    <>
      <h1>{viaggio.luogoPartenza} → {viaggio.luogoArrivo}</h1>
      <div className="card">
        <p>{formattaData(viaggio.dataOraPartenza)} <span className="badge">{viaggio.stato}</span></p>
        <p className="muted">
          Conducente: <Link to={`/utenti/${viaggio.conducenteUsername}`}>{viaggio.conducenteUsername}</Link> ★ {viaggio.conducenteVoto.toFixed(1)}
        </p>
        <p>Posti disponibili: {viaggio.postiDisponibili} / {viaggio.postiTotali}</p>
        {viaggio.informazioniAggiuntive && <p>{viaggio.informazioniAggiuntive}</p>}
        <p className="prezzo">{euro(viaggio.prezzo)} a posto</p>
      </div>

      {esito && <div className="successo">{esito}</div>}
      {errore && <div className="errore">{errore}</div>}

      {!utente && <p className="muted"><Link to="/login">Accedi</Link> per prenotare.</p>}
      {utente && proprio && <p className="muted">Questo è un tuo viaggio.</p>}
      {utente && !proprio && prenotabile && (
        <div className="card">
          <h3>Prenota</h3>
          <label>Posti</label>
          <input type="number" min={1} max={viaggio.postiDisponibili} value={posti}
            onChange={(e) => setPosti(Number(e.target.value))} style={{ maxWidth: 120 }} />
          <p className="muted">Totale: {euro(viaggio.prezzo * posti)} · pagamento gestito dal fornitore esterno (simulato).</p>
          <button onClick={prenotaOra} disabled={invio}>{invio ? '…' : 'Prenota e paga'}</button>
        </div>
      )}
      {utente && !proprio && !prenotabile && <p className="muted">Viaggio non prenotabile.</p>}
    </>
  )
}
