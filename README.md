# SignalH

SignalH is a developer workbench for observing systems you do not control. It will combine outbound monitoring and inbound webhook evidence, then detect meaningful changes and present a trustworthy operational history.

The project begins with one deliberately narrow vertical slice: store a generic HTTP `GET` monitor, run it manually against Open-Meteo, and retain bounded run metadata.

## Current stage

The repository is in inception. The current artifacts define the decisions to make before implementation:

- [Product boundaries](docs/product-boundaries.md)
- [Domain model](docs/domain-model.md)
- [Repository and testing strategy](docs/engineering-strategy.md)
- [Threat assumptions](docs/threat-model.md)
- [ADR-0001: modular monolith and first vertical slice](docs/decisions/0001-modular-monolith-and-first-slice.md)

## Prerequisites

- .NET SDK `10.0.300` or a compatible patch selected by [global.json](global.json)
- Git
- VS Code with the recommended workspace extensions, or Visual Studio with ASP.NET support

## Build locally

```powershell
dotnet restore SignalH.slnx
dotnet build SignalH.slnx
dotnet test SignalH.slnx
dotnet run --project src/SignalH.Api
```

The API currently exposes only `GET /health`. No production feature implementation has been added yet.
