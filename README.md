# StangaNetLib.SchemaRegistry

[![.NET CI](https://github.com/StangaNet/StangaNetLib.SchemaRegistry/actions/workflows/main.yml/badge.svg)](https://github.com/StangaNet/StangaNetLib.SchemaRegistry/actions/workflows/main.yml)
![NuGet](https://img.shields.io/badge/nuget-2.0.0-blue)
![.NET](https://img.shields.io/badge/.NET-10.0%20%7C%2011.0-512BD4)

JSON payload validation against versioned schemas with pluggable in-memory and HTTP registry backends. Uses `Result` / `Guard` from [`StangaNetLib.Core`](https://github.com/StangaNet/StangaNetLib.Core); optional HTTP resilience via [`StangaNetLib.Resilience`](https://github.com/StangaNet/StangaNetLib.Resilience) (`IResilientExecutor`).

## Installation

The package is hosted on **GitHub Packages** (pulls Core/Resilience from the same feed).

```xml
<!-- NuGet.config — source key must match your packageSourceCredentials -->
<configuration>
  <packageSources>
    <add key="StangaNet" value="https://nuget.pkg.github.com/StangaNet/index.json" />
  </packageSources>
</configuration>
```

```xml
<!-- .csproj -->
<PackageReference Include="StangaNetLib.SchemaRegistry" Version="2.0.0" />
```

## Supported frameworks

| Package version | Target frameworks | Status |
|---|---|---|
| 2.x | `net10.0`, `net11.0` | Active |
| 1.x (last: 1.1.1) | `net8.0`, `net9.0`, `net10.0` | Deprecated — no further updates, including security fixes |

.NET 8 and .NET 9 reached end of support on November 10, 2026. Projects that still target them can keep using `StangaNetLib.SchemaRegistry` 1.1.1; every new release targets .NET 10 and .NET 11 only.

Requires `StangaNetLib.Resilience` **1.0.0** (not 1.0.1). See [CHANGELOG.md](./CHANGELOG.md).

## How it's built

The 1.x line of this library was written by hand. From 2.0.0, it is developed together with several AI models (cloud-hosted and locally-run), and every change is reviewed by the maintainer before a release.

The 2.x line is an experimental environment: Semantic Versioning is respected, but the library is not guaranteed for critical production use. See [AI in StangaNet development](https://github.com/StangaNet/.github/blob/main/AI.md).

## Core Components

| Namespace | Components | Purpose |
|---|---|---|
| `StangaNetLib.SchemaRegistry.Abstractions` | `ISchemaRegistry`, `ISchemaValidator` | Contracts |
| `StangaNetLib.SchemaRegistry.Models` | `SchemaDefinition`, `SchemaValidationResult` | Domain models |
| `StangaNetLib.SchemaRegistry.Settings` | `SchemaRegistrySettings`, `SchemaRegistryProvider` | Options |
| `StangaNetLib.SchemaRegistry.Extensions` | `AddStangaNetLibSchemaRegistry` | DI |

## Quick Start

```csharp
builder.Services.AddStangaNetLibSchemaRegistry(builder.Configuration);
// Optional: builder.Services.AddStangaNetLibResilience(...) before HTTP provider
```

```json
{
  "SchemaRegistrySettings": {
    "Provider": "InMemory"
  }
}
```

## License

Apache-2.0 — see [LICENSE](./LICENSE) and [NOTICE](./NOTICE).
