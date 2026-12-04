# 15. Rate limiting per user, stricter on money movement

**Status:** Accepted

**Decision:** The built-in rate-limiting middleware, placed **after authentication** (so it partitions by user ID; anonymous requests by IP) and **before authorization** (so floods of 401s count too).
- Global: a fixed window of 100 requests per minute.
- Top-ups, withdrawals and transfers: a token bucket (burst 10, one token back every 6 s).
- 429 is ProblemDetails with `Retry-After`. Health checks are exempt.
- Behind nginx, `X-Forwarded-For` is trusted only from nginx's address, so a client can't spoof its IP.

**Trade-off to mention:** The counters live in memory, per instance. With N instances the real limit is N×, which would need Redis or a gateway-level limiter.
