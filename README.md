# LyraBank

A graduation-project banking system built with ASP.NET Core + React + MSSQL.

- **Backend:** `BankAPI/` — ASP.NET Core 9 Web API, EF Core, JWT auth
- **Frontend:** `bank-frontend/` — React + Vite
- **Database:** MSSQL (SQL Server / SQL Server Express)
- **Tests:** `BankAPI.Tests/` — xUnit (18 tests)

### Dokümantasyon

- [docs/ERD.md](docs/ERD.md) — Veritabanı şeması (Mermaid)
- [docs/Architecture.md](docs/Architecture.md) — Mimari + akış diyagramları

### Testleri çalıştırma

```bash
cd BankAPI.Tests
dotnet test
```

---

## 1. Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)
- SQL Server / SQL Server Express
- `dotnet-ef` tool (for database migrations):
  ```bash
  dotnet tool install --global dotnet-ef
  ```

---

## 2. Run the backend locally

```bash
cd BankAPI
cp appsettings.Development.sample.json appsettings.Development.json   # on first clone only
# (edit the file to fill in your Gmail + connection string + JWT key)
dotnet restore
dotnet run
```

The API runs at `http://localhost:5000` (Swagger at `http://localhost:5000/swagger`).

> `appsettings.Development.json` is git-ignored because it contains your local
> Gmail App Password and JWT secret. Use `appsettings.Development.sample.json`
> as a template.

Local development configuration lives in `appsettings.Development.json`:
- the default connection string points at `localhost\SQLEXPRESS`
- a development-only JWT key is provided
- CORS allows `http://localhost:3000` and `http://localhost:5173`

On first run the app automatically:
- applies EF Core migrations (creates the database if it doesn't exist), and
- seeds demo users and accounts (see `Data/SeedData.cs`).

### Demo accounts

| Role  | TC Kimlik   | Password  |
|-------|-------------|-----------|
| Admin | 11111111111 | Admin123! |
| User  | 12345678901 | User123!  |

---

## 3. Run the frontend locally

```bash
cd bank-frontend
npm install
cp .env.example .env          # or copy manually on Windows
npm run dev
```

The dev server runs at `http://localhost:5173`. It reads the backend URL from
`VITE_API_URL` (falls back to `http://localhost:5000/api`).

---

## 4. Environment variables (for deployment)

The backend reads every secret from configuration. In production, set them as
environment variables — ASP.NET Core maps `Section__Key` to `Section:Key`.

| Variable | Purpose |
|---|---|
| `ConnectionStrings__DefaultConnection` | MSSQL connection string |
| `Jwt__Key` | JWT signing secret (use a long random string) |
| `Jwt__Issuer` | Token issuer (default `BankAPI`) |
| `Jwt__Audience` | Token audience (default `BankApp`) |
| `Email__From` | Sender Gmail address (leave empty to disable email) |
| `Email__AppPassword` | Gmail app password |
| `Cors__AllowedOrigins__0` | First allowed frontend origin, e.g. `https://bank.example.com` |
| `Cors__AllowedOrigins__1` | Additional origin, etc. |
| `Seed__AdminPassword` | Override the seed admin password (strongly recommended in production) |
| `Seed__UserPassword` | Override the seed demo user password |
| `ASPNETCORE_ENVIRONMENT` | Set to `Production` in production |

The frontend needs one build-time variable:

| Variable | Purpose |
|---|---|
| `VITE_API_URL` | Public URL of the backend API, e.g. `https://api.example.com/api` |

---

## 5. Database migrations

The project already includes an initial migration under `BankAPI/Migrations/`.

To add a new migration after changing entities:

```bash
cd BankAPI
dotnet ef migrations add <MigrationName>
```

To apply pending migrations manually (the app also does this on startup):

```bash
dotnet ef database update
```

---

## 6. Deploy the backend

1. Provision an MSSQL database and grab its connection string.
2. Set all environment variables from section 4 on your host
   (IIS, Azure App Service, Render, a VPS, etc.).
3. Publish:
   ```bash
   cd BankAPI
   dotnet publish -c Release -o ./publish
   ```
4. Copy the `publish/` folder to the server and run `dotnet BankAPI.dll`
   (or configure IIS / systemd / your platform's process manager).
5. On first start the app applies migrations and seeds demo data.

---

## 7. Deploy the frontend

```bash
cd bank-frontend
# Point the build at your deployed API
echo "VITE_API_URL=https://api.example.com/api" > .env.production
npm install
npm run build
```

The static output is in `bank-frontend/dist/`. Host it anywhere that serves
static files (Netlify, Vercel, IIS, Nginx, GitHub Pages, etc.).

**SPA routing fallback** — every route must fall back to `index.html` so
React Router can handle it on refresh. The repo already includes:
- `bank-frontend/vercel.json` (Vercel)
- `bank-frontend/netlify.toml` + `public/_redirects` (Netlify)

For IIS / Nginx / other static hosts, add a catch-all rewrite to `/index.html`.

Make sure the backend's `Cors__AllowedOrigins__0` includes the exact origin
where the frontend is served (scheme + host + port, no trailing slash).

---

## 8. Before you deploy — manual checklist

- [ ] Fill all production env vars (connection string, JWT key, CORS origins)
- [ ] Use a **new** long random `Jwt__Key` (do not reuse the dev value)
- [ ] Override `Seed__AdminPassword` / `Seed__UserPassword` so the demo accounts
      don't use the public default values
- [ ] Run the backend once with `ASPNETCORE_ENVIRONMENT=Production` to verify
      migrations and CORS
- [ ] Build the frontend with the production `VITE_API_URL`
- [ ] Confirm HTTPS is enabled at the host / reverse proxy level
