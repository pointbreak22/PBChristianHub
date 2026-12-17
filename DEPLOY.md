# Deploying PBChristian Hub to Oracle Cloud

Target: the Oracle Cloud Always Free VM that used to run ARTstil: A1.Flex (**ARM**), Oracle Linux 9,
user `opc`. `docker-compose.yml` runs `api` (.NET 10), `client` (Angular SSR) and `caddy` (reverse
proxy + automatic HTTPS on 80/443). SQLite lives in the `api_data` volume.

GitHub Actions builds ARM images and delivers everything over SSH, so the VM needs no access to the
git repository. It does need to reach `ghcr.io` to pull the images (checked in section 2).

## 1. Domain

Placeholder domain everywhere is `pbchristianhub.com`. Once the real one is registered, replace it in:
`Caddyfile`, `.env` (`ALLOWED_ORIGIN`, `SITE_BASE_URL`), `Client/pbchristian-client/src/app/core/seo/site.ts`,
`Client/pbchristian-client/public/robots.txt`, `allowedHosts` in `Client/pbchristian-client/angular.json`.
Point DNS A records for `@` and `www` at the VM's IP.

## 2. One-time VM setup

Only one process can own ports 80/443, so the old ARTstil stack has to be stopped first. Before that:

1. Check that the ARTstil domain no longer points at this VM and that its owner confirms the move.
2. Take a final backup of its database and uploads, and copy it **off** the VM.
3. Disable its timers, or it may redeploy itself, then stop it in its folder (reversible with `start`):
   `sudo systemctl disable --now artstil-deploy.timer artstil-backup.timer`
   `docker compose --profile prod stop`
4. Delete its containers, volumes and files only later, once nobody needs them.

Then check the VM:

```bash
uname -m                                   # aarch64
docker compose version                     # already installed for ARTstil
df -h /                                    # a few GB free for images
sudo ss -ltnp | grep -E ':(80|443) '       # prints nothing once ARTstil is stopped
curl -sS -o /dev/null -w '%{http_code}\n' https://ghcr.io/v2/   # 401 = reachable
```

The VCN security list must allow 22 (the deploy job connects from GitHub's changing addresses), 80
and 443. The VM's public IP is ephemeral: reserve it in the Oracle console before pointing DNS at it.

## 3. Admin login

One admin account; the API issues its own JWT. Generate a signing key and a password hash:

```bash
mkdir -p /tmp/keygen && cd /tmp/keygen
dotnet new console -o . && dotnet add package Microsoft.Extensions.Identity.Core
cat > Program.cs <<'CS'
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
Console.WriteLine("ADMIN_PASSWORD_HASH=" + new PasswordHasher<object>().HashPassword(new object(), "<your password>"));
Console.WriteLine("JWT_SIGNING_KEY=" + Convert.ToBase64String(RandomNumberGenerator.GetBytes(48)));
CS
dotnet run
```

Put both values and `ADMIN_USERNAME` into `.env`, on the VM. After changing them later, run
`docker compose up -d api` there.

## 4. Automatic deploys

`.github/workflows/deploy.yml` builds both ARM images on every push to `main` and pushes them to GHCR.
The SSH deploy runs only once these repository secrets exist:

- `VM_HOST` — the VM's IP or hostname
- `VM_SSH_KEY` — a dedicated deploy private key (its public half in the VM's `~/.ssh/authorized_keys`)

Optional repository variable `VM_USER` — the SSH user, `opc` by default (`ubuntu` on Ubuntu VMs).

First deploy: create the folder and `.env` on the VM, add the secrets, then run the workflow by hand
(Actions → Build and deploy → Run workflow):

```bash
mkdir -p ~/pbchristianhub && cd ~/pbchristianhub
nano .env                                  # contents: .env.example plus the values from section 3
chmod 600 .env
```

Each run copies `docker-compose.yml` and `Caddyfile` to the VM, logs in to GHCR with the run's own
short-lived token (the packages can stay private), pulls and restarts. `.env` is never touched.

If the VM cannot reach `ghcr.io`, images have to be copied through another machine:
`docker save <image> | gzip | ssh opc@<VM> 'gunzip | docker load'`, then `docker compose up -d`.

## 5. Backups

```bash
docker run --rm -v pbchristianhub_api_data:/data -v "$PWD":/backup:z alpine \
  tar czf /backup/pbchristian-db-backup.tar.gz -C /data .
```

Run it while nobody is editing articles, and keep a copy off the VM. An S3 backup cron like
pointcraftaws' `scripts/backup-to-s3.sh` can be added later.
