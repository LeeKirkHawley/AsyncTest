# 01-upgrade-asynctest: Upgrade AsyncTest to .NET 10

Upgrade `AsyncTest\AsyncTest.csproj` from net8.0 to the confirmed net10.0 target as one atomic change. The project is SDK-style, has no project references or NuGet packages, and the assessment reports 58 compatible APIs with no breaking API changes; its single mandatory assessment issue is the target-framework change. Confirm the .NET 10 SDK and any `global.json` compatibility before the upgrade, and investigate any compile-time issues encountered in the project’s 84 LOC.

**Done when**: The project targets net10.0, dependency restore succeeds, the full solution builds with zero errors, and any applicable existing tests pass.

## Research findings

- Project: `D:\Work\C#\AsyncTest\AsyncTest\AsyncTest.csproj`
- Solution: `D:\Work\C#\AsyncTest\AsyncTest.sln`
- Current target: `net8.0`; confirmed target: `net10.0`.
- Project format: SDK-style console application (`Microsoft.NET.Sdk`, `OutputType Exe`).
- Dependencies: no `PackageReference`, `ProjectReference`, or local MSBuild target imports.
- Source scope: one C# file, `AsyncTest\Program.cs`; 84 LOC.
- Assessment: 58 APIs compatible, 0 API/binding/package issues, 1 mandatory finding (`Project.0002`) requiring the target-framework change.
- No `// STUB:` markers found in the project.
- No test projects or test package references found.
- No `global.json` exists. SDK verification found installed stable .NET SDK `10.0.402` and .NET 10 runtime `10.0.16`; no SDK pinning conflict is present.
- Build tool decision: `dotnet build` / `dotnet restore` is appropriate because this is one modern SDK-style console project with no legacy/MSBuild-specific requirements.
- Final implementation: replace only `<TargetFramework>net8.0</TargetFramework>` with `<TargetFramework>net10.0</TargetFramework>`.
- Validation scope: restore solution, build full solution, inspect output under `bin/<configuration>/net10.0/`, and run applicable tests (none discovered).

## Behavioral API review

- Assessment finding is limited to the project target-framework property change.
- No behavioral API changes or package migrations apply.
- Local evidence: project source contains only `Task`, `Console`, `TimeSpan`, and sample task methods; assessment reports no behavioral/API incidents.
- Disposition: not applicable.

## Decomposition assessment

- Execution stage: `execution.md`.
- Breakdown hints evaluated: `breakdown-hints/common.md` and `breakdown-hints/test.md`.
- Verdict: `atomic`. The task changes one SDK-style project, has no project dependencies/packages/test projects/stubs, and falls within the explicit all-at-once single-task strategy.
