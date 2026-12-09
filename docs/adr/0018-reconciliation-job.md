# 18. Reconciliation job: read-only checks that report, never fix

**Status:** Accepted

**Context:** The stored balance and the ledger are written together (ADR 5), and a transfer writes its two entries in the same transaction (ADR 9). A bug, a bad migration or a manual edit could still break that, and nothing would notice.

**Decision:**
- `ReconciliationService` (a `BackgroundService`) runs `RunReconciliationHandler` once at startup and then every `Reconciliation:Interval` (1 day; 10 minutes in Development).
- Two checks, each one SQL statement behind `IReconciliationQueries`:
  - **Balances:** every wallet's `Balance` equals incoming − outgoing over its entries, and no entry is in another currency.
  - **Transfers:** every transfer has exactly one `TransferOut` on the source wallet for `Amount`, exactly one `TransferIn` on the destination for `ReceivedAmount`, and no other entry pointing to it.
- Only mismatches come back. Each one is logged at Error with its numbers; the run ends with a summary and a span tagged with the counts.
- It **never changes money**. Which side is right (the balance or the ledger) is a person's call, and the fix is a new entry (a reversal, #19), never an edited balance.

**Why:**
- One statement per check reads one consistent snapshot under RCSI (ADR 7), so a transfer in progress can't show up as a false mismatch. No locks are taken.
- An automatic fix would hide the bug that caused the mismatch.
- The two checks catch different things: an entry deleted together with its balance change still reconciles per wallet, but not per transfer.

**Trade-offs:**
- It runs in the API process. With several instances each one runs it: harmless (read-only) but duplicated. A database lock (`sp_getapplock`) or a separate worker would fix that.
- It scans every wallet and transfer on each run. A large ledger would check from a checkpoint, or against a daily closing balance.
- The report is only logs and a span. Saving runs to a table and showing them on an admin endpoint belongs with roles (#14), and a mismatch gauge with business metrics (#12).
- The SQL is checked by hand against a real database until the API integration tests exist (#8).
