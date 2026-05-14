# LauncherHero Scale

> A **Clean Architecture .NET 8 Web API** template — CQRS with MediatR, JWT + Refresh Token Rotation, Role-based Auth, and EF Core with PostgreSQL. Ready to scale.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?logo=postgresql&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-ready-2496ED?logo=docker&logoColor=white)
![License](https://img.shields.io/badge/license-MIT-green)

---

## What's Included

A production-structured API split into four clean layers — Domain, Application, Infrastructure, and API. CQRS keeps commands and queries explicit; MediatR keeps handlers decoupled.

| Feature | Details |
|---|---|
| **JWT Authentication** | Access token (2h), HMAC-SHA256 signing |
| **Refresh Token Rotation** | Persisted, IP-tracked, one-time-use rotation |
| **Role-Based Authorization** | `user` and `admin` roles, seeded on startup |
| **CQRS + MediatR** | `RegisterUserCommand`, `LoginUserCommand`, `RefreshTokenCommand` |
| **Password Hashing** | BCrypt via `BcryptPasswordHasher` |
| **EF Core + PostgreSQL** | Code-first migrations with separate `IEntityTypeConfiguration<T>` classes |
| **Repository Pattern** | `IUserRepository`, `IRoleRepository` — no EF leaking into Application layer |
| **Exception Middleware** | Global `ExceptionMiddleware` — consistent ProblemDetails responses |
| **Swagger UI** | Interactive docs with Bearer auth (Development) |
| **Docker** | Multi-stage Alpine build, non-root user, `docker-compose` included |
| **Health Check** | `/health` endpoint |
| **Auto Migrations** | Migrations applied on startup — no manual `dotnet ef database update` needed |

---

## Tech Stack

- **Runtime** — .NET 8 / ASP.NET Core 8
- **Database** — PostgreSQL 16 via `Npgsql.EntityFrameworkCore.PostgreSQL`
- **CQRS** — `MediatR`
- **Auth** — `Microsoft.AspNetCore.Authentication.JwtBearer`
- **Password** — `BCrypt.Net-Next`
- **Docs** — Swashbuckle / Swagger UI
- **Container** — Docker (Alpine runtime, non-root)

---

## Quick Start

### Option A — Docker Compose (recommended)

```bash
git clone https://github.com/mturan07/launcherhero-scale.git
cd launcherhero-scale

docker-compose up --build
```

The API is ready at **`http://localhost:5090`**. PostgreSQL starts first; the API waits until it is healthy, then auto-applies migrations and seeds roles.

Open Swagger UI: **`http://localhost:5090/swagger`**

---

### Option B — Local (.NET CLI)

**Prerequisites:** .NET 8 SDK, PostgreSQL running locally.

```bash
# 1. Clone
git clone https://github.com/mturan07/launcherhero-scale.git
cd launcherhero-scale

# 2. Configure the connection string
#    Edit src/LauncherHero.Scale.Api/appsettings.json

# 3. Run (migrations apply automatically on startup)
dotnet run --project src/LauncherHero.Scale.Api
```

Open Swagger UI: **`http://localhost:5209/swagger`** *(port may differ — check terminal output)*

---

## Configuration

All settings live in `appsettings.json`. Values you **must** change before going to production:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=launcherhero_scale;Username=postgres;Password=postgres"
  },
  "Jwt": {
    "Secret": "CHANGE_THIS_TO_A_STRONG_SECRET_KEY",
    "Issuer": "launcherhero",
    "Audience": "launcherhero_scale"
  }
}
```

| Key | Description |
|---|---|
| `ConnectionStrings:DefaultConnection` | PostgreSQL connection string |
| `Jwt:Secret` | Signing key — **min 32 chars**, keep it secret |
| `Jwt:Issuer` / `Jwt:Audience` | JWT issuer and audience values |

---

## API Reference

### Auth

#### `POST /auth/register`
Create a new account.

```json
// Request
{
  "email": "jane@example.com",
  "password": "MySecret123!",
  "role": "user"
}

// Response 200
{
  "accessToken": "eyJhbGci...",
  "expiresAt": "2025-01-01T12:00:00Z",
  "refreshToken": "a1b2c3d4...",
  "user": {
    "id": "...",
    "email": "jane@example.com",
    "role": "user"
  }
}
```

Returns `409 Conflict` if the email is already registered.

---

#### `POST /auth/login`
Sign in with existing credentials.

```json
// Request
{
  "email": "jane@example.com",
  "password": "MySecret123!"
}

// Response 200 — same shape as /register
```

Returns `401 Unauthorized` on invalid credentials.

---

#### `POST /auth/refresh`
Exchange a valid refresh token for a new access token + refresh token pair.

```json
// Request
{
  "refreshToken": "a1b2c3d4..."
}

// Response 200 — same shape as /register
```

Old refresh token is invalidated on use (rotation).

---

#### `GET /auth/me` `[Authorize]`
Returns the authenticated user's profile.

```json
// Response 200
{
  "id": "...",
  "email": "jane@example.com",
  "role": "user"
}
```

---

### Users

#### `GET /user/profile` `[Authorize]`
Returns the authenticated user's profile (alias endpoint).

---

## Project Structure

```
LauncherHero.Scale/
├── src/
│   ├── LauncherHero.Scale.Domain/
│   │   └── Entities/
│   │       ├── user.cs
│   │       ├── role.cs
│   │       ├── refresh_token.cs
│   │       └── BaseEntity.cs
│   │
│   ├── LauncherHero.Scale.Application/
│   │   ├── Auth/
│   │   │   ├── Commands/           # RegisterUserCommand, LoginUserCommand, RefreshTokenCommand
│   │   │   ├── Handlers/           # One handler per command
│   │   │   ├── Interfaces/         # IUserRepository, IRoleRepository
│   │   │   └── DTO/                # AuthResponse, UserDto
│   │   └── Common/
│   │       └── Interfaces/         # IJwtService, IPasswordHasher
│   │
│   ├── LauncherHero.Scale.Infrastructure/
│   │   ├── Persistence/
│   │   │   ├── app_db_context.cs
│   │   │   ├── Configurations/     # UserConfiguration, RoleConfiguration, RefreshTokenConfiguration
│   │   │   ├── Migrations/
│   │   │   └── DatabaseSeeder.cs   # Seeds "user" and "admin" roles
│   │   ├── Repositories/           # UserRepository, RoleRepository
│   │   ├── Security/               # JwtService, BcryptPasswordHasher, JwtSettings
│   │   └── DependencyInjection.cs
│   │
│   └── LauncherHero.Scale.Api/
│       ├── Controllers/
│       │   ├── AuthController.cs   # POST /auth/register, /login, /refresh, GET /auth/me
│       │   └── UserController.cs   # GET /user/profile
│       ├── Contracts/Auth/         # RegisterRequest, LoginRequest, RefreshTokenRequest
│       ├── Middleware/             # ExceptionMiddleware
│       ├── appsettings.json
│       ├── docker-compose.yml
│       └── Dockerfile
├── docker-compose.yml
└── README.md
```

---

## Seeded Roles

On first startup, `DatabaseSeeder` creates two roles if they don't already exist:

| Role | Description |
|---|---|
| `user` | Standard user — pass `"role": "user"` in the register request |
| `admin` | Administrator — pass `"role": "admin"` in the register request |

---

## Extending This Template

| What | How |
|---|---|
| **Add a new entity** | Create `Domain/Entities/` → `IEntityTypeConfiguration<T>` in Infrastructure → Repository interface in Application → Handler → Controller |
| **Add claims** | Extend `JwtService.GenerateToken()` to include extra `Claim` objects |
| **Protect endpoints** | Add `[Authorize]` or `[Authorize(Roles = "admin")]` to controllers |
| **Add more pipeline behaviors** | Register `IPipelineBehavior<,>` with MediatR — validation, logging, etc. |
| **Switch to enterprise patterns** | See [LauncherHero Pro](https://github.com/mturan07/launcherhero-pro) |

---

## LauncherHero Template Family

| Template | Architecture | Best for |
|---|---|---|
| **Starter** | Single project | Learning, prototypes, small APIs |
| **Scale** *(this)* | Clean Architecture + CQRS | Production monoliths |
| **Pro** | Modular + Enterprise patterns | Large teams, complex domains |

---

## License

MIT © [Murat Turan](https://github.com/mturan07)
