# .NET Version Upgrade Plan

## Overview

**Target**: Upgrade the AsyncTest project from net8.0 to net10.0.
**Scope**: Small, single-project SDK-style solution with no project dependencies or NuGet packages.

### Selected Strategy
**All-at-Once** — All projects upgraded simultaneously in a single operation.
**Rationale**: One SDK-style project targets net8.0, has no project dependencies, and the assessment found no package or breaking API issues.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | The assessment found one low-difficulty net8.0 project, no project dependencies, no NuGet packages, and no breaking API issues. |

## Tasks

### 01-upgrade-asynctest: Upgrade AsyncTest to .NET 10

Upgrade `AsyncTest\AsyncTest.csproj` from net8.0 to the confirmed net10.0 target as one atomic change. The project is SDK-style, has no project references or NuGet packages, and the assessment reports 58 compatible APIs with no breaking API changes; its single mandatory assessment issue is the target-framework change. Confirm the .NET 10 SDK and any `global.json` compatibility before the upgrade, and investigate any compile-time issues encountered in the project’s 84 LOC.

**Done when**: The project targets net10.0, dependency restore succeeds, the full solution builds with zero errors, and any applicable existing tests pass.
