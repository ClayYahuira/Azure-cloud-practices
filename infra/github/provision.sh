#!/usr/bin/env bash
set -euo pipefail
source "$(dirname "$0")/../variables.sh"

echo ">> registering Microsoft.ManagedIdentity"
az provider register --namespace Microsoft.ManagedIdentity --wait

echo ">> creating identity $GITHUB_IDENTITY"
az identity create --name "$GITHUB_IDENTITY" --resource-group "$RG" --location "$LOCATION" --output table

echo ">> trusting the main branch of $GITHUB_REPO"
SUBJECT="$(gh api "repos/$GITHUB_REPO/actions/oidc/customization/sub" --jq .sub_claim_prefix):ref:refs/heads/main"
az identity federated-credential create --name github-main --identity-name "$GITHUB_IDENTITY" --resource-group "$RG" --issuer https://token.actions.githubusercontent.com --subject "$SUBJECT" --audiences api://AzureADTokenExchange --output table

echo ">> allowing it to deploy to $RG"
PRINCIPAL_ID="$(az identity show --name "$GITHUB_IDENTITY" --resource-group "$RG" --query principalId --output tsv)"
RG_ID="$(az group show --name "$RG" --query id --output tsv)"
az role assignment create --assignee-object-id "$PRINCIPAL_ID" --assignee-principal-type ServicePrincipal --role "Website Contributor" --scope "$RG_ID" --output none

echo ">> saving the ids in GitHub"
gh secret set AZURE_CLIENT_ID --repo "$GITHUB_REPO" --body "$(az identity show --name "$GITHUB_IDENTITY" --resource-group "$RG" --query clientId --output tsv)"
gh secret set AZURE_TENANT_ID --repo "$GITHUB_REPO" --body "$(az account show --query tenantId --output tsv)"
gh secret set AZURE_SUBSCRIPTION_ID --repo "$GITHUB_REPO" --body "$(az account show --query id --output tsv)"

echo ">> done"