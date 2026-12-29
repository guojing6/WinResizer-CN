using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using WinResizer.Common.Exceptions;
using WinResizer.Configuration;
using WinResizer.Core.Startup;
using WinResizer.Presentation;
using WinResizer.Services;

namespace WinResizer.Views;

public partial class SettingsView : UserControl
{
    public SettingsView()
        : this((Application.Current as App)?.StartupService ?? SystemStartupService.CreateForCurrentHost())
    {
    }

    public SettingsView(SystemStartupService startup)
    {
        InitializeComponent();
        StartupCheckBox.DataContext = new StartupViewModel(startup);
        RefreshStartup();
        Loaded += (_, _) => RefreshStartup();
    }

    public string ConfigPath => ConfigFactory.ConfigPath;

    private void RefreshStartup()
    {
        try
        {
            ((StartupViewModel)StartupCheckBox.DataContext).Refresh();
        }
        catch (Exception exception)
        {
            PortableLog.Append($"无法读取 Windows 启动设置：{exception}");
        }
    }

    private void Startup_Click(object sender, RoutedEventArgs e) => RunAction(
        () => ((StartupViewModel)StartupCheckBox.DataContext).SetEnabled(StartupCheckBox.IsChecked == true),
        "更改 Windows 启动设置");

    private void ConfigPath_Click(object sender, RoutedEventArgs e) => RunAction(
        () =>
        {
            using var process = Process.Start(AboutActions.CreateConfigStartInfo());
        }, "在资源管理器中显示配置文件");

    private void Import_Click(object sender, RoutedEventArgs e) => RunAction(() =>
    {
        var dialog = AboutActions.CreateImportDialog();
        if (dialog.ShowDialog(Window.GetWindow(this)) != true)
        {
            return;
        }

        var backupPath = AboutActions.Import(dialog.FileName);
        MessageBox.Show(
            Window.GetWindow(this),
            AboutActions.ImportSuccessMessage(backupPath),
            "配置已导入",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }, "导入配置");

    private void Export_Click(object sender, RoutedEventArgs e) => RunAction(() =>
    {
        var dialog = AboutActions.CreateExportDialog();
        if (dialog.ShowDialog(Window.GetWindow(this)) == true)
        {
            AboutActions.Export(dialog.FileName);
        }
    }, "导出配置");

    private void Theme_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is not ComboBox { DataContext: ThemeViewModel model, SelectedItem: string theme } ||
            model.IsRefreshing || theme == model.SelectedTheme)
        {
            return;
        }

        try
        {
            model.SetTheme(theme);
        }
        catch (Exception exception) when (exception is IOException || exception is ArgumentException ||
                                          exception is InvalidOperationException)
        {
            PortableLog.Append($"主题更改失败：{exception}");
            MessageBox.Show(
                Window.GetWindow(this),
                exception is IOException
                    ? "由于无法保存便携配置，主题未更改。"
                    : exception.Message,
                "WinResizer",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void DwmFrameCompensation_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not CheckBox { DataContext: DwmFrameCompensationViewModel model } check)
        {
            return;
        }

        try
        {
            model.SetCompensateDwmFrameEffects(check.IsChecked == true);
        }
        catch (Exception exception) when (exception is IOException || exception is WinResizerException ||
                                          exception is ArgumentException || exception is InvalidOperationException)
        {
            model.Refresh();
            PortableLog.Append($"DWM 边框补偿设置失败：{exception}");
            MessageBox.Show(
                Window.GetWindow(this),
                exception is IOException
                    ? "由于无法保存便携配置，设置未更改。"
                    : exception.Message,
                "WinResizer",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void RunAction(Action action, string description)
    {
        try
        {
            action();
        }
        catch (Exception exception)
        {
            PortableLog.Append($"设置操作失败（{description}）：{exception}");
            MessageBox.Show(
                Window.GetWindow(this),
                $"无法{description}。\n\n{exception.Message}",
                "WinResizer",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}
