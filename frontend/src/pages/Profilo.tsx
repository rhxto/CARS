import { useEffect, useState, type FormEvent } from 'react'
import {
  aggiornaDatiAmministrativi, aggiornaPreferenze, aggiornaProfilo,
  aggiungiVeicolo, eliminaVeicolo, getMe,
} from '../api/profilo'
import { messaggioErrore } from '../api/client'
import { useAuth } from '../auth/AuthContext'
import type { ProfiloPersonale, Tipologia } from '../types'

type Tab = 'personali' | 'conducente' | 'veicoli' | 'preferenze'
interface SezioneProps { me: ProfiloPersonale; onSalva: () => void; onErrore: (e: string) => void }

export function Profilo() {
  const { ricarica } = useAuth()
  const [me, setMe] = useState<ProfiloPersonale | null>(null)
  const [tab, setTab] = useState<Tab>('personali')
  const [errore, setErrore] = useState<string | null>(null)
  const [ok, setOk] = useState<string | null>(null)

  const carica = async () => {
    try { setMe(await getMe()) } catch (e) { setErrore(messaggioErrore(e)) }
  }

  useEffect(() => { carica() }, [])

  const dopoSalvataggio = async (msg: string) => {
    setOk(msg)
    setErrore(null)
    await carica()
    await ricarica()
  }

  if (!me) return <p className="muted">Caricamento…</p>

  return (
    <>
      <h1>Profilo</h1>
      <div className="tabs">
        <button className={tab === 'personali' ? 'attivo' : ''} onClick={() => setTab('personali')}>Personali</button>
        <button className={tab === 'conducente' ? 'attivo' : ''} onClick={() => setTab('conducente')}>Conducente</button>
        <button className={tab === 'veicoli' ? 'attivo' : ''} onClick={() => setTab('veicoli')}>Veicoli</button>
        <button className={tab === 'preferenze' ? 'attivo' : ''} onClick={() => setTab('preferenze')}>Preferenze</button>
      </div>
      {ok && <div className="successo">{ok}</div>}
      {errore && <div className="errore">{errore}</div>}

      {tab === 'personali' && <SezionePersonali me={me} onSalva={() => dopoSalvataggio('Dati personali aggiornati.')} onErrore={setErrore} />}
      {tab === 'conducente' && <SezioneConducente me={me} onSalva={() => dopoSalvataggio('Dati amministrativi aggiornati.')} onErrore={setErrore} />}
      {tab === 'veicoli' && <SezioneVeicoli me={me} onSalva={() => dopoSalvataggio('Veicoli aggiornati.')} onErrore={setErrore} />}
      {tab === 'preferenze' && <SezionePreferenze me={me} onSalva={() => dopoSalvataggio('Preferenze aggiornate.')} onErrore={setErrore} />}
    </>
  )
}

function SezionePersonali({ me, onSalva, onErrore }: SezioneProps) {
  const [nome, setNome] = useState(me.nome)
  const [cognome, setCognome] = useState(me.cognome)
  const [biografia, setBiografia] = useState(me.biografia ?? '')
  const [immagine, setImmagine] = useState(me.immagineProfilo ?? '')

  const submit = async (e: FormEvent) => {
    e.preventDefault()
    try {
      await aggiornaProfilo({ nome, cognome, biografia: biografia || null, immagineProfilo: immagine || null })
      onSalva()
    } catch (err) { onErrore(messaggioErrore(err)) }
  }

  return (
    <form onSubmit={submit}>
      <div className="row">
        <div><label>Nome</label><input value={nome} onChange={(e) => setNome(e.target.value)} required /></div>
        <div><label>Cognome</label><input value={cognome} onChange={(e) => setCognome(e.target.value)} required /></div>
      </div>
      <label>Biografia</label>
      <textarea value={biografia} onChange={(e) => setBiografia(e.target.value)} rows={3} />
      <label>URL immagine profilo</label>
      <input value={immagine} onChange={(e) => setImmagine(e.target.value)} />
      <div style={{ marginTop: '0.8rem' }}><button>Salva</button></div>
    </form>
  )
}

function SezioneConducente({ me, onSalva, onErrore }: SezioneProps) {
  const d = me.datiAmministrativi
  const [cf, setCf] = useState(d?.codiceFiscale ?? '')
  const [pat, setPat] = useState(d?.numeroPatente ?? '')
  const [scad, setScad] = useState(d?.dataScadenzaPatente ?? '')
  const [iban, setIban] = useState(d?.iban ?? '')
  const [ind, setInd] = useState(d?.indirizzoResidenza ?? '')

  const submit = async (e: FormEvent) => {
    e.preventDefault()
    try {
      await aggiornaDatiAmministrativi({ codiceFiscale: cf, numeroPatente: pat, dataScadenzaPatente: scad, iban, indirizzoResidenza: ind })
      onSalva()
    } catch (err) { onErrore(messaggioErrore(err)) }
  }

  return (
    <form onSubmit={submit}>
      <p className="muted">Necessari per pubblicare viaggi come conducente.</p>
      <label>Codice fiscale</label><input value={cf} onChange={(e) => setCf(e.target.value)} required />
      <label>Numero patente</label><input value={pat} onChange={(e) => setPat(e.target.value)} required />
      <label>Scadenza patente</label><input type="date" value={scad} onChange={(e) => setScad(e.target.value)} required />
      <label>IBAN</label><input value={iban} onChange={(e) => setIban(e.target.value)} required />
      <label>Indirizzo di residenza</label><input value={ind} onChange={(e) => setInd(e.target.value)} required />
      <div style={{ marginTop: '0.8rem' }}><button>Salva</button></div>
    </form>
  )
}

function SezioneVeicoli({ me, onSalva, onErrore }: SezioneProps) {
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
      onSalva()
    } catch (err) { onErrore(messaggioErrore(err)) }
  }

  const elimina = async (id: number) => {
    try { await eliminaVeicolo(id); onSalva() } catch (err) { onErrore(messaggioErrore(err)) }
  }

  return (
    <>
      {me.veicoli.length === 0 && <p className="muted">Nessun veicolo.</p>}
      {me.veicoli.map((v) => (
        <div className="card" key={v.id}>
          <div className="row" style={{ alignItems: 'center' }}>
            <div>{v.marca} {v.modello} · {v.targa} · {v.tipo} · {v.posti} posti</div>
            <div style={{ textAlign: 'right' }}><button className="pericolo" onClick={() => elimina(v.id)}>Elimina</button></div>
          </div>
        </div>
      ))}
      <form onSubmit={aggiungi}>
        <h3>Aggiungi veicolo</h3>
        <div className="row">
          <div><label>Targa</label><input value={targa} maxLength={7} onChange={(e) => setTarga(e.target.value.toUpperCase())} required /></div>
          <div><label>Marca</label><input value={marca} onChange={(e) => setMarca(e.target.value)} required /></div>
          <div><label>Modello</label><input value={modello} onChange={(e) => setModello(e.target.value)} required /></div>
        </div>
        <div className="row">
          <div>
            <label>Tipo</label>
            <select value={tipo} onChange={(e) => setTipo(e.target.value as Tipologia)}>
              <option value="Auto">Auto</option>
              <option value="Furgone">Furgone</option>
              <option value="Moto">Moto</option>
            </select>
          </div>
          <div><label>Posti</label><input type="number" min={1} value={posti} onChange={(e) => setPosti(Number(e.target.value))} required /></div>
        </div>
        <div style={{ marginTop: '0.8rem' }}><button>Aggiungi</button></div>
      </form>
    </>
  )
}

function SezionePreferenze({ me, onSalva, onErrore }: SezioneProps) {
  const [animali, setAnimali] = useState(me.preferenze.animali)
  const [fumo, setFumo] = useState(me.preferenze.fumo)
  const [musica, setMusica] = useState(me.preferenze.musica)

  const submit = async (e: FormEvent) => {
    e.preventDefault()
    try { await aggiornaPreferenze({ animali, fumo, musica }); onSalva() }
    catch (err) { onErrore(messaggioErrore(err)) }
  }

  const stile = { width: 'auto', marginRight: 8 }
  return (
    <form onSubmit={submit}>
      <label><input type="checkbox" checked={animali} onChange={(e) => setAnimali(e.target.checked)} style={stile} /> Animali ammessi</label>
      <label><input type="checkbox" checked={fumo} onChange={(e) => setFumo(e.target.checked)} style={stile} /> Fumatori</label>
      <label><input type="checkbox" checked={musica} onChange={(e) => setMusica(e.target.checked)} style={stile} /> Musica</label>
      <div style={{ marginTop: '0.8rem' }}><button>Salva</button></div>
    </form>
  )
}
