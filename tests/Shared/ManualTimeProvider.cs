// Copyright (c) Richasy. All rights reserved.

namespace Rodel.Timer.Tests.TestSupport;

/// <summary>
/// A deterministic <see cref="TimeProvider"/> for headless tests: a manually-advanced wall clock plus a
/// manually-advanced monotonic timestamp, kept as independent axes so tests can verify elapsed time is immune to
/// wall-clock jumps.
/// </summary>
public sealed class ManualTimeProvider : TimeProvider
{
    private DateTimeOffset _utcNow;
    private long _timestamp;

    /// <summary>Creates the provider at <paramref name="utcNow"/> with a zero monotonic timestamp.</summary>
    /// <param name="utcNow">The initial wall-clock instant.</param>
    /// <param name="localTimeZone">The zone <see cref="LocalTimeZone"/> reports; defaults to <see cref="TimeZoneInfo.Utc"/>.</param>
    public ManualTimeProvider(DateTimeOffset utcNow, TimeZoneInfo? localTimeZone = null)
    {
        _utcNow = utcNow;
        LocalTimeZoneOverride = localTimeZone ?? TimeZoneInfo.Utc;
    }

    /// <summary>The zone reported by <see cref="LocalTimeZone"/>.</summary>
    public TimeZoneInfo LocalTimeZoneOverride { get; set; }

    /// <inheritdoc/>
    public override TimeZoneInfo LocalTimeZone => LocalTimeZoneOverride;

    /// <inheritdoc/>
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;

    /// <inheritdoc/>
    public override DateTimeOffset GetUtcNow() => _utcNow;

    /// <inheritdoc/>
    public override long GetTimestamp() => _timestamp;

    /// <summary>Advances both the wall clock and the monotonic timestamp by <paramref name="delta"/>.</summary>
    /// <param name="delta">The amount to advance; must not be negative.</param>
    public void Advance(TimeSpan delta)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(delta, TimeSpan.Zero);
        _utcNow += delta;
        _timestamp = checked(_timestamp + delta.Ticks);
    }

    /// <summary>
    /// Moves only the wall clock by <paramref name="delta"/> (which may be negative), leaving the monotonic timestamp
    /// untouched.
    /// </summary>
    /// <param name="delta">The wall-clock shift; may be negative.</param>
    public void ShiftWallClock(TimeSpan delta) => _utcNow += delta;
}
