# Build and deployment

## Build

```bash
dotnet restore
dotnet build --no-restore
```

## Test

```bash
dotnet test
```

## Distribution

The library is packed as the `NuciWeb.Automation` NuGet package. Published GitHub releases trigger the GitHub Release workflow, which packs the project and uploads the package with a SHA256 checksum. The NuGet.org workflow then publishes the package using NuGet trusted publishing.

The package is an in-process dependency. It has no service process, deployment environment, listening port, database, or independent health check.

## Dependency updates

GitHub Dependabot, configured in `.github/dependabot.yml`, opens weekly pull requests that update NuGet package references to their latest versions. Each pull request is validated by the `.NET` workflow before merge.
