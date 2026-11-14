#!/usr/bin/env bash
# Build images and deploy to the current kubectl context (the k3d `auction` cluster).
#
# Usage: deploy.sh [--backend-only]
#   --backend-only   skip the Next.js frontend (run it with `pnpm dev` instead)
set -euo pipefail
cd "$(dirname "$0")"

BACKEND_ONLY=false
for arg in "$@"; do
  case "$arg" in
    --backend-only) BACKEND_ONLY=true ;;
    *) echo "unknown argument: $arg" >&2; exit 2 ;;
  esac
done

if [ "$BACKEND_ONLY" = true ]; then
  ./build-images.sh --backend-only
  kubectl apply -k backend
  # Switching from a full deploy: remove the frontend if it is still there.
  kubectl -n auction delete deploy/web-app svc/web-app svc/web-app-lb secret/web-secrets --ignore-not-found
else
  ./build-images.sh
  kubectl apply -k .
fi
kubectl -n auction get pods
