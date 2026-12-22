#!/usr/bin/env bash
set -euo pipefail
source "$(dirname "$0")/../variables.sh"

read -rsp "SQL admin password: " SQL_PASSWORD
echo

echo ">> registering Microsoft.Sql"
az provider register --namespace Microsoft.Sql --wait

echo ">> creating SQL server $SQL_SERVER"
az sql server create --name "$SQL_SERVER" --resource-group "$RG" --location "$LOCATION" --admin-user "$SQL_ADMIN" --admin-password "$SQL_PASSWORD" --output table

echo ">> allowing Azure services"
az sql server firewall-rule create --name AllowAzureServices --server "$SQL_SERVER" --resource-group "$RG" --start-ip-address 0.0.0.0 --end-ip-address 0.0.0.0 --output table

echo ">> allowing my IP"
MY_IP="$(curl -fsS https://api.ipify.org)"
az sql server firewall-rule create --name MyMac --server "$SQL_SERVER" --resource-group "$RG" --start-ip-address "$MY_IP" --end-ip-address "$MY_IP" --output table

echo ">> creating database $SQL_DB (free offer)"
az sql db create --name "$SQL_DB" --server "$SQL_SERVER" --resource-group "$RG" --edition GeneralPurpose --compute-model Serverless --family Gen5 --capacity 2 --use-free-limit --free-limit-exhaustion-behavior AutoPause --backup-storage-redundancy Local --output table

echo ">> checking the free offer"
az sql db show --name "$SQL_DB" --server "$SQL_SERVER" --resource-group "$RG" --query "{free:useFreeLimit, whenExhausted:freeLimitExhaustionBehavior}" --output table