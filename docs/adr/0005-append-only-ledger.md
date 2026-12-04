# 5. Append-only ledger next to a stored balance

**Status:** Accepted

**Decision:** Every balance change creates a `LedgerEntry` (TopUp, Withdrawal, TransferOut, TransferIn) with a positive amount; its type gives the direction. Entries are never updated or deleted. `Wallet.Balance` is also stored and changes in the same transaction as the entry.

**Why:**
- The ledger is the audit trail and lets a balance be rebuilt.
- The stored balance makes reads and the overdraft check cheap, so the ledger isn't summed on every request.

**Consequences:** The balance and the ledger could drift apart if a bug writes one without the other. The planned reconciliation job (#16) reports mismatches and never fixes money automatically. A mistake is corrected with a new entry (a reversal, #19), never by editing an old one.

**Alternatives:** Event sourcing (the balance exists only as a projection). That's more powerful but much more complex.
