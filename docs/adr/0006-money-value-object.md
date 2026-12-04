# 6. `Money` value object; reject, never round, user input

**Status:** Accepted

**Decision:**
- `Money` is a record of `decimal` + `Currency`: no negatives, at most 2 decimals. Input with 3 decimals is **rejected**, not rounded.
- `ExchangeRate` has up to 8 decimals and the publication date. `Convert` **rounds toward zero** to cents.
- Stored as `decimal(18,2)`; enums are stored and serialized as text (`"EUR"`).

**Why:**
- `decimal`, not `double`: binary floating point can't represent 0.1.
- Silently rounding what a user typed changes their intent.
- Rounding a conversion down means the system never gives away money it doesn't have. A conversion that rounds to 0.00 is rejected.

**Trade-off to mention:** Currencies with 0 or 3 minor units (JPY, KWD) would need a per-currency scale.
