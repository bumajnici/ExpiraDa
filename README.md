# ExpiraDa

ExpiraDa is a .NET 10 modular monolith backed by PostgreSQL and Entity Framework Core. The Web API uses controllers and JWT bearer authentication.

## Local Docker Compose

1. Copy `.env.example` to `.env` in the repository root.
2. Replace the sample PostgreSQL password and JWT signing key. Use a random JWT key of at least 32 bytes. Keep `.env` local; Git ignores it.
3. Keep `ASPNETCORE_ENVIRONMENT=Development` for local Swagger and automatic development migrations.
4. Start the stack from the repository root:

   ```powershell
   docker compose up --build -d
   ```

   The API is exposed at `http://localhost:8080` and PostgreSQL at `localhost:5433`. Swagger UI is available at `http://localhost:8080/swagger` in Development. PostgreSQL data persists in the `postgres_data` volume.

Compose loads `.env` for interpolation. Keep `ConnectionStrings__DefaultConnection` in sync with `POSTGRES_DB`, `POSTGRES_USER`, and `POSTGRES_PASSWORD`; inside Docker it must use `Host=postgres;Port=5432`. The API started directly from Rider loads `.env` from the solution directory, then uses `appsettings.Development.json` and environment variables. Existing process environment variables take precedence. The committed Development settings are local-only defaults and must never be reused as production credentials.

## Configuration

ASP.NET Core environment variables use double underscores for nested settings:

| Variable | Purpose |
| --- | --- |
| `POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD` | PostgreSQL initialization values |
| `ConnectionStrings__DefaultConnection` | Npgsql connection string used by all module contexts |
| `Jwt__SecretKey` | HS256 signing key; at least 32 bytes, required at runtime |
| `Jwt__Issuer`, `Jwt__Audience`, `Jwt__ExpirationMinutes` | JWT validation and token lifetime settings |
| `Cors__AllowedOrigins__0` | First permitted frontend origin; add `__1`, `__2`, etc. for more |
| `Database__MigrateOnStartup` | Optional migration switch outside Development; defaults to false |
| `EMAIL_VERIFICATION_REQUIRED` | Require email verification before inventory writes; defaults to true. Set to `false` when deployment cannot send email |
| `ASPNETCORE_ENVIRONMENT` | Selects Development or Production configuration |
| `SMTP_HOST`, `SMTP_PORT`, `SMTP_USERNAME`, `SMTP_PASSWORD` | SMTP server and optional authentication |
| `SMTP_SENDER_EMAIL`, `SMTP_SENDER_NAME` | Sender address and display name |
| `SMTP_SECURITY`, `SMTP_TIMEOUT_MILLISECONDS` | MailKit TLS mode and connection timeout |
| `NOTIFICATIONS_EXPIRATION_CHECK_ENABLED`, `NOTIFICATIONS_EXPIRATION_CHECK_INTERVAL_MINUTES` | Enable periodic expiration checks and set their interval |

`appsettings.json` contains non-secret defaults only. Production secrets must be injected by the deployment environment or a secret manager, never committed to the repository. `appsettings.Production.json` leaves CORS origins empty (which denies browser origins) and disables startup migrations. Configure explicit HTTPS frontend origins for production; wildcard origins are rejected outside Development. CORS does not replace authentication or authorization.

When a user's `EmailEnabled` notification setting is on, Notifications reads that user's current email address from Users and sends notification email through the shared SMTP sender. SMTP failures are logged and do not prevent other notifications in the same expiration check from being delivered. The periodic checker waits for its configured interval before the first run; it is enabled in Development and Compose, while the base/Production setting is disabled unless explicitly enabled. In a multi-instance deployment, enable the worker on only one instance to avoid duplicate checks. The authenticated `POST /api/notifications/check-now` endpoint remains available for manual checks.

## Migrations

All module migrations are applied automatically when the API runs in Development. In Production, the default is to apply migrations as a deployment step and keep `Database__MigrateOnStartup=false`. To deliberately migrate at startup, set `Database__MigrateOnStartup=true` (or `MIGRATE_ON_STARTUP=true` in Compose) for a controlled deployment. Startup migration requires a database account with schema modification rights.

## API protections

- JWT bearer authentication protects user-owned endpoints.
- CORS allows only configured origins and does not allow credentialed wildcard access.
- Authentication endpoints have per-client-IP fixed-window limits: 10 login requests and 5 registration requests per minute. Rejected requests return HTTP 429 with `Retry-After`.
- When `EMAIL_VERIFICATION_REQUIRED=true` (the default), verification tokens expire after 15 minutes and allow five attempts. Resending has a one-minute per-account cooldown and IP rate limit. Inventory write operations require a verified email and return a coded 403 ProblemDetails otherwise. Set it to `false` to skip verification email delivery and allow inventory writes without verified email.
- Production uses the global ProblemDetails handler, which returns a generic message for unexpected server errors rather than stack traces. Detailed exception information remains in server logs.
- Swagger is enabled only in Development. Terminate TLS at the production reverse proxy and provide the API with the correct public HTTPS origin and host configuration.

Rate limiting uses the connection's remote IP. When hosted behind a reverse proxy, configure trusted forwarded headers at the hosting boundary so clients are partitioned by their real address rather than the proxy address.

## Unit tests

Run all database-free unit tests from the repository root:

```powershell
dotnet test ExpiraDa.slnx
```

The `tests/` projects cover Inventory expiration/PAO calculations and status boundaries, Users email/profile/password-hash rules and salted password hashing, and Notifications settings and email-delivery behavior. They do not start PostgreSQL or Docker. The Docker build restores and publishes only the WebApi project; `tests/` is excluded from its build context and runtime image.

## Web client

The React + TypeScript + Vite client lives in `web/` and is intentionally excluded from the WebApi Docker build. From a terminal:

```powershell
cd web
npm install
Copy-Item .env.example .env.local
npm run dev
```

Vite serves the client at `http://localhost:5173`. `VITE_API_BASE_URL` defaults to `http://localhost:8080` (the Docker Compose API port); set it in `web/.env.local` when the API uses a different address. Start the backend with `docker compose up -d` first. The backend Development CORS policy allows `http://localhost:5173`.

To exercise email verification in the browser, set `EMAIL_VERIFICATION_REQUIRED=true`, configure the `SMTP_*` values in the repository-root `.env`, start the backend, and register with an inbox you can access. The client switches to a token-entry form after registration. When `EMAIL_VERIFICATION_REQUIRED=false`, registration skips SMTP and signs the user in immediately; inventory writes are allowed without email verification.

### Web Push notifications

Set `VAPID_PUBLIC_KEY`, `VAPID_PRIVATE_KEY`, and `VAPID_SUBJECT` in the repository-root `.env`. Generate a matching key pair with the `web-push` CLI (`npx web-push generate-vapid-keys`) and keep the private key server-side. The API exposes the public key at `GET /api/notifications/push/vapid-public-key`; the authenticated browser registers its service worker and saves its `PushManager` subscription through the Notifications API. Apply the Notifications migration before using push subscriptions.

Run the client at `http://localhost:5173` (or use HTTPS outside localhost), sign in, open Notifications, and enable Web Push. Allow browser notifications when prompted, then use **Надіслати тестове сповіщення** to verify delivery. Push subscriptions are per browser/device; users can disable the channel in Notifications settings. The service worker opens the associated list when a notification includes one, and revoked subscriptions are removed after the push service returns HTTP 404 or 410.
