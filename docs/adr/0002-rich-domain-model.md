# 2. Rich domain model, exceptions for broken rules

**Status:** Accepted

**Context:** Rules such as "no overdraft", "a ledger entry never exists without its balance change" and "a conversion never creates money" must hold whichever code path runs.

**Decision:** Entities guard their own state: private setters, factory methods (`Wallet.Create`) and behaviour methods (`TopUp`, `Withdraw`). The ledger factories are `internal`, so only `Wallet` can create entries. A broken rule throws a `DomainException` subtype, which the API maps to an HTTP status in one place. The domain receives `now` as a parameter instead of reading the clock.

**Consequences:**
- An invalid object can't be built, so handlers stay thin.
- Using exceptions for expected failures costs a little performance and is debatable style, but keeps signatures simple.

**Alternatives:** The Result pattern (`Result<T, Error>`): more explicit, but noisier in C#.
