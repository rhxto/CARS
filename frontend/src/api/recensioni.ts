import { api } from './client'
import type { Recensione } from '../types'

export const creaRecensione = (req: {
  viaggioId: number; usernameDestinatario: string; voto: number; commento: string | null
}) => api.post<Recensione>('/recensioni', req).then((r) => r.data)
