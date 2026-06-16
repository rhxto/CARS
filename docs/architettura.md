# Architettura del prototipo

## Stile
Client/Server a 3 livelli, thin client, backend stateless. Architettura logica **Boundary-Control-Entity (BCE)**:

| BCE | Realizzazione |
|---|---|
| Boundary | SPA React (`frontend/`) |
| Control | Controller ASP.NET Core (`backend/Api/Controllers`) |
| Entity | Entità di dominio (`backend/Api/Domain`) |
| Persistenza | Repository + EF Core `ContestoCarSharing` → PostgreSQL |

Comunicazione REST/JSON; in dev proxy *same-origin* (Vite e nginx) → niente CORS.

## Pattern (dal documento §4)
- **Repository** — `IRepository<T>` + `Repository<T>` su EF Core. Il `DbContext` scoped per richiesta è l'unità di lavoro: una sola `SaveChanges` persiste atomicamente modifiche correlate (es. prenotazione = decremento posti + creazione prenotazione).
- **Adapter** — `IServizioPagamento` con `SimulatorePagamenti` (locale). Passare al provider reale = nuovo adapter + una riga di DI (DIP), senza toccare i controller.
- **MVC** — Controller + DTO + viste React.
- **Design by contract** — gli invarianti stanno nelle entità (`Viaggio.annulla()` solo se PROGRAMMATO, voto recensione 1..5, ecc.); le `DominioException` sono mappate da un `IExceptionHandler` su ProblemDetails 400.

## Decisioni e semplificazioni del prototipo
- **Un solo progetto backend** (`Api`) con i layer BCE per cartelle (niente multi-progetto).
- **Singleton `ContestoCarSharingFactory`**: non incluso ora — nel documento serve al solo modulo Log (fuori scope); verrà introdotto con quello.
- **Pagamento ed ente fiscale**: simulati in locale (nessun provider esterno reale).
- **Date** in UTC (`timestamptz`); formattazione it-IT solo nella UI (R10N).
- **Sicurezza**: JWT, hashing password (PBKDF2), lockout dopo 3 tentativi persistito su `Utente` (R19N); enum mappati a stringa; `decimal(10,2)` per il denaro.

## Fuori scope (milestone successive)
Messaggistica, penali, pagamento/ente fiscale reali, report, log/audit, pannello amministratore + sospensione, gestione segnalazioni.

## Esecuzione
Vedi `README.md`: `docker compose up --build` → frontend `:5173`, API/Swagger `:8080`.
