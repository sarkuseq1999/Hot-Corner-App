using System.Runtime.InteropServices;

namespace HotCornerApp.Interop;

[StructLayout(LayoutKind.Sequential)]
public struct POINT
{
    public int X;
    public int Y;
}

[StructLayout(LayoutKind.Sequential)]
public struct INPUT
{
    public uint Type;
    public INPUTUNION Data;

    public const uint KEYBOARD = 1;
}

// Size must match the largest union member (MOUSEINPUT = 32 bytes on x64)
// Without this, SendInput gets the wrong cbSize and fails silently
[StructLayout(LayoutKind.Explicit, Size = 32)]
public struct INPUTUNION
{
    [FieldOffset(0)]
    public KEYBDINPUT Keyboard;
}

[StructLayout(LayoutKind.Sequential)]
public struct KEYBDINPUT
{
    public ushort VirtualKey;
    public ushort ScanCode;
    public uint Flags;
    public uint Time;
    public IntPtr ExtraInfo;
}
