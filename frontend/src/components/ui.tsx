import { MapPin, Star, User } from 'lucide-react'
import type { InputHTMLAttributes, ReactNode } from 'react'
import { C } from '../lib/tema'

export function Brand({ size = 22 }: { size?: number }) {
  return (
    <span style={{ display: 'inline-flex', alignItems: 'center', fontWeight: 900, fontSize: size, color: C.green, letterSpacing: -0.5 }}>
      <span style={{ position: 'relative' }}>
        c
        <MapPin size={size * 0.5} fill={C.ink} color={C.ink} style={{ position: 'absolute', top: -size * 0.32, right: -3 }} />
      </span>
      <span>ars</span>
    </span>
  )
}

export function Stelle({ voto, suffix }: { voto: number; suffix?: string }) {
  return (
    <span className="stelle">
      <Star size={12} fill={C.gold} color={C.gold} /> {voto.toFixed(1)}{suffix ? ` · ${suffix}` : ''}
    </span>
  )
}

export function Avatar({ size = 32, img }: { size?: number; img?: string | null }) {
  if (img) return <img src={img} alt="" style={{ width: size, height: size, borderRadius: 999, objectFit: 'cover' }} />
  return (
    <span style={{ width: size, height: size, borderRadius: 999, background: C.green, display: 'inline-flex', alignItems: 'center', justifyContent: 'center', flex: 'none' }}>
      <User size={size * 0.55} color="#fff" />
    </span>
  )
}

type CampoProps = { icon: ReactNode; label: string } & InputHTMLAttributes<HTMLInputElement>
export function Campo({ icon, label, ...input }: CampoProps) {
  return (
    <div className="campo">
      <span className="ic">{icon}</span>
      <div className="cc">
        <span className="et">{label}</span>
        <input {...input} />
      </div>
    </div>
  )
}

export function Toggle({ on, onClick }: { on: boolean; onClick: () => void }) {
  return (
    <button type="button" className={`toggle ${on ? 'on' : ''}`} onClick={onClick} aria-pressed={on}>
      <span className="pallino" />
    </button>
  )
}

export function Stepper({ value, min, max, onChange }: { value: number; min: number; max: number; onChange: (n: number) => void }) {
  return (
    <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', border: `1.5px solid ${C.line}`, borderRadius: 14, padding: '8px 14px' }}>
      <button type="button" onClick={() => onChange(Math.max(min, value - 1))}
        style={{ width: 32, height: 32, borderRadius: 10, border: 'none', background: C.greenSoft, color: C.greenDk, fontSize: 20, fontWeight: 900, cursor: 'pointer', padding: 0 }}>–</button>
      <span style={{ fontWeight: 900, fontSize: 20, color: C.ink }}>{value}</span>
      <button type="button" onClick={() => onChange(Math.min(max, value + 1))}
        style={{ width: 32, height: 32, borderRadius: 10, border: 'none', background: C.green, color: '#fff', fontSize: 20, fontWeight: 900, cursor: 'pointer', padding: 0 }}>+</button>
    </div>
  )
}
