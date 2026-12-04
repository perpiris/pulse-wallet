# 11. Hand-written resilience handlers instead of Polly

**Status:** Accepted

**Decision:** The Frankfurter typed `HttpClient` has a pipeline of `DelegatingHandler`s, outermost first:
1. **Retry:** GET only, 2 retries, exponential backoff with jitter, only on transient failures (5xx, 408, 429, network errors).
2. **Circuit breaker:** opens after 5 failures in a row, for 30 s, then lets one trial call through (half-open). Its state is a keyed singleton, because `IHttpClientFactory` recycles handlers.
3. **Per-attempt timeout:** 2 s. `HttpClient.Timeout` caps the whole call at 8 s.

**Why:** It's a learning project, and writing these by hand shows how each part works. In production I'd use `Microsoft.Extensions.Http.Resilience` (Polly v8).

**Points to know:**
- Retry only idempotent calls.
- Jitter avoids a thundering herd.
- The breaker sits inside the retry, so each attempt counts toward it.
- The timeout goes per attempt *and* overall.
