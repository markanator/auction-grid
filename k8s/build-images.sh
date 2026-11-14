#!/usr/bin/env bash
# Build all service images and push them to the k3d local registry (localhost:5050).
# In-cluster the registry is reachable as auction-registry:5000 (see k8s/apps/*.yaml).
set -euo pipefail
cd "$(dirname "$0")/.."

REGISTRY="${REGISTRY:-localhost:5050}"
SERVICES=(
  "auction-svc:AuctionService"
  "bid-svc:BidService"
  "identity-svc:IdentityService"
  "search-svc:SearchService"
  "gateway-svc:GatewayService"
)

build() {
  local image="${1%%:*}" dir="${1##*:}"
  docker build -q -f "src/$dir/Dockerfile" -t "$REGISTRY/$image:latest" . >/dev/null
  docker push -q "$REGISTRY/$image:latest" >/dev/null
  echo "pushed $image"
}

pids=()
for s in "${SERVICES[@]}"; do build "$s" & pids+=($!); done
for p in "${pids[@]}"; do wait "$p"; done
