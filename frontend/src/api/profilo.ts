import { api } from './client'
import type {
  DatiAmministrativi, Preferenze, ProfiloPersonale, ProfiloPubblico, Recensione, Tipologia, Veicolo,
} from '../types'

export const getMe = () => api.get<ProfiloPersonale>('/profilo/me').then((r) => r.data)

export const aggiornaProfilo = (req: {
  nome: string; cognome: string; biografia: string | null; immagineProfilo: string | null
}) => api.put('/profilo/me', req)

export const aggiornaPreferenze = (req: Preferenze) => api.put('/profilo/me/preferenze', req)

export const aggiornaDatiAmministrativi = (req: DatiAmministrativi) =>
  api.put('/profilo/me/dati-amministrativi', req)

export const aggiungiVeicolo = (req: {
  targa: string; marca: string; modello: string; tipo: Tipologia; posti: number
}) => api.post<Veicolo>('/profilo/me/veicoli', req).then((r) => r.data)

export const eliminaVeicolo = (id: number) => api.delete(`/profilo/me/veicoli/${id}`)

export const getProfiloPubblico = (username: string) =>
  api.get<ProfiloPubblico>(`/utenti/${username}`).then((r) => r.data)

export const getRecensioni = (username: string) =>
  api.get<Recensione[]>(`/utenti/${username}/recensioni`).then((r) => r.data)
