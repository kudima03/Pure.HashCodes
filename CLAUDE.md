# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

All `dotnet` commands must be run from the `./src` directory.

```bash
dotnet restore
dotnet build --no-restore -warnaserror /p:RunAnalyzers=true
dotnet format --verify-no-changes                          # check code style (CI enforces this)
dotnet format                                              # auto-fix code style
dotnet test --no-build --verbosity normal --logger trx --collect:"XPlat Code Coverage"
dotnet pack --configuration Release -p:Version=<version> --output .
```

CI additionally passes `-p:AssemblyVersion` (pinned to the major) and `-p:FileVersion`; see `.github/workflows/publish-nuget.yml`.

To run benchmarks (from `./src/Tests/Pure.HashCodes.Benchmarks`):

```bash
dotnet run --configuration Release
```

## Architecture

This is a **NuGet library** providing deterministic, byte-enumerable hash codes for primitive types from the Pure ecosystem.

**Public API — one type:**
- `DeterminedHash` (`sealed record`) — implements `IDeterminedHash : IEnumerable<byte>`. Accepts any `Pure.Primitives.Abstractions` interface type via overloaded constructors, plus `IEnumerable<IDeterminedHash>` for compound hashes (child hashes are sorted first, so the aggregate is order-insensitive) and `IEnumerable<byte>` for raw bytes. `Equals()`, `GetHashCode()` and `ToString()` intentionally throw `NotSupportedException`; hashes are compared byte by byte (`SequenceEqual`).

**Internal structure:**
- `Pure.HashCodes.Internals/` — one internal sealed class per primitive type (`HashFromBool`, `HashFromChar`, `HashFromDate`, etc.), each implementing `IDeterminedHash`. Every internal type throws `NotSupportedException` from `Equals`, `GetHashCode` and `ToString`, like `DeterminedHash`.
- `Pure.HashCodes.Internals/AggregatedHash/` — `AggregatedHash` (combines multiple `IDeterminedHash`), `DeterminedHashComparer` (byte-by-byte comparison), `OrderedHashes`.

**Dependencies on Pure packages:**
- `Pure.HashCodes.Abstractions` supplies the `IDeterminedHash` interface — the return type of every hash operation.
- `Pure.Primitives.Abstractions` supplies the input interfaces (`IBool`, `IChar`, `IDate`, `ITime`, `IDateTime`, `IDayOfWeek`, `INumber<T>` for `double`, `float`, `int`, `uint`, `ushort`, `long`, `ulong`, `short` and `decimal`, `IGuid`, `IString`) — `DeterminedHash` constructors accept only these abstractions, never concrete types.

**Multi-targeting:** `net7.0;net8.0;net9.0;net10.0;net11.0`. All code must remain AOT-compatible (`IsAotCompatible = true`).

**Package validation:** `EnablePackageValidation = true` with `PackageValidationBaselineVersion = 2.2.0`. Breaking API changes fail the build.

**Publishing:** triggered by pushing a semver tag (e.g. `2.2.0`). The tag value becomes the `PackageVersion`. Packages are pushed to both GitHub Packages and NuGet.org.

**Tests:** xunit, targeting `net11.0`. Internal types are visible to `Pure.HashCodes.Tests` via `InternalsVisibleTo`. CI enforces ≥ 98% code coverage.

**Benchmarks:** BenchmarkDotNet, targeting `net10.0` (output executable). Run them locally; CI does not run benchmarks, so performance regressions are not detected automatically.

## Code Style

Enforced via `.editorconfig` and `dotnet format --verify-no-changes` in CI:

- No `var` — always use explicit types.
- No expression-bodied methods, constructors, operators, or local functions — use block bodies.
- Properties, indexers, and accessors should use expression bodies where possible.
- Private fields: `_camelCase` prefix.
- File-scoped namespaces (`namespace Foo;` not `namespace Foo { }`).
- All `using` directives outside the namespace.
- Always use braces for code blocks — no single-line `if`/`for`/etc.
- Max line length: 90 characters.
- Explicit accessibility modifiers required on all members.

## Commit Messages

Do not mention Claude or AI assistance in commit messages.
