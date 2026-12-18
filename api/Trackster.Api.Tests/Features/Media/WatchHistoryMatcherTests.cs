using NUnit.Framework;
using Trackster.Api.Features.Media;

namespace HomeBoxLanding.Api.Tests.Features.Media;

[TestFixture]
public class WatchHistoryMatcherTests
{
    private static readonly DateTime WatchedAt = new(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

    [TestCase(0)]
    [TestCase(15)]
    [TestCase(59)]
    public void IsSameWatch_TreatsTimestampsWithinOneMinuteAsTheSameWatch(int seconds)
    {
        Assert.That(WatchHistoryMatcher.IsSameWatch(WatchedAt, WatchedAt.AddSeconds(seconds)), Is.True);
        Assert.That(WatchHistoryMatcher.IsSameWatch(WatchedAt, WatchedAt.AddSeconds(-seconds)), Is.True);
    }

    [TestCase(61)]
    [TestCase(3600)]
    [TestCase(24 * 3600)]
    public void IsSameWatch_TreatsDistinctWatchesAsDifferent(int seconds)
    {
        Assert.That(WatchHistoryMatcher.IsSameWatch(WatchedAt, WatchedAt.AddSeconds(seconds)), Is.False);
    }

    [Test]
    public void Contains_FindsExistingWatchRegardlessOfTicks()
    {
        var existing = new[] { WatchedAt.AddDays(-2), WatchedAt.AddTicks(-1) };

        Assert.That(WatchHistoryMatcher.Contains(existing, WatchedAt), Is.True);
        Assert.That(WatchHistoryMatcher.Contains(existing, WatchedAt.AddHours(2)), Is.False);
    }

    [Test]
    public void Contains_WithTolerance_UsesTheGivenWindow()
    {
        var existing = new[] { WatchedAt.AddMinutes(-20) };

        Assert.That(WatchHistoryMatcher.Contains(existing, WatchedAt, TimeSpan.FromMinutes(30)), Is.True);
        Assert.That(WatchHistoryMatcher.Contains(existing, WatchedAt, TimeSpan.FromMinutes(10)), Is.False);
    }

    [TestCase(0, 30)]
    [TestCase(5 * 60 * 1000, 5)]
    [TestCase(29 * 60 * 1000, 29)]
    [TestCase(30 * 60 * 1000, 30)]
    [TestCase(135 * 60 * 1000, 30)]
    public void MinimumWatchedMarkGap_IsTheMediaLengthCappedAtThirtyMinutes(int durationMilliseconds, int expectedMinutes)
    {
        var gap = WatchHistoryMatcher.MinimumWatchedMarkGap(durationMilliseconds);

        Assert.That(gap, Is.EqualTo(TimeSpan.FromMinutes(expectedMinutes)));
    }

    [Test]
    public void Distinct_CollapsesNearDuplicateTimestamps()
    {
        var result = WatchHistoryMatcher.Distinct(new[]
        {
            WatchedAt,
            WatchedAt.AddSeconds(30),
            WatchedAt.AddDays(1)
        });

        Assert.That(result, Has.Count.EqualTo(2));
    }
}
