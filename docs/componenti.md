# CARS — Componenti del prototipo e mappatura con la teoria

Guida per spiegare il primo prototipo durante la discussione: per ogni parte diciamo **cosa fa**, **perché c'è** e **quale principio degli appunti realizza**. In fondo: la mappa principi→codice, le scelte di semplicità (per evitare over‑engineering) e cosa è volutamente fuori scope.

---

## 1. Architettura in breve

- **Client/Server a 3 livelli, thin client** (Mod2, "Scelta dell'architettura"): la logica sta sul server, il client è solo presentazione.
- **Architettura logica Boundary‑Control‑Entity** (§12.5): le viste React sono i **Boundary**, i controller ASP.NET Core sono i **Control**, le entità di dominio sono le **Entity**; sotto, la persistenza (Repository + EF Core + PostgreSQL).
- **Flusso di una richiesta:** React → HTTP/REST (JSON) → Controller → Repository → `ContestoCarSharing` (DbContext) → PostgreSQL. In sviluppo le chiamate `/api` sono inoltrate stessa‑origine (proxy Vite/nginx) → niente CORS.

```
Boundary (React)  →  Control (Controller)  →  Repository  →  EF Core DbContext  →  PostgreSQL
                                  ↘ Adapter pagamento (simulato)
        Entity (entità di dominio: attraversano tutti i livelli come modello)
```

---

## 2. Backend (ASP.NET Core 8, C#) — `backend/Api`

### 2.1 Dominio — livello *Entity* (`Domain/`)
**Cosa:** le entità del modello del dominio: `Utente`, `DatiAmministrativi` (0..1), `PreferenzeViaggio` (1), `Veicolo` (1..*), `Viaggio`, `Prenotazione`, `Recensione`; gli enum `Tipologia` e `StatoViaggio`; le eccezioni di dominio (`DominioException` e derivate).

**Principi degli appunti:**
- **ADT / incapsulamento / information hiding** (§2.1–2.2): campi con `private set`, lo stato si modifica solo tramite metodi (`AggiornaProfilo`, `DecrementaPosti`, …).
- **Design by contract** (§5.7, §12.4): gli **invarianti** stanno nell'entità — `Viaggio.Annulla()`/`Modifica()` solo se `PROGRAMMATO`, `DecrementaPosti` mai sotto zero, `Recensione` con voto 1..5 — e violarli lancia un'eccezione di dominio.
- **Reificazione delle associazioni molti‑a‑molti** (§8.2, §12.4): `Prenotazione` (Utente×Viaggio) e `Recensione` (Utente×Utente) sono classi con attributi propri.
- **Composizione invece di ereditarietà forzata** (§2.4, SRP): `DatiAmministrativi` e `PreferenzeViaggio` sono classi separate collegate a `Utente`, non campi appesi a tutti gli utenti.

### 2.2 Persistenza (`Persistence/`)
**Cosa:** `ContestoCarSharing` (DbContext EF Core) + una `IEntityTypeConfiguration` per entità; `IRepository<T>` e `Repository<T>`; le migrazioni; una `DesignTimeFactory`.

**Principi:**
- **Progettazione della persistenza / mapping E‑R** (§12.6): mappatura quasi 1‑1 dominio→tabelle via **ORM**; vincoli espliciti (unique su `username`, lunghezze, `enum`→stringa, `decimal(10,2)` per il denaro, FK con `Restrict` dove ci sono due FK verso la stessa tabella).
- **Pattern Repository + DIP** (§5.4, §7): i controller dipendono dall'astrazione `IRepository<T>`, non da EF Core.
- **Migrazioni = versioning dello schema** (coerente con il VCS, §6): committate, applicate allo startup.
- *Nota:* la `ContestoCarSharingDesignTimeFactory` serve **solo** a `dotnet ef` per generare le migrazioni; **non** è il Singleton `ContestoCarSharingFactory` del documento (vedi §7).

### 2.3 Control — i Controller (`Controllers/`)
**Cosa:** cinque controller, uno per area funzionale: `ControllerAutenticazione`, `ControllerProfilo`, `ControllerViaggi`, `ControllerPrenotazioni`, `ControllerRecensioni`.

**Principi:**
- **MVC / livello Control del BCE** (§7.12, §12.5): ricevono l'input (DTO), orchestrano dominio + repository + adapter, restituiscono DTO.
- **SRP** (§5.3): un controller per responsabilità (profilo, viaggi, …).
- **Validare tutti gli input prima delle query** (§13.7 linea guida 7; precondizioni del design by contract): le `DataAnnotations` sui DTO + `[ApiController]` rifiutano i dati non validi **prima** di EF/DB, restituendo un `ProblemDetails` leggibile (→ "fallire in modo controllato").
- **Operazione atomica** (prenotazione/annullamento): un'unica `SaveChanges()` = una transazione (l'Unit of Work è il DbContext scoped per richiesta).

### 2.4 Adapter del pagamento (`Adapters/`)
**Cosa:** porta `IServizioPagamento` + implementazione `SimulatorePagamenti` (transazione finta in locale).

**Principi:** **pattern Adapter** (§7.4) + **DIP/OCP** (§5.4, §5.6): il controller dipende solo dall'interfaccia; per passare al fornitore reale basta una nuova classe + una riga di DI, senza toccare la logica. È simulato perché il pagamento esterno è **fuori scope** (§3.8.1).

### 2.5 Autenticazione e sicurezza (`Auth/`, `GestoreEccezioniDominio`)
**Cosa:** `IHasherPassword` (PBKDF2), `IGeneratoreToken` (JWT), `OpzioniJwt`, `Validatori` (username/password), gestore eccezioni → `ProblemDetails`.

**Principi (cap. 13):** autenticazione **JWT** stateless; **password sempre hashate**, mai in chiaro (GDPR, §13.1); **lockout dopo 3 tentativi** (R19N) persistito su `Utente` così il backend resta stateless; HTTPS/TLS; validazione input contro input malevoli.

### 2.6 DTO (`Dto/`)
**Cosa:** `record` di richiesta/risposta separati dalle entità.

**Principi:** disaccoppiano **Boundary** ed **Entity** (non si espone il dominio sul filo), portano le regole di validazione, e tengono le firme stabili. Mapping **manuale** (vedi §7, anti‑over‑engineering).

---

## 3. Frontend (React + TypeScript) — `frontend/src`

È il livello **Boundary**: solo presentazione e chiamate API, **nessuna logica di business** (thin client).

| Parte | Cosa fa |
|---|---|
| `main.tsx`, `App.tsx` | bootstrap + tabella delle rotte |
| `auth/AuthContext` + `ProtectedRoute` | sessione JWT (token in `localStorage`), rotte protette |
| `api/*` | client REST tipizzato (axios) con interceptor del Bearer |
| `types/` | interfacce TypeScript che rispecchiano i DTO |
| `components/ui` + `Layout` | UI kit (Brand, Campo, Stelle, Avatar, Toggle, Stepper) + shell |
| `lib/tema`, `lib/format` | palette e formattazione (date/valuta in it‑IT) |
| `pages/*` | 10 schermate (login, registrazione, ricerca, dettaglio, crea/modifica/gestisci viaggio, profilo, profilo pubblico, recensione) |

Design system **verde menta / Nunito / icone lucide** come dai mockup del documento (§4.2.3). Formattazione di date e prezzi nel formato locale **solo in UI** (R10N); sul filo le date viaggiano in UTC/ISO.

---

## 4. Modello dati (PostgreSQL via EF Core)

Tabelle: `utenti`, `dati_amministrativi`, `preferenze_viaggio`, `veicoli`, `viaggi`, `prenotazioni`, `recensioni`. Relazioni: Utente 1—0..1 DatiAmministrativi, 1—1 PreferenzeViaggio, 1—* Veicolo, 1—* Viaggio (conducente); `Prenotazione` e `Recensione` reificano le molti‑a‑molti. Scelte: `enum`→stringa (schema leggibile), `decimal(10,2)` per il denaro, **timestamp in UTC**.

---

## 5. Deployment & CI

- **Docker / docker‑compose:** container `backend` (immagine multi‑stage) + `frontend` (nginx che serve la SPA e fa da proxy `/api`) + `postgres`. Migrazioni applicate allo startup. (§ deployment §12.6, §4.5 del documento)
- **CI (GitHub Actions):** backend `restore → format (analisi statica) → build → test`; frontend `lint → build`. Realizza la **continuous integration** e il controllo qualità sui semilavorati (§1.2).
- **Test:** 34 test NUnit (dominio + controller + integrazione) su **SQLite in‑memory**, definiti per ogni fase (§12.1 "piano di collaudo").

---

## 6. Mappa principi del corso → dove sono nel codice

| Principio / costrutto (appunti) | Dove |
|---|---|
| Architettura a livelli / **BCE** (§3, §12.5) | React (Boundary) · Controllers (Control) · Domain (Entity) |
| **Client/Server thin client** (Mod2) | React ↔ API REST ASP.NET Core |
| **SRP** (§5.3) | un controller / una configurazione / una entità per responsabilità |
| **DIP** (§5.4) | `IRepository<T>`, `IServizioPagamento`, `IHasherPassword`, `IGeneratoreToken` |
| **OCP** (§5.6) | adapter pagamento sostituibile senza modifiche ai controller |
| **Repository** (§7, §8.3) | `IRepository<T>` + `Repository<T>` su EF Core |
| **Adapter** (§7.4) | `IServizioPagamento` → `SimulatorePagamenti` |
| **MVC** (§7.12) | Controller + DTO + viste React |
| **Design by contract** (§5.7, §12.4) | invarianti nelle entità + validazione precondizioni nei controller |
| **Reificazione M:N** (§8.2) | `Prenotazione`, `Recensione` |
| **Incapsulamento** (§2.2) | campi `private set`, modifica solo via metodi |
| **Persistenza/E‑R via ORM** (§12.6) | `ContestoCarSharing` + configurazioni + migrazioni |
| **Sicurezza** (§13) | JWT, hashing, lockout R19N, validazione input, ProblemDetails |
| **Prototipo / incrementale‑iterativo** (§9.4–9.6) | una fase A0–A8 per funzionalità, ogni fase testata |

---

## 7. Scelte di semplicità (perché NON è over‑engineering)

| Cosa NON abbiamo fatto | Perché (giustificazione) |
|---|---|
| Niente soluzione multi‑progetto (Domain/Application/Infrastructure separati) | un solo progetto con i livelli BCE per **cartelle**: più lineare per un prototipo, i confini restano chiari |
| Niente Unit‑of‑Work separato | il **DbContext scoped** per richiesta è già la UoW; una `SaveChanges` = una transazione |
| Niente Moq | i test usano **SQLite in‑memory** + piccoli fake scritti a mano (es. `PagamentoFallisce`): più semplici e realistici |
| Niente AutoMapper | mapping **manuale** tra entità e DTO: poche righe, zero dipendenza/“magia” |
| Niente Singleton `ContestoCarSharingFactory` | nel documento serve **solo** al modulo Log, che è fuori scope → introdotto insieme a quello |
| Repository **leggero** | solo i metodi che servono (`Query`, `Find`, `Add`, …): il pattern del documento senza ceremony inutile |
| Entità fuori scope **non create** | `Segnalazione`, `Report`, `Log`, `Pagamento` non esistono ancora: niente codice morto |
| Pagamento/ente fiscale **simulati** | dietro l'Adapter, come previsto per il primo prototipo |

Principio guida: **rasoio di Occam / semplicità** (§5.2) — "ciò che non c'è non si rompe".

---

## 8. Fuori scope del primo prototipo (§3.8.1)

Volutamente **non** implementati (milestone successive): messaggistica interna, penali di annullamento, pagamento ed ente fiscale **reali**, modulo report, log/audit, pannello amministratore + sospensione utenti, gestione segnalazioni. Le entità di dominio relative non sono state create per non lasciare codice non usato.
