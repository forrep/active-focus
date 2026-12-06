using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rect = ActiveFocus.BorderApp.RECT;

namespace ActiveFocus.Tests;

[TestClass]
public sealed class OverlayTests
{
    [TestMethod]
    [DataRow(-1080, true)]
    [DataRow(-1081, true)]
    [DataRow(-1079, false)]
    public void FullScreenCoverageRequiresTheEntireMonitor(int frameTop, bool covers)
    {
        var monitor = Bounds(-1920, -1080, 0, 0);
        var frame = Bounds(-1920, frameTop, 0, 0);

        Assert.AreEqual(covers, BorderApp.Covers(frame, monitor));
    }

    [TestMethod]
    [DataRow(51, true)]
    [DataRow(60, false)]
    public void OnlyOverlapWithTheTopTaskbarIsDetected(int frameTop, bool overlaps)
    {
        var monitor = Bounds(0, 0, 2880, 1800);
        var work = Bounds(0, 60, 2880, 1800);
        var taskbar = Bounds(0, 0, 2880, 60);
        var frame = Bounds(0, frameTop, 2880, 1800);

        Assert.AreEqual(overlaps, BorderApp.OverlapsTopTaskbar(taskbar, monitor, work, frame));
    }

    [TestMethod]
    public void BottomAndOtherMonitorTaskbarsAreIgnored()
    {
        var monitor = Bounds(0, 0, 1920, 1080);
        var workWithBottomTaskbar = Bounds(0, 0, 1920, 1040);
        var workWithTopTaskbar = Bounds(0, 40, 1920, 1080);
        var otherMonitorTaskbar = Bounds(-1920, 0, 0, 40);
        var bottomTaskbar = Bounds(0, 1040, 1920, 1080);

        Assert.IsFalse(BorderApp.OverlapsTopTaskbar(bottomTaskbar, monitor, workWithBottomTaskbar, monitor));
        Assert.IsFalse(BorderApp.OverlapsTopTaskbar(otherMonitorTaskbar, monitor, workWithTopTaskbar, monitor));
    }

    [TestMethod]
    [DataRow(5, true)]
    [DataRow(1400, true)]
    [DataRow(87, false)]
    public void OnlyKnownTransientWin32ErrorsAreRetried(int error, bool retry)
    {
        Assert.AreEqual(retry, BorderApp.IsRecoverableOverlayError(error));
    }

    static Rect Bounds(int left, int top, int right, int bottom) =>
        new() { Left = left, Top = top, Right = right, Bottom = bottom };
}
