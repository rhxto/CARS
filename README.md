# CARS — Condivisione Automatica Rotte e Spostamenti

Piattaforma di car sharing — progetto di Ingegneria del Software T (gruppo 39: Bosi, Iachetta, Meola).
Questo repository contiene il **primo prototipo**: backend ASP.NET Core + PostgreSQL, frontend React, deployment a container.

## Stack
- Backend: ASP.NET Core 8 (C#), API REST, autenticazione JWT
- Persistenza: PostgreSQL 16 + Entity Framework Core
- Frontend: React + TypeScript (in arrivo nello Stage B)
- Test: NUnit + SQLite in-memory
- Deploy: Docker + docker-compose · CI: GitHub Actions

## Prerequisiti
- .NET 8 SDK · Docker + Docker Compose · Node 20+ (per il frontend)

## Avvio rapido (Docker)
```bash
cp .env.example .env      # poi modifica le credenziali
docker compose up --build # backend su http://localhost:8080 (Swagger: /swagger)
```

## Sviluppo backend (senza Docker)
```bash
dotnet build CARS.sln
dotnet test  CARS.sln
dotnet run --project backend/Api
```

## Struttura
```
backend/Api      progetto ASP.NET Core (Domain, Persistence, Adapters, Auth, Controllers, Dto)
backend/Tests    NUnit
frontend         SPA React (Stage B)
docker           Dockerfile
docs             documentazione (piano, modello, test plan)
```

Il piano di lavoro completo è in `docs/piano-prototipo.md`.
