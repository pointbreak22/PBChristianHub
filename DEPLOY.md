# Deploying PBChristian Hub to a single Ubuntu VM

Same setup as pointcraftaws: `docker-compose.yml` runs `api` (.NET 10), `client` (Angular SSR) and
`caddy` (reverse proxy + automatic HTTPS on 80/443). SQLite lives in the `api_data` volume.

> **Same VM as pointcraftaws?** Only one process can own ports 80/443. Either use a separate VM, or
> drop the `caddy` service here, join both stacks to one Docker network and add this site's block
> from `Caddyfile` to the existing pointcraft Caddyfile.

## 1. Domain

Placeholder domain everywhere is `pbchristianhub.com`. Once the real one is registered, replace it in:
`Caddyfile`, `.env` (`ALLOWED_ORIGIN`, `SITE_BASE_URL`), `Client/pbchristian-client/src/app/core/seo/site.ts`,
`Client/pbchristian-client/public/robots.txt`, `allowedHosts` in `Client/pbchristian-client/angular.json`.
Point DNS A records for `@` and `www` at the VM's IP.

## 2. One-time VM setup

Security group: allow 22 (ideally your IP only), 80 and 443. Then:

```bash
curl -fsSL https://get.docker.com | sudo sh
sudo usermod -aG docker $USER && newgrp docker
git clone https://github.com/pointbreak22/PBChristianHub.git ~/pbchristianhub
cd ~/pbchristianhub
cp .env.example .env && nano .env      # see "Admin login" below
docker compose up -d --build
```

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

Put both values and `ADMIN_USERNAME` into `.env`, then `docker compose up -d api`.

## 4. Automatic deploys

`.github/workflows/deploy.yml` builds both images on every push to `main` and pushes them to GHCR.
The SSH deploy step runs only once these repository secrets exist:

- `VM_HOST` — the VM's IP or hostname
- `VM_SSH_KEY` — a dedicated deploy private key (its public half in the VM's `~/.ssh/authorized_keys`)

After the first run, make the two GHCR packages public (Profile → Packages → package settings) so the
VM can `docker compose pull` without registry credentials.

## 5. Backups

```bash
docker run --rm -v pbchristianhub_api_data:/data -v "$PWD":/backup alpine \
  tar czf /backup/pbchristian-db-backup.tar.gz -C /data .
```

(The volume name is prefixed with the folder name — check `docker volume ls`.) An S3 backup cron
like pointcraftaws' `scripts/backup-to-s3.sh` can be added later.
