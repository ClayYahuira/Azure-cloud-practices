# Azure Cloud Lab - Roadmap

A hands-on lab that grows a real backend (a social network idea) while practicing
the Azure services a .NET developer should know. Each service maps to a topic in
the "Cloud / Azure" category of the Diving in Code blog, so every practice becomes
a post.

## Principles

- One solution, one resource group. Deleting the group tears everything down.
- Infrastructure lives as scripts under `infra/`, one folder per Azure service.
- Code is organized by deployable unit under `src/`, named after what it is, not where it runs.
- Add one project per service, only when the product needs it.
- Prefer the free tier (F1). Scale up only when a feature requires it (slots, autoscale).
- The developer runs every command; the goal is to learn by doing.

## Target structure

```
real-friends/
  RealFriends.sln
  src/
    RealFriends.Api/         the API, hosted on App Service
    RealFriends.Functions/   Azure Functions (pending)
    RealFriends.Shared/      code shared by Api and Functions (pending)
  infra/
    variables.sh             shared names, region, resource group
    provision.sh             creates the resource group, then calls each service
    teardown.sh              deletes the resource group
    appservice/              provision, deploy, deploy-staging, swap, autoscale, alert
    storage/                 Blob Storage (pending)
    identity/                Managed Identity and role assignments (pending)
    keyvault/                Key Vault (pending)
    functions/               Azure Functions (pending)
  PRODUCT.md
  ROADMAP.md
```

## Status legend

- done
- in progress
- pending

## Phase 1 - Core backend

| Service                      | Purpose in the product            | Blog topic | Status      |
| ---------------------------- | --------------------------------- | ---------- | ----------- |
| App Service                  | Host the API                      | 2          | in progress |
| Managed Identity + Key Vault | Store secrets without credentials | 10, 11     | pending     |
| Cosmos DB (or Azure SQL)     | Store users and posts             | 6          | pending     |
| Blob Storage                 | Store avatars and post media      | 4          | in progress |

## Phase 2 - Async and serverless

| Service                        | Purpose in the product                              | Blog topic | Status  |
| ------------------------------ | --------------------------------------------------- | ---------- | ------- |
| Azure Functions                | Process images on upload (Blob trigger), thumbnails | 3          | pending |
| Service Bus (or Queue Storage) | Notifications and feed fan-out on new post          | 13, 5      | pending |

## Phase 3 - Production readiness

| Service                      | Purpose in the product                               | Blog topic | Status  |
| ---------------------------- | ---------------------------------------------------- | ---------- | ------- |
| App Insights + Azure Monitor | Metrics, traces, alerts                              | 16         | pending |
| API Management               | Gateway for the MAUI client (versioning, throttling) | 12         | pending |

## Phase 4 - Scale and advanced

| Service                          | Purpose in the product                   | Blog topic | Status  |
| -------------------------------- | ---------------------------------------- | ---------- | ------- |
| Containers (ACR, Container Apps) | Package and scale services               | 7, 9       | pending |
| Event Grid / Event Hubs          | Reactive events and streaming            | 14, 15     | pending |
| AI / OpenAI / Vector search      | Content moderation, feed recommendations | 17-20      | pending |

## App Service breakdown (current focus)

### Free tier (F1) - do these first

| Topic | Status |
| --- | --- |
| Resource group + plan + app (scripts) | done |
| Minimal API + manual deploy | done |
| HTTPS only | done |
| Logs and log streaming | done |
| Metrics and monitoring | done |
| Health check endpoint (/health in code) | done |
| Alerts (Azure Monitor: action group + rule) | done |
| Lifecycle: restart, stop, start | pending |
| Kudu / SCM console | pending |
| ARR affinity (setting; effect visible only with scale-out) | pending |

### Requires scaling up (S1) - do these last

| Topic | Status |
| --- | --- |
| Vertical scaling (F1 to S1) | done |
| Horizontal scaling / autoscale (CPU based) | done |
| Health check platform activation (needs 2+ instances) | done |
| Deployment slot + swap | done |
| CI/CD to slot with manual swap approval (optional) | pending |


## Blob Storage breakdown

Cost: an empty Storage Account is free. Billing is per GB stored, per operation and
per GB of egress, so a handful of test photos costs fractions of a cent.

### Level 1 - Fundamentals

| Topic | Status |
| --- | --- |
| Storage Account by script (LRS, Hot tier, TLS 1.2, no public access) | pending |
| Data plane access with Entra ID (Storage Blob Data Contributor role) | pending |
| Container and blobs from the CLI (upload, list, download, delete, prefixes) | pending |
| SDK in the API (Azure.Storage.Blobs + DefaultAzureCredential, DI registration) | pending |
| Upload and list endpoints (multipart, IFormFile, streams, content type) | pending |
| Deploy to App Service and watch it fail without an identity | pending |

### Level 2 - Security and access (with Managed Identity + Key Vault)

| Topic | Status |
| --- | --- |
| Managed Identity: the app uploads blobs with no secrets | pending |
| SAS types (account, service, user delegation), permissions, expiry | pending |
| Read private photos through short-lived SAS URLs | pending |
| Direct upload from the client with a write SAS, CORS for the web | pending |

### Level 3 - Events (with Azure Functions)

| Topic | Status |
| --- | --- |
| Blob trigger in Azure Functions: generate thumbnails on upload | pending |
| BlobCreated event through Event Grid (event based vs polling trigger) | pending |
| Blob + AI: moderate or describe a photo on upload | pending |

### Level 4 - Operations (concept only, on demand)

| Topic | Status |
| --- | --- |
| Blob properties and metadata (HTTP headers, Cache-Control) | pending |
| Access tiers and lifecycle rules (Hot, Cool, Cold, Archive) | pending |
| Data protection: soft delete and versioning | pending |
| Concurrency: ETags and leases | pending |
