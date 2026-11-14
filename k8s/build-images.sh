#!/usr/bin/env bash
# Build service images and push them to the k3d local registry (localhost:5050).
# In-cluster the registry is reachable as auction-registry:5000 (see k8s/*/ manifests).
#
# Usage: build-images.sh [--backend-only]
set -euo pipefail
cd "$(dirname "$0")/.."

REGISTRY="${REGISTRY:-localhost:5050}"
BACKEND_ONLY=false
for arg in "$@"; do
  case "$arg" in
    --backend-only) BACKEND_ONLY=true ;;
    *) echo "unknown argument: $arg" >&2; exit 2 ;;
  esac
done

# image:dockerfile:context
IMAGES=(
  "auction-svc:src/AuctionService/Dockerfile:."
  "bid-svc:src/BidService/Dockerfile:."
  "identity-svc:src/IdentityService/Dockerfile:."
  "search-svc:src/SearchService/Dockerfile:."
  "gateway-svc:src/GatewayService/Dockerfile:."
)
if [ "$BACKEND_ONLY" = false ]; then
  IMAGES+=("web-app:frontend/web-app/Dockerfile:frontend/web-app")
fi

build() {
  IFS=: read -r image dockerfile context <<<"$1"
  docker build -q -f "$dockerfile" -t "$REGISTRY/$image:latest" "$context" >/dev/null
  docker push -q "$REGISTRY/$image:latest" >/dev/null
  echo "pushed $image"
}

pids=()
for i in "${IMAGES[@]}"; do build "$i" & pids+=($!); done
for p in "${pids[@]}"; do wait "$p"; done
