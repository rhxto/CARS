# CARS — Piano del Primo Prototipo (Giugno 2026)

## Context
**CARS = "Condivisione Automatica Rotte e Spostamenti"**, piattaforma di car sharing — progetto di Ingegneria del Software T, gruppo 39 (Bosi, Iachetta, Meola). Il documento di progettazione (`CARS-final.pdf`) è già consegnato e prescrive stack, modello del dominio, architettura BCE, persistenza, test, CI e deployment a container. Il repo `~/Git/CARS` è vuoto.

Obiettivo: costruire il **primo prototipo** (scopo dichiarato §3.8.1: validare l'architettura e dimostrare il flusso d'uso principale end‑to‑end), restando **semplice, lineare e leggibile** — niente complessità aggiunta non necessaria a un prototipo.

**Decisioni:** Frontend **React** (come da PDF) · strategia **Backend‑first** (prima l'API REST completa con test/Docker/CI, validabile via Swagger; poi la SPA React) · repo e CI su **GitHub + GitHub Actions**.

> Prerequisito: installare **.NET 8 SDK (LTS)** + tool `dotnet-ef` (la macchina ha Node e Docker, non il .NET SDK). Versione fissata via `global.json`.

## Stack (fisso dal documento §4.1.3)
| Area | Tecnologia |
|---|---|
| Backend | ASP.NET Core 8, C# — API REST, stateless |
| Auth | JWT + hashing password (`PasswordHasher<T>`) |
| Frontend | React + TypeScript (Vite), responsive |
| Persistenza | PostgreSQL 16 + Entity Framework Core |
| Pattern | MVC, Repository (leggero), Adapter (pagamento simulato) |
| Test | NUnit + SQLite in‑memory (**niente Moq**) |
| Deploy | Docker + docker‑compose (backend + postgres) |
| CI | GitHub Actions: compile → analisi statica → unit → integration |

## Scelte di semplicità (cosa NON facciamo)
- **Un solo progetto backend** (`Api`) con i layer BCE espressi per **cartelle**, non 4‑5 progetti separati. Più un progetto `Tests`.
- **Niente Moq**: i test usano il `DbContext` SQLite in‑memory e piccoli **fake scritti a mano** (es. `PagamentoOk`, `PagamentoFallisce`).
- **Niente AutoMapper**: DTO come `record` + mapping manuale.
- **Niente Unit‑of‑Work esplicito**: EF Core esegue ogni `SaveChanges()` in transazione → i flussi atomici (prenotazione, annullamento) si fanno con un solo `SaveChanges`.
- **Niente Singleton `ContestoCarSharingFactory` ora**: si usa `AddDbContext` scoped standard. La factory Singleton del documento serve solo al modulo Log → arriva con quello (fuori scope).
- Repository **leggero**: un `IRepository<T>` generico + i pochi metodi di query che servono (es. ricerca per filtri, ricerca per username).

## Architettura: BCE → cartelle
React (Boundary) → Controllers ASP.NET (Control) → Repository → `ContestoCarSharing` (EF Core) → PostgreSQL. Le **entità di dominio** contengono gli invarianti (design by contract: es. `Viaggio.annulla()` valido solo se `PROGRAMMATO`). Adapter per il pagamento (simulato).

```
CARS/
├─ global.json · .gitignore · README.md · CARS.sln
├─ backend/
│  ├─ Api/                     # unico progetto ASP.NET Core
│  │  ├─ Domain/               # entità, enum, eccezioni di dominio (logica/invarianti qui)
│  │  ├─ Persistence/          # ContestoCarSharing, Configurations/, Repository, Migrations/
│  │  ├─ Adapters/             # IServizioPagamento + SimulatorePagamenti
│  │  ├─ Auth/                 # JWT + hashing password
│  │  ├─ Controllers/          # Control (orchestrano dominio + repository + adapter)
│  │  ├─ Dto/                  # record request/response
│  │  └─ Program.cs            # DI, EF/Npgsql, JWT, CORS, Swagger, Migrate() allo startup
│  └─ Tests/                   # NUnit: test di dominio + test con SQLite in‑memory
├─ frontend/                   # React + TS (Vite): src/{api,types,auth,pages,components}
├─ docker/Dockerfile · docker-compose.yml · .env.example
└─ .github/workflows/{backend-ci.yml, frontend-ci.yml}
```

**File chiave:** `backend/Api/Domain/Viaggio.cs` (macchina a stati + invarianti) · `backend/Api/Persistence/ContestoCarSharing.cs` · `backend/Api/Controllers/ControllerPrenotazioni.cs` (prenotazione atomica) · `backend/Api/Program.cs` · `docker-compose.yml`.

## Scope del prototipo (§3.8.1)
**Incluso:** Registrazione · Autenticazione (JWT + lockout dopo 3 tentativi) · GestioneProfilo (dati personali, dati amministrativi [0..1], veicoli [1..*], preferenze [1]) · VisualizzaProfilo · CreazioneViaggio (conducente; applica quota piattaforma) · RicercaViaggio + filtri · PrenotazioneViaggio **con pagamento simulato** · GestioneViaggio (modifica/annulla un viaggio `PROGRAMMATO`, con cancellazione a cascata delle prenotazioni) · CreazioneRecensione + GestioneRecensioni (voto 1..5).
**Escluso (milestone successive):** messaggistica, penali, pagamento esterno reale, ente fiscale, report, log/audit, pannello admin + sospensione, segnalazioni.

## Build order — Backend‑first
**Stage A — API REST completa + test + Docker + CI**
- **A0** Scaffolding: repo GitHub, `global.json`, `CARS.sln`, progetti `Api` + `Tests` che compilano, `backend-ci.yml` verde.
- **A1** Fondamenta: entità `Utente`, `ContestoCarSharing` + configurazione (unique su `username`), migration iniziale, repository generico; `docker-compose.yml` (backend + postgres) con `Migrate()` allo startup + Swagger. *Exit:* `docker compose up` ok.
- **A2** Auth: registrazione, login, JWT, hashing, **lockout 3 tentativi** (stato su `Utente`: `tentativiFalliti`, `bloccatoFinoA`). `PreferenzeViaggio` con default.
- **A3** Profilo: `DatiAmministrativi` (0..1, `dataScadenzaPatente` futura), `Veicolo` (1..*, targa 7, enum `Tipologia`), preferenze; profilo pubblico in lettura.
- **A4** CreazioneViaggio: `Viaggio` + metodi di stato (enum `StatoViaggio`); richiede dati amministrativi + ≥1 veicolo; applica quota piattaforma (prezzo finale > base).
- **A5** Ricerca + filtri: solo `PROGRAMMATO` con `postiDisponibili>0`; filtri partenza/arrivo, data/ora, tipo, posti, fascia prezzo.
- **A6** Prenotazione + pagamento simulato: `IServizioPagamento` + `SimulatorePagamenti`; `Prenotazione`; flusso **atomico** (un `SaveChanges`): se il pagamento fallisce si lancia prima → niente scritto; se ok si crea la prenotazione con `idTransazione` e si decrementano i posti.
- **A7** GestioneViaggio: modifica/annulla (solo `PROGRAMMATO`→`ANNULLATO`; cascata sulle prenotazioni; rimborso simulato; un `SaveChanges`).
- **A8** Recensioni: `Recensione` (voto 1..5; FK autore/destinatario + viaggio); solo se viaggio `COMPLETATO` e condiviso; aggiorna media/numero recensioni.

*Exit Stage A:* intero flusso dimostrabile via **Swagger** contro Postgres in Docker; CI verde.

**Stage B — SPA React (sopra l'API finita)**
B0 scaffold Vite+TS (`AuthContext`, `api/client.ts` con Bearer, routing, shell responsive; `frontend-ci.yml` verde) → B1 Registrazione/Login → B2 Profilo (tab) + profilo pubblico → B3 CreaViaggio → B4 Ricerca/filtri/Dettaglio → B5 Prenotazione + "I miei viaggi" → B6 Modifica/Annulla → B7 Recensioni → B8 `frontend/Dockerfile` (nginx) in compose. *Exit:* demo full‑stack con `docker compose up`.

Ogni fase entra in `main` solo a test verdi. A2–A5 parallelizzabili; A6 dipende da A4+A5; A7 da A6; A8 da A6.

## Persistenza EF Core — punti chiave
Enum mappati a **stringa**; denaro `decimal` con `HasPrecision(10,2)`; `username` unique; `targa` lunghezza fissa 7; relazioni `Utente`↔`DatiAmministrativi` 1:0..1, ↔`PreferenzeViaggio` 1:1, ↔`Veicolo` 1:1..*; `Prenotazione`/`Recensione` come associazioni reificate (sulle due FK a `Utente` di `Recensione` usare `DeleteBehavior.Restrict`). Timestamp in **UTC**, formattazione it‑IT solo nella UI (R10N). Migrations committate; connection string da env.

## Sicurezza
JWT con chiave da env; `[Authorize]` ovunque tranne `/api/auth/*` e profilo pubblico. Password sempre hashate, mai in log (GDPR R03N). Lockout persistito su `Utente` (backend resta stateless).

## Test (semplici, niente Moq)
- **Dominio (puri):** `Viaggio` (transizioni, `decrementaPosti`, `annulla` guard), `Recensione` (voto fuori [1,5] → eccezione), `Utente`.
- **Con SQLite in‑memory:** ricerca ritorna solo `PROGRAMMATO`; unicità username; prenotazione decrementa i posti; **pagamento fallito → nessuna prenotazione** (fake `PagamentoFallisce`); lockout dopo 3 login errati; annullamento a cascata.
- `docs/test-plan.md`: matrice requisito → test. Merge bloccato se rosso.

## Docker & CI
**Dockerfile** multi‑stage (sdk 8 → aspnet 8). **docker-compose.yml**: `postgres` (volume + healthcheck) + `backend` (`depends_on: service_healthy`, env per connection string/JWT); `frontend` (nginx) in Stage B; segreti via `.env` (gitignored), `.env.example` committato. **GitHub Actions** `backend-ci.yml`: restore → `dotnet format --verify-no-changes` → build → `dotnet test` (unit, poi integration su SQLite, nessun servizio Postgres in CI). `frontend-ci.yml`: `npm ci` → lint → build. Branch protection: entrambi verdi per il merge.

## Divisione del lavoro
| Team (documento) | Owner |
|---|---|
| Persistenza | **Bosi** — DbContext, configurazioni, repository, migrations, harness SQLite |
| Sviluppo + Progettazione | **Iachetta** — entità+invarianti, controller, DTO, confini BCE |
| Grafico + frontend | **Meola** — SPA React, api client, JWT, layout responsive |
| Sicurezza | Bosi + Iachetta (lockout/persistenza; JWT/hashing) |
| Collaudo | a rotazione — chi costruisce la slice ne scrive i test; PR riviste da ≥1 altro |

Anti‑blocco: concordare i **DTO di ogni fase prima**; backend e frontend procedono in parallelo (Meola mocka finché l'endpoint non c'è); persistenza una fase avanti.

## Verifica (end‑to‑end)
1. `dotnet test` → tutto verde (inclusi rollback pagamento e cascata annullamento).
2. `docker compose up` → backend + postgres su, migrazioni applicate.
3. Flusso via **Swagger** (`/swagger`): register → login (JWT) → dati profilo + veicolo → crea viaggio (prezzo con quota) → ricerca con filtri → prenota (posti decrementati) → annulla (cascata) → recensione (1..5). Verifica lockout: 3 login errati → bloccato.
4. Push su GitHub → `backend-ci` e `frontend-ci` verdi.
5. Fine Stage B: `docker compose up` con `frontend` → stessi flussi dalla UI React.

> Nota: come primo passo (A0) questo piano viene salvato anche nel repo come `docs/piano-prototipo.md`, così resta un artefatto del progetto.
