import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { ChevronLeft, ChevronRight, CreditCard } from 'lucide-react'
import { dettaglio } from '../api/viaggi'
import { prenota } from '../api/prenotazioni'
import { messaggioErrore } from '../api/client'
import { useAuth } from '../auth/AuthContext'
import type { Viaggio } from '../types'
import { euro, formattaData } from '../lib/format'
import { Avatar, Stelle, Stepper } from '../components/ui'
import { C } from '../lib/tema'

export function DettaglioViaggio() {
  const { id } = useParams()
  const viaggioId = Number(id)
  const navigate = useNavigate()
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
      setEsito(`Prenotazione confermata! Transazione ${p.idTransazione}.`)
      setViaggio(await dettaglio(viaggioId))
    } catch (e) {
      setErrore(messaggioErrore(e))
    } finally {
      setInvio(false)
    }
  }

  if (errore && !viaggio) return <div className="corpo"><div className="errore">{errore}</div></div>
  if (!viaggio) return <div className="corpo"><p className="muted">Caricamento…</p></div>

  const proprio = utente?.username === viaggio.conducenteUsername
  const prenotabile = viaggio.stato === 'Programmato' && viaggio.postiDisponibili > 0

  return (
    <>
      <div className="testata">
        <div className="titolo-back">
          <button className="tondo" onClick={() => navigate(-1)}><ChevronLeft size={17} color={C.ink} /></button>
          <span className="t">Dettaglio viaggio</span>
        </div>
        <div className="card-ombra">
          <div className="riga">
            <div>
              <div style={{ fontWeight: 900, fontSize: 17 }}>{viaggio.luogoPartenza} → {viaggio.luogoArrivo}</div>
              <div className="muted" style={{ fontSize: 12.5, marginTop: 1 }}>{formattaData(viaggio.dataOraPartenza)}</div>
            </div>
            <span className="badge">{viaggio.stato}</span>
          </div>
          <div className="divisore" />
          <Link to={`/utenti/${viaggio.conducenteUsername}`} style={{ display: 'flex', alignItems: 'center', gap: 9, color: C.ink }}>
            <Avatar size={38} />
            <div style={{ flex: 1 }}>
              <div style={{ fontWeight: 800, fontSize: 13.5 }}>{viaggio.conducenteUsername}</div>
              <Stelle voto={viaggio.conducenteVoto} />
            </div>
            <ChevronRight size={18} color={C.mute} />
          </Link>
        </div>
      </div>

      <div className="corpo">
        {esito && <div className="successo">{esito}</div>}
        {errore && <div className="errore">{errore}</div>}

        {utente && !proprio && prenotabile && (
          <>
            <div>
              <div className="sezione-tit" style={{ marginBottom: 7 }}>Posti da prenotare</div>
              <Stepper value={posti} min={1} max={viaggio.postiDisponibili} onChange={setPosti} />
              <div className="muted" style={{ fontSize: 11, marginTop: 5 }}>{viaggio.postiDisponibili} posti disponibili</div>
            </div>
            <div style={{ background: C.greenSoft, borderRadius: 14, padding: 13 }}>
              <div className="riga" style={{ fontSize: 12.5, fontWeight: 700, marginBottom: 5 }}>
                <span>{euro(viaggio.prezzo)} × {posti} posti</span><span>{euro(viaggio.prezzo * posti)}</span>
              </div>
              <div className="riga muted" style={{ fontSize: 11.5 }}><span>Quota piattaforma inclusa</span><span>—</span></div>
              <div style={{ height: 1, background: '#cfe6da', margin: '9px 0' }} />
              <div className="riga" style={{ fontWeight: 900, fontSize: 16 }}><span>Totale</span><span>{euro(viaggio.prezzo * posti)}</span></div>
            </div>
            <button className="btn" onClick={prenotaOra} disabled={invio}><CreditCard size={16} /> {invio ? '…' : 'Prenota e paga'}</button>
            <div className="muted center" style={{ fontSize: 10 }}>Pagamento gestito dal fornitore esterno (simulato)</div>
          </>
        )}

        {!utente && <p className="muted"><Link to="/login">Accedi</Link> per prenotare.</p>}
        {utente && proprio && <p className="muted">Questo è un tuo viaggio.</p>}
        {utente && !proprio && !prenotabile && <p className="muted">Viaggio non prenotabile.</p>}
      </div>
    </>
  )
}
