# 13. Keyset (cursor) pagination for wallet history

**Status:** Accepted

**Decision:** `GET /ledger-entries` returns `nextCursor`, an opaque encoding of the last entry's `(CreatedAt, Id)`. The next page queries `WHERE (CreatedAt, Id) < cursor ORDER BY CreatedAt DESC, Id DESC`, served by the index on `(WalletId, CreatedAt)`.

**Why not OFFSET:** New entries shift every page, so rows get duplicated or skipped, and `OFFSET n` gets slower as n grows.

**Consequences:** There's no "jump to page 7" and no total count. The UI uses "Load more", which fits a transaction feed. `Id` breaks ties between entries with the same timestamp.
