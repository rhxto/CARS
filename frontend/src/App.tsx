import { Route, Routes } from 'react-router-dom'
import { Layout } from './components/Layout'
import { ProtectedRoute } from './auth/ProtectedRoute'
import { RicercaViaggi } from './pages/RicercaViaggi'
import { Login } from './pages/Login'
import { Registrazione } from './pages/Registrazione'
import { DettaglioViaggio } from './pages/DettaglioViaggio'
import { CreaViaggio } from './pages/CreaViaggio'
import { ModificaViaggio } from './pages/ModificaViaggio'
import { IMieiViaggi } from './pages/IMieiViaggi'
import { Profilo } from './pages/Profilo'
import { ProfiloPubblico } from './pages/ProfiloPubblico'
import { ScriviRecensione } from './pages/ScriviRecensione'

export default function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route path="/" element={<RicercaViaggi />} />
        <Route path="/login" element={<Login />} />
        <Route path="/registrazione" element={<Registrazione />} />
        <Route path="/viaggi/:id" element={<DettaglioViaggio />} />
        <Route path="/utenti/:username" element={<ProfiloPubblico />} />
        <Route path="/crea-viaggio" element={<ProtectedRoute><CreaViaggio /></ProtectedRoute>} />
        <Route path="/viaggi/:id/modifica" element={<ProtectedRoute><ModificaViaggio /></ProtectedRoute>} />
        <Route path="/i-miei-viaggi" element={<ProtectedRoute><IMieiViaggi /></ProtectedRoute>} />
        <Route path="/profilo" element={<ProtectedRoute><Profilo /></ProtectedRoute>} />
        <Route path="/viaggi/:id/recensione" element={<ProtectedRoute><ScriviRecensione /></ProtectedRoute>} />
      </Route>
    </Routes>
  )
}
