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

The `k8s/` directory deploys the whole backend to a local k3s cluster running inside Docker.

Prerequisites: Docker, [`k3d`](https://k3d.io), `kubectl`. [Headlamp](https://headlamp.dev) is optional, for a GUI.

### One-time setup

```bash
brew install k3d
k3d cluster create auction \
  --registry-create auction-registry:0.0.0.0:5050 \
  -p "8080:80@loadbalancer" \
  -p "5001:5001@loadbalancer" \
  -p "6001:6001@loadbalancer"

k8s/build-images.sh          # build + push the 5 service images to localhost:5050
kubectl apply -k k8s/        # deploy everything into the `auction` namespace
kubectl -n auction get pods -w
```

The cluster registry is `localhost:5050` from your machine and `auction-registry:5000` inside the cluster. The manifests use the latter.

When all pods are `Running`, the identity service is at <http://localhost:5001> and the gateway at <http://localhost:6001>. Run the frontend (below) against them.

### Day to day

| I want to... | Run |
|---|---|
| Start the cluster (after a reboot or `k3d cluster stop`) | `k3d cluster start auction` |
| Stop it, keeping data | `k3d cluster stop auction` |
| See what's running | `kubectl -n auction get pods` |
| Tail a service's logs | `kubectl -n auction logs -f deploy/auction-svc` |
| Ship a code change to one service | `k8s/build-images.sh && kubectl -n auction rollout restart deploy/auction-svc` |
| Ship a manifest change | `kubectl apply -k k8s/` |
| Open a shell in a pod | `kubectl -n auction exec -it deploy/auction-svc -- sh` |
| Reach Postgres from your machine | `kubectl -n auction port-forward svc/postgres 5435:5432` |
| Open the RabbitMQ UI | `kubectl -n auction port-forward svc/rabbitmq 15672:15672`, then <http://localhost:15672> (`guest` / `guest`) |
| Wipe the data and start fresh | `kubectl delete ns auction && kubectl apply -k k8s/` |
| Tear everything down | `k3d cluster delete auction` |

Service names for `deploy/...` are `auction-svc`, `bid-svc`, `search-svc`, `identity-svc`, `gateway-svc`, `rabbitmq`. Postgres and Meilisearch are StatefulSets: use `sts/postgres` and `sts/meilisearch`.

If a pod is stuck, `kubectl -n auction describe pod <name>` shows the reason. Pods that wait on Postgres or RabbitMQ sit in `Init:` until those are ready.

### Using Headlamp

Open Headlamp and select the `k3d-auction` cluster (it reads `~/.kube/config`), then choose the `auction` namespace. From there you can see pod status, logs, and exec into containers. If the cluster doesn't show up, restart Headlamp.

Credentials in `k8s/secrets.yaml` are local-dev values copied from `docker-compose.yml`. Don't reuse them anywhere real.

## Frontend

```bash
cd frontend/web-app
cp .example.env .env.local     # then fill in the values
pnpm install
pnpm dev                       # http://localhost:3000
```

The app expects the identity service on `localhost:5001` and the gateway on `localhost:6001`, which both the compose stack and the k3d cluster provide.

Requires Node `26.13.1` (see `.nvmrc`) and pnpm `12.18.0` (the `packageManager` field in `package.json`). pnpm 12 does not ship with Node, so install it with `npm install -g --allow-scripts=pnpm pnpm@12.18.0`.

### Docker image

`frontend/web-app/Dockerfile` builds a standalone Next.js image on `node:26-alpine` with pnpm.

```bash
cd frontend/web-app
docker build -t auction-web .
docker run --rm -p 3000:3000 \
  -e NEXTAUTH_URL=http://localhost:3000 \
  -e NEXTAUTH_SECRET=<secret> \
  -e ID_URL=http://localhost:5001 \
  -e CLIENT_SECRET=<secret> \
  auction-web
```

Notes:
- The API base URL (`http://localhost:6001/`) is hard-coded in `lib/apiFetch.ts`. Inside a container, `localhost` is the container itself, so server-side API calls won't reach the gateway until that URL is made configurable.
- Pass the PNPM version with `--build-arg PNPM_VERSION=<version>` to override the default.
