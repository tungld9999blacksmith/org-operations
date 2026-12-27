# deployments/logs

Output of deployment scripts run by hand from a workstation, for example:

```bash
HRM_HOME=$PWD HRM_LOG_DIR=$PWD/deployments/logs bash deployments/scripts/smoke-test.sh
```

Every file here except this README is git-ignored (see `.gitignore` in this folder). Logs written on servers stay on the server in `/opt/hrm/logs` and are attached to each GitHub deploy run ([logging.md](../docs/logging.md)). Long-term evidence of a release goes into [ops/WORKLOG.md](../ops/WORKLOG.md) as one line.
