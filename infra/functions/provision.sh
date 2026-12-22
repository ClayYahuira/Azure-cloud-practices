#!/usr/bin/env bash
set -euo pipefail
source "$(dirname "$0")/../variables.sh"

echo ">> creating storage account $STORAGE"
az storage account create --name "$STORAGE" --resource-group "$RG" --location "$LOCATION" --sku Standard_LRS --min-tls-version TLS1_2 --allow-blob-public-access false --output table

echo ">> creating function app $FUNC_APP"
az functionapp create --name "$FUNC_APP" --resource-group "$RG" --storage-account "$STORAGE" --flexconsumption-location "$LOCATION" --runtime dotnet-isolated --runtime-version 10 --https-only true --output table

echo ">> creating queue encounters"
az storage queue create --name encounters --account-name "$STORAGE" --auth-mode key --output table

echo ">> creating queue send-code"
az storage queue create --name send-code --account-name "$STORAGE" --auth-mode key --output table