using System;
using System.Globalization;
using System.Windows.Data;

namespace WinResizer.Presentation;

/// <summary>
/// Shows localized display names for values whose persisted identifiers stay unchanged.
/// </summary>
public sealed class DisplayNameConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value?.ToString() switch
        {
            "System" => "跟随系统",
            "Light" => "浅色",
            "Dark" => "深色",
            "Any" => "任意",
            "Exact" => "完全匹配",
            "Contains" => "包含",
            "StartsWith" => "开头匹配",
            "EndsWith" => "结尾匹配",
            _ => value?.ToString() ?? string.Empty,
        };

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
