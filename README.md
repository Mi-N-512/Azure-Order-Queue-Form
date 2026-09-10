# Web Order Queue Form

Serializes submitted order data and sends it to an Azure Storage queue.

## Implemented behavior and limitations

Serializes submitted order data and sends it to an Azure Storage queue.

No queue consumer or payment processing. Live database/storage workflows were not exercised because external services and local credentials were not supplied.

## Technology and architecture

- Language: C#.
- Framework: ASP.NET Core MVC.
- Application type: Web application.
- Target framework(s): net8.0.
- Build system: .NET SDK / MSBuild.

HTTP requests flow through controllers/page handlers and their model/service classes.

Entry points: `Program.cs`.

## Important structure

- `WebToQueue.csproj`
- `WebToQueue.sln`
- `Controllers/`
- `Models/`
- `Services/`
- `Views/`

## Prerequisites and setup

Install a .NET SDK compatible with the target framework listed above.  Clone the repository and run commands from its root.

### Restore dependencies

```powershell
dotnet restore "WebToQueue.csproj"
```

Declared dependencies:

- `Azure.Storage.Queues` 12.19.1

### Build

```powershell
dotnet build "WebToQueue.csproj"
```

### Tests

No automated test project is included. A successful build is not a functional test.

### Run

```powershell
dotnet run --project "WebToQueue.csproj" --no-launch-profile
```

## Environment and local configuration

- `AzureQueueSettings__ QueueName`: supply a local value.
- `ConnectionStrings__AzureQueueConnectionString`: supply a local value.

Configuration files: `appsettings.Development.json`, `appsettings.json`. Replace placeholder values locally; use environment variables for secret values. ASP.NET Core maps double underscores in environment variable names to nested configuration keys.

Example (PowerShell):

```powershell
$env:AzureQueueSettings__ QueueName = "REPLACE_WITH_LOCAL_CONFIGURATION"
$env:ConnectionStrings__AzureQueueConnectionString = "REPLACE_WITH_LOCAL_CONFIGURATION"
```

## Database, datasets and external systems

No external dataset or database is required; sample data is defined in source.

Azure integration requires the configured storage account/resources. Storage functions and queue/table code create resources only where their source explicitly calls CreateIfNotExists. Azure Files shares must already exist. No production services were invoked during verification.

## Verification

Build passed but no meaningful tests exist. Verified on Windows on 2026-09-10 using the declared project files. No automated test suite was present; compilation alone does not prove runtime behavior.

## Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.
