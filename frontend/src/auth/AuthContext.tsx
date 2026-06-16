import { createContext, useContext, useEffect, useState, type ReactNode } from 'react'
import { clearToken, getToken, setToken } from '../api/client'
import { getMe } from '../api/profilo'
import * as authApi from '../api/auth'
import type { ProfiloPersonale } from '../types'

interface AuthState {
  utente: ProfiloPersonale | null
  caricamento: boolean
  login: (username: string, password: string) => Promise<void>
  registra: (req: authApi.RegistrazioneRequest) => Promise<void>
  logout: () => void
  ricarica: () => Promise<void>
}

const AuthContext = createContext<AuthState | undefined>(undefined)

export function AuthProvider({ children }: { children: ReactNode }) {
  const [utente, setUtente] = useState<ProfiloPersonale | null>(null)
  const [caricamento, setCaricamento] = useState(true)

  const ricarica = async () => {
    try {
      setUtente(await getMe())
    } catch {
      setUtente(null)
    }
  }

  useEffect(() => {
    if (!getToken()) {
      setCaricamento(false)
      return
    }
    ricarica().finally(() => setCaricamento(false))
  }, [])

  const login = async (username: string, password: string) => {
    const { token } = await authApi.login({ username, password })
    setToken(token)
    await ricarica()
  }

  const registra = async (req: authApi.RegistrazioneRequest) => {
    const { token } = await authApi.registra(req)
    setToken(token)
    await ricarica()
  }

  const logout = () => {
    clearToken()
    setUtente(null)
  }

  return (
    <AuthContext.Provider value={{ utente, caricamento, login, registra, logout, ricarica }}>
      {children}
    </AuthContext.Provider>
  )
}

// eslint-disable-next-line react-refresh/only-export-components
export function useAuth() {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth deve essere usato dentro <AuthProvider>')
  return ctx
}
