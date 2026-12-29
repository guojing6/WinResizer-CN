using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Newtonsoft.Json;
using WinResizer.Configuration;
using WinResizer.Runtime;
using WinResizer.Core.Startup;
using WinResizer.Services;

namespace WinResizer;

public partial class App : Application
{
    private readonly object _reportedExceptionsSync = new object();
    private readonly HashSet<Exception> _reportedExceptions = new HashSet<Exception>();
    private SingleInstanceGuard? _singleInstance;
    private WinResizerRuntime? _runtime;
    private SettingsWindowController? _settings;
    private TrayService? _tray;
    private bool _errorHandlersAttached;
    private bool _isExiting;
    internal SystemStartupService? StartupService { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        _singleInstance = SingleInstanceGuard.TryAcquire();
        if (_singleInstance is null)
        {
            MessageBox.Show(
                "WinResizer 已在运行。",
                "WinResizer",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            Shutdown();
            return;
        }

        AttachErrorHandlers();
        ConfigFactory.InitializePortablePath(AppContext.BaseDirectory);
        PortableLog.SetDirectory(ConfigFactory.ConfigDirectory);
        ConfigFactory.SetCallbackFailureLogger(PortableLog.Append);

        try
        {
            StartupService = SystemStartupService.CreateForCurrentHost();
            StartupService.RepairPathIfEnabled();
        }
        catch (Exception exception)
        {
            PortableLog.Append($"Windows 启动项路径修复失败：{exception}");
        }

        if (!TryLoadPortableConfiguration())
        {
            ShutdownAfterStartupFailure();
            return;
        }

        try
        {
            var runtime = new WinResizerRuntime(new WinResizerRuntimeOptions
            {
                Log = PortableLog.Append,
            });
            _runtime = runtime;
            runtime.Start();
            _settings = new SettingsWindowController(() => new SettingsPrototypeWindow(runtime));
            _tray = new TrayService(runtime, ShowSettings, RequestExit, PortableLog.Append);
        }
        catch (Exception exception)
        {
            PortableLog.Append($"WPF 宿主启动失败：{exception}");
            MessageBox.Show(
                "WinResizer 无法启动运行时。详情请查看 WinResizer.error.log。",
                "WinResizer",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            ShutdownAfterStartupFailure();
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Cleanup();
        base.OnExit(e);
    }

    private bool TryLoadPortableConfiguration()
    {
        try
        {
            ConfigFactory.Load();
            return true;
        }
        catch (ConfigurationPersistenceException exception)
        {
            ShowConfigurationWriteFailure(exception);
            return false;
        }
        catch (ConfigurationReadException exception)
        {
            return TryRecoverConfiguration(
                $"无法从 {ConfigFactory.ConfigPath} 读取配置。已恢复默认配置。",
                exception);
        }
        catch (JsonReaderException exception)
        {
            return TryRecoverConfiguration(
                $"位于 {ConfigFactory.ConfigPath} 的配置包含无效的 JSON。已恢复默认配置。",
                exception);
        }
        catch (JsonSerializationException exception)
        {
            return TryRecoverConfiguration(
                $"位于 {ConfigFactory.ConfigPath} 的配置包含无效数据。已恢复默认配置。",
                exception);
        }
        catch (Exception exception)
        {
            return TryRecoverConfiguration(
                $"无法加载位于 {ConfigFactory.ConfigPath} 的配置。已恢复默认配置。",
                exception);
        }
    }

    private bool TryRecoverConfiguration(string message, Exception originalException)
    {
        try
        {
            var backupPath = ConfigFactory.RecoverFromLoadFailure();
            ConfigFactory.Save();
            if (backupPath is not null)
            {
                message += $" 原配置已备份到：{backupPath}";
            }

            PortableLog.Append($"{message}{Environment.NewLine}异常：{originalException}");
            MessageBox.Show(message, "WinResizer", MessageBoxButton.OK, MessageBoxImage.Warning);
            return true;
        }
        catch (ConfigurationPersistenceException recoveryException)
        {
            PortableLog.Append(
                $"配置恢复失败。{Environment.NewLine}" +
                $"原始异常：{originalException}{Environment.NewLine}" +
                $"恢复异常：{recoveryException}");
            ShowConfigurationWriteFailure(recoveryException);
            return false;
        }
    }

    private static void ShowConfigurationWriteFailure(Exception exception)
    {
        var message =
            $"WinResizer 无法将配置写入可执行文件所在目录：{Environment.NewLine}" +
            $"{ConfigFactory.ConfigPath}{Environment.NewLine}{Environment.NewLine}" +
            "请将程序移动到可写文件夹，或修复文件夹权限。";
        PortableLog.Append($"{message}{Environment.NewLine}异常：{exception}");
        MessageBox.Show(message, "WinResizer", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    private void ShowSettings()
    {
        if (_isExiting)
        {
            return;
        }

        if (!Dispatcher.CheckAccess())
        {
            Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(ShowSettings));
            return;
        }

        _settings?.Show();
    }

    private void RequestExit()
    {
        if (!Dispatcher.CheckAccess())
        {
            Dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(RequestExit));
            return;
        }

        if (_isExiting)
        {
            return;
        }

        _isExiting = true;
        _settings?.BeginExit();
        Cleanup();
        Shutdown();
    }

    private void ShutdownAfterStartupFailure()
    {
        _isExiting = true;
        _settings?.BeginExit();
        Cleanup();
        Shutdown(-1);
    }

    private void Cleanup()
    {
        _settings?.BeginExit();

        var tray = _tray;
        _tray = null;
        try
        {
            tray?.Dispose();
        }
        catch (Exception exception)
        {
            PortableLog.Append($"托盘清理失败：{exception}");
        }

        var runtime = _runtime;
        _runtime = null;
        try
        {
            runtime?.Dispose();
        }
        catch (Exception exception)
        {
            PortableLog.Append($"运行时清理失败：{exception}");
        }

        var settings = _settings;
        _settings = null;
        try
        {
            settings?.CloseForApplicationExit();
        }
        catch (Exception exception)
        {
            PortableLog.Append($"设置窗口清理失败：{exception}");
        }

        DetachErrorHandlers();
        var singleInstance = _singleInstance;
        _singleInstance = null;
        try
        {
            singleInstance?.Dispose();
        }
        catch (Exception exception)
        {
            PortableLog.Append($"单实例清理失败：{exception}");
        }
    }

    private void AttachErrorHandlers()
    {
        if (_errorHandlersAttached)
        {
            return;
        }

        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
        _errorHandlersAttached = true;
    }

    private void DetachErrorHandlers()
    {
        if (!_errorHandlersAttached)
        {
            return;
        }

        DispatcherUnhandledException -= OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException -= OnDomainUnhandledException;
        TaskScheduler.UnobservedTaskException -= OnUnobservedTaskException;
        _errorHandlersAttached = false;
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        ReportUnhandledException(e.Exception, showMessage: true);
        e.Handled = true;
    }

    private void OnDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        var exception = e.ExceptionObject as Exception ?? new Exception(e.ExceptionObject?.ToString());
        ReportUnhandledException(exception, showMessage: true);
    }

    private void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        ReportUnhandledException(e.Exception, showMessage: false);
        e.SetObserved();
    }

    private void ReportUnhandledException(Exception exception, bool showMessage)
    {
        var firstReport = false;
        lock (_reportedExceptionsSync)
        {
            firstReport = _reportedExceptions.Add(exception);
        }

        if (!firstReport)
        {
            return;
        }

        PortableLog.Append(exception.ToString());
        if (showMessage)
        {
            MessageBox.Show(
                "发生错误。详情请查看 WinResizer.error.log。",
                "WinResizer",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}
