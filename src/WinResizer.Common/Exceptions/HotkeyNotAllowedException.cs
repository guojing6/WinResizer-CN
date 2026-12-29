namespace WinResizer.Common.Exceptions;

public sealed class HotkeyNotAllowedException : WinResizerException
{
    public const string Title = "不允许使用此快捷键";
    public const string Explanation = "不包含 Windows 键的 Ctrl+Alt 快捷键可能与 AltGr 冲突，导致无法输入部分国家/地区字符。\n请添加 Windows 键或选择其他快捷键。";

    public HotkeyNotAllowedException() : base(Explanation)
    {
    }
}
