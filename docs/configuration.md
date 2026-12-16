# Configuration

There are no configuration files, environment variables, or command-line options in this repository. The library provides a settings class that consuming applications bind from their own configuration through dependency injection.

## NuciWebAutomationDebugSettings

`NuciWeb.Automation.Configuration.NuciWebAutomationDebugSettings` is a public sealed settings class whose configuration section is named `debugSettings` (`NuciWebAutomationDebugSettings.SectionName`).

| Key | Type | Default | Effect |
|-----|------|---------|--------|
| `crashScreenshotFileName` | `string` | `""` | File name for a crash screenshot; capture is enabled when non-blank (`IsCrashScreenshotEnabled`). |
| `crashPageFileName` | `string` | `""` | File name for a crash page snapshot; capture is enabled when non-blank (`IsCrashPageEnabled`). |
| `isDebugMode` | `bool` | `false` | Enables debug mode; `IsHeadless` is its inverse. |

Configuration keys are lowercase camelCase and bind case-insensitively to the PascalCase properties.

## Dependency injection

`NuciWeb.Automation.ServiceCollectionExtensions.AddNuciWebAutomationDebugSettings(IServiceCollection, IConfiguration)` binds the `debugSettings` section and registers the resulting `NuciWebAutomationDebugSettings` instance as a singleton alongside the `IOptions<NuciWebAutomationDebugSettings>` snapshot:

```csharp
services.AddNuciWebAutomationDebugSettings(configuration);
```

Runtime configuration is also exposed through public processor properties and method arguments:

| Setting | Default | Effect |
|---------|---------|--------|
| `RetryOnDomFailure` | `false` | Retries attribute, text, and selected-text collection reads after adapter exceptions. |
| `GoToUrl` retry count | `3` | Default navigation attempt count passed to the adapter. |
| Retry delay | `333 ms` | Default delay passed by the navigation overload chain. |
| Condition timeout | `20 s` | Maximum polling duration in shared wait helpers. |
