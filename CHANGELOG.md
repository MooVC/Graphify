# Changelog
All notable changes to Graphify will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

# [Unreleased]

# [2.0.0] - 2026-12-28

## Changed

- **Breaking change** The minimum compiler is now Roslyn 5.6 (Visual Studio 2026 version 18.6 or .NET SDK 10.0.300). Generated code can still target earlier frameworks.
- Lock build dependencies and test the packed generator with the minimum supported .NET SDK.
- Update `MooVC.Syntax.CSharp` to `11.0.3` and preserve type names ending in `Attribute` without inserting comments into generated code.

# [1.3.2] - 2026-12-10

## Changed

- Raised the minimum `System.Collections.Immutable` version to `10.0.16`, keeping the exclusive `11.0.0` upper bound (#110).
- Updated `MooVC.Syntax.CSharp` to `10.1.1` and `Valuify` to `1.11.1` (#103).
- Updated `SonarAnalyzer.CSharp` to `10.38.0.16364` and `TUnit` to `1.91.0`.

# [1.3.1] - 2026-11-24

## Fixed

- Reverted and pinned `System.Collections.Immutable` to `10.0.15`.

# [1.3.0] - 2026-11-23

## Changed

- Generated source now uses fully qualified types to avoid build failures when consumers declare types that can potentially be ambiguous.
- Updated `System.Collections.Immutable` from `10.0.15` to `11.0.0`.

# [1.2.0] - 2026-11-14

## Added

- Synchronous and asynchronous navigators visit the root through the generated graph type before visiting descendants.

## Changed

- Generated source now uses fully qualified types to avoid build failures when consumers declare types that can potentially be ambiguous.

# [1.1.3] - 2026-11-01

## Fixed

- Updated [System.Collections.Immutable](https://github.com/dotnet/dotnet) from `10.0.13` to `10.0.14`.

# [1.1.2] - 2026-10-14

## Fixed

- Updated [System.Collections.Immutable](https://github.com/dotnet/dotnet) from `10.0.12` to `10.0.13`.

# [1.1.1] - 2026-10-05

## Fixed

- `PropertyPrefix` now correctly applies only to the fixed graph properties `Root`, `Index`, and `Value` while preserving existing names by default and the `IGraph<T>.Root` contract. Parent references retain their node names.

# [1.1.0] - 2026-10-04

## Added

- Add `GraphifyAttribute.GraphName` to customize the type containing generated graph nodes, preserving `Graph` as the default and supporting configuration alongside `PropertyPrefix`.
- Report `GRAFY06` when a property prefix cannot form valid C# identifiers.
- Report `GRAFY07` when a graph name is empty, is a reserved keyword, or cannot form a valid C# identifier.

# [1.0.3] - 2026-09-09

## Fixed

- Updated `System.Collections.Immutable` from `10.0.11` to `10.0.12`.

# [1.0.2] - 2026-09-07

## Fixed

- Prevent null reference exceptions when synchronous or asynchronous navigators traverse collection elements without registered visitors, while continuing to visit their properties.

# [1.0.1] - 2026-09-04

## Fixed

- Rerelease of 1.0.0 due to issue during merge.

# [1.0.0] - 2026-09-04

- Initial Release