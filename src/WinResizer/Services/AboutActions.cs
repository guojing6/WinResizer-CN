using System;
using System.Diagnostics;
using System.IO;
using Microsoft.Win32;
using WinResizer.Configuration;

namespace WinResizer.Services;

public static class AboutActions
{
    public const string GitHubUrl = "https://github.com/tesiek/WinResizer";
    public const string OriginalProjectUrl = "https://github.com/caoyue/WindowResizer";
    public static ProcessStartInfo CreateGitHubStartInfo() => new(GitHubUrl) { UseShellExecute = true };
    public static ProcessStartInfo CreateOriginalProjectStartInfo() => new(OriginalProjectUrl) { UseShellExecute = true };

    public static ProcessStartInfo CreateConfigStartInfo()
    {
        var path = ConfigFactory.ConfigPath;
        if (!File.Exists(path)) throw new FileNotFoundException("当前配置文件不存在。", path);
        return new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"),
            "/select,\"" + path + "\"") { UseShellExecute = true };
    }

    public static OpenFileDialog CreateImportDialog() => new()
    {
        InitialDirectory = ConfigFactory.ConfigDirectory,
        Filter = "JSON 配置文件 (*.json)|*.json", DefaultExt = ".json",
        CheckFileExists = true, Multiselect = false, Title = "导入 WinResizer 配置",
    };

    public static SaveFileDialog CreateExportDialog() => new()
    {
        InitialDirectory = ConfigFactory.ConfigDirectory,
        Filter = "JSON 配置文件 (*.json)|*.json", DefaultExt = ".json",
        AddExtension = true, OverwritePrompt = true, FileName = "WinResizer.config.export.json",
        Title = "导出 WinResizer 配置",
    };

    public static string? Import(string path) => ConfigFactory.LoadWithBackup(path);
    public static string ImportSuccessMessage(string? backupPath) =>
        "配置已成功导入。" + Environment.NewLine + Environment.NewLine +
        (backupPath is null ? "没有可备份的先前配置。" :
            "先前的配置已备份到：" + Environment.NewLine + backupPath);
    public static void Export(string path) => ConfigFactory.Export(path);
}
