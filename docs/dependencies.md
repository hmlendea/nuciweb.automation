# Dependencies

## Runtime

- `NuciWeb` 4.1.0 supplies shared HTML attribute-name constants used by convenience getters.
- `Microsoft.Extensions.Configuration.Abstractions` 11.0.0 supplies the configuration section contract used by `AddNuciWebAutomationDebugSettings`.
- `Microsoft.Extensions.DependencyInjection.Abstractions` 11.0.0 supplies the service collection registration contract.
- `Microsoft.Extensions.Options.ConfigurationExtensions` 11.0.0 supplies configuration binding and options registration.
- .NET 10.0 supplies collections, timing, randomisation, disposal, and threading APIs.

## Development

- NUnit 5.0.0 provides unit-test attributes and assertions.
- Moq 4.21.0 is referenced by the test project for test doubles.
- Microsoft.Extensions.Configuration 11.0.0 and Microsoft.Extensions.DependencyInjection 11.0.0 support settings binding and registration tests.
- Microsoft.NET.Test.Sdk 18.11.0 and NUnit3TestAdapter 6.3.1 integrate tests with `dotnet test`.

The repository has no browser-driver dependency. Adapters and consuming applications select that dependency outside this package.
