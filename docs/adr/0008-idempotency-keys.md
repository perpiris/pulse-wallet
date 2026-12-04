# 8. Idempotency keys stored with the money change

**Status:** Accepted

**Context:** Networks time out. A client that retries a transfer must not send the money twice.

**Decision:**
- An `Idempotency-Key` header (a GUID) is **required** on top-ups, withdrawals and transfers.
- The key is stored on the ledger entry (or the `Transfer`) with a **unique index per wallet**, in the **same transaction** as the money change.
- Same key + same request → the original result is replayed and no money moves. Same key + different request → **422**.
- Two concurrent requests with the same key: the unique index rejects the loser → 409, and its retry gets the replay.
- The ownership check runs **before** the replay, so a replay can't leak someone else's data.

**Why not a separate idempotency table or cache:** Storing the key with the data makes "money moved" and "key recorded" atomic, with no window where one exists without the other.

**Trade-off to mention:** It replays the *current* state of the resource, not a stored copy of the original response. Keys never expire.
