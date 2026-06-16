import axios from 'axios'

export const api = axios.create({ baseURL: '/api' })

const KEY = 'cars_token'
export const getToken = () => localStorage.getItem(KEY)
export const setToken = (t: string) => localStorage.setItem(KEY, t)
export const clearToken = () => localStorage.removeItem(KEY)

api.interceptors.request.use((config) => {
  const t = getToken()
  if (t) config.headers.Authorization = `Bearer ${t}`
  return config
})

api.interceptors.response.use(
  (r) => r,
  (error) => {
    if (axios.isAxiosError(error) && error.response?.status === 401) clearToken()
    return Promise.reject(error)
  },
)

/** Estrae un messaggio leggibile da un errore (string, ProblemDetails o axios). */
export function messaggioErrore(e: unknown): string {
  if (axios.isAxiosError(e)) {
    const data = e.response?.data as unknown
    if (typeof data === 'string') return data
    if (data && typeof data === 'object' && 'detail' in data) {
      return String((data as { detail: unknown }).detail)
    }
    return e.message
  }
  return 'Errore imprevisto'
}
