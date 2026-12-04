# 3. One handler per use case, no mediator library

**Status:** Accepted

**Decision:** Each use case is a plain class (`CreateTransferHandler.HandleAsync`) registered in DI and injected into the controller action with `[FromServices]`.

**Why:** It's explicit: "Go to definition" lands on the code. There's no reflection-based dispatch and no extra dependency (MediatR is now commercially licensed).

**Consequences:** Cross-cutting behaviour (logging, telemetry) is written in each handler or done with middleware, not with pipeline behaviours. The top-up and withdraw handlers are near-duplicates (#21).

**Trade-off to mention:** A mediator pays off when many handlers need the same pipeline (validation, transactions). That isn't the case here yet.
