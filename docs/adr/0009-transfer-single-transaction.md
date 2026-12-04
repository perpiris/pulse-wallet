# 9. Instant transfers change two aggregates in one transaction

**Status:** Accepted

**Context:** The DDD guideline is to change one aggregate per transaction. A transfer changes two wallets.

**Decision:** `Transfer.Execute(source, destination, ...)` debits and credits both wallets and returns the `Transfer` plus two ledger entries. One `SaveChanges` commits everything. Each wallet's row version still catches concurrent changes.

**Why:** An instant transfer must never be half done. Both wallets are in the same database, so a local transaction is simple and correct.

**Consequences:** Opposite transfers at the same moment (A→B and B→A) can deadlock → 409 and a retry. It won't scale if wallets ever live in different databases.

**Alternatives:** A saga or process manager (debit, then credit through an outbox, with compensation). That's needed for future-dated or batch transfers (#6, #17), but it's overkill for instant ones.
