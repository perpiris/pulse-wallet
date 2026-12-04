# 10. Exchange rates: cache first, database fallback, stale needs consent

**Status:** Accepted

**Context:** Rates come from Frankfurter (ECB, published once per working day). An external call inside a transfer request adds latency and a point of failure.

**Decision:**
- Rates are loaded into `IMemoryCache` at startup, before the server accepts requests. `ExchangeRateRefreshService` (a `BackgroundService` with a `PeriodicTimer`) reloads them every hour.
- Transfers read **only from the cache**; no request waits on Frankfurter.
- Every successful fetch is saved to an `ExchangeRates` table. If Frankfurter is down at startup, the saved rates fill the cache.
- If a rate is missing → 503, and same-currency transfers keep working.
- A rate older than `MaxRateAgeInDays` (4) is **stale**: the first request gets a 422 carrying the rate, and the client resends with `acceptedRateDate` equal to that rate's date. The date, not a yes/no flag, ties the consent to the exact rate the sender saw.
- The rate is fetched **before** the transaction opens, so no locks are held during I/O.

**Trade-off to mention:** The memory cache is per instance; with several instances, each one refreshes on its own. Use a distributed cache only if that becomes a problem.
