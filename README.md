# Takwene — Track Management

A full-stack app for managing artists, their tracks, and the distribution of those tracks to
DSPs (Digital Service Providers) such as Spotify, Apple Music and YouTube.

| Part | Stack |
|------|-------|
| **API** | ASP.NET Core Web API · .NET 10 · EF Core 10 + SQLite · FluentValidation · JWT Bearer · Swagger |
| **Client** | Angular 21 (standalone components, signals) |
| **Architecture** | Clean Architecture: Domain · Application · Infrastructure · Api |

---

## Contents

1. [Quick start](#1-quick-start)
2. [Configuration & secrets](#2-configuration--secrets)
3. [Run the API](#3-run-the-api)
4. [Database & migrations](#4-database--migrations)
5. [Get a JWT token](#5-get-a-jwt-token)
6. [Run the Angular client](#6-run-the-angular-client)
7. [API reference](#7-api-reference)
8. [Project structure](#8-project-structure)

---

## 1. Quick start

**Prerequisites:** [.NET SDK 10+](https://dotnet.microsoft.com/download) and [Node.js](https://nodejs.org) 20.19+ / 22.12+.

```bash
git clone https://github.com/MohamedKonsowa/takwene-track-management.git
cd takwene-track-management

# 1) secrets (one time) — see section 2
dotnet user-secrets set "Jwt:Key" "replace-with-a-random-value-of-at-least-32-characters" --project src/TrackManagement.Api
dotnet user-secrets set "DemoUser:Password" "Takwene@2026" --project src/TrackManagement.Api

# 2) API → opens Swagger at http://localhost:5232/swagger
dotnet run --project src/TrackManagement.Api --launch-profile http

# 3) client (second terminal) → http://localhost:4200
cd client
npm install
npm start
```

---

## 2. Configuration & secrets

Non-sensitive settings live in `src/TrackManagement.Api/appsettings.json`:

| Key | Value | Purpose |
|-----|-------|---------|
| `ConnectionStrings:Default` | `Data Source=trackmanagement.db` | SQLite file |
| `Jwt:Issuer` / `Jwt:Audience` | `TrackManagement.Api` / `TrackManagement.Client` | Token validation |
| `Jwt:ExpiryMinutes` | `60` | Token lifetime |
| `DemoUser:Username` | `admin` | Demo login |

**Secrets are never committed.** Set them per machine:

| Secret | How to set |
|--------|-----------|
| `Jwt:Key` (≥ 32 chars) | `dotnet user-secrets set "Jwt:Key" "<random value>" --project src/TrackManagement.Api` |
| `DemoUser:Password` | `dotnet user-secrets set "DemoUser:Password" "<password>" --project src/TrackManagement.Api` |

- In **Visual Studio**: right-click the `TrackManagement.Api` project → **Manage User Secrets**.
- In **Docker / CI**: use environment variables `Jwt__Key` and `DemoUser__Password`.
- The API **refuses to start** if `Jwt:Key` is missing or shorter than 32 characters, with a message explaining how to set it.

---

## 3. Run the API

```bash
dotnet run --project src/TrackManagement.Api --launch-profile http
```

Or press **F5** in Visual Studio (`http` or `https` profile).

| | URL |
|--|-----|
| API | http://localhost:5232 (https profile: https://localhost:7120) |
| Swagger UI | http://localhost:5232/swagger (opens automatically) |

In the **Development** environment the API creates the SQLite database and applies all migrations,
including the seed data, on startup.

---

## 4. Database & migrations

- Database file: `src/TrackManagement.Api/trackmanagement.db` (git-ignored)
- Migrations: `src/TrackManagement.Infrastructure/Persistence/Migrations` — `InitialCreate` (schema) and `SeedData` (demo data)

```bash
# restore the pinned dotnet-ef tool (dotnet-tools.json)
dotnet tool restore

# apply migrations manually
dotnet ef database update --project src/TrackManagement.Infrastructure --startup-project src/TrackManagement.Api

# create a new migration after changing the model
dotnet ef migrations add <Name> --project src/TrackManagement.Infrastructure --startup-project src/TrackManagement.Api --output-dir Persistence/Migrations

# reset: delete the file; it is recreated and re-seeded on the next run
rm src/TrackManagement.Api/trackmanagement.db
```

> `dotnet ef` starts the API project to read its configuration, so set the secrets first.

### Seed data

| | |
|--|--|
| DSPs | Spotify, Apple Music, YouTube |
| Artists | TUL8TE (EG), Lege-Cy (EG), Saint Levant (PS), Marwan Pablo (EG) |
| Tracks | 9 tracks across Arabic Pop, Hip-Hop, Alternative and Trap, in all three statuses |
| Distributions | 16, consistent with each track's status (draft → none, submitted → pending/rejected, distributed → at least one live) |

Artist names and track titles are real trending releases; e-mails (`example.com`), ISRCs (fake `DEM`
registrant code), release dates and statuses are placeholder demo values.

---

## 5. Get a JWT token

Demo user: **`admin`** with the password you set as `DemoUser:Password`.
Login is limited to 5 attempts per minute per IP address.

### In Swagger
1. Open **POST /api/auth/login** → **Try it out** → send
   `{ "username": "admin", "password": "Takwene@2026" }`
2. Copy `accessToken` from the response.
3. Click **Authorize** (top right), paste the token, click **Authorize**.
4. Endpoints with a 🔒 now send `Authorization: Bearer <token>`.

### curl
```bash
curl -X POST http://localhost:5232/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"Takwene@2026"}'
```

### PowerShell
```powershell
$token = (Invoke-RestMethod -Method Post -Uri http://localhost:5232/api/auth/login `
  -ContentType "application/json" -Body '{"username":"admin","password":"Takwene@2026"}').accessToken
```

Response:
```json
{ "accessToken": "eyJhbGciOi...", "expiresAt": "2026-11-27T14:00:00Z" }
```

Protected call example:
```bash
curl -X POST http://localhost:5232/api/tracks/7/distribute \
  -H "Authorization: Bearer <accessToken>" \
  -H "Content-Type: application/json" \
  -d '{"dspIds":[1,2]}'
```

---

## 6. Run the Angular client

```bash
cd client
npm install
npm start
```

Open http://localhost:4200 (start the API first).

- **Track list** — title, artist, genre and status, with a status filter.
- **Track detail** — full track info plus each DSP's distribution status and submission date.

The dev server proxies `/api` to `http://localhost:5232` (`client/proxy.conf.json`), so no CORS setup is needed.

---

## 7. API reference

| Method | Route | Auth | Description |
|--------|-------|:----:|-------------|
| POST | `/api/auth/login` | | Get a JWT |
| GET | `/api/artists` | | List artists (id, name, country — no e-mails) |
| POST | `/api/artists` | 🔒 | Create an artist |
| GET | `/api/tracks?artistId=&genre=&status=` | | List tracks (all filters optional) |
| GET | `/api/tracks/{id}` | | Track details with DSP distribution statuses |
| POST | `/api/tracks` | 🔒 | Create a track (starts as `draft`) |
| POST | `/api/tracks/{id}/distribute` | 🔒 | Submit to DSPs — `{ "dspIds": [1, 2] }` |
| PATCH | `/api/tracks/{id}/status` | 🔒 | Change status — `{ "status": "submitted" }` |

### Business rules
- New tracks start as **draft**. Status only moves forward, one step at a time: `draft → submitted → distributed`.
- Distributing a draft track moves it to **submitted**. A track can be sent to each DSP only once.
- The artist must exist. ISRC is unique and has 12 characters (e.g. `EGDEM2500001`). Artist e-mail is unique.

### Errors (ProblemDetails, RFC 7807)

| Status | When |
|--------|------|
| 400 | Invalid input (field errors) or a broken business rule |
| 401 | Missing/invalid token, or wrong login |
| 404 | Track or artist not found |
| 409 | Duplicate ISRC / e-mail, or the track was already sent to that DSP (also for simultaneous duplicate requests) |
| 429 | More than 5 login attempts per minute from the same IP |
| 500 | Unexpected error (generic message, details only in the server log) |

---

## 8. Project structure

```
src/
├─ TrackManagement.Domain/            Entities and enums — properties only, no logic
├─ TrackManagement.Application/
│  ├─ Interfaces/                     Service, DbContext and token interfaces
│  ├─ Services/                       All business logic
│  ├─ DTOs/                           Request / response records
│  ├─ Validators/                     FluentValidation input rules
│  ├─ Exceptions/                     NotFound · Conflict · BusinessRule · Unauthorized
│  └─ Settings/                       Demo user settings
├─ TrackManagement.Infrastructure/
│  ├─ Persistence/                    AppDbContext, migrations, seed data
│  └─ Auth/                           JWT creation
└─ TrackManagement.Api/
   ├─ Controllers/                    Thin: call one service method, return the result
   ├─ Middleware/                     Exception → ProblemDetails
   ├─ Swagger/                        Lock icon only on [Authorize] endpoints
   └─ Program.cs
client/                               Angular app
```

Dependencies point inward: **Api → Application / Infrastructure → Domain**.

See [DECISIONS.md](DECISIONS.md) for design decisions and how AI tools were used.
