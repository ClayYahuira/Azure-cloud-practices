#!/usr/bin/env bash
set -euo pipefail
source "$(dirname "$0")/../variables.sh"
cd "$(dirname "$0")/../.."

read -rsp "SQL admin password: " SQL_PASSWORD
echo

CONNECTION="Server=$SQL_SERVER.database.windows.net,1433;Database=$SQL_DB;User Id=$SQL_ADMIN;Password=$SQL_PASSWORD;Encrypt=True;Connect Timeout=60"

echo ">> applying migrations to $SQL_SERVER"
dotnet tool restore
dotnet restore src/RealFriends.Api
dotnet ef database update --project src/RealFriends.Api --connection "$CONNECTION"