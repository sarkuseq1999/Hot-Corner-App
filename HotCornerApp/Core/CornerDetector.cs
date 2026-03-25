namespace HotCornerApp.Core;

public class CornerDetector
{
    private enum State
    {
        Idle,
        Triggered,
        WaitingForLeave
    }

    private State _state = State.Idle;
    private const int CornerZoneSize = 10;
    private const int LeaveZoneSize = 50;  // Must move further away before re-trigger is possible
    private const int CooldownMs = 150;
    private DateTime _triggerTime;

    // Track which screen triggered to prevent cross-monitor double-triggers
    private Rectangle _triggerScreenBounds;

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

    public bool Check(int cursorX, int cursorY)
    {
        var point = new System.Drawing.Point(cursorX, cursorY);
        var screen = Screen.FromPoint(point);
        var bounds = screen.Bounds;

        bool inCorner = IsInCornerZone(cursorX, cursorY, bounds);
        bool outsideLeaveZone = IsOutsideLeaveZone(cursorX, cursorY, bounds);

        switch (_state)
        {
            case State.Idle:
                if (inCorner)
                {
                    _state = State.Triggered;
                    _triggerTime = DateTime.UtcNow;
                    _triggerScreenBounds = bounds;
                    Log($"TRIGGERED at ({cursorX},{cursorY}) on screen {bounds}");
                    return true;
                }
                break;

            case State.Triggered:
                if ((DateTime.UtcNow - _triggerTime).TotalMilliseconds >= CooldownMs)
                {
                    _state = State.WaitingForLeave;
                }
                break;

            case State.WaitingForLeave:
                // Must move well away from the corner (LeaveZoneSize) before re-triggering
                // Check against the screen that originally triggered, OR if cursor moved to
                // a different screen entirely
                bool onDifferentScreen = (bounds != _triggerScreenBounds);
                bool farFromOriginalCorner = onDifferentScreen
                    ? IsOutsideLeaveZone(cursorX, cursorY, _triggerScreenBounds)
                    : outsideLeaveZone;

                if (farFromOriginalCorner)
                {
                    _state = State.Idle;
                    Log($"Left corner zone, ready for next trigger");
                }
                break;
        }

        return false;
    }

    private static bool IsInCornerZone(int cursorX, int cursorY, Rectangle bounds)
    {
        int cornerX = bounds.Right - 1;
        int cornerY = bounds.Top;

        return cursorX >= cornerX - CornerZoneSize
            && cursorY >= cornerY
            && cursorY <= cornerY + CornerZoneSize;
    }

    private static bool IsOutsideLeaveZone(int cursorX, int cursorY, Rectangle bounds)
    {
        int cornerX = bounds.Right - 1;
        int cornerY = bounds.Top;

        // Cursor must be at least LeaveZoneSize pixels away from the corner
        return cursorX < cornerX - LeaveZoneSize
            || cursorY > cornerY + LeaveZoneSize;
    }
}
