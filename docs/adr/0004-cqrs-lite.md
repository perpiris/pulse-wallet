# 4. CQRS-lite: repositories for writes, query services for reads

**Status:** Accepted

**Decision:**
- **Writes:** a repository per aggregate (`IWalletRepository`, `ITransferRepository`) plus `IUnitOfWork`. The aggregates are loaded and tracked, and `SaveChanges` commits them.
- **Reads:** query services (`IWalletQueries`, `ITransferQueries`) project straight into read models (`WalletDetails`) with `Select`. Projections are never tracked. They also join data the domain doesn't model, such as the counterparty's email.

**Why:** Reads don't need invariants or change tracking. Loading aggregates only to map them to DTOs is wasteful and couples the read shape to the domain.

**Consequences:** It's one database with no separate read store or eventual consistency: just two paths in code. A handler often writes, then reads its result back through the query service.
