# Web Customer Table Form

Submits customer entities to Azure Table Storage and displays a success page.

## Implemented behavior and limitations

Submits customer entities to Azure Table Storage and displays a success page.

Requires Azure Storage; no full customer management workflow. Live database/storage workflows were not exercised because external services and local credentials were not supplied.

## Technology and architecture

- Language: C#.
- Framework: ASP.NET Core MVC.
- Application type: Web application.
- Target framework(s): net8.0.
- Build system: .NET SDK / MSBuild.

HTTP requests flow through controllers/page handlers and their model/service classes.

Entry points: `Program.cs`.

## Important structure

- `WebToTable.csproj`
- `WebToTable.sln`
- `Controllers/`
- `Models/`
- `Views/`

## Prerequisites and setup

Install a .NET SDK compatible with the target framework listed above.  Clone the repository and run commands from its root.

### Restore dependencies

```powershell
dotnet restore "WebToTable.csproj"
```

Declared dependencies:

- `Azure.Data.Tables` 12.9.0

### Build

```powershell
dotnet build "WebToTable.csproj"
```

### Tests

No automated test project is included. A successful build is not a functional test.

### Run

```powershell
dotnet run --project "WebToTable.csproj" --no-launch-profile
```

## Environment and local configuration

- `AzureStorage__ConnectionString`: supply a local value.

Configuration files: `appsettings.Development.json`, `appsettings.json`. Replace placeholder values locally; use environment variables for secret values. ASP.NET Core maps double underscores in environment variable names to nested configuration keys.

Example (PowerShell):

```powershell
$env:AzureStorage__ConnectionString = "REPLACE_WITH_LOCAL_CONFIGURATION"
```

## Database, datasets and external systems

No external dataset or database is required; sample data is defined in source.

Azure integration requires the configured storage account/resources. Storage functions and queue/table code create resources only where their source explicitly calls CreateIfNotExists. Azure Files shares must already exist. No production services were invoked during verification.

## Verification

Build passed but no meaningful tests exist. Verified on Windows on 2026-09-10 using the declared project files. No automated test suite was present; compilation alone does not prove runtime behavior.

## Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.
