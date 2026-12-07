# Rodel.Timer Architecture

## Layer Responsibilities

```text
src/
  Rodel.Timer.Core/          UI-independent domain, timing, persistence (schema v1-v3), legacy migration
  Rodel.Timer.Presentation/  Headless reactive TimerAppStore, layout resolvers, policies, ItemsView factories
  Rodel.Timer/               Sprout native host: App, Program, AppData, Controls, Theming, Features/* (Assets/ holds MSIX binary assets only)
tests/
  Shared/                    Deterministic ManualTimeProvider linked by both test projects
  Rodel.Timer.Core.Tests/    Domain, persistence, migration, bootstrap, and timing invariants
  Rodel.Timer.Tests/         Store lifecycle/concurrency, layout/policy contracts, mounted ItemsView projections
```

## State Ownership & Lifecycles

1. **`TimerAppStore` (`Presentation/Workspace`)**: Single writer of the loaded `TimerWorkspace` aggregate. Owns bootstrap (`LatestOperation`), debounced auto-save (`SequentialOperation` + `Debouncer`), `TimerSession`, local-date rollover, and immutable per-revision snapshot arrays (`Folders`, `Entries`, `SelectedEntries`, `SelectedFolder`). `Revision` tracks real workspace mutations only — never UI theme or language switches.
2. **`WindowSession` (`App/Features/Shell`)**: Reactive `[Store]` owning window-scoped state: viewport size, compact-overlay presenter flag, pin/maximize state, active save-error message, backdrop ownership (`TimerWindowBackground`), and mode-specific placement coordination.
3. **`WindowPreferences` (`App/Features/Shell`)**: Single applier for theme, backdrop, font family, language, and layout mode. Resolves startup and OS-change language via `Application.SystemLanguage` and exposes reactive `FormatCulture` derived from `Localizer.CurrentLanguage`.
4. **`PanelHost` (`App/Features/Shell`)**: Owns the single active chrome-less side-panel `PopupHandle`, anchor bounds, enter/exit slide timing, and immediate teardown on layout switch or compact entry.
5. **`ShellRoot` (`App/Features/Shell`)**: Thin composition root hosting `TimerSurface` and conditional `TimerLoadingView` / `TimerMessageView` overlays, plus load/save retry coordination.
6. **`TimerSurface` (`App/Features/Timer`)**: Owns the unsaved `SessionTitle` draft above the normal/compact `When` branch and the single mounted 1-second timer driving `TimerAppStore.Tick()`.

## Feature Modules & UI Composition

Every `[View]` and `Control` is scoped to a single cohesive responsibility (at most 5 parameters):

- **Shared `Controls/`**: `IconActionButton`, `ListRowTile`, `PaneHeader` / `ActionPaneHeader`, `SidePanelFrame`, `DialogFieldLabel`, `MetadataRowView`.
- **`Features/Shell/`**: `TimerTitleBarControl` (owns the two stable anchored flyouts), `TimerTitleBarView`, `TitleBarListCommands`, `TitleBarWindowCommands`, `CompactTimerTitleBarView`, `StartupNotices`, `TimerLoadingView`, `TimerMessageView`.
- **`Features/Timer/`**: `TimerSurface`, `NormalTimerView`, `NormalTimerStageView`, `NormalTimerFooterView`, `CompactTimerView`, `ClockFace`, `SessionTitleField`, `StartStopButton`.
- **`Features/Folders/`**: `FolderPane`, `FolderRowView`, `FolderDialogs`, `FolderEditContent`, `IconPickerView`, `IconCellView`, `FolderIconNames`.
- **`Features/History/`**: `HistoryPane`, `HistoryRowView`, `HistoryDialogs`, `HistoryDetailsContent`, `MoveHistoryContent`.
- **`Features/Settings/`**: `SettingsDialog`, `SettingsControl` (reads `TimerAppStore.Preferences` directly with no shadow state), `AboutSettingsView`, `FontChoice`, `TimerLauncher`.

## Sprout Reactivity & Compatibility Contracts

- **Theming & Window Background**: Paint-time tokens (`Brush.Theme`, `ButtonColorScheme`, `ToggleButtonPalette.Default`, `TimerVisuals.GhostPalette`, `TimerVisuals.GhostTogglePalette`, `HyperlinkButton` defaults) re-color automatically on Light/Dark/High-Contrast changes. `WindowSpec.Background` is left unset so Sprout automatically tracks `Theme.Colors.SolidBackgroundFillColorBase` across theme changes without manual `ActualThemeChanged` boilerplate. Computed gradients, shadows, acrylic materials, and tinted row tiles receive immutable `TimerAppearance.Capture()` captured inside a reactive `Control.Body` or tracked `ItemsView` item template.
- **Localization & RTL**: 15 languages matching `Rodel.MinecraftLauncher` (`en-US`, `zh-CN`, `zh-Hant`, `ja`, `ko`, `de`, `fr`, `es`, `pt-BR`, `ru`, `it`, `pl`, `tr`, `id`, `ar`). Views and controls read generated `Resources.*` directly, derive culture from `WindowPreferences.FormatCulture`, and set `Window.FlowDirection` via `LanguageResolver.IsRightToLeft`. `ClockFace` stays `Flow(FlowDirection.LeftToRight, ...)`, numeric ratios/durations use bidi isolation (`\u2066...\u2069`), and `PanelHost` mirrors logical side-panel edges (`TimerSidePanelLayoutResolver.ResolvePhysicalSide`) in RTL.
- **Persistence & Packaging**: `TimerDataRepository` writes atomically via temp file + overwrite move and preserves corrupt files untouched. Schema v1–v3 documents (including removed `LiquidGlassWallpaper` -> `Mica`) and archived Work-Timer storage remain supported. `Sprout.Packaging` produces NativeAOT MSIX/Store packages (`60520B029E250.WorkingTimer`) without shipping compiler XML documentation files.
