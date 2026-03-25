using HotCornerApp.Core;
using Microsoft.Win32;

namespace HotCornerApp.App;

public class TrayApplication : ApplicationContext
{
    private readonly NotifyIcon _trayIcon;
    private readonly MouseMonitor _monitor;
    private readonly ToolStripMenuItem _enableItem;
    private readonly ToolStripMenuItem _startupItem;

    private const string AppName = "HotCornerApp";
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

    public TrayApplication()
    {
        _monitor = new MouseMonitor();

        _enableItem = new ToolStripMenuItem("Enabled", null, OnToggleEnabled)
        {
            Checked = true
        };

        _startupItem = new ToolStripMenuItem("Start with Windows", null, OnToggleStartup)
        {
            Checked = IsStartupEnabled()
        };

        var menu = new ContextMenuStrip();
        menu.Items.Add(_enableItem);
        menu.Items.Add(_startupItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, OnExit);

        _trayIcon = new NotifyIcon
        {
            Icon = LoadEmbeddedIcon(),
            Text = "Hot Corners",
            ContextMenuStrip = menu,
            Visible = true
        };

        _trayIcon.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
                OnToggleEnabled(this, EventArgs.Empty);
        };
    }

    private void OnToggleEnabled(object? sender, EventArgs e)
    {
        _enableItem.Checked = !_enableItem.Checked;
        _monitor.Enabled = _enableItem.Checked;
        _trayIcon.Text = _enableItem.Checked ? "Hot Corners (Active)" : "Hot Corners (Disabled)";
    }

    private void OnToggleStartup(object? sender, EventArgs e)
    {
        _startupItem.Checked = !_startupItem.Checked;
        SetStartupEnabled(_startupItem.Checked);
    }

    private void OnExit(object? sender, EventArgs e)
    {
        _trayIcon.Visible = false;
        _monitor.Dispose();
        Application.Exit();
    }

    private static bool IsStartupEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey, false);
        return key?.GetValue(AppName) != null;
    }

    private static void SetStartupEnabled(bool enabled)
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey, true);
        if (key == null) return;

        if (enabled)
        {
            string exePath = Application.ExecutablePath;
            key.SetValue(AppName, $"\"{exePath}\"");
        }
        else
        {
            key.DeleteValue(AppName, false);
        }
    }

    private static Icon LoadEmbeddedIcon()
    {
        var assembly = System.Reflection.Assembly.GetExecutingAssembly();
        using var stream = assembly.GetManifestResourceStream("HotCornerApp.Resources.app.ico");
        if (stream != null)
            return new Icon(stream, 32, 32);

        // Fallback: simple generated icon
        var bmp = new Bitmap(16, 16);
        using (var g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.Transparent);
            using var brush = new SolidBrush(Color.FromArgb(0, 120, 215));
            g.FillRectangle(brush, 2, 2, 12, 12);
        }
        return System.Drawing.Icon.FromHandle(bmp.GetHicon());
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _trayIcon.Dispose();
            _monitor.Dispose();
        }
        base.Dispose(disposing);
    }
}
