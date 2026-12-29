using System;

namespace WinResizer.Common.Exceptions;

public class HotkeyHookException : WinResizerException
{
    public HotkeyHookException()
        : base("无法注册快捷键。")
    {
    }

    public HotkeyHookException(string message)
        : base(message)
    {
    }

    public HotkeyHookException(string message, Exception inner)
        : base(message, inner)
    {
    }
}
