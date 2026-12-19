#!/usr/bin/env bash
set -euo pipefail
source "$(dirname "$0")/../variables.sh"
FUNCTIONS_DIR="$(dirname "$0")/../../src/RealFriends.Functions"

echo ">> deploying to $FUNC_APP"
cd "$FUNCTIONS_DIR"
func azure functionapp publish "$FUNC_APP"