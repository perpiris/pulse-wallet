# Docs

- [Brief](brief.md): what the project is, the pitch, the life of a transfer request
- Architecture decision records (ADRs):

| # | Decision |
|---|---|
| [1](adr/0001-clean-architecture.md) | Clean architecture with four projects |
| [2](adr/0002-rich-domain-model.md) | Rich domain model, exceptions for broken rules |
| [3](adr/0003-handlers-without-mediator.md) | One handler per use case, no mediator |
| [4](adr/0004-cqrs-lite.md) | CQRS-lite: repositories for writes, query services for reads |
| [5](adr/0005-append-only-ledger.md) | Append-only ledger next to a stored balance |
| [6](adr/0006-money-value-object.md) | `Money` value object; reject, never round |
| [7](adr/0007-optimistic-concurrency.md) | Optimistic concurrency + RCSI |
| [8](adr/0008-idempotency-keys.md) | Idempotency keys stored with the money change |
| [9](adr/0009-transfer-single-transaction.md) | Transfers change two aggregates in one transaction |
| [10](adr/0010-exchange-rate-caching.md) | Exchange rates: cache, DB fallback, stale needs consent |
| [11](adr/0011-hand-written-resilience.md) | Hand-written retry, circuit breaker, timeouts |
| [12](adr/0012-auth-and-ownership.md) | Identity tokens, fail-closed auth, 404 for others' data |
| [13](adr/0013-keyset-pagination.md) | Keyset pagination |
| [14](adr/0014-problem-details.md) | All errors as ProblemDetails |
| [15](adr/0015-rate-limiting.md) | Rate limiting per user |
| [16](adr/0016-observability.md) | Serilog + OpenTelemetry |
| [17](adr/0017-frontend.md) | Angular in the same repo, same origin |
| [18](adr/0018-reconciliation-job.md) | Reconciliation job: read-only checks that report, never fix |

A new decision gets the next number; a reversed one is marked *Superseded by N*, never deleted.
