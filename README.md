# DesignPatterns.Samples

**English** | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [日本語](README.ja.md)

[![CI](https://github.com/Skymly/DesignPatterns.Samples/actions/workflows/ci.yml/badge.svg)](https://github.com/Skymly/DesignPatterns.Samples/actions/workflows/ci.yml)

Runnable console applications for **[Skymly/DesignPatterns](https://github.com/Skymly/DesignPatterns)** — Strategy, Chain of Responsibility, Command Router, Composite, Factory Registry, Decorator, Event Aggregator, State transition table, Step Builder, Fork–Join Work Graph, Singleton, and MSDI integration.

## Prerequisites

- Install the [.NET 11 SDK](https://dotnet.microsoft.com/download) for the C# 15 Command Router sample. [`global.json`](global.json) specifies SDK 10.0.301 with `latestMajor` roll-forward, so the .NET CLI selects SDK 11 when installed. Running the samples also requires the .NET 8 runtime. The full CI gate uses the .NET 10 runtime for its Nuke build host.

## Clone layout

Samples default to a **local sibling** of the generator repo for development:

```
<workspace>/
  DesignPatterns/
  DesignPatterns.Samples/    ← this repo
  DesignPatterns.Docs/
```

```powershell
git clone https://github.com/Skymly/DesignPatterns.git
git clone https://github.com/Skymly/DesignPatterns.Samples.git
cd DesignPatterns.Samples
```

When `../DesignPatterns/DesignPatterns.slnx` exists, `UseLocalDesignPatterns` is **true** by default (`Directory.Build.props`).

## Run one sample

```powershell
dotnet run --project DesignPatterns.Samples.CommandRouter -c Release
dotnet run --project DesignPatterns.Samples.Strategy -c Release
dotnet run --project DesignPatterns.Samples.DependencyInjection -c Release
```

## Run all (CI)

```powershell
./build.ps1 --target Ci --configuration Release
```

Equivalent: `dotnet run --project build/_build.csproj -- --root . --target Ci --configuration Release`

## Projects

| Sample | Demonstrates |
|--------|--------------|
| **DesignPatterns.Samples.Strategy** | `[RegisterStrategy]` → Keys + static `Instance` registry; sync pay + async `ExecuteAsync`; guard predicate (`TryGetWithGuard`); execution tracing (`ExecuteTracedAsync`) |
| **DesignPatterns.Samples.Chain** | `[HandlerOrder]` → generated handler pipeline; traced invocation (`InvokeTracedAsync`); exception observability (`IHandlerExceptionObserver`) |
| **DesignPatterns.Samples.CommandRouter** | Business-owned order result union (accepted, out of stock, payment declined), manual `CommandRouterBuilder` + `[RegisterCommandHandler]` → `SendAsync` / `TrySendAsync`; DI via `RegisterDi` + `AddCommandRouter` |
| **DesignPatterns.Samples.Composite** | `[CompositePart]` → `BuildForest()` / `TraverseForest` (+ `BuildRoot`, manual builder) |
| **DesignPatterns.Samples.Factory** | `[RegisterFactory]` factory registry; async factory (`IAsyncFactoryRegistry`); pooled factory (`IPooledFactoryRegistry` with `RentAsync`/`Return`) |
| **DesignPatterns.Samples.RegisterFactory** | Manual `FactoryRegistryBuilder` registration |
| **DesignPatterns.Samples.Decorator** | `[Decorator]` → stack + `DecoratorOrder` + conditional `Add` |
| **DesignPatterns.Samples.EventAggregator** | `IEventAggregator` publish/subscribe; error isolation (`ContinueOnError`); publish tracing (`PublishTracedAsync`) |
| **DesignPatterns.Samples.GenerateSingleton** | `[GenerateSingleton]` lazy singleton |
| **DesignPatterns.Samples.DependencyInjection** | `RegisterDi` for Strategy / Factory / Handler |
| **DesignPatterns.Samples.State** | Manual `TransitionTableBuilder` + `[StateMachine]` / `[Transition]` order lifecycle; guard predicates; entry/exit actions; `IStateMachine` wrapper; `TransitionTrace` |
| **DesignPatterns.Samples.StepBuilder** | `[GenerateBuilder]` HTTP request: required Url+Method type-state; optional Header/Body; mutex BearerToken vs BasicAuth |
| **DesignPatterns.Samples.WorkGraph** | Request-prep fork–join graph: `Auth` ∥ `LoadConfig` → `BuildPrincipal` → `Authorize`; manual `WorkGraphBuilder` + generated `RequestPrepWorkGraph.Create` / `RequestPrepWorkStepKeys` (needs local sibling until a NuGet with Work Graph ships) |
| **DesignPatterns.Samples.PluginAssemblies** | Multi-assembly `[RegisterStrategy]` + `RegisterAutofac` + `RegistryConfiguration` (`IConfiguration`; see nested [README](DesignPatterns.Samples.PluginAssemblies/README.md)) |

## Published NuGet consumption

The published `0.2.3-preview2` package is pinned in `Directory.Build.props`. To run
the package-backed samples, set `UseLocalDesignPatterns=false`:

```powershell
dotnet run --project build/_build.csproj -- --root . --target Ci --configuration Release --use-local-design-patterns false
```

`PluginAssemblies` also works fully from NuGet (`Skymly.DesignPatterns` + Autofac + Configuration extensions) when `UseLocalDesignPatterns=false`.

## Related

| Link | Description |
|------|-------------|
| [DesignPatterns](https://github.com/Skymly/DesignPatterns) | Runtime, source generators, tests |
| [DesignPatterns.Docs](https://github.com/Skymly/DesignPatterns.Docs) | User documentation (VitePress) |

## License

MIT — see [LICENSE](LICENSE).
