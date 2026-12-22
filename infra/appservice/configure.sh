#!/usr/bin/env bash
set -euo pipefail
source "$(dirname "$0")/../variables.sh"

read -rsp "SQL admin password: " SQL_PASSWORD
echo

SQL_CONNECTION="Server=$SQL_SERVER.database.windows.net,1433;Database=$SQL_DB;User Id=$SQL_ADMIN;Password=$SQL_PASSWORD;Encrypt=True;Connect Timeout=60"
STORAGE_CONNECTION="$(az storage account show-connection-string --name "$STORAGE" --resource-group "$RG" --query connectionString --output tsv)"

echo ">> configuring $APP"
az webapp config appsettings set --name "$APP" --resource-group "$RG" --settings "ConnectionStrings__sql=$SQL_CONNECTION" "ConnectionStrings__storage=$STORAGE_CONNECTION" --output none

echo ">> done"