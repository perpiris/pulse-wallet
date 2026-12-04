# 1. Clean architecture with four projects

**Status:** Accepted

**Context:** Business rules about money must be easy to find, test and protect from framework churn.

**Decision:** Four projects: Domain, Application, Infrastructure and Api. Dependencies point inward: Api → Infrastructure → Application → Domain. The domain references nothing. Application declares interfaces (`IUnitOfWork`, `IExchangeRateProvider`) and Infrastructure implements them.

**Consequences:**
- The domain is tested with plain unit tests: no mocks, no database.
- There's more ceremony (commands, results, mapping) than in a single-project API.
- Nothing enforces the layering yet (architecture tests, #9).

**Trade-off to mention:** For a small CRUD app this is overkill; it pays off when the rules are the hard part, as they are with money.
