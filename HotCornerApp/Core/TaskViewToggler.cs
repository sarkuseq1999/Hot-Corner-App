using System.Runtime.InteropServices;
using HotCornerApp.Interop;

namespace HotCornerApp.Core;

public static class TaskViewToggler
{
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

    public static void Toggle()
    {
        var inputs = new INPUT[4];
        int size = Marshal.SizeOf<INPUT>();
        Log($"INPUT struct size = {size} bytes");

        // Key down: Left Win
        inputs[0].Type = INPUT.KEYBOARD;
        inputs[0].Data.Keyboard.VirtualKey = (ushort)NativeMethods.VK_LWIN;
        inputs[0].Data.Keyboard.ScanCode = NativeMethods.SC_LWIN;

        // Key down: Tab
        inputs[1].Type = INPUT.KEYBOARD;
        inputs[1].Data.Keyboard.VirtualKey = (ushort)NativeMethods.VK_TAB;
        inputs[1].Data.Keyboard.ScanCode = NativeMethods.SC_TAB;

        // Key up: Tab
        inputs[2].Type = INPUT.KEYBOARD;
        inputs[2].Data.Keyboard.VirtualKey = (ushort)NativeMethods.VK_TAB;
        inputs[2].Data.Keyboard.ScanCode = NativeMethods.SC_TAB;
        inputs[2].Data.Keyboard.Flags = NativeMethods.KEYEVENTF_KEYUP;

        // Key up: Left Win
        inputs[3].Type = INPUT.KEYBOARD;
        inputs[3].Data.Keyboard.VirtualKey = (ushort)NativeMethods.VK_LWIN;
        inputs[3].Data.Keyboard.ScanCode = NativeMethods.SC_LWIN;
        inputs[3].Data.Keyboard.Flags = NativeMethods.KEYEVENTF_KEYUP;

        uint sent = NativeMethods.SendInput(4, inputs, size);
        if (sent != 4)
        {
            int err = Marshal.GetLastWin32Error();
            Log($"SendInput FAILED: sent={sent}, expected=4, lastError={err}");
        }
        else
        {
            Log($"SendInput OK: sent={sent} events");
        }
    }
}
