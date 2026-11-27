# Track Management — Simple Implementation Plan

> **Note:** this is the implementation plan written and reviewed **before** coding. The final project
> differs in a few places: real trending Arabic artists in the seed data, Swagger opening on startup,
> and three security fixes (login rate limiting, no e-mails in the public artist list, 409 instead of
> 500 for simultaneous duplicates). See [README.md](README.md) and [DECISIONS.md](DECISIONS.md) for the final state.

> Goal: meet **every requirement in the brief** with the **least code**, so every line is easy to explain in an interview.
> Stack: **.NET 10**, EF Core + **SQLite**, JWT, Swagger, **Angular 21**.

## 1. What the brief requires (checklist)

- [ ] Entities: Artist, Track, DSP, TrackDistribution
- [ ] 7 endpoints (artists ×2, tracks ×5)
- [ ] EF Core with migrations
- [ ] Clean Architecture
- [ ] Input validation with meaningful errors
- [ ] At least one JWT-protected endpoint
- [ ] Seed: 3+ artists, 8+ tracks (different genres/statuses), 3 DSPs
- [ ] Angular: Track List (filter by status) + Track Detail
- [ ] README.md (setup, migrations, how to get a JWT) + DECISIONS.md
- [ ] Clean commit history (several small commits)

Nothing else. No extra endpoints, no extra features.

## 2. Project structure (Clean Architecture, kept minimal)

```
TrackManagement.sln
src/
  TrackManagement.Domain/
    Entities/        Artist, Track, Dsp, TrackDistribution   (properties only, no methods)
    Enums/           TrackStatus, DistributionStatus
  TrackManagement.Application/
    Interfaces/      IArtistService, ITrackService, IAuthService, IAppDbContext, ITokenService
    Services/        ArtistService, TrackService, AuthService   ← ALL business logic lives here
    DTOs/            request/response records
    Validators/      FluentValidation validators (input format rules only)
    Exceptions/      NotFoundException, ConflictException, BusinessRuleException
  TrackManagement.Infrastructure/
    Persistence/     AppDbContext, entity configurations, migrations, seed data
    Auth/            TokenService (creates the JWT)
  TrackManagement.Api/
    Controllers/     ArtistsController, TracksController, AuthController (thin: call a service, return result)
    Middleware/      ExceptionMiddleware
    Program.cs
client/              Angular app
```

**Rules for where code goes**
- **Entities:** properties only. No methods, no logic.
- **Controllers:** no logic. Receive the request → call one service method → return the result.
- **Services:** all business logic (existence checks, uniqueness, status rules, distribution).
- **Interfaces** live in `Interfaces/`, implementations in `Services/` — never in the same file or folder.
- **No tests** project.

Dependencies point inward: Api → Application/Infrastructure → Domain.
Application talks to the database through `IAppDbContext` (implemented in Infrastructure).

## 3. Data model

| Entity | Fields | Notes |
|--------|--------|-------|
| Artist | Id, Name, Email, Country | |
| Track | Id, Title, ArtistId, Isrc, ReleaseDate, Genre, Status | ISRC has a **unique index** |
| Dsp | Id, Name | Spotify, Apple Music, YouTube |
| TrackDistribution | Id, TrackId, DspId, SubmittedAt, Status | |

- `TrackStatus`: Draft, Submitted, Distributed
- `DistributionStatus`: Pending, Live, Rejected
- Enums stored as text in the DB and sent as text in JSON (`"draft"`, `"pending"`).
- Plain classes with public properties only — no methods, no logic.

## 4. Endpoints

| Method | Route | Auth | Does |
|--------|-------|------|------|
| POST | `/api/auth/login` | public | Returns a JWT for the demo user |
| POST | `/api/artists` | 🔒 | Create artist |
| GET | `/api/artists` | public | List artists |
| POST | `/api/tracks` | 🔒 | Create track (starts as `draft`) |
| GET | `/api/tracks?artistId=&genre=&status=` | public | List tracks, optional filters |
| GET | `/api/tracks/{id}` | public | Track + its DSP distributions |
| POST | `/api/tracks/{id}/distribute` | 🔒 | Body `{ "dspIds": [1,2] }` |
| PATCH | `/api/tracks/{id}/status` | 🔒 | Body `{ "status": "submitted" }` |

Reads are public (the Angular app only reads); writes need a token.

## 5. Business rules (all in `TrackService`)

1. **Create track:** artist must exist (404); ISRC must be unique (409).
2. **Status update:** only forward, one step at a time: `draft → submitted → distributed`. Anything else → 400 with a clear message.
3. **Distribute:**
   - track must exist (404), DSP ids must exist (400)
   - a DSP the track is already sent to → 409
   - creates one `pending` distribution per DSP with `SubmittedAt = now (UTC)`
   - if the track was `draft`, it becomes `submitted`

## 6. Validation & errors

- **FluentValidation** validators in `Application/Validators/`, one per request DTO.
  They only check **input format** (required, length, email, ISRC pattern, status value).
  Anything that needs the database (artist exists, ISRC unique, status rules) stays in the **services**.
- The **service** calls `validator.ValidateAndThrowAsync(request)` as its first line, so controllers stay empty of logic.
- ISRC format: 12 chars, `^[A-Z]{2}[A-Z0-9]{3}[0-9]{7}$` (e.g. `EGA0A2400001`).
- One small **exception middleware** turns exceptions into ProblemDetails:

| Exception | HTTP |
|-----------|------|
| `ValidationException` (FluentValidation) | 400 + field errors |
| `BusinessRuleException` | 400 |
| `NotFoundException` | 404 |
| `ConflictException` | 409 |
| anything else | 500, generic message, no stack trace |

## 7. JWT (simple)

- `POST /api/auth/login` with `{ "username": "admin", "password": "..." }`.
- Demo credentials and the signing key come from **configuration** (not hard-coded in C#):
  - `appsettings.json`: issuer, audience, expiry
  - **user-secrets** (local only, never committed): `Jwt:Key`, `DemoUser:Password`
- Token lifetime 60 min; issuer, audience, lifetime and signature are validated.
- No users table, no roles. (Documented as a known simplification in DECISIONS.md.)

## 8. Seed data (EF `HasData`, fixed values only)

- 3 DSPs: Spotify, Apple Music, YouTube
- 3 artists (fictional, MENA: Egypt, Saudi Arabia, Lebanon)
- 8 tracks across genres (Arabic Pop, Mahraganat, Khaleeji, Indie, Rai, Hip-Hop) and all 3 statuses
- A few distributions matching the statuses (draft → none, submitted → pending, distributed → live)
- Fixed IDs and fixed dates — **no `DateTime.Now`** (it would create a new migration on every build)

## 9. Angular (simple)

- `TrackListComponent` — table: title, artist, genre, status + a status dropdown filter
- `TrackDetailComponent` — track info + table of DSP name / status / submitted date
- `TrackService` — 2 `HttpClient` calls
- Routes: `/tracks`, `/tracks/:id`. No UI library, no auth in the UI (reads are public).
- Angular dev proxy to the API (avoids CORS setup issues in dev).

## 10. Build order → commits

| # | Commit |
|---|--------|
| 1 | `chore: create solution with clean architecture projects` |
| 2 | `feat: add entities and DbContext with initial migration` |
| 3 | `feat: seed artists, tracks and DSPs` |
| 4 | `feat: add error handling middleware` |
| 5 | `feat: add artists service, validators and endpoints` |
| 6 | `feat: add tracks service, validators and endpoints` |
| 7 | `feat: add JWT login and protect write endpoints` |
| 8 | `feat: add Angular track list and detail views` |
| 9 | `docs: add README and DECISIONS` |

## 11. What we dropped from the first version (and why)

| Dropped | Why it's OK |
|---------|-------------|
| Rich domain entities (private setters, methods) | All rules live in services — one place to read |
| Users table + password hashing | Single demo user from config is enough for "one JWT endpoint" |
| Extra endpoints (DSP callback, artist by id) | Not in the brief |
| Withdraw to draft, resubmit rejected | Not in the brief; forward-only status is simpler |
| Custom OpenAPI transformers | Swagger with a standard Bearer button |
| Unit tests | Not required by the brief; no tests project |

## 12. DECISIONS.md — keep notes while building

For each step: what AI generated, what you changed and why, security issues spotted, AI mistakes fixed.
Watch for: hard-coded JWT key, disabled token validation, `AllowAnyOrigin`, returning EF entities directly, `DateTime.Now` in seed data, stack traces in error responses.
