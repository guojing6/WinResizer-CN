using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using WinResizer.Configuration;
using WinResizer.Core.WindowControl;
using static WinResizer.Base.WindowUtils;

namespace WinResizer.Base;

public static class WindowCmd
{
    public static bool Resize(string? configPath, string? profileName, string? process, string? title,
        Action<string>? onError = null,
        Action<List<TargetWindow>>? onDebug = null)
    {
        var profile = LoadConfig(configPath, profileName, onError);
        if (profile is null)
        {
            return false;
        }

        var windows = Resizer.GetOpenWindows();
        windows.Reverse();

        var targets = new List<TargetWindow>();

        foreach (var handler in windows)
        {
            if (!IsProcessAvailable(handler, out string processName, null))
            {
                continue;
            }

            var t = Resizer.GetWindowTitle(handler);

            targets.Add(new TargetWindow(handler, processName, t));
        }

        bool resizeAllProcesses = string.IsNullOrEmpty(process);

        if (!resizeAllProcesses)
        {
            targets = targets.Where(i => i.ProcessName.Equals(process, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if (!string.IsNullOrEmpty(title))
        {
            try
            {
                var regex = new Regex(title, RegexOptions.None, TimeSpan.FromMilliseconds(500));
                targets = targets.Where(i => !string.IsNullOrEmpty(i.Title) && regex.IsMatch(i.Title!)).ToList();
            }
            catch (RegexMatchTimeoutException)
            {
                onError?.Invoke("窗口标题匹配超时。请选择更简单的 --title 模式。");
                return false;
            }
        }

        var successfulResizeCount = 0;
        foreach (var tp in targets)
        {
            var succeeded = TryResizeWindow(tp.Handle, profile, (p, e) =>
            {
                tp.Result = "可能需要管理员权限。";
                if (!resizeAllProcesses)
                {
                    onError?.Invoke($"无法调整进程 <{p}> 的窗口，可能需要管理员权限。");
                }
            }, (p, t) =>
            {
                var message = "没有已保存的设置。";
                tp.Result = message;
                if (!resizeAllProcesses)
                {
                    onError?.Invoke($"没有 <{p} :: {t}> 的已保存设置。");
                }
            });

            if (succeeded)
            {
                successfulResizeCount++;
            }
            else if (string.IsNullOrEmpty(tp.Result))
            {
                tp.Result = "窗口调整未完成。";
            }
        }

        onDebug?.Invoke(targets);

        return successfulResizeCount > 0;
    }

    public class TargetWindow
    {
        public TargetWindow(IntPtr handle, string processName, string? title)
        {
            Handle = handle;
            ProcessName = processName;
            Title = title;
        }

        public IntPtr Handle { get; }

        public string ProcessName { get; }

        public string? Title { get; }

        public string Result { get; set; } = string.Empty;
    }

    private static Config? LoadConfig(string? configPath, string? profileName, Action<string>? onError)
    {
        if (!ConfigUtils.Load(configPath, onError))
        {
            return null;
        }

        if (string.IsNullOrEmpty(profileName))
        {
            return ConfigFactory.Current;
        }

        var p = ConfigFactory.Profiles.Configs.FirstOrDefault(i =>
            i.ProfileName.Equals(profileName, StringComparison.OrdinalIgnoreCase));
        if (p is null)
        {
            onError?.Invoke($"配置方案 <{profileName}> 不存在。");
        }

        return p;
    }
}
