# 14. All errors as ProblemDetails from one handler

**Status:** Accepted

**Decision:** `GlobalExceptionHandler` (`IExceptionHandler`) maps exceptions to RFC 9457 ProblemDetails:

| Status | Cause |
|---|---|
| 400 | `DomainException` (a broken rule in the request) |
| 404 | Not found, or not yours |
| 409 | Concurrency, unique-index race, deadlock |
| 422 | Insufficient funds, idempotency key reused, stale rate (with an `exchangeRate` extension) |
| 503 | Rate unavailable |
| 500 | Anything else: logged with the exception; the client gets a generic message |

Model validation (400) and rate limiting (429) produce ProblemDetails too.

**Why:** Clients get one error shape (the Angular interceptor turns it into one `ApiError`), and controllers contain no try/catch.

**Points to know:**
- 400 is a malformed request; 422 is a well-formed one that the business rules refuse.
- 4xx responses aren't logged as errors.
