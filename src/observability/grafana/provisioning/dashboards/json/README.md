# Dashboard Grafana

Put `*.json` files here; Grafana loads them automatically into the **HRM** folder. Suggested first set:

| Dashboard | Source |
|---|---|
| HRM API — RED (rate, error, duration by route) | Prometheus: `http_server_request_duration_seconds` |
| Background jobs and outbox | Prometheus: meter `HRM.*` |
| AI — tokens, latency, errors by model | Prometheus: `gen_ai_client_token_usage`, `gen_ai_client_operation_duration` |
| PostgreSQL, Redis | Prometheus: metrics from the receiver `postgresql`, `redis` of the collector |
