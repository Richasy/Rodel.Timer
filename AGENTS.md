# Rodel.Timer — Engineering & AI Collaboration Guide

## Scope & Architecture

Rodel.Timer (**Working Timer**) is a native Windows count-up timer built on .NET 11 and [Sprout](https://github.com/Richasy/Sprout), published as a NativeAOT single-binary MSIX package.

Dependency direction is strictly one-way: **`Rodel.Timer` (Windows Sprout App) -> `Rodel.Timer.Presentation` -> `Rodel.Timer.Core`**.

- **`Rodel.Timer.Core`**: UI-independent domain model, monotonic `TimerSession`, `TimerWorkspace` aggregate invariants, atomic versioned JSON persistence (schema v1–v3), and one-time legacy Work-Timer migration. No Sprout or Windows API dependencies.
- **`Rodel.Timer.Presentation`**: Headless reactive `[Store]` (`TimerAppStore`), layout resolvers, pin/placement/what's-new/language policies, and `ItemsView` list configurations.
- **`Rodel.Timer`**: Native Sprout UI organized by feature (`Features/Shell`, `Features/Timer`, `Features/Folders`, `Features/History`, `Features/Settings`), shared `Controls/`, `Theming/`, and Windows `AppData/` adapters. Keep `Assets/` strictly for MSIX binary assets (never place `.cs` files in `Assets/`, because `Sprout.Packaging` packs the directory into the MSIX payload).

Detailed ownership boundaries live in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## Coding & UI Rules

- Follow `.editorconfig` strictly: Richasy file header (`IDE0073`), `string.Empty` over `""` (`RCS1078`), file-scoped namespaces, `ConfigureAwait(false)` in `Core` (`CA2007`), zero warnings (`TreatWarningsAsErrors=true`), and accurate English XML documentation comments on public members.
- **No over-defensive code**: do not add one-line wrapper classes, duplicate state mirrors, shadow properties, or speculative abstractions. Keep genuine domain and persistence guards (atomic saves, corrupt-file preservation, last-folder invariant, failed-close retry, stale async target checks).
- **Small, composable UI components**: aim for **at most 5 parameters** on every `[View]` and `Control` (justify rare exceptions). Compose shared primitives (`IconActionButton`, `ListRowTile`, `PaneHeader`, `SidePanelFrame`, `DialogFieldLabel`, `MetadataRowView`) instead of duplicating chrome or threading god-objects across the tree.
- **Sprout reactivity & theming (`SPROUT074`)**:
  - Pure `[View]` structs must never read live `Theme.Resolve()` directly or indirectly. Prefer paint-time tokens (`Brush.Theme(ThemeColorToken.*)`, `ButtonColorScheme`, `ToggleButtonPalette.Default`, `HyperlinkButton` defaults).
  - When a computed color, gradient, shadow, or acrylic recipe needs concrete colors, capture immutable `TimerAppearance.Capture()` inside the nearest reactive `Control.Body` or tracked `ItemsView` item template and pass it by value.
  - Read generated `Resources.*` directly at the consuming view or control and derive date/number culture from `WindowPreferences.FormatCulture` (which reads `Localizer.CurrentLanguage`). Do not reintroduce global theme-stamp counters or language-keyed remount workarounds.
- When adding a parameter to an existing method, pass it explicitly at every call site rather than hiding it behind a default parameter value.
- Preserve Microsoft Store identity (`60520B029E250.WorkingTimer`), Windows 10 19041+ compatibility, persisted JSON schema v1–v3 compatibility, legacy Work-Timer migration, and independent standard/compact window placement slots.

## Verification Commands

```pwsh
dotnet build Rodel.Timer.slnx -c Release
dotnet test --solution Rodel.Timer.slnx -c Release --no-build
dotnet format Rodel.Timer.slnx --no-restore --verify-no-changes
dotnet publish src\Rodel.Timer\Rodel.Timer.csproj -c Release -r win-x64
```

- Follow [tests/GUIDELINES.md](tests/GUIDELINES.md) before adding or modifying tests. Never add hand-authored fake UIA trees, constant assertions, or duplicate coverage.
- Run real window UIA and screenshot verification in an isolated Hyper-V VM via `sprout-devtools` (pool `default`) — never launch interactive UI automation directly against the host desktop or touch real user timer data.
- **Text-only fast path**: prose-only Markdown edits require link/diff review and `git diff --check` (no builds or tests).

## Workflow & Worktree Discipline

- Use the matching `eng-core` workflow (`quick-change`, `legacy-migration`, or `long-horizon-autonomous`) with transient manifests/handoffs under locally excluded `.copilot-work/`; pair `rodel-ui-craft` with [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) and this repo's `SPROUT074` / `<= 5`-param rules (plus `sprout-devtools` VM pool `default`) for Sprout UI changes.
- Keep documentation focused on current contracts; do not commit historical session logs or temporary artifacts.
- Keep the primary `main` checkout clean for integration, develop features in a branch or worktree, and do not merge to `main` until human behavior review is complete.
