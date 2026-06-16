import { useEffect, useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { ArrowRight, Calendar, Car, MapPin, Search, SlidersHorizontal, Users } from 'lucide-react'
import { cerca } from '../api/viaggi'
import { messaggioErrore } from '../api/client'
import type { Tipologia, Viaggio } from '../types'
import { euro, giorno, ora } from '../lib/format'
import { Avatar, Campo, Stelle } from '../components/ui'
import { C } from '../lib/tema'

export function RicercaViaggi() {
  const [partenza, setPartenza] = useState('')
  const [arrivo, setArrivo] = useState('')
  const [data, setData] = useState('')
  const [posti, setPosti] = useState('')
  const [tipo, setTipo] = useState<Tipologia | ''>('')
  const [risultati, setRisultati] = useState<Viaggio[]>([])
  const [errore, setErrore] = useState<string | null>(null)
  const [caricamento, setCaricamento] = useState(false)

  const esegui = async (tipoVal: Tipologia | '') => {
    setCaricamento(true)
    setErrore(null)
    try {
      setRisultati(await cerca({
        luogoPartenza: partenza || undefined,
        luogoArrivo: arrivo || undefined,
        data: data || undefined,
        postiMinimi: posti ? Number(posti) : undefined,
        tipoVettura: tipoVal || undefined,
      }))
    } catch (e) {
      setErrore(messaggioErrore(e))
    } finally {
      setCaricamento(false)
    }
  }

  // eslint-disable-next-line react-hooks/exhaustive-deps
  useEffect(() => { esegui('') }, [])

  const submit = (e: FormEvent) => { e.preventDefault(); esegui(tipo) }
  const clickPill = (t: Tipologia) => { const n = tipo === t ? '' : t; setTipo(n); esegui(n) }

  return (
    <>
      <div className="testata">
        <form onSubmit={submit} className="card-ombra" style={{ display: 'flex', flexDirection: 'column', gap: 8 }}>
          <Campo icon={<MapPin size={15} />} label="Partenza" value={partenza} onChange={(e) => setPartenza(e.target.value)} placeholder="Bologna" />
          <Campo icon={<MapPin size={15} />} label="Arrivo" value={arrivo} onChange={(e) => setArrivo(e.target.value)} placeholder="Firenze" />
          <div className="due">
            <Campo icon={<Calendar size={15} />} label="Data" type="date" value={data} onChange={(e) => setData(e.target.value)} />
            <Campo icon={<Users size={15} />} label="Posti" type="number" min={1} value={posti} onChange={(e) => setPosti(e.target.value)} placeholder="2" />
          </div>
          <button className="btn" disabled={caricamento}><Search size={16} /> Cerca viaggi</button>
        </form>
        <div style={{ display: 'flex', gap: 7, marginTop: 11, overflowX: 'auto', alignItems: 'center' }}>
          <span style={{ display: 'flex', alignItems: 'center', gap: 4, fontSize: 11.5, fontWeight: 800, color: C.greenDk }}>
            <SlidersHorizontal size={13} /> Filtri
          </span>
          {(['Auto', 'Furgone', 'Moto'] as Tipologia[]).map((t) => (
            <button key={t} type="button" className={`pill ${tipo === t ? 'attiva' : ''}`} onClick={() => clickPill(t)} style={{ border: 'none', cursor: 'pointer' }}>{t}</button>
          ))}
        </div>
      </div>

      <div className="corpo">
        {errore && <div className="errore">{errore}</div>}
        <div className="sezione-tit">{caricamento ? 'Ricerca…' : `${risultati.length} viaggi trovati`}</div>
        {!caricamento && risultati.length === 0 && <p className="muted">Nessun viaggio trovato.</p>}
        {risultati.map((v) => (
          <Link key={v.id} to={`/viaggi/${v.id}`} className="card" style={{ display: 'block', color: 'inherit' }}>
            <div className="riga">
              <div style={{ display: 'flex', alignItems: 'center', gap: 7, fontWeight: 900, fontSize: 14.5 }}>
                {ora(v.dataOraPartenza)} <ArrowRight size={13} color={C.mute} />
              </div>
              <div className="prezzo" style={{ fontSize: 16 }}>{euro(v.prezzo)}</div>
            </div>
            <div className="muted" style={{ fontSize: 12.5, marginTop: 2 }}>{v.luogoPartenza} → {v.luogoArrivo} · {giorno(v.dataOraPartenza)}</div>
            <div className="divisore" />
            <div className="riga">
              <span style={{ display: 'flex', alignItems: 'center', gap: 7 }}>
                <Avatar size={24} />
                <span style={{ fontSize: 12, fontWeight: 800 }}>{v.conducenteUsername}</span>
                <Stelle voto={v.conducenteVoto} />
              </span>
              <span className="muted" style={{ display: 'flex', alignItems: 'center', gap: 4, fontSize: 11 }}><Car size={12} /> {v.postiDisponibili}</span>
            </div>
          </Link>
        ))}
      </div>
    </>
  )
}
