using System;
using System.Collections.Generic;
using System.Linq;
using WinResizer.Configuration;
using WinResizer.Core.WindowControl;
using static WinResizer.Base.WindowUtils;

namespace WinResizer.Base;

public static class WinResizerCmd
{
    public static bool Resize(string? configPath, string? profileName, string? process, string? title, Action<string>? onError)
    {
        var profile = LoadConfig(configPath, profileName, onError);
        if (profile is null)
        {
            return false;
        }

        var targets = new List<IntPtr>();
        if (string.IsNullOrWhiteSpace(process))
        {
            var fp = Resizer.GetForegroundHandle();
            targets.Add(fp);
        }
        else
        {
            var processes = Resizer.GetOpenWindows();

            foreach (var handler in processes)
            {
                if (!IsProcessAvailable(handler, out string name, null))
                {
                    continue;
                }

                if (!name.Equals(process, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var t = Resizer.GetWindowTitle(handler);
                if (string.IsNullOrWhiteSpace(t) || string.IsNullOrWhiteSpace(title))
                {
                    targets.Add(handler);
                }
                else if (!string.IsNullOrWhiteSpace(title) && t?.Contains(title) == true)
                {
                    targets.Add(handler);
                }
            }
        }

        foreach (var tp in targets)
        {
            ResizeWindow(tp, profile, (p, e) =>
            {
                onError?.Invoke($"无法调整进程 <{p}> 的窗口，可能需要管理员权限。");
            }, (p, t) =>
            {
                onError?.Invoke($"没有 <{p} :: {t}> 的已保存设置。");
            });
        }

        return true;
    }

    public static bool ResizeAll(string? configPath, string? profileName, Action<string>? onError)
    {
        var profile = LoadConfig(configPath, profileName, onError);
        return profile is not null && ResizeAllWindow(profile, onError);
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
