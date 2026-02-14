# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

RegexWorkbench is a cross-platform desktop regex testing tool built with C# (.NET 9.0) and Avalonia UI 11.3.10. It uses the Fluent theme and targets Windows, macOS, and Linux.

## Build & Run Commands

```bash
dotnet restore          # Restore NuGet packages
dotnet build            # Build (Debug)
dotnet build -c Release # Build (Release)
dotnet run              # Run the application
```

No test projects or linting tools are configured yet.

## Architecture

**MVVM pattern** using CommunityToolkit.Mvvm (source-generator based):

- **ViewModels/** — Inherit from `ViewModelBase` (which extends `ObservableObject`). Use `[ObservableProperty]` and `[RelayCommand]` attributes for source-generated properties and commands.
- **Views/** — Avalonia XAML files with compiled bindings enabled by default (`x:DataType` is required on bindings).
- **Models/** — Domain model classes.
- **ViewLocator.cs** — Resolves Views from ViewModels by convention (e.g., `FooViewModel` → `FooView`). Registered as a global `IDataTemplate` in `App.axaml`.

**Key conventions:**
- Compiled bindings are enforced project-wide via `<AvaloniaUseCompiledBindingsByDefault>true</AvaloniaUseCompiledBindingsByDefault>` in the csproj. Always specify `x:DataType` in XAML.
- `DataAnnotationsValidationPlugin` is explicitly removed in `App.axaml.cs` — CommunityToolkit.Mvvm handles validation.
- Avalonia.Diagnostics is included only in Debug builds (conditional `PackageReference`).
