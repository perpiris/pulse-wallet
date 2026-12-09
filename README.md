# PulseWallet

[![CI](https://github.com/perpiris/pulse-wallet/actions/workflows/ci.yml/badge.svg?branch=master)](https://github.com/perpiris/pulse-wallet/actions/workflows/ci.yml)
[![.NET](https://img.shields.io/badge/.NET-10.0%20LTS-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)

A digital wallet API built with .NET 10 and domain-driven design. Users sign in, create wallets with a name of their choice and a base currency, top them up, withdraw from it and send money to other wallets, with currency conversion when the wallets use different currencies.

PulseWallet is a learning project: the aim is a realistic fintech backend that shows clean architecture, DDD and production-minded practices, built step by step, with an Angular web client on top.

## Goals

**Features**
- Create wallets with a friendly name (unique per user) and a base currency
- Top up and withdraw
- Transfer money between wallets
- Convert currencies using live exchange rates when wallets use different currencies
- Send money to several users at once (for example `@user1 @user2`) using background jobs

**Engineering**
- Domain-driven design: business rules live in the domain model, not in controllers or services
- Clean architecture: dependencies point inward, and the domain has no dependencies
- Reliable money handling: decimals, consistent balances, transaction history
- Runs with one command in Docker

**Testing**
- Unit tests for the domain model (`Wallet` rules, money operations) and the use case handlers
- Integration tests for the API against a real SQL Server (Testcontainers)
- Architecture tests that fail the build if a layer depends on the wrong project

**Advanced backend techniques**
These are the problems real payment systems have to solve, and the main things this project is meant to explore:
- **Idempotency:** an `Idempotency-Key` header on money-moving requests, so a retried request never transfers money twice
- **Concurrency control:** optimistic concurrency on wallets, so two simultaneous withdrawals can't overdraw a balance
- **Resilience:** timeouts, retries with backoff and circuit breakers around external calls (the exchange rate API)
- **Caching:** exchange rates cached in memory and refreshed in the background, with the database as a fallback; a rate that's too old is only used when the sender agrees to it
- **Domain events and the transactional outbox:** "money received" style events that are never lost, even if the app crashes after saving
- **Background jobs:** batch transfers and other long-running work processed outside the HTTP request
- **Ledger:** every balance change recorded as an append-only transaction, so balances can be audited and rebuilt
- **Validation and ProblemDetails:** consistent, clear errors for every endpoint
- **Rate limiting:** protect the API from abuse
- **Observability:** structured logs plus OpenTelemetry tracing, so one request can be followed through every layer

## Frontend

A web client for creating wallets, viewing balances and transaction history, and sending money, built with **Angular**: batteries included, and common in enterprise and banking.

- Lives in `web/`, in the same repository as the API, so a change to the HTTP contract is one commit that updates both sides
- Standalone components, signals and zoneless change detection; resources (`rxResource`) for loading data instead of subscribe-and-flags
- Grouped by feature (`wallets/`), with app-wide pieces in `core/`; a typed API service per resource, and one interceptor that turns ProblemDetails responses into a single `ApiError`
- Tailwind CSS for styling, with a light and a dark theme (follows the OS until the user picks one); the Angular CDK for behaviour (dialogs, overlays) instead of Angular Material
- ESLint (Angular and accessibility rules) and Prettier, like the analyzers and `dotnet format` on the API side
- No server-side rendering: a wallet is an interactive app with per-user data and nothing to index, so a static build served by nginx is enough
- The browser only talks to its own origin: `/api` is forwarded to the API (by the dev server locally, by nginx in Docker), so the API needs no CORS

## Optional / future

Secondary for this project, possible later:
- Cloud deployment (Azure)
- Container orchestration

## Progress

Every open item links to its [GitHub issue](https://github.com/perpiris/pulse-wallet/issues); add new work there and here together.

**Foundation**
- [x] Solution structure (Api, Application, Domain, Infrastructure)
- [x] Central package management and shared build settings
- [x] Structured logging with Serilog
- [x] OpenAPI document and Swagger UI
- [x] Health check including SQL Server
- [x] Docker Compose with SQL Server

**Wallets**
- [x] `Wallet` entity with a friendly name (free text, 1–40 characters, unique per owner)
- [x] EF Core mapping for wallets
- [x] Create wallet: save to the database, return 201 with `Location`
- [x] Get wallet by ID (200 / 404)
- [x] Error handling with ProblemDetails (400 / 404 / 409 / 422 / 500)
- [x] Database migrations
- [x] Apply migrations automatically at startup (Development only; production will run them from the pipeline)

**Transactions**
- [x] `Money` value object (amount + currency, no negatives, at most 2 decimals)
- [x] `LedgerEntry` model and migration (`AddLedgerEntries`)
- [x] Wallet details include the 10 latest ledger entries
- [x] Top up and withdraw (`POST /api/wallets/{id}/top-ups`, `/withdrawals`; 422 on insufficient funds)
- [x] Wallet history (`GET /api/wallets/{id}/ledger-entries`: date range, incoming/outgoing, keyset paging; transfer rows show the email of the other wallet's owner)
- [x] Instant transfers between wallets in the same currency (`POST /api/transfers`, `GET /api/transfers/{id}`)
- [x] Exchange rates client (Frankfurter, ECB rates; typed `HttpClient`)
- [x] Transfers between wallets in different currencies (rate fetched before saving; amount converted and rounded down; rate, rate date and received amount stored on the transfer)

**Testing**
- [x] Test projects (xUnit v3 + NSubstitute) with a first example each
- [x] Domain unit tests
- [x] Handler unit tests: top-up, withdraw, transfer, history
- [ ] Handler unit test: create wallet with a friendly name the owner already uses ([#2](https://github.com/perpiris/pulse-wallet/issues/2))
- [ ] Infrastructure unit tests ([#31](https://github.com/perpiris/pulse-wallet/issues/31))
- [ ] API integration tests (Testcontainers) ([#8](https://github.com/perpiris/pulse-wallet/issues/8))
- [ ] Architecture tests ([#9](https://github.com/perpiris/pulse-wallet/issues/9))
- [ ] End-to-end tests with Playwright ([#25](https://github.com/perpiris/pulse-wallet/issues/25))

**Advanced**
- [x] Optimistic concurrency (row version on wallets, 409 on conflict) + read committed snapshot isolation
- [x] Idempotency keys (`Idempotency-Key` header on top-up, withdraw and transfers: a retry replays, a reused key is a 422)
- [x] Resilience for the exchange rate client (timeouts, retries, circuit breaker)
- [x] Exchange rate caching (loaded at startup, refreshed every hour, saved to the database as a fallback when the provider is down)
- [x] Stale exchange rates need the sender's confirmation (configurable age limit; 422 with the rate, resend with `acceptedRateDate`)
- [ ] Domain events + transactional outbox ([#15](https://github.com/perpiris/pulse-wallet/issues/15))
- [ ] Future-dated transfers with background jobs ([#6](https://github.com/perpiris/pulse-wallet/issues/6))
- [ ] Delayed withdrawals ([#7](https://github.com/perpiris/pulse-wallet/issues/7))
- [ ] Batch transfers ([#17](https://github.com/perpiris/pulse-wallet/issues/17))
- [x] Reconciliation job: balances vs ledger entries, transfers vs their two entries; report, never fix money automatically (at startup, then daily)
- [ ] Limits and fees ([#18](https://github.com/perpiris/pulse-wallet/issues/18))
- [ ] Reversals ([#19](https://github.com/perpiris/pulse-wallet/issues/19))
- [x] Rate limiting (per user or IP, stricter on money-moving endpoints; real client IP behind nginx via forwarded headers)
- [x] OpenTelemetry: traces, metrics and logs over OTLP, shown in the Aspire Dashboard locally
- [ ] Business metrics (transfers per minute, failures by reason) ([#12](https://github.com/perpiris/pulse-wallet/issues/12))
- [x] Authentication: ASP.NET Core Identity, register / login / refresh at `/api/auth` (bearer tokens)
- [x] Sign-in required by default (fallback policy); health, OpenAPI and register/login stay public
- [x] Wallet ownership: users only see and use the wallets they own (someone else's wallet is a 404)
- [ ] Roles and permissions (Customer, Admin), seeded; admin endpoints ([#14](https://github.com/perpiris/pulse-wallet/issues/14))
- [ ] Persist Data Protection keys so sign-ins survive restarts ([#26](https://github.com/perpiris/pulse-wallet/issues/26))

**HTTP standards**
- [ ] `Cache-Control: no-store` on authenticated responses ([#35](https://github.com/perpiris/pulse-wallet/issues/35))
- [ ] `ETag` and `304 Not Modified` on wallet reads ([#36](https://github.com/perpiris/pulse-wallet/issues/36))
- [ ] `If-Match` on money-moving requests: 412 / 428 ([#40](https://github.com/perpiris/pulse-wallet/issues/40), after [#36](https://github.com/perpiris/pulse-wallet/issues/36))
- [ ] `Retry-After` on 503 responses ([#37](https://github.com/perpiris/pulse-wallet/issues/37))
- [ ] Verify `WWW-Authenticate` on 401 and `Allow` on 405 ([#38](https://github.com/perpiris/pulse-wallet/issues/38))
- [ ] `406 Not Acceptable` for unsupported `Accept` headers ([#39](https://github.com/perpiris/pulse-wallet/issues/39))

**Frontend**
- [x] Choose a framework: Angular
- [x] Angular app (Tailwind, Vitest) served by nginx, started with the rest of the stack by Docker Compose
- [x] Connect to the API (`/api` proxy, typed API services, ProblemDetails errors)
- [x] Login and register (token interceptor with refresh, route guards)
- [x] My wallets and a page per wallet: balance and latest transactions
- [x] Light and dark theme, ESLint and Prettier
- [x] Create wallet (Signal Forms, client checks mirroring the domain rules, API errors shown on the form)
- [x] History screen (direction and date filters, "Load more" with the keyset cursor)
- [x] Top up and withdraw (CDK dialog; one `Idempotency-Key` per operation, reused on retry; 422 insufficient funds on the amount)
- [x] Send money (dialog on the wallet page; to your own or anyone's wallet by ID; one `Idempotency-Key` per transfer)
- [x] Stale exchange rate warning in the send dialog (old rate, its date and an estimate; send only after ticking "I accept")
- [ ] Transfer details page ([#5](https://github.com/perpiris/pulse-wallet/issues/5))

**Optional / future**
- [x] CI pipeline (GitHub Actions: build, tests, format check)
- [ ] CI for the frontend + path-filtered workflows ([#24](https://github.com/perpiris/pulse-wallet/issues/24))
- [ ] Require CI checks before merging to master ([#32](https://github.com/perpiris/pulse-wallet/issues/32))
- [ ] Cloud deployment (Azure, CD) ([#11](https://github.com/perpiris/pulse-wallet/issues/11))

**Tech debt**
- [ ] Error type URIs and an `X-Trace-Id` response header ([#20](https://github.com/perpiris/pulse-wallet/issues/20))
- [ ] Top-up and withdraw handlers are almost identical ([#21](https://github.com/perpiris/pulse-wallet/issues/21))
- [ ] Connection string is read twice ([#22](https://github.com/perpiris/pulse-wallet/issues/22))

## Architecture

```
src/
  PulseWallet.Api              HTTP layer: controllers, requests/responses, error handling, composition root
  PulseWallet.Application      Use cases: one handler per operation, commands, results
  PulseWallet.Domain           Business model and rules: entities, value objects, domain exceptions, repository interfaces
  PulseWallet.Infrastructure   Technical details: EF Core, SQL Server, repository and query implementations
tests/
  PulseWallet.Domain.UnitTests        Business rules, no mocks
  PulseWallet.Application.UnitTests   Handlers, with NSubstitute for repositories and queries
web/                                  Angular client: built with Node, served by nginx in Docker
```

Dependencies point inward:

```
Api → Infrastructure → Application → Domain
```

A request travels through the layers like this:

```
CreateWalletRequest (Api) → CreateWalletCommand (Application) → CreateWalletHandler
    → Wallet.Create(...) (Domain: enforces the rules)
    → IWalletRepository + IUnitOfWork (implemented in Infrastructure with EF Core)
```

### Design decisions
The reasoning and trade-offs behind each one are in [docs/](docs/README.md) (a project brief and ADRs).

- **Controllers**, with plural lowercase routes (`api/wallets`)
- **One handler per use case**, no mediator library
- **Request → Command in, Result → Response out:** the HTTP contract is kept separate from the use cases
- **Repository per aggregate + unit of work** for writes; reads go through query services (`IWalletQueries`) that project straight into read models (CQRS-lite)
- **Ledger:** every balance change is an append-only `LedgerEntry` with a positive amount; its type gives the direction. Entries are never deleted, and only `Wallet` can create them (the factory methods are `internal`), so an entry never exists without its balance change
- **Transfers:** one endpoint (`POST /api/transfers`) for every kind of transfer; future-dated transfers will extend the same request. In a cross-currency transfer, `amount` + `currency` is what the sender pays; the receiver gets it converted at the latest rate, **rounded down** to cents, so a conversion never creates money. The rate is fetched before anything is saved, so no transaction is open while the provider is called, and the transfer stores the rate, the day it was published and the received amount. A transfer is a `Transfer` row plus two ledger entries (`TransferOut` on the sender, `TransferIn` on the receiver) that point to it. `Transfer.Execute` changes both wallets in one transaction, on purpose: an instant transfer must never be half done. The idempotency key lives on the `Transfer`, unique per sender. A deadlock (SQL error 1205) returns 409 like any other conflict
- **Wallet history** uses keyset paging: an opaque `nextCursor` (the last entry's `CreatedAt` + `Id`) instead of page numbers, so new entries never shift the pages
- **`Money` value object** for amounts that travel with their currency; amounts someone enters are rejected, never rounded
- **Top-up and withdraw are separate operations** (`Wallet.TopUp`, `Wallet.Withdraw`): the wallet changes its balance and returns the ledger entry, and both are saved in one transaction
- **Optimistic concurrency:** a `rowversion` on `Wallets` (an EF shadow property, so the domain stays clean). A conflicting save returns 409 and the client retries
- **Authentication:** ASP.NET Core Identity in the same database (`IdentityDbContext`, Guid keys); `/api/auth` endpoints from `MapIdentityApi` issue bearer + refresh tokens. A **fallback policy** requires a signed-in user on every endpoint that doesn't opt out with `AllowAnonymous`, so a forgotten `[Authorize]` fails closed
- **Ownership (resource-based authorization):** a wallet has an `OwnerId` (a foreign key to `AspNetUsers`, unknown to the domain). Commands load the wallet and check `IsOwnedBy` before anything else, including the idempotency replay; reads filter by owner in the SQL. Someone else's wallet or transfer gets the same 404 as a missing one, so ids can't be probed. A transfer can go to anyone's wallet, and both sides can see it
- **Idempotency:** money-moving requests require an `Idempotency-Key` header. The key is stored on the ledger entry with a unique index per wallet, in the same transaction as the money change. Same key and same request → the result is replayed and no money moves; same key, different request → 422. A unique-index race (two requests with the same key, or the same wallet name for one owner, at the same moment) returns 409, and the retry gets the replay
- **Read committed snapshot isolation (RCSI)** on the database: reads use the last committed row version instead of waiting for locks, so a read can't deadlock with a concurrent update
- **Exchange rates:** `IExchangeRateProvider` in Application, implemented in Infrastructure as a typed `HttpClient` for [Frankfurter](https://frankfurter.dev/) (ECB rates, published once per working day; no API key). An `ExchangeRate` keeps up to 8 decimals and the date the rate was published. Resilience is hand-written as `DelegatingHandler`s in the client's pipeline (no Polly), tuned for a user waiting on a transfer: retry (GET only, 2 retries with exponential backoff and jitter) → circuit breaker (opens after 5 failures in a row for 30s, then lets one trial call through) → 2s per try, with `HttpClient.Timeout` capping the whole call at 8s. The breaker's state is a keyed singleton, because the factory recycles handlers. Rates are loaded into `IMemoryCache` at startup (one call per base currency) and transfers read only from the cache (`CachedExchangeRateProvider`), so no request waits on Frankfurter; `ExchangeRateRefreshService` (a `BackgroundService` with a `PeriodicTimer`) reloads them every hour. Every successful fetch is also saved to an `ExchangeRates` table (one row per pair); when Frankfurter is down, the saved rates fill the cache instead, so a restart during an outage still has rates. If a rate couldn't be loaded, the API returns 503 and same-currency transfers keep working. A rate older than `ExchangeRates:MaxRateAgeInDays` is stale: a transfer at that rate gets a 422 carrying the rate, and only goes through when it's sent again with that rate's date as `acceptedRateDate`, so the sender agrees to exactly the rate they saw
- **Reconciliation:** `ReconciliationService` runs at startup and then every `Reconciliation:Interval` (a day). Two read-only checks, each one SQL statement so it reads one consistent snapshot under RCSI: every wallet's balance equals the sum of its ledger entries, and every transfer has exactly one matching `TransferOut` (source wallet, `Amount`) and one matching `TransferIn` (destination wallet, `ReceivedAmount`). Each mismatch is logged as an error; nothing is ever fixed automatically, because a correction is a new entry made by a person
- **Rate limiting:** the built-in middleware, after authentication so signed-in requests are counted per user (anonymous ones per IP): a global fixed window, plus a token bucket on top-ups, withdrawals and transfers. A 429 is ProblemDetails with `Retry-After`. Behind nginx, `X-Forwarded-For` is trusted only from nginx's fixed address, so a client can't fake its IP to get a fresh limit
- **Observability:** Serilog for structured logs, OpenTelemetry for traces (ASP.NET Core, HttpClient, SqlClient, plus our own spans in the money-moving handlers) and metrics. Everything goes out over OTLP when `OTEL_EXPORTER_OTLP_ENDPOINT` is set, so the backend (Aspire Dashboard locally) is configuration, not code
- **Exceptions for broken business rules**, mapped to ProblemDetails (RFC 9457) in one place
- **`TimeProvider`** for the current time, so time-dependent logic is testable
- **Enums travel as text** in JSON (`"EUR"`, never `0`)
- **Contracts are records:** responses positional, requests non-positional with `required` properties (a missing field is a 400, never a silent default)
- **Code style enforced in the build:** explicit types instead of `var`, block bodies for methods
- **Tests:** xUnit v3 on Microsoft Testing Platform (opted in through `global.json`), xUnit's own assertions, NSubstitute for test doubles. Domain tests use no mocks; the domain receives `now`, so time needs no fake

## Tech stack

.NET 10 · ASP.NET Core (controllers) · ASP.NET Core Identity · EF Core 10 · SQL Server 2025 · Serilog · OpenTelemetry · Swagger UI · Docker Compose · Aspire Dashboard · xUnit v3 · NSubstitute · GitHub Actions

Angular 22 · TypeScript · Tailwind CSS 4 · Vitest · ESLint · Prettier · nginx

## Running locally

**Prerequisites:** Docker Desktop.

1. Create a `.env` file in the repository root (it's git-ignored) with a SQL Server password. It needs 8+ characters with three of: upper case, lower case, digits, symbols:
   ```
   MSSQL_SA_PASSWORD=YourStrong_Passw0rd!
   ```
2. Start everything:
   ```bash
   docker compose up --build -d
   ```
   The API creates the database and applies pending migrations when it starts (Development only), so there's no manual step.
3. Open:
   - Web app: http://localhost:4200
   - Swagger UI: http://localhost:5147/swagger
   - Health check: http://localhost:5147/health
   - Or call the endpoints from `src/PulseWallet.Api/PulseWallet.Api.http` (Rider / Visual Studio HTTP client). It generates a new `Idempotency-Key` on every call

Useful commands:

SQL Server is also reachable from your machine on `localhost,1433` (user `sa`, password from `.env`).

```bash
dotnet test                     # run the unit tests (no Docker needed)
docker compose logs -f api      # follow the API logs
docker compose up --build web   # rebuild and restart only the web app
docker compose down             # stop (data is kept)
docker compose down -v          # stop and delete the database
```

### Running from the IDE
Store the connection string as a user secret, pointing at the SQL Server container:

```bash
dotnet user-secrets set "ConnectionStrings:PulseWallet" "Server=localhost,1433;Database=PulseWallet;User Id=sa;Password=<your password>;Encrypt=True;TrustServerCertificate=True" --project src/PulseWallet.Api
```

### Test coverage
With [coverlet.console](https://github.com/coverlet-coverage/coverlet) (`dotnet tool install -g coverlet.console`), which prints a coverage table per assembly in the terminal. It runs the compiled tests, so build first. Each test project is one run: the Domain run writes `coverage.json`, and the Application run merges into it, so the second table covers both.

```bash
dotnet build

coverlet tests/PulseWallet.Domain.UnitTests/bin/Debug/net10.0/PulseWallet.Domain.UnitTests.dll --target dotnet --targetargs "tests/PulseWallet.Domain.UnitTests/bin/Debug/net10.0/PulseWallet.Domain.UnitTests.dll" --include "[PulseWallet.*]*" --exclude "[*.UnitTests]*" --exclude-by-attribute GeneratedCodeAttribute --output TestResults/coverlet/coverage.json

coverlet tests/PulseWallet.Application.UnitTests/bin/Debug/net10.0/PulseWallet.Application.UnitTests.dll --target dotnet --targetargs "tests/PulseWallet.Application.UnitTests/bin/Debug/net10.0/PulseWallet.Application.UnitTests.dll" --include "[PulseWallet.*]*" --exclude "[*.UnitTests]*" --exclude-by-attribute GeneratedCodeAttribute --merge-with TestResults/coverlet/coverage.json --output TestResults/coverlet/
```

- `--include` / `--exclude`: measure only our own assemblies, not the test projects.
- `--exclude-by-attribute GeneratedCodeAttribute`: leaves out source-generated code such as `[LoggerMessage]` methods, which the tests never run (they use `NullLogger`).
- `--target dotnet`: runs the xUnit v3 test DLL through `dotnet`; coverlet can't start the test `.exe` from a relative path.

The test projects also reference `Microsoft.Testing.Extensions.CodeCoverage`, so `dotnet test --coverage --coverage-output-format cobertura` writes Cobertura files to `TestResults/` (for CI or a report tool) without installing anything.

### Working on the frontend
**Prerequisites:** Node.js 24 and the Angular CLI (`npm install -g @angular/cli`). The app's structure and an Angular 15–17 → 22 cheat sheet are in [web/README.md](web/README.md).

`npm start` forwards `/api` to the API on http://localhost:5147 (`web/proxy.conf.json`), so run the API too (Docker or the IDE).

```bash
cd web
npm install       # once, and after package changes
npm start         # dev server with live reload at http://localhost:4200 (stop the web container first, it uses the same port)
npm test          # unit tests (Vitest)
npm run lint      # ESLint
npm run format    # Prettier (format:check to only check)
npm run build     # production build into web/dist
```
