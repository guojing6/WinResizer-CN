using System;

namespace WinResizer.Common.Exceptions;

public class HotkeyNotValidException : WinResizerException
{
    public HotkeyNotValidException()
        : base("不是有效的快捷键。")
    {
    }

    public HotkeyNotValidException(string message)
        : base(message)
    {
    }

    public HotkeyNotValidException(string message, Exception inner)
        : base(message, inner)
    {
    }
}
