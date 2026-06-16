import { useEffect, useState, type FormEvent, type ReactNode } from 'react'
import { useNavigate } from 'react-router-dom'
import { Calendar, Car, ChevronLeft, Cigarette, CreditCard, MapPin, Music, PawPrint, Plus, Trash2, User } from 'lucide-react'
import {
  aggiornaDatiAmministrativi, aggiornaPreferenze, aggiornaProfilo,
  aggiungiVeicolo, eliminaVeicolo, getMe,
} from '../api/profilo'
import { messaggioErrore } from '../api/client'
import { useAuth } from '../auth/AuthContext'
import type { Preferenze, ProfiloPersonale, Tipologia } from '../types'
import { Avatar, Campo, Stelle, Toggle } from '../components/ui'
import { C } from '../lib/tema'

type Tab = 'Personali' | 'Conducente' | 'Veicoli'
interface Props { me: ProfiloPersonale; onMsg: (s: string) => void; onErrore: (s: string) => void }

export function Profilo() {
  const { ricarica } = useAuth()
  const navigate = useNavigate()
  const [me, setMe] = useState<ProfiloPersonale | null>(null)
  const [tab, setTab] = useState<Tab>('Personali')
  const [ok, setOk] = useState<string | null>(null)
  const [errore, setErrore] = useState<string | null>(null)

  const carica = async () => {
    try { setMe(await getMe()) } catch (e) { setErrore(messaggioErrore(e)) }
  }
  useEffect(() => { carica() }, [])

  const aggiornato = async (msg: string) => { setOk(msg); setErrore(null); await carica(); await ricarica() }

  if (!me) return <div className="corpo"><p className="muted">Caricamento…</p></div>
  const props: Props = { me, onMsg: aggiornato, onErrore: setErrore }

  return (
    <>
      <div className="testata">
        <div className="titolo-back">
          <button className="tondo" onClick={() => navigate(-1)}><ChevronLeft size={17} color={C.ink} /></button>
          <span className="t">Il mio profilo</span>
        </div>
        <div style={{ display: 'flex', flexDirection: 'column', alignItems: 'center', gap: 6 }}>
          <span style={{ border: '3px solid #fff', borderRadius: 999, boxShadow: '0 6px 14px -6px rgba(28,43,36,.4)', display: 'flex' }}>
            <Avatar size={64} img={me.immagineProfilo} />
          </span>
          <div style={{ fontWeight: 900, fontSize: 16 }}>{me.username}</div>
          <Stelle voto={me.voto} suffix={`${me.numRecensioni} recensioni`} />
        </div>
        <div className="seg" style={{ marginTop: 13 }}>
          {(['Personali', 'Conducente', 'Veicoli'] as Tab[]).map((t) => (
            <button key={t} className={tab === t ? 'attivo' : ''} onClick={() => setTab(t)}>{t}</button>
          ))}
        </div>
      </div>

      <div className="corpo">
        {ok && <div className="successo">{ok}</div>}
        {errore && <div className="errore">{errore}</div>}
        {tab === 'Personali' && <Personali {...props} />}
        {tab === 'Conducente' && <Conducente {...props} />}
        {tab === 'Veicoli' && <Veicoli {...props} />}
      </div>
    </>
  )
}

function Personali({ me, onMsg, onErrore }: Props) {
  const [nome, setNome] = useState(me.nome)
  const [cognome, setCognome] = useState(me.cognome)
  const [bio, setBio] = useState(me.biografia ?? '')
  const [img, setImg] = useState(me.immagineProfilo ?? '')
  const [pref, setPref] = useState<Preferenze>(me.preferenze)

  const salva = async (e: FormEvent) => {
    e.preventDefault()
    try { await aggiornaProfilo({ nome, cognome, biografia: bio || null, immagineProfilo: img || null }); onMsg('Dati personali aggiornati.') }
    catch (err) { onErrore(messaggioErrore(err)) }
  }
  const toggle = async (k: keyof Preferenze) => {
    const nuovo = { ...pref, [k]: !pref[k] }
    setPref(nuovo)
    try { await aggiornaPreferenze(nuovo); onMsg('Preferenze aggiornate.') }
    catch (err) { onErrore(messaggioErrore(err)); setPref(pref) }
  }

  const righe: { k: keyof Preferenze; ic: ReactNode; l: string }[] = [
    { k: 'animali', ic: <PawPrint size={15} />, l: 'Animali ammessi' },
    { k: 'fumo', ic: <Cigarette size={15} />, l: 'Fumatori' },
    { k: 'musica', ic: <Music size={15} />, l: 'Musica' },
  ]

  return (
    <>
      <form onSubmit={salva} style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
        <Campo icon={<User size={15} />} label="Nome" value={nome} onChange={(e) => setNome(e.target.value)} required />
        <Campo icon={<User size={15} />} label="Cognome" value={cognome} onChange={(e) => setCognome(e.target.value)} required />
        <Campo icon={<MapPin size={15} />} label="E-mail" value={me.email} readOnly />
        <div>
          <label className="lbl">Biografia</label>
          <textarea value={bio} onChange={(e) => setBio(e.target.value)} rows={3} />
        </div>
        <Campo icon={<User size={15} />} label="URL immagine" value={img} onChange={(e) => setImg(e.target.value)} />
        <button className="btn">Salva</button>
      </form>
      <div className="sezione-tit" style={{ marginTop: 4 }}>Preferenze di viaggio</div>
      {righe.map((r) => (
        <div key={r.k} className="riga-toggle">
          <span className="et"><span className="ic">{r.ic}</span>{r.l}</span>
          <Toggle on={pref[r.k]} onClick={() => toggle(r.k)} />
        </div>
      ))}
    </>
  )
}

function Conducente({ me, onMsg, onErrore }: Props) {
  const d = me.datiAmministrativi
  const [cf, setCf] = useState(d?.codiceFiscale ?? '')
  const [pat, setPat] = useState(d?.numeroPatente ?? '')
  const [scad, setScad] = useState(d?.dataScadenzaPatente ?? '')
  const [iban, setIban] = useState(d?.iban ?? '')
  const [ind, setInd] = useState(d?.indirizzoResidenza ?? '')

  const salva = async (e: FormEvent) => {
    e.preventDefault()
    try {
      await aggiornaDatiAmministrativi({ codiceFiscale: cf, numeroPatente: pat, dataScadenzaPatente: scad, iban, indirizzoResidenza: ind })
      onMsg('Dati amministrativi aggiornati.')
    } catch (err) { onErrore(messaggioErrore(err)) }
  }

  return (
    <form onSubmit={salva} style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
      <div className="sezione-tit">Dati amministrativi (per pubblicare viaggi)</div>
      <Campo icon={<User size={15} />} label="Codice fiscale" value={cf} onChange={(e) => setCf(e.target.value)} required />
      <Campo icon={<CreditCard size={15} />} label="Numero patente" value={pat} onChange={(e) => setPat(e.target.value)} required />
      <Campo icon={<Calendar size={15} />} label="Scadenza patente" type="date" value={scad} onChange={(e) => setScad(e.target.value)} required />
      <Campo icon={<CreditCard size={15} />} label="IBAN" value={iban} onChange={(e) => setIban(e.target.value)} required />
      <Campo icon={<MapPin size={15} />} label="Residenza" value={ind} onChange={(e) => setInd(e.target.value)} required />
      <button className="btn">Salva</button>
    </form>
  )
}

function Veicoli({ me, onMsg, onErrore }: Props) {
  const [targa, setTarga] = useState('')
  const [marca, setMarca] = useState('')
  const [modello, setModello] = useState('')
  const [tipo, setTipo] = useState<Tipologia>('Auto')
  const [posti, setPosti] = useState(4)

  const aggiungi = async (e: FormEvent) => {
    e.preventDefault()
    try {
      await aggiungiVeicolo({ targa, marca, modello, tipo, posti })
      setTarga(''); setMarca(''); setModello('')
      onMsg('Veicolo aggiunto.')
    } catch (err) { onErrore(messaggioErrore(err)) }
  }
  const elimina = async (idV: number) => {
    try { await eliminaVeicolo(idV); onMsg('Veicolo eliminato.') } catch (err) { onErrore(messaggioErrore(err)) }
  }

  return (
    <>
      {me.veicoli.length === 0 && <p className="muted">Nessun veicolo.</p>}
      {me.veicoli.map((v) => (
        <div key={v.id} className="card" style={{ display: 'flex', alignItems: 'center', gap: 12 }}>
          <span style={{ width: 42, height: 42, borderRadius: 12, background: C.greenSoft, display: 'flex', alignItems: 'center', justifyContent: 'center', flex: 'none' }}>
            <Car size={22} color={C.greenDk} />
          </span>
          <div style={{ flex: 1, minWidth: 0 }}>
            <div style={{ fontWeight: 900, fontSize: 14 }}>{v.marca} {v.modello}</div>
            <div className="muted" style={{ fontSize: 11.5 }}>{v.tipo} · {v.posti} posti · {v.targa}</div>
          </div>
          <button className="link-btn" onClick={() => elimina(v.id)} title="Elimina" style={{ color: '#e5534b' }}><Trash2 size={18} /></button>
        </div>
      ))}
      <form onSubmit={aggiungi} style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
        <div className="sezione-tit" style={{ marginTop: 4 }}>Aggiungi veicolo</div>
        <Campo icon={<Car size={15} />} label="Targa" value={targa} maxLength={7} onChange={(e) => setTarga(e.target.value.toUpperCase())} required />
        <div className="due">
          <Campo icon={<Car size={15} />} label="Marca" value={marca} onChange={(e) => setMarca(e.target.value)} required />
          <Campo icon={<Car size={15} />} label="Modello" value={modello} onChange={(e) => setModello(e.target.value)} required />
        </div>
        <div className="due">
          <div>
            <label className="lbl">Tipo</label>
            <select value={tipo} onChange={(e) => setTipo(e.target.value as Tipologia)}>
              <option value="Auto">Auto</option>
              <option value="Furgone">Furgone</option>
              <option value="Moto">Moto</option>
            </select>
          </div>
          <div>
            <label className="lbl">Posti</label>
            <input type="number" min={1} value={posti} onChange={(e) => setPosti(Number(e.target.value))} required />
          </div>
        </div>
        <button className="btn dashed"><Plus size={16} /> Aggiungi veicolo</button>
      </form>
    </>
  )
}
