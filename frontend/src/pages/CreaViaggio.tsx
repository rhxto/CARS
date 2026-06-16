import { useEffect, useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { Calendar, ChevronLeft, Euro, MapPin, Users } from 'lucide-react'
import { creaViaggio } from '../api/viaggi'
import { getMe } from '../api/profilo'
import { messaggioErrore } from '../api/client'
import type { Veicolo } from '../types'
import { euro } from '../lib/format'
import { Campo } from '../components/ui'
import { C } from '../lib/tema'

export function CreaViaggio() {
  const navigate = useNavigate()
  const [veicoli, setVeicoli] = useState<Veicolo[]>([])
  const [puoGuidare, setPuoGuidare] = useState<boolean | null>(null)
  const [veicoloId, setVeicoloId] = useState(0)
  const [partenza, setPartenza] = useState('')
  const [arrivo, setArrivo] = useState('')
  const [quando, setQuando] = useState('')
  const [posti, setPosti] = useState(1)
  const [prezzo, setPrezzo] = useState(0)
  const [info, setInfo] = useState('')
  const [errore, setErrore] = useState<string | null>(null)
  const [invio, setInvio] = useState(false)

  useEffect(() => {
    getMe().then((me) => {
      setVeicoli(me.veicoli)
      setPuoGuidare(me.datiAmministrativi !== null && me.veicoli.length > 0)
      if (me.veicoli.length > 0) setVeicoloId(me.veicoli[0].id)
    }).catch((e) => setErrore(messaggioErrore(e)))
  }, [])

  const submit = async (e: FormEvent) => {
    e.preventDefault()
    setErrore(null)
    setInvio(true)
    try {
      const v = await creaViaggio({
        veicoloId,
        luogoPartenza: partenza,
        luogoArrivo: arrivo,
        dataOraPartenza: new Date(quando).toISOString(),
        posti,
        prezzo,
        informazioniAggiuntive: info || null,
      })
      navigate(`/viaggi/${v.id}`)
    } catch (err) {
      setErrore(messaggioErrore(err))
      setInvio(false)
    }
  }

  return (
    <>
      <div className="testata">
        <div className="titolo-back">
          <button className="tondo" onClick={() => navigate(-1)}><ChevronLeft size={17} color={C.ink} /></button>
          <span className="t">Pubblica un viaggio</span>
        </div>
      </div>
      <div className="corpo">
        {errore && <div className="errore">{errore}</div>}
        {puoGuidare === false ? (
          <div className="card">
            <p style={{ marginTop: 0 }}>Per pubblicare un viaggio inserisci prima i <b>dati amministrativi</b> e almeno un <b>veicolo</b>.</p>
            <Link className="btn piccolo" to="/profilo">Completa il profilo</Link>
          </div>
        ) : (
          <form onSubmit={submit} style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
            <div>
              <label className="lbl">Veicolo</label>
              <select value={veicoloId} onChange={(e) => setVeicoloId(Number(e.target.value))} required>
                {veicoli.map((v) => <option key={v.id} value={v.id}>{v.marca} {v.modello} ({v.targa}, {v.posti} posti)</option>)}
              </select>
            </div>
            <Campo icon={<MapPin size={15} />} label="Partenza" value={partenza} onChange={(e) => setPartenza(e.target.value)} required />
            <Campo icon={<MapPin size={15} />} label="Arrivo" value={arrivo} onChange={(e) => setArrivo(e.target.value)} required />
            <Campo icon={<Calendar size={15} />} label="Data e ora" type="datetime-local" value={quando} onChange={(e) => setQuando(e.target.value)} required />
            <div className="due">
              <Campo icon={<Users size={15} />} label="Posti" type="number" min={1} value={posti} onChange={(e) => setPosti(Number(e.target.value))} required />
              <Campo icon={<Euro size={15} />} label="Prezzo base" type="number" min={0} step="0.5" value={prezzo} onChange={(e) => setPrezzo(Number(e.target.value))} required />
            </div>
            <div className="muted" style={{ fontSize: 12 }}>Prezzo finale per i passeggeri (quota +10%): {euro(prezzo * 1.1)}</div>
            <div>
              <label className="lbl">Informazioni aggiuntive</label>
              <textarea value={info} onChange={(e) => setInfo(e.target.value)} rows={3} />
            </div>
            <button className="btn" disabled={invio}>{invio ? '…' : 'Pubblica'}</button>
          </form>
        )}
      </div>
    </>
  )
}
