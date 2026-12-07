# Test Design Guidelines

These guidelines govern adding, editing, and pruning automated tests in `Rodel.Timer`.

## Core Principles

1. **Protect real behavior and failure modes**: Every test must defend a meaningful contract — data integrity, persistence/migration compatibility, async scheduling/save/close recovery, layout no-overlap/bounds invariants, or mounted control projection — not inflate test counts.
2. **Value review before adding a test**: Identify the plausible bug that would break it, confirm existing coverage does not already catch it, and verify assertions check observable outcomes derived from the contract rather than mirroring the implementation.
3. **Never write low-value tests**:
   - Do not test trivial one-line boolean helpers, constants, URL strings, auto-properties, or framework/BCL guarantees.
   - Do not author hand-built fake UIA/semantics trees that merely assert on what the test just constructed. Verify real window UIA and visuals in an isolated VM through `sprout-devtools`.
   - Do not keep duplicate test methods or stale workaround tests after removing the workaround.
4. **Clear intent and focused boundaries**: Give each test a concise purpose comment describing the risk it protects. Keep deterministic unit and mounted projection tests fast, isolated, and free of sleeps, real wall-clock races, or personal machine data.
5. **Distinguish verification tiers honestly**:
   - `Rodel.Timer.Core.Tests` / `Rodel.Timer.Tests` (Microsoft.Testing.Platform): deterministic offline behavioral and mounted `ItemsView` projection checks.
   - Isolated VM (`sprout-devtools`, pool `default`): real NativeAOT/MSIX window launch, live UIA interaction, theme/language switching, and pixel-level screenshot inspection.
