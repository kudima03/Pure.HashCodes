# Changelog

All notable changes to Pure.HashCodes are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [3.0.0] — 2026-12-21

### Added
- `DeterminedHash` constructors for `INumber<long>`, `INumber<ulong>`,
  `INumber<short>`, and `INumber<decimal>`. Equal decimals hash the same
  regardless of trailing zeros.

### Changed
- **Breaking:** strings are now hashed as UTF-16 little-endian code units instead
  of UTF-8, so every `IString` hash value changes, as does every aggregate that
  contains one. Persisted hashes must be recomputed.
- **Breaking:** aggregated hashes now include a type prefix, like every other hash
  except raw bytes, so every aggregate hash value changes, including that of an
  empty collection. Persisted hashes must be recomputed.
- **Breaking:** `DeterminedHash.Equals` now throws `NotSupportedException`, like
  `GetHashCode` and `ToString`. It used to compare the values the hashes were made
  from instead of the hash bytes, so hashes of equal values could compare as
  different. `==` between two different instances throws as well, and so does the
  generated `Equals` of a record that holds a `DeterminedHash`. Compare hashes byte
  by byte with `SequenceEqual`.

### Fixed
- An aggregate no longer has the same hash as the raw bytes of its child hashes.
- Strings with unpaired surrogates no longer share a hash with each other or with
  strings containing U+FFFD.
- Hashing nested aggregates no longer re-computes every child hash on each
  sort comparison; each child is now computed once. Hash values are unchanged.
- Numeric, character and date/time hashes now always use little-endian bytes, so
  they no longer depend on the byte order of the machine. Hash values change
  only on big-endian platforms.

## [2.2.0] — 2026-11-11

### Added
- Package now multi-targets `net11.0` in addition to `net7.0`, `net8.0`,
  `net9.0`, and `net10.0`.

### Changed
- Updated `Pure.HashCodes.Abstractions` to 1.0.0 and
  `Pure.Primitives.Abstractions` to 4.4.0.

## [2.1.0] — 2025-12-05

### Added
- Package now multi-targets `net7.0`, `net8.0`, `net9.0`, and `net10.0`
  (previously `net9.0` only).

## [2.0.0] — 2025-11-01

### Changed
- **Breaking:** `IDeterminedHash` moved out of `Pure.HashCodes` into the new
  `Pure.HashCodes.Abstractions` package. Consumers referencing the interface
  directly must add a reference to `Pure.HashCodes.Abstractions`.

### Removed
- **Breaking:** `AggregatedHash` is internal again and no longer part of the
  public API.

## [1.0.0] — 2025-08-25

### Fixed
- Hashing an empty byte collection (via `DeterminedHash(IEnumerable<byte>)`)
  no longer throws `ArgumentException`; it now returns the SHA-256 hash of
  the empty collection.

## [0.4.0] — 2025-06-23

### Added
- **`DeterminedHash(IEnumerable<byte>)`** — new public constructor for
  hashing raw byte sequences directly.

## [0.3.0] — 2025-06-16

### Added
- **`AggregatedHash(params IDeterminedHash[])`** — new params constructor
  overload for combining hashes without building a collection first.

## [0.2.0] — 2025-06-08

### Added
- **`AggregatedHash`** — made public (previously internal); can now be
  constructed directly to combine multiple `IDeterminedHash` instances.

## [0.1.0] — 2025-06-07

### Added
- Initial release.
- **`DeterminedHash`** — deterministic, byte-enumerable hash for values from
  the `Pure.Primitives.Abstractions` ecosystem: `IBool`, `IChar`, `IDate`,
  `IDateTime`, `IDayOfWeek`, `IGuid`, `IString`, `ITime`, and numeric types
  `INumber<double>`, `INumber<float>`, `INumber<int>`, `INumber<uint>`,
  `INumber<ushort>`. Also accepts `IEnumerable<IDeterminedHash>` to combine
  multiple hashes into one.
- **`IDeterminedHash`** — base interface (`IEnumerable<byte>`) implemented
  by every hash type.
