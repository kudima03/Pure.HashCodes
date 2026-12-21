# Pure.HashCodes

Deterministic hash code generation for the **Pure** ecosystem — stable, byte-enumerable hashes over immutable primitive types.

[![.NET build & test](https://github.com/kudima03/Pure.HashCodes/actions/workflows/build-and-test.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.HashCodes/actions/workflows/build-and-test.yml)
[![Build and Deploy](https://github.com/kudima03/Pure.HashCodes/actions/workflows/publish-nuget.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.HashCodes/actions/workflows/publish-nuget.yml)
[![NuGet](https://img.shields.io/nuget/v/Pure.HashCodes)](https://www.nuget.org/packages/Pure.HashCodes)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE.txt)

## Overview

`Pure.HashCodes` provides a single entry point — `DeterminedHash` — that produces a stable, ordered sequence of bytes for any value implementing a `Pure.Primitives.Abstractions` interface. Unlike `object.GetHashCode()`, the output is deterministic across processes and runtimes and can be combined from multiple hashes into a single compound hash (order-insensitively; see [Combining multiple fields](#combining-multiple-fields)).

`Equals()`, `GetHashCode()` and `ToString()` are intentionally unsupported on `DeterminedHash` and throw `NotSupportedException` — callers must consume the byte sequence directly. Compare hashes byte by byte with `SequenceEqual` (see [Comparing hashes](#comparing-hashes)), never with `Equals`.

## API

`DeterminedHash` is a `sealed record` implementing `IDeterminedHash : IEnumerable<byte>`.

### Constructors

| Constructor | Input type |
|---|---|
| `DeterminedHash(IBool)` | Boolean value |
| `DeterminedHash(IChar)` | Single character |
| `DeterminedHash(IDate)` | Date (day / month / year) |
| `DeterminedHash(ITime)` | Time (hour / minute / second / …) |
| `DeterminedHash(IDateTime)` | Date + time composition |
| `DeterminedHash(IDayOfWeek)` | Day of week |
| `DeterminedHash(INumber<double>)` | 64-bit floating point |
| `DeterminedHash(INumber<float>)` | 32-bit floating point |
| `DeterminedHash(INumber<int>)` | Signed 32-bit integer |
| `DeterminedHash(INumber<uint>)` | Unsigned 32-bit integer |
| `DeterminedHash(INumber<ushort>)` | Unsigned 16-bit integer |
| `DeterminedHash(INumber<long>)` | Signed 64-bit integer |
| `DeterminedHash(INumber<ulong>)` | Unsigned 64-bit integer |
| `DeterminedHash(INumber<short>)` | Signed 16-bit integer |
| `DeterminedHash(INumber<decimal>)` | 128-bit decimal; equal values such as `1.0` and `1.00` hash the same |
| `DeterminedHash(IGuid)` | GUID value |
| `DeterminedHash(IString)` | String value |
| `DeterminedHash(IEnumerable<IDeterminedHash>)` | Aggregated compound hash — **order-insensitive** (child hashes are sorted before hashing; see [Combining fields](#combining-multiple-fields)) |
| `DeterminedHash(IEnumerable<byte>)` | Raw byte sequence |

## Design Principles

- **Deterministic** — identical inputs always produce identical byte sequences, regardless of runtime or process lifetime.
- **Abstraction-driven** — works exclusively with `Pure.Primitives.Abstractions` interfaces, not concrete types.
- **Composable** — multiple `DeterminedHash` values can be aggregated into a single compound hash via `IEnumerable<IDeterminedHash>`. The aggregate has set semantics: the order of the child hashes does not affect the result.
- **AOT-compatible** — the library is fully compatible with Native AOT compilation.

## Dependencies

- [`Pure.HashCodes.Abstractions`](https://github.com/kudima03/Pure.HashCodes.Abstractions/tree/0.2.0) — defines `IDeterminedHash : IEnumerable<byte>`, the core hash abstraction
- [`Pure.Primitives.Abstractions`](https://github.com/kudima03/Pure.Primitives.Abstractions/tree/4.3.0) — read-only interfaces for primitive types (`IBool`, `IChar`, `IDate`, `ITime`, `IDateTime`, `IDayOfWeek`, `INumber<T>`, `IGuid`, `IString`)

## Target Frameworks

- .NET 7
- .NET 8
- .NET 9
- .NET 10
- .NET 11

## Installation

```shell
dotnet add package Pure.HashCodes
```

## Usage

Hash a single primitive:

```csharp
using Pure.HashCodes;
using Pure.Primitives.Number;

INumber<int> id = new Int(42);
IEnumerable<byte> hashBytes = new DeterminedHash(id);
```

### Comparing hashes

Two hashes are equal when their bytes are equal, so compare them with `SequenceEqual`:

```csharp
using Pure.HashCodes;
using Pure.HashCodes.Abstractions;
using Pure.Primitives.Number;

IDeterminedHash first = new DeterminedHash(new Int(42));
IDeterminedHash second = new DeterminedHash(new Int(42));

bool equal = first.SequenceEqual(second); // true
```

`Equals` throws `NotSupportedException`, and so does `==` between two different `DeterminedHash` instances. The same applies to anything that calls `Equals` or `GetHashCode` on a hash: `Assert.Equal` on two variables of type `DeterminedHash`, `Distinct`, `HashSet<DeterminedHash>`, dictionary keys, and the generated `Equals` of a record that holds a hash.

### Combining multiple fields

Combine several hashes into one compound hash:

```csharp
using Pure.HashCodes;
using Pure.HashCodes.Abstractions;
using Pure.Primitives.Number;

IDeterminedHash xHash = new DeterminedHash(new Int(1));
IDeterminedHash yHash = new DeterminedHash(new Int(2));

IEnumerable<byte> compound = new DeterminedHash(new[] { xHash, yHash });
```

> **Warning: the aggregate ignores order.** `DeterminedHash(IEnumerable<IDeterminedHash>)` sorts the child hashes (byte-wise) before hashing them, so it has set semantics. `new DeterminedHash(new[] { xHash, yHash })` and `new DeterminedHash(new[] { yHash, xHash })` produce the same bytes. For a type with two fields of the same primitive type, for example `Point(X: 1, Y: 2)` and `Point(X: 2, Y: 1)`, the compound hashes are **equal**. Use this constructor only when the order of the parts is irrelevant (for example hashing an unordered collection), not for positional fields.

The library has no dedicated order-preserving combinator for hashes. If you need one, the only option within the public API is to concatenate the child hash bytes in field order and pass them to the raw-bytes constructor, `DeterminedHash(IEnumerable<byte>)`, which SHA-256-hashes the bytes as given:

```csharp
IEnumerable<byte> ordered = new DeterminedHash(new[] { xHash, yHash }.SelectMany(x => x));
```

With this form, swapping `xHash` and `yHash` gives a different result. Be aware that, unlike the aggregate and every single-value hash, it adds no type marker, so it is indistinguishable from the raw-bytes hash of the same concatenated bytes.
