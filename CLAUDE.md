# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

DingDing（叮叮）is a group-buying platform with a .NET 7 backend and Angular 17 frontend.

## Running the Project

### Backend (runs on http://localhost:5094)
```bash
cd backend
dotnet run --project src/DingDing.API
```
Swagger UI available at `http://localhost:5094/swagger` in Development mode.

### Frontend (runs on http://localhost:4200)
```bash
cd frontend
# Use full node path if 'npm'/'npx' not in PATH after fresh install:
"C:\Program Files\nodejs\npm.cmd" install
"C:\Program Files\nodejs\npx.cmd" ng serve
```

### Database
PostgreSQL 16 runs as a Windows service (`postgresql-x64-16`). Two databases exist:
- `dingding_dev` — used by Development environment (appsettings.Development.json)
- `dingding` — used by Production / Docker

Initialize a fresh database:
```bash
psql -U postgres -c "CREATE DATABASE dingding_dev;"
psql -U postgres -d dingding_dev -f database/init.sql
```

Default admin credentials: account `admin`, password `Admin@123`.

### Build & check
```bash
cd backend
dotnet build DingDing.sln          # build all projects
dotnet build DingDing.sln -c Release  # release build
```

## Backend Architecture

Clean Architecture with four projects under `backend/src/`:

```
DingDing.Domain          → Entities, Enums (no dependencies)
DingDing.Application     → Services, Interfaces, DTOs (depends on Domain)
DingDing.Infrastructure  → Repositories, JwtService, DbConnectionFactory (depends on Application+Domain)
DingDing.API             → Controllers, Program.cs (depends on Application+Infrastructure)
```

**Key design rules:**
- Controllers never touch the DB — they call Services only
- Services contain all business logic
- Repositories (Dapper) handle all SQL — raw SQL, no query builder
- `DefaultTypeMap.MatchNamesWithUnderscores = true` is set in `DapperConfig.Configure()` so PostgreSQL `snake_case` columns map automatically to C# `PascalCase` properties
- All API responses use `ApiResponse<T>` / `ApiResponse` from `DingDing.Application.Common`
- All DI registration is in `DingDing.Infrastructure.DependencyInjection.AddInfrastructure()`

**Business rules enforced in Services:**
- Orders snapshot `price` and `product_name` at creation time — these must never be updated
- GroupBuy `price` cannot be changed after creation (only Draft status allows edits, and price is excluded from `UpdateAsync`)
- Only `status = Active` GroupBuys accept new orders; orders also check `end_at`
- A user may only have one active order per GroupBuy

**JWT claims:** `sub` = user UUID, `unique_name` = account, `role` = Member|Admin. Controllers read user ID via `User.FindFirstValue(ClaimTypes.NameIdentifier)`.

## Frontend Architecture

Angular 17 standalone components under `frontend/src/app/`:

```
core/
  guards/        → authGuard, adminGuard (functional guards)
  interceptors/  → authInterceptor (attaches Bearer token)
  services/      → AuthService (signal-based state), GroupBuyService, OrderService
features/
  auth/          → login, register
  dashboard/     → dashboard (requires auth)
  group-buy/     → list, detail, form
  order/         → my-orders
  admin/         → admin-dashboard, admin-users, admin-groupbuys
shared/models/   → TypeScript interfaces matching backend DTOs
environments/    → environment.ts sets apiUrl = http://localhost:5094/api
```

All routes use lazy-loaded `loadComponent` / `loadChildren`. `AuthService` exposes `isLoggedIn` and `currentUser` as Angular signals; token is stored in `localStorage` under key `dd_token`.

## Database Schema

Three tables: `users`, `group_buys`, `orders`. See `database/init.sql` for full DDL.

Enum values stored as `SMALLINT`:
- `users.role`: 0=Member, 1=Admin
- `users.status`: 0=Active, 1=Disabled
- `group_buys.status`: 0=Draft, 1=Active, 2=Closed, 3=Completed, 4=Cancelled
- `orders.status`: 0=Active, 1=Cancelled

## Configuration

Backend reads from `appsettings.json` (overridden by `appsettings.Development.json` in dev):
- `ConnectionStrings:Default` — Npgsql connection string
- `Jwt:Key` / `Jwt:Issuer` / `Jwt:Audience`
- `AllowedOrigins` — comma-separated CORS origins

Frontend API base URL: `frontend/src/environments/environment.ts` → `apiUrl`.
