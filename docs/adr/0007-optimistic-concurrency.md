# 7. Optimistic concurrency + read committed snapshot isolation

**Status:** Accepted

**Context:** Two withdrawals at the same moment could both pass the balance check and overdraw the wallet: a lost update.

**Decision:**
- A `rowversion` column on `Wallets`, mapped as an EF shadow property so the domain doesn't see it. EF adds `WHERE RowVersion = @old` to the update; 0 rows affected → `DbUpdateConcurrencyException` → **409**, and the client retries.
- RCSI on the database: reads see the last committed version instead of waiting on locks.
- Deadlocks (SQL error 1205) and unique-index races also map to 409.

**Why optimistic:** Conflicts are rare (it's one user's wallet), and holding locks while calling an external API would be worse.

**Alternatives:** Pessimistic `UPDLOCK`, or an atomic `UPDATE ... SET Balance = Balance - @x WHERE Balance >= @x`. That's simpler for a single counter, but it bypasses the domain model.
