# 12. Identity bearer tokens, fail-closed authorization, 404 for others' resources

**Status:** Accepted

**Decision:**
- ASP.NET Core Identity in the same database, with `MapIdentityApi` at `/api/auth` (opaque bearer + refresh tokens, not JWT).
- A **fallback policy** requires a signed-in user everywhere; public endpoints opt out explicitly. A forgotten `[Authorize]` fails closed.
- **Resource-based ownership:** commands load the wallet and check `IsOwnedBy` first; reads filter by owner in SQL. Someone else's wallet → **404**, not 403, so IDs can't be probed.
- The domain knows only an `OwnerId` Guid, not the user entity.

**Trade-off to mention:** Identity's bearer tokens are fine for a first-party SPA. Third-party clients or SSO would call for OpenID Connect with an identity provider. Data Protection keys aren't persisted yet, so a restart signs everyone out (#26).
