# Dashboard Grafana

Put `*.json` files here; Grafana loads them automatically into the **HRM** folder. Suggested first set:

| Dashboard | Nguồn |
|---|---|
| HRM API — RED (rate, error, duration theo route) | Prometheus: `http_server_request_duration_seconds` |
| Job nền và outbox | Prometheus: meter `HRM.*` |
| AI — token, độ trễ, lỗi theo model | Prometheus: `gen_ai_client_token_usage`, `gen_ai_client_operation_duration` |
| PostgreSQL, Redis | Prometheus: metric từ receiver `postgresql`, `redis` của collector |
