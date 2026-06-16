import { api } from './client'
import type { Tipologia, Viaggio } from '../types'

export interface FiltriRicerca {
  luogoPartenza?: string
  luogoArrivo?: string
  data?: string
  tipoVettura?: Tipologia
  postiMinimi?: number
  prezzoMin?: number
  prezzoMax?: number
}

export const cerca = (f: FiltriRicerca) =>
  api.get<Viaggio[]>('/viaggi', { params: f }).then((r) => r.data)

export const dettaglio = (id: number) =>
  api.get<Viaggio>(`/viaggi/${id}`).then((r) => r.data)

export const mieiViaggi = () => api.get<Viaggio[]>('/viaggi/miei').then((r) => r.data)

export const creaViaggio = (req: {
  veicoloId: number; luogoPartenza: string; luogoArrivo: string; dataOraPartenza: string
  posti: number; prezzo: number; informazioniAggiuntive: string | null
}) => api.post<Viaggio>('/viaggi', req).then((r) => r.data)

export const modificaViaggio = (id: number, req: {
  dataOraPartenza: string; prezzo: number; informazioniAggiuntive: string | null
}) => api.put(`/viaggi/${id}`, req)

export const annullaViaggio = (id: number) => api.delete(`/viaggi/${id}`)
