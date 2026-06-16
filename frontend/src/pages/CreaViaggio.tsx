import { useEffect, useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { creaViaggio } from '../api/viaggi'
import { getMe } from '../api/profilo'
import { messaggioErrore } from '../api/client'
import type { Veicolo } from '../types'
import { euro } from '../lib/format'

export function CreaViaggio() {
  const navigate = useNavigate()
  const [veicoli, setVeicoli] = useState<Veicolo[]>([])
  const [puoGuidare, setPuoGuidare] = useState<boolean | null>(null)
  const [f, setF] = useState({
    veicoloId: 0, luogoPartenza: '', luogoArrivo: '', dataOraPartenza: '',
    posti: 1, prezzo: 0, informazioniAggiuntive: '',
  })
  const [errore, setErrore] = useState<string | null>(null)
  const [invio, setInvio] = useState(false)

  useEffect(() => {
    getMe().then((me) => {
      setVeicoli(me.veicoli)
      setPuoGuidare(me.datiAmministrativi !== null && me.veicoli.length > 0)
      if (me.veicoli.length > 0) setF((s) => ({ ...s, veicoloId: me.veicoli[0].id }))
    }).catch((e) => setErrore(messaggioErrore(e)))
  }, [])

  const submit = async (e: FormEvent) => {
    e.preventDefault()
    setErrore(null)
    setInvio(true)
    try {
      const v = await creaViaggio({
        veicoloId: f.veicoloId,
        luogoPartenza: f.luogoPartenza,
        luogoArrivo: f.luogoArrivo,
        dataOraPartenza: new Date(f.dataOraPartenza).toISOString(),
        posti: f.posti,
        prezzo: f.prezzo,
        informazioniAggiuntive: f.informazioniAggiuntive || null,
      })
      navigate(`/viaggi/${v.id}`)
    } catch (err) {
      setErrore(messaggioErrore(err))
      setInvio(false)
    }
  }

  if (puoGuidare === false) {
    return (
      <>
        <h1>Pubblica un viaggio</h1>
        <div className="card">
          <p>Per pubblicare un viaggio inserisci prima i <b>dati amministrativi</b> e almeno un <b>veicolo</b>.</p>
          <Link className="btn" to="/profilo">Completa il profilo</Link>
        </div>
      </>
    )
  }

  return (
    <>
      <h1>Pubblica un viaggio</h1>
      {errore && <div className="errore">{errore}</div>}
      <form onSubmit={submit}>
        <label>Veicolo</label>
        <select value={f.veicoloId} onChange={(e) => setF({ ...f, veicoloId: Number(e.target.value) })} required>
          {veicoli.map((v) => (
            <option key={v.id} value={v.id}>{v.marca} {v.modello} ({v.targa}, {v.posti} posti)</option>
          ))}
        </select>
        <div className="row">
          <div><label>Partenza</label><input value={f.luogoPartenza} onChange={(e) => setF({ ...f, luogoPartenza: e.target.value })} required /></div>
          <div><label>Arrivo</label><input value={f.luogoArrivo} onChange={(e) => setF({ ...f, luogoArrivo: e.target.value })} required /></div>
        </div>
        <label>Data e ora di partenza</label>
        <input type="datetime-local" value={f.dataOraPartenza} onChange={(e) => setF({ ...f, dataOraPartenza: e.target.value })} required />
        <div className="row">
          <div><label>Posti</label><input type="number" min={1} value={f.posti} onChange={(e) => setF({ ...f, posti: Number(e.target.value) })} required /></div>
          <div><label>Prezzo base (€)</label><input type="number" min={0} step="0.5" value={f.prezzo} onChange={(e) => setF({ ...f, prezzo: Number(e.target.value) })} required /></div>
        </div>
        <p className="muted">Prezzo finale per i passeggeri (quota piattaforma +10%): {euro(f.prezzo * 1.1)}</p>
        <label>Informazioni aggiuntive</label>
        <textarea value={f.informazioniAggiuntive} onChange={(e) => setF({ ...f, informazioniAggiuntive: e.target.value })} rows={3} />
        <div style={{ marginTop: '0.8rem' }}><button disabled={invio}>{invio ? '…' : 'Pubblica'}</button></div>
      </form>
    </>
  )
}
