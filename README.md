# Azure Order Queue Form

Serializes submitted order data and sends it to a user-configured Azure Storage queue.

## Implemented behavior

GET `/` shows CustomerName, Product and Quantity inputs. POST `/Home/Create` assigns a new OrderId and sends Base64-encoded JSON to the queue, creating it if absent.

## Technology and structure

C# / .NET 8; ASP.NET Core MVC. Build system: .NET SDK / MSBuild.

Entry points: `Program.cs`.

Project: `WebToQueue.csproj`.

`Controllers/` handles HTTP requests; `Models/` defines input/entities; `Views/` contains Razor forms. Storage services call the Azure SDK only when an operation is submitted. `StorageSettings.cs` and `StorageErrorFilter.cs` handle missing or invalid configuration.

Declared packages:

- `Azure.Storage.Queues` 12.19.1

## Prerequisites

Install the .NET 8 SDK and restore the declared packages. Supply your own Azure Storage account and resource names. A general-purpose account supporting the required services is suitable; the connection string must permit resource creation and the documented data operations. No original account, subscription, endpoint or key is supplied.

## Configure your own storage

Run commands from the repository root. Copy the example, then edit only the ignored local file:

```powershell

Copy-Item appsettings.Local.example.json appsettings.Local.json

```

The example deliberately leaves account-specific values empty:

```json

{
  "AzureStorage": {
    "ConnectionString": "",
    "QueueName": ""
  }
}

```

Set `AzureStorage.ConnectionString` to your own Storage account connection string. Set each resource name to a name you control. Existing configuration files contain no usable credential; do not place secrets in tracked `appsettings.json`. Environment variables override the local file:

- `AzureStorage__ConnectionString`

- `AzureStorage__QueueName`

The application starts and displays its forms without storage configuration. A storage submission without a required setting returns HTTP 503 naming the missing setting. Invalid connection strings or Azure SDK errors return a generic HTTP 502 response without credential values.

Resource names must satisfy the relevant Azure service rules. Choose lowercase container/share/queue names; table names use letters and numbers and start with a letter. Use a private blob container. No SQL database, migrations or external dataset is needed. The records or text described above are supplied through the forms or query parameters.

For local Blob/Queue/Table or Durable storage, Azurite can be used with `UseDevelopmentStorage=true` while its required endpoints are running. This is a local emulator setting, not a cloud credential.

## Install and build

```powershell

dotnet restore "WebToQueue.csproj"

dotnet build "WebToQueue.csproj"

```

## Test and run

No automated test project is included, so there is no repository test-suite command. Compilation is checked with the build command above. For a manual functional check, start the app, submit synthetic data using the documented route, and inspect your own storage resource. Never test using credentials copied from someone else.

```powershell

dotnet run --project "WebToQueue.csproj" --no-launch-profile --urls http://localhost:5080

```

## Verification and current limitations

Verified on 2026-09-10: the .NET 8 build passed. The web app started without credentials, its form routes returned HTTP 200, and submitting without configuration returned HTTP 503. Actual storage service calls were checked locally.

Across the Azure projects, 22 local storage/configuration checks and 16 HTTP checks passed. Blob, Queue and Table operations used Azurite with a newly generated temporary test key; Files operations used a local protocol stub that checked the payload and signed test-account requests. No real Azure account or former third-party API was contacted. Live cloud permissions, deployment and Azure Files service behavior remain unverified.

No queue consumer, payment processing, login or complete order-validation workflow is included.

## Security and excluded configuration

Original third-party credentials, account identifiers and deployment-specific configuration are not supplied. Each user must configure resources they own. Local settings, publishing profiles, private certificates, build output and machine-specific files are ignored. Do not commit real connection strings or keys. Published commit history was scanned as well as staged files.

This is a learning application. Web forms have no complete authentication/authorization workflow and some lack antiforgery enforcement; restrict access before exposing a deployment. Function demos accept data in query strings, which can be recorded in HTTP logs; use synthetic, non-sensitive test data. No production-hardening claim is made.
