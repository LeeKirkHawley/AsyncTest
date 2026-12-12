# .NET Version Upgrade

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: .NET 10 (net10.0)

## Source Control
- **Source Branch**: main
- **Working Branch**: upgrade-dotnet-10
- **Commit Strategy**: After Each Task
- **Branch Sync**: Auto (Merge)

## Upgrade Options
- **Upgrade Strategy**: All-at-Once

## Strategy
**Selected**: All-at-Once
**Rationale**: The assessment found one low-difficulty net8.0 SDK-style project, no project dependencies, no NuGet packages, and no breaking API issues.

### Execution Constraints
- Upgrade the project's target framework and any required project or code changes together as one atomic task.
- Verify .NET 10 SDK availability and `global.json` compatibility before project edits.
- Restore and build the full solution after the upgrade, then run applicable existing tests before completing the task.
- Keep the work in one implementation task; do not add conversion, phasing, or separate validation tasks.
- The All-at-Once strategy recommends a single commit at the end. Preserve the pre-initialization `After Each Task` setting; with one implementation task, it also yields one final commit.
