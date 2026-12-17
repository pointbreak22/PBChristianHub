# Deploying PBChristian Hub to Oracle Cloud

Target: a **separate** Oracle Cloud Always Free VM of its own (not the old ARTstil VM, which stays as
it is): shape VM.Standard.A1.Flex (**ARM**), Oracle Linux 9 (user `opc`) or Ubuntu (user `ubuntu`,
set the repository variable `VM_USER`). `docker-compose.yml` runs `api` (.NET 10), `client`
(Angular SSR) and `caddy` (reverse proxy + automatic HTTPS on 80/443). SQLite lives in the
`api_data` volume.

GitHub Actions builds ARM images and delivers everything over SSH, so the VM needs no access to the
git repository. It does need to reach `ghcr.io` to pull the images (checked in section 2).

## 1. Domain

Placeholder domain everywhere is `pbchristianhub.com`. Once the real one is registered, replace it in:
`Caddyfile`, `.env` (`ALLOWED_ORIGIN`, `SITE_BASE_URL`), `Client/pbchristian-client/src/app/core/seo/site.ts`,
`Client/pbchristian-client/public/robots.txt`, `allowedHosts` in `Client/pbchristian-client/angular.json`.
Point DNS A records for `@` and `www` at the VM's IP.

## 2. One-time VM setup

In the Oracle console (owner):

1. Compute → Instances → Create: image Oracle Linux 9 (or Ubuntu 24.04), shape VM.Standard.A1.Flex,
   e.g. 1–2 OCPU / 6–12 GB. Always Free allows 4 OCPU / 24 GB of A1 in total per tenancy, shared with
   any other A1 VM there. Add your SSH public key.
2. Networking → Reserved public IPs: reserve one and attach it to the VM's VNIC (an ephemeral IP
   changes after stop/start).
3. VCN → Security list → Ingress rules: TCP 80 and 443 from 0.0.0.0/0 (22 is open by default; the
   deploy job connects from GitHub's changing addresses).

On the VM:

```bash
# Oracle Linux 9
sudo dnf install -y dnf-plugins-core
sudo dnf config-manager --add-repo https://download.docker.com/linux/centos/docker-ce.repo
sudo dnf install -y docker-ce docker-ce-cli containerd.io docker-compose-plugin
sudo systemctl enable --now docker && sudo usermod -aG docker $USER   # log in again afterwards
sudo firewall-cmd --permanent --add-service=http --add-service=https && sudo firewall-cmd --reload

uname -m                                   # aarch64
docker compose version
curl -sS -o /dev/null -w '%{http_code}\n' https://ghcr.io/v2/   # 401 = reachable
```

(Ubuntu images block 80/443 with iptables rules in `/etc/iptables/rules.v4`; open them there instead
of firewalld.)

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
