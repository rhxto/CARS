import { api } from './client'
import type { Prenotazione } from '../types'

export const prenota = (viaggioId: number, posti: number) =>
  api.post<Prenotazione>(`/viaggi/${viaggioId}/prenotazioni`, { posti }).then((r) => r.data)

export const miePrenotazioni = () =>
  api.get<Prenotazione[]>('/prenotazioni/mie').then((r) => r.data)
