# Revit.Context

[![Revit 2021-2027](https://img.shields.io/badge/Revit-2021%20--%202027-green.svg)](https://autodesk.com/revit)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://opensource.org/licenses/MIT)
[![VolocyNazad](https://img.shields.io/badge/VolocyNazad-blue.svg)](https://github.com/VolocyNazad)

> An implementation of the Context Object pattern for convenient access to Revit API context objects.

Revit.Context is a set of services for accessing the Revit API context with support for DI containerization.

## Features

- `IRevitContext` — an interface for accessing the non-UI Revit API context objects: `ControlledApplication`, `Application`, `ActiveDocument`. Its contract references no Revit UI types.
- `IRevitUiContext` — inherits `IRevitContext` and adds the UI context objects: `UIControlledApplication`, `UIApplication`, `ActiveUIDocument`.
- `IRevitContextInitializer` — an interface for initializing the context during add-in startup (`OnStartup`).
- `RevitContext` — the single implementation of `IRevitUiContext` (and therefore `IRevitContext`) and `IRevitContextInitializer`; it tracks the `ApplicationInitialized` event so that `Application` and its derived properties (`UIApplication`, `ActiveUIDocument`, `ActiveDocument`) become available right after Revit starts, not only after a document is opened.
- One-line DI registration via `AddRevitContext()`.

## Installation

```
dotnet add package VolocyNazad.Revit.Context
```

## Usage

Registering services in the DI container:

```csharp
using Microsoft.Extensions.DependencyInjection;
using Revit.Context.DI;

services.AddRevitContext();
```

Initialization in `IExternalApplication.OnStartup`:

```csharp
using Autodesk.Revit.UI;
using Revit.Context.Abstractions.Services;

public Result OnStartup(UIControlledApplication application)
{
    var initializer = serviceProvider.GetRequiredService<IRevitContextInitializer>();
    initializer.Initialize(application);

    return Result.Succeeded;
}
```

Using the non-UI context in any service:

```csharp
using Revit.Context.Abstractions.Services;

public sealed class MyService(IRevitContext context)
{
    public void DoSomething()
    {
        var app = context.Application;
        var doc = context.ActiveDocument;
        // ...
    }
}
```

Using the UI context when the Revit UI application or the active UI document is needed:

```csharp
using Revit.Context.Abstractions.Services;

public sealed class MyUiService(IRevitUiContext context)
{
    public void DoSomething()
    {
        var uiApp = context.UIApplication;
        var uiDoc = context.ActiveUIDocument;
        // ...
    }
}
```

## Supported Revit versions

The package is built and tested for Revit 2021.1.100, 2022.1.80, 2023.1.90, 2024.3.60, 2025.4.60, 2026.4.10, and 2027.3.0. Revit 2021-2024 target net48; Revit 2025-2026 target net8.0-windows; Revit 2027 targets net10.0-windows.

## Requirements

- .NET SDK 10.0.103+ (see `global.json`)
- Revit API (packages `Nice3point.Revit.Api.RevitAPI` / `Nice3point.Revit.Api.RevitAPIUI`, floating `$(MajorRevitVersion).*`)

## License

MIT, see [LICENSE.md](LICENSE.md).

## Development documentation

- [Repository policy index](docs/policies/README.md)
- [Repository guide and technology stack](docs/repository.md)

## Contributing

Read [CONTRIBUTING.md](CONTRIBUTING.md) before submitting changes.
