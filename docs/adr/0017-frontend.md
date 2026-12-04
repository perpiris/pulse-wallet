# 17. Angular client in the same repository, same origin

**Status:** Accepted

**Decision:**
- Angular 22 in `web/`: standalone components, signals, zoneless, `rxResource`, Signal Forms, Tailwind and the CDK.
- It's a static build served by nginx, with no SSR (per-user data, nothing to index).
- The browser calls only its own origin: `/api` is proxied (the dev server locally, nginx in Docker), so the API needs **no CORS**.
- The same repository means a contract change is one commit on both sides.
- The client sends one `Idempotency-Key` per user operation and reuses it on retry.

**Trade-off to mention:** The two parts can't be deployed independently, and CI isn't path-filtered yet (#24).
