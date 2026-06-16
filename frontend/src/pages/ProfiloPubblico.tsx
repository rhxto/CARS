import { useEffect, useState } from 'react'
import { useParams } from 'react-router-dom'
import { getProfiloPubblico, getRecensioni } from '../api/profilo'
import { messaggioErrore } from '../api/client'
import type { ProfiloPubblico as TProfiloPubblico, Recensione } from '../types'
import { formattaData } from '../lib/format'

export function ProfiloPubblico() {
  const { username } = useParams()
  const [profilo, setProfilo] = useState<TProfiloPubblico | null>(null)
  const [recensioni, setRecensioni] = useState<Recensione[]>([])
  const [errore, setErrore] = useState<string | null>(null)

  useEffect(() => {
    if (!username) return
    getProfiloPubblico(username).then(setProfilo).catch((e) => setErrore(messaggioErrore(e)))
    getRecensioni(username).then(setRecensioni).catch(() => { /* nessuna recensione */ })
  }, [username])

  if (errore) return <div className="errore">{errore}</div>
  if (!profilo) return <p className="muted">Caricamento…</p>

  return (
    <>
      <h1>{profilo.nome} <span className="muted">@{profilo.username}</span></h1>
      <div className="card">
        {profilo.immagineProfilo && <img src={profilo.immagineProfilo} alt="" style={{ maxWidth: 120, borderRadius: 8 }} />}
        {profilo.biografia && <p>{profilo.biografia}</p>}
        <p>★ {profilo.voto.toFixed(1)} · {profilo.numRecensioni} recensioni</p>
      </div>

      <h3>Recensioni ricevute</h3>
      {recensioni.length === 0 && <p className="muted">Nessuna recensione.</p>}
      {recensioni.map((r) => (
        <div className="card" key={r.id}>
          <p>★ {r.voto} · da <b>{r.autore}</b> · {formattaData(r.dataRecensione)}</p>
          {r.commento && <p>{r.commento}</p>}
        </div>
      ))}
    </>
  )
}
