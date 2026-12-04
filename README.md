# Car Auctions 
### using .NET Microservices & Nextjs

| Service | Role | Host port |
|---|---|---|
| `identity-svc` | Duende IdentityServer (OIDC) | 5001 |
| `gateway-svc` | YARP reverse proxy, the API entry point | 6001 |
| `auction-svc` | Auctions CRUD (Postgres) | 7001 (compose only) |
| `search-svc` | Search (Meilisearch) | 7002 (compose only) |
| `bid-svc` | Bids (Postgres) | 7003 (compose only) |
| `frontend/web-app` | Next.js UI | 3000 |

Infrastructure: Postgres, RabbitMQ, Meilisearch.

## Run locally with Docker Compose

```bash
docker compose up --build -d
```

## Run locally on k3s (k3d)

The `k8s/` directory deploys the app to a local k3s cluster running inside Docker.

```
k8s/
  backend/    namespace, secrets, Postgres/RabbitMQ/Meilisearch, the 5 .NET services
  frontend/   the Next.js web-app
  deploy.sh   build images + apply (accepts --backend-only)
```

Prerequisites: Docker, [`k3d`](https://k3d.io), `kubectl`. [Headlamp](https://headlamp.dev) is optional, for a GUI.

### One-time setup

```bash
brew install k3d
k3d cluster create auction \
  --registry-create auction-registry:0.0.0.0:5050 \
  -p "8080:80@loadbalancer" \
  -p "3000:3000@loadbalancer" \
  -p "5001:5001@loadbalancer" \
  -p "6001:6001@loadbalancer"

k8s/deploy.sh                     # everything: backend + frontend
k8s/deploy.sh --backend-only      # backend only, run the frontend yourself with `pnpm dev`
kubectl -n auction get pods -w
```

The cluster registry is `localhost:5050` from your machine and `auction-registry:5000` inside the cluster. The manifests use the latter.

When all pods are `Running`: UI <http://localhost:3000>, identity <http://localhost:5001>, gateway <http://localhost:6001>. Seeded users are `mark` and `lore`, both with password `Pass123!`.

With `--backend-only`, port 3000 is free for `pnpm dev` (see [Frontend](#frontend)). Running `deploy.sh --backend-only` on a cluster that already has the frontend removes it. If you created the cluster before the frontend was added, add the port with `k3d cluster edit auction --port-add 3000:3000@loadbalancer`.

### Day to day

| I want to... | Run |
|---|---|
| Start the cluster (after a reboot or `k3d cluster stop`) | `k3d cluster start auction` |
| Stop it, keeping data | `k3d cluster stop auction` |
| See what's running | `kubectl -n auction get pods` |
| Tail a service's logs | `kubectl -n auction logs -f deploy/auction-svc` |
| Ship a code change to one service | `k8s/build-images.sh && kubectl -n auction rollout restart deploy/auction-svc` |
| Ship a frontend change | `k8s/build-images.sh && kubectl -n auction rollout restart deploy/web-app` |
| Ship a manifest change | `kubectl apply -k k8s/` (or `-k k8s/backend`) |
| Switch to backend-only | `k8s/deploy.sh --backend-only` |
| Open a shell in a pod | `kubectl -n auction exec -it deploy/auction-svc -- sh` |
| Reach Postgres from your machine | `kubectl -n auction port-forward svc/postgres 5435:5432` |
| Open the RabbitMQ UI | `kubectl -n auction port-forward svc/rabbitmq 15672:15672`, then <http://localhost:15672> (`guest` / `guest`) |
| Wipe the data and start fresh | `kubectl delete ns auction && k8s/deploy.sh` |
| Tear everything down | `k3d cluster delete auction` |

`build-images.sh` also takes `--backend-only`. Names for `deploy/...` are `auction-svc`, `bid-svc`, `search-svc`, `identity-svc`, `gateway-svc`, `web-app`, `rabbitmq`. Postgres and Meilisearch are StatefulSets: use `sts/postgres` and `sts/meilisearch`.

If a pod is stuck, `kubectl -n auction describe pod <name>` shows the reason. Pods that wait on Postgres or RabbitMQ sit in `Init:` until those are ready.

### Using Headlamp

Open Headlamp and select the `k3d-auction` cluster (it reads `~/.kube/config`), then choose the `auction` namespace. From there you can see pod status, logs, and exec into containers. If the cluster doesn't show up, restart Headlamp.

Credentials in `k8s/*/secrets.yaml` are local-dev values (the backend ones are copied from `docker-compose.yml`). Don't reuse them anywhere real.

## Frontend

```bash
cd frontend/web-app
cp .example.env .env.local     # then fill in the values
pnpm install
pnpm dev                       # http://localhost:3000
```

The app expects the identity service on `localhost:5001` and the gateway on `localhost:6001`, which both the compose stack and the k3d cluster (including `--backend-only`) provide. For local `pnpm dev` set `ID_URL=http://localhost:5001`, `NEXTAUTH_URL=http://localhost:3000` and `CLIENT_SECRET=secret`, and leave `ID_URL_INTERNAL`, `ID_ISSUER` and `API_URL` empty.

Requires Node `26.14.0` (see `.nvmrc`) and pnpm `12.26.0` (the `packageManager` field in `package.json`). pnpm 12 does not ship with Node, so install it with `npm install -g --allow-scripts=pnpm pnpm@12.26.0`.

### Configuration

| Variable | Purpose |
|---|---|
| `NEXTAUTH_URL`, `NEXTAUTH_SECRET` | next-auth base URL (what the browser sees) and signing secret |
| `ID_URL` | Identity URL as the **browser** reaches it |
| `CLIENT_SECRET` | OIDC client secret for the `nextApp` client |
| `API_URL` | Gateway URL as the **Next.js server** reaches it. Default `http://localhost:6001/` |
| `ID_URL_INTERNAL`, `ID_ISSUER` | Only when the server reaches identity at a different address than the browser (as in the cluster). Token, userinfo and JWKS calls use `ID_URL_INTERNAL`; `ID_ISSUER` must match the issuer in identity's tokens (`identity-svc` in the Docker environment) |

### Docker image

`frontend/web-app/Dockerfile` builds a standalone Next.js image on `node:26-alpine` with pnpm. `k8s/build-images.sh` builds and pushes it as `web-app`. To build it by hand:

```bash
cd frontend/web-app
docker build -t auction-web .
```

Pass `--build-arg PNPM_VERSION=<version>` to override the pnpm version.
