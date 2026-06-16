import { Navigate } from 'react-router-dom'
import type { ReactNode } from 'react'
import { useAuth } from './AuthContext'

export function ProtectedRoute({ children }: { children: ReactNode }) {
  const { utente, caricamento } = useAuth()
  if (caricamento) return <p className="container">Caricamento…</p>
  return utente ? <>{children}</> : <Navigate to="/login" replace />
}
