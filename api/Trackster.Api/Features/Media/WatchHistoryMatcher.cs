namespace Trackster.Api.Features.Media;

public static class WatchHistoryMatcher
{
    /// <summary>
    /// Trakt timestamps are stable to the second, but records created by webhooks or manual
    /// marking can drift by a few seconds from the Trakt equivalent. A one minute window keeps
    /// a sync idempotent without merging genuine re-watches.
    /// </summary>
    private static readonly TimeSpan Tolerance = TimeSpan.FromMinutes(1);

    /// <summary>
    /// Plex scrobbles again when playback is scrubbed into the last few percent of a file, so
    /// re-watching a credits scene would otherwise add a watch record. Suppressing a mark while
    /// the previous one is inside this window keeps those scrubs from duplicating the history.
    /// </summary>
    private static readonly TimeSpan MaximumWatchedMarkGap = TimeSpan.FromMinutes(30);

    public static TimeSpan MinimumWatchedMarkGap(int mediaDurationMilliseconds)
    {
        if (mediaDurationMilliseconds <= 0)
            return MaximumWatchedMarkGap;

        var duration = TimeSpan.FromMilliseconds(mediaDurationMilliseconds);

        return duration < MaximumWatchedMarkGap ? duration : MaximumWatchedMarkGap;
    }

    public static bool IsSameWatch(DateTime existing, DateTime incoming)
    {
        return IsSameWatch(existing, incoming, Tolerance);
    }

    public static bool IsSameWatch(DateTime existing, DateTime incoming, TimeSpan tolerance)
    {
        return (existing - incoming).Duration() <= tolerance;
    }

    public static bool Contains(IEnumerable<DateTime> existingWatches, DateTime incoming)
    {
        return Contains(existingWatches, incoming, Tolerance);
    }

    public static bool Contains(IEnumerable<DateTime> existingWatches, DateTime incoming, TimeSpan tolerance)
    {
        return existingWatches.Any(existing => IsSameWatch(existing, incoming, tolerance));
    }

    public static List<DateTime> Distinct(IEnumerable<DateTime> watchedAt)
    {
        var distinct = new List<DateTime>();

        foreach (var entry in watchedAt)
        {
            if (!Contains(distinct, entry))
                distinct.Add(entry);
        }

        return distinct;
    }
}
