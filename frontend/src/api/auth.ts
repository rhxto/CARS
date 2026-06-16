import { api } from './client'
import type { TokenResponse } from '../types'

export interface RegistrazioneRequest {
  username: string
  password: string
  email: string
  nome: string
  cognome: string
}

export interface LoginRequest {
  username: string
  password: string
}

export const registra = (req: RegistrazioneRequest) =>
  api.post<TokenResponse>('/auth/register', req).then((r) => r.data)

export const login = (req: LoginRequest) =>
  api.post<TokenResponse>('/auth/login', req).then((r) => r.data)
