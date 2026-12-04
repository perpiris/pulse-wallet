# PulseWallet: project brief

## What it is
A digital wallet API (.NET 10) with an Angular client. Users sign up, create wallets (one currency each), top up, withdraw and send money to any wallet, with currency conversion when the currencies differ.

It's a learning project: a realistic fintech backend built to practice the problems payment systems actually have.

## The 30-second pitch
> "A wallet API where money can never be created, lost or moved twice. Every balance change is an append-only ledger entry, written in the same transaction as the balance. Retries are safe because of idempotency keys, and concurrent requests are safe because of optimistic concurrency. Cross-currency transfers read cached exchange rates, so a request never waits on the external provider, and the sender has to confirm before a stale rate is used."

## Core flows
| Flow | Endpoint | Key guarantees |
|---|---|---|
| Create wallet | `POST /api/wallets` | Name unique per owner, 201 + `Location` |
| Top up / withdraw | `POST /api/wallets/{id}/top-ups`, `/withdrawals` | Idempotent, no overdraft (422), 409 on conflict |
| Transfer | `POST /api/transfers` | Atomic (both sides or none), idempotent, converts with stored rate |
| History | `GET /api/wallets/{id}/ledger-entries` | Filters + keyset paging |
| Auth | `/api/auth/*` | Identity bearer + refresh tokens |

## Shape of the code
```
Api → Infrastructure → Application → Domain
```
- **Domain:** `Wallet`, `Transfer`, `LedgerEntry`, `Money`, `ExchangeRate`. All the business rules.
- **Application:** one handler per use case; interfaces for what it needs from outside (`IExchangeRateProvider`, `IUnitOfWork`).
- **Infrastructure:** EF Core / SQL Server, the Frankfurter HTTP client, the rate cache and its background refresh.
- **Api:** controllers, contracts, error mapping, auth, rate limiting, telemetry wiring.

## Life of a transfer request
1. The controller binds the request and the `Idempotency-Key` header, then builds a `CreateTransferCommand`.
2. The handler loads the source wallet **owned by the caller** (otherwise 404).
3. If a transfer with this key already exists: same request → return it (replay); different request → 422.
4. Load the destination wallet (anyone's).
5. Different currencies → read the rate from the memory cache. A stale rate without `acceptedRateDate` → 422 carrying the rate.
6. `Transfer.Execute` checks the rules, converts (rounding down), debits and credits both wallets and creates 2 ledger entries.
7. One `SaveChanges` = one transaction. A row version mismatch, unique-index race or deadlock → 409, and the client retries.

## Where it's going
Outbox + domain events, background jobs (scheduled/batch transfers), reconciliation, reversals, limits/fees, integration and architecture tests, HTTP caching standards (`ETag`, `If-Match`).

## Decisions
See [adr/](adr/). Each ADR ends with the trade-off to mention if asked.
