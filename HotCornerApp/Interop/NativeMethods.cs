using System.Runtime.InteropServices;

namespace HotCornerApp.Interop;

public static class NativeMethods
{
    [DllImport("user32.dll")]
    public static extern bool GetCursorPos(out POINT lpPoint);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    [DllImport("user32.dll")]
    public static extern short GetAsyncKeyState(int vKey);

    public const int VK_LBUTTON = 0x01;
    public const int VK_LWIN = 0x5B;
    public const int VK_TAB = 0x09;

    public const uint KEYEVENTF_KEYUP = 0x0002;

    public const ushort SC_LWIN = 0x5B;
    public const ushort SC_TAB = 0x0F;
}
