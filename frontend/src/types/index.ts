export type Tipologia = 'Auto' | 'Furgone' | 'Moto'
export type StatoViaggio = 'Programmato' | 'InCorso' | 'Completato' | 'Annullato'

export interface TokenResponse {
  token: string
}

export interface Preferenze {
  animali: boolean
  fumo: boolean
  musica: boolean
}

export interface DatiAmministrativi {
  codiceFiscale: string
  numeroPatente: string
  dataScadenzaPatente: string // ISO date (yyyy-MM-dd)
  iban: string
  indirizzoResidenza: string
}

export interface Veicolo {
  id: number
  targa: string
  marca: string
  modello: string
  tipo: Tipologia
  posti: number
}

export interface ProfiloPersonale {
  username: string
  email: string
  nome: string
  cognome: string
  biografia: string | null
  immagineProfilo: string | null
  voto: number
  numRecensioni: number
  preferenze: Preferenze
  datiAmministrativi: DatiAmministrativi | null
  veicoli: Veicolo[]
}

export interface ProfiloPubblico {
  username: string
  nome: string
  biografia: string | null
  immagineProfilo: string | null
  voto: number
  numRecensioni: number
}

export interface Viaggio {
  id: number
  luogoPartenza: string
  luogoArrivo: string
  dataOraPartenza: string
  postiTotali: number
  postiDisponibili: number
  prezzo: number
  informazioniAggiuntive: string | null
  stato: StatoViaggio
  conducenteId: number
  veicoloId: number
  conducenteUsername: string
  conducenteVoto: number
  veicoloMarca: string
  veicoloModello: string
  veicoloTipo: Tipologia
  conducenteAnimali: boolean
  conducenteFumo: boolean
  conducenteMusica: boolean
}

export interface Prenotazione {
  id: number
  viaggioId: number
  passeggeroId: number
  postiPrenotati: number
  idTransazione: string
  importoPagato: number
  dataPrenotazione: string
}

export interface Recensione {
  id: number
  viaggioId: number
  autore: string
  destinatario: string
  voto: number
  commento: string | null
  dataRecensione: string
}
