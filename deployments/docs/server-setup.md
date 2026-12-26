# Server Setup — prepare a Linux host once

> Design status: TARGET V1 · Implementation status: NOT STARTED (no server provisioned yet; DEP-Q1)

Do this once per environment (staging, prod). After this, every deploy is done by [`deploy.sh`](../scripts/deploy.sh) from GitHub Actions. Record each step in [ops/WORKLOG.md](../ops/WORKLOG.md).

## 1. Host requirements

| Item | Staging | Prod |
|---|---|---|
| OS | Ubuntu 24.04 LTS (or another distribution with Docker Engine support) | Same |
| CPU / RAM | 2 vCPU / 4 GB | 4 vCPU / 8 GB *(proposed; size against the [reference workload](../../onboarding/docs/requirements/non-functional-requirements.md#reference-workload))* |
| Disk | 40 GB SSD | 100 GB SSD + separate volume or off-site target for backups (DEP-Q4) |
| Network in | 80, 443 from users; 22 from the GitHub runner IP ranges or a bastion only | Same; 22 restricted |
| Network out | GHCR, IdP, SMTP / Microsoft Graph, S3, AI provider | Same |
| DNS | `hrm-staging.<company domain>` → host | `hrm.<company domain>` → host |

## 2. Base packages

```bash
sudo apt-get update && sudo apt-get -y upgrade
# Docker Engine + compose plugin from Docker's repository (https://docs.docker.com/engine/install/ubuntu/)
sudo apt-get -y install ca-certificates curl ufw unattended-upgrades
curl -fsSL https://get.docker.com | sudo sh
docker compose version            # must be v2
sudo dpkg-reconfigure -plow unattended-upgrades
```

## 3. Deploy user and folders

```bash
sudo adduser --disabled-password --gecos "" deploy
sudo usermod -aG docker deploy
sudo install -d -o deploy -g deploy -m 750 /opt/hrm /opt/hrm/scripts /opt/hrm/logs /opt/hrm/state /opt/hrm/backups
```

`deploy` can run Docker, which is root-equivalent on the host. Only the CI key and the operator use this account.

## 4. SSH access for CI

On a workstation:

```bash
ssh-keygen -t ed25519 -C "hrm-ci-staging" -f hrm-ci-staging -N ""
ssh-keyscan -t ed25519 hrm-staging.<company domain>    # → secret HRM_SSH_KNOWN_HOSTS
```

On the server, add the public key to `/home/deploy/.ssh/authorized_keys`, then harden SSH:

```bash
sudo sed -i 's/^#\?PasswordAuthentication .*/PasswordAuthentication no/; s/^#\?PermitRootLogin .*/PermitRootLogin no/' /etc/ssh/sshd_config
sudo systemctl reload ssh
sudo ufw allow 22/tcp && sudo ufw allow 80/tcp && sudo ufw allow 443/tcp && sudo ufw --force enable
```

Note: Docker publishes ports through iptables and is not filtered by `ufw`. Only Caddy publishes ports in [docker-compose.server.yml](../compose/docker-compose.server.yml); keep it that way.

Store the private key and known-hosts line in the GitHub environment ([ci-cd-github §3](ci-cd-github.md#3-secrets-and-variables)).

## 5. Environment file

```bash
# as deploy, on the server
cp docker-compose.server.yml Caddyfile /opt/hrm/          # first time only; CI copies them on each deploy
nano /opt/hrm/.env                                       # from deployments/compose/.env.example
chmod 600 /opt/hrm/.env
```

Generate every secret on the server (`openssl rand -base64 32`). Never paste production secrets into chat, tickets or the repository. Keep a copy in the company password manager.

## 6. Scheduled jobs

```bash
crontab -e   # as deploy
# Daily database backup at 02:00 server time, keeps HRM_BACKUP_KEEP_DAYS days
0 2 * * * /opt/hrm/scripts/backup-db.sh --label daily >/dev/null 2>&1
# Delete script logs older than 90 days
30 3 * * * find /opt/hrm/logs -name '*.log' -mtime +90 -delete
```

Each run writes its own log in `/opt/hrm/logs` ([logging.md](logging.md)).

## 7. First deploy

1. Run the `deploy` workflow manually for the environment with the SHA of the current `main` (or push to `main` for staging).
2. The first run has no previous tag and no database: `deploy.sh` skips the backup, runs migrations on an empty database, starts the stack.
3. Check: `ssh deploy@host /opt/hrm/scripts/deploy.sh status` and open `https://<domain>`.
4. Record the first deploy in [ops/WORKLOG.md](../ops/WORKLOG.md).

## 8. Checklist before prod opens to real users

- [ ] TLS certificate valid; `https://<domain>/health` returns 404 from outside.
- [ ] `.env` has production secrets, `HRM_ENVIRONMENT=Production`, `HRM_AI_ENABLED` decided (Q-15).
- [ ] Backup cron runs; a restore has been tested on staging in the last 3 months.
- [ ] Backups copied off the host (DEP-Q4).
- [ ] Threat-model controls for the go-live scope verified ([Onboarding threat model](../../onboarding/docs/security/threat-model.md)).
- [ ] GitHub environment `production` requires a reviewer other than the person who created the tag.
