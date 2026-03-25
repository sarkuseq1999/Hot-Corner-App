namespace HotCornerApp.Core;

public class MouseMonitor : IDisposable
{
    private readonly CornerDetector _detector = new();
    private readonly System.Windows.Forms.Timer _timer;
    private bool _enabled = true;
    private int _tickCount = 0;

    private static readonly string LogPath = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "hotcorner_debug.log");

    private static void Log(string msg)
    {
        try
        {
            File.AppendAllText(LogPath, $"[{DateTime.Now:HH:mm:ss.fff}] {msg}\n");
        }
        catch { }
    }

    public MouseMonitor()
    {
        Log("MouseMonitor starting...");

        // Log all screens
        foreach (var s in Screen.AllScreens)
        {
            Log($"  Screen: {s.DeviceName} Bounds={s.Bounds} Primary={s.Primary}");
        }

        _timer = new System.Windows.Forms.Timer();
        _timer.Interval = 50;
        _timer.Tick += Poll;
        _timer.Start();

        Log("Timer started (50ms interval)");
    }

    public bool Enabled
    {
        get => _enabled;
        set => _enabled = value;
    }

    private void Poll(object? sender, EventArgs e)
    {
        _tickCount++;

        if (!_enabled)
            return;

        // Skip if left mouse button is held (user is dragging)
        if ((Control.MouseButtons & MouseButtons.Left) != 0)
            return;

        var pt = Cursor.Position;

        // Log first few ticks to confirm timer is working
        if (_tickCount <= 3)
        {
            Log($"Poll tick #{_tickCount} cursor=({pt.X},{pt.Y})");
        }

        if (_detector.Check(pt.X, pt.Y))
        {
            Log(">>> Calling TaskViewToggler.Toggle()");
            TaskViewToggler.Toggle();
        }
    }

    public void Dispose()
    {
        _timer.Stop();
        _timer.Dispose();
    }
}
