# CARS — Condivisione Automatica Rotte e Spostamenti

Piattaforma di car sharing — progetto di Ingegneria del Software T (gruppo 39: Bosi, Iachetta, Meola).
Primo prototipo: backend ASP.NET Core + PostgreSQL, frontend React, deployment a container.

## Stack
- Backend: ASP.NET Core 8 (C#), API REST, autenticazione JWT
- Persistenza: PostgreSQL 16 + Entity Framework Core
- Frontend: React + TypeScript (Vite)
- Test: NUnit + SQLite in-memory (34 test)
- Deploy: Docker + docker-compose · CI: GitHub Actions

## Avvio rapido (tutto in Docker)
```bash
cp .env.example .env        # poi personalizza le credenziali
docker compose up --build
```
- Frontend: http://localhost:5173
- API + Swagger: http://localhost:8080/swagger

## Sviluppo backend (senza Docker)
Serve un PostgreSQL locale (es. `docker compose up postgres`).
```bash
dotnet build CARS.sln
dotnet test  CARS.sln
dotnet run --project backend/Api       # http://localhost:8080
```

## Sviluppo frontend (senza Docker)
```bash
cd frontend
npm install
npm run dev                            # http://localhost:5173 (proxy /api -> :8080)
```
Richiede il backend attivo su :8080.

## Struttura
```
backend/Api      progetto ASP.NET Core (Domain, Persistence, Adapters, Auth, Controllers, Dto)
backend/Tests    NUnit (dominio + controller/integrazione su SQLite)
frontend         SPA React + TypeScript (Vite)
docker           Dockerfile del backend
docs             documentazione (piano, architettura)
```

Prerequisiti dev: .NET 8 SDK, Node 20+, Docker. Piano completo in `docs/piano-prototipo.md`, note di architettura in `docs/architettura.md`.
