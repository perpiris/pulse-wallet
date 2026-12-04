# 16. Serilog + OpenTelemetry over OTLP

**Status:** Accepted

**Decision:**
- Serilog writes structured logs, with one request log line enriched with the problem title and detail.
- `[LoggerMessage]` source-generated log methods.
- OpenTelemetry covers traces (ASP.NET Core, HttpClient, SqlClient, plus custom spans and tags in the money handlers) and metrics.
- Export over OTLP when `OTEL_EXPORTER_OTLP_ENDPOINT` is set. Locally that's the Aspire Dashboard, so the backend is configuration, not code.

**Why:** A single trace follows a transfer through the controller, the handler and SQL.

**Next:** Business metrics such as transfers per minute and failures by reason (#12).
