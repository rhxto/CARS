import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { ChevronLeft } from 'lucide-react'
import { getProfiloPubblico, getRecensioni } from '../api/profilo'
import { messaggioErrore } from '../api/client'
import type { ProfiloPubblico as TProfiloPubblico, Recensione } from '../types'
import { formattaData } from '../lib/format'
import { Avatar, Stelle } from '../components/ui'
import { C } from '../lib/tema'

export function ProfiloPubblico() {
  const { username } = useParams()
  const navigate = useNavigate()
  const [profilo, setProfilo] = useState<TProfiloPubblico | null>(null)
  const [recensioni, setRecensioni] = useState<Recensione[]>([])
  const [errore, setErrore] = useState<string | null>(null)

  useEffect(() => {
    if (!username) return
    getProfiloPubblico(username).then(setProfilo).catch((e) => setErrore(messaggioErrore(e)))
    getRecensioni(username).then(setRecensioni).catch(() => { /* nessuna recensione */ })
  }, [username])

  if (errore) return <div className="corpo"><div className="errore">{errore}</div></div>
  if (!profilo) return <div className="corpo"><p className="muted">Caricamento…</p></div>

  return (
    <>
      <div className="testata">
        <div className="titolo-back">
          <button className="tondo" onClick={() => navigate(-1)}><ChevronLeft size={17} color={C.ink} /></button>
          <span className="t">Profilo</span>
        </div>
        <div style={{ display: 'flex', flexDirection: 'column', alignItems: 'center', gap: 6 }}>
          <span style={{ border: '3px solid #fff', borderRadius: 999, boxShadow: '0 6px 14px -6px rgba(28,43,36,.4)', display: 'flex' }}>
            <Avatar size={64} img={profilo.immagineProfilo} />
          </span>
          <div style={{ fontWeight: 900, fontSize: 16 }}>{profilo.nome} <span className="muted">@{profilo.username}</span></div>
          <Stelle voto={profilo.voto} suffix={`${profilo.numRecensioni} recensioni`} />
        </div>
      </div>
      <div className="corpo">
        {profilo.biografia && <div className="card">{profilo.biografia}</div>}
        <div className="sezione-tit">Recensioni ricevute</div>
        {recensioni.length === 0 && <p className="muted">Nessuna recensione.</p>}
        {recensioni.map((r) => (
          <div key={r.id} className="card">
            <div className="riga">
              <Stelle voto={r.voto} />
              <span className="muted" style={{ fontSize: 11.5 }}>{formattaData(r.dataRecensione)}</span>
            </div>
            <div className="muted" style={{ fontSize: 12, marginTop: 2 }}>da <b style={{ color: C.ink }}>{r.autore}</b></div>
            {r.commento && <div style={{ marginTop: 6 }}>{r.commento}</div>}
          </div>
        ))}
      </div>
    </>
  )
}
