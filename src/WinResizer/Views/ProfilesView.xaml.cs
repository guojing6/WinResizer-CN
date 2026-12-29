using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using WinResizer.Presentation;
using WinResizer.Services;

namespace WinResizer.Views;

public partial class ProfilesView : UserControl
{
    public ProfilesView()
    {
        InitializeComponent();
    }

    private ProfilesViewModel? ViewModel => DataContext as ProfilesViewModel;

    private void NewProfile_Click(object sender, RoutedEventArgs e)
    {
        var dialog = CreateNameDialog("新建配置方案", "请输入新的配置方案名称：");
        if (dialog.ShowDialog() == true)
        {
            RunOperation(
                () =>
                {
                    ViewModel!.AddProfile(dialog.ProfileName);
                    return true;
                },
                "无法添加配置方案。");
        }
    }

    private void Active_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not CheckBox checkBox ||
            GetRow(sender) is not { } profile ||
            ViewModel is null)
        {
            return;
        }

        if (profile.IsActive)
        {
            checkBox.SetCurrentValue(ToggleButton.IsCheckedProperty, true);
            return;
        }

        if (checkBox.IsChecked != true)
        {
            checkBox.SetCurrentValue(ToggleButton.IsCheckedProperty, true);
        }

        if (!RunOperation(
                () => ViewModel.SwitchProfile(profile),
                "无法切换配置方案。"))
        {
            checkBox.SetCurrentValue(ToggleButton.IsCheckedProperty, profile.IsActive);
        }
    }

    private void RemoveProfile_Click(object sender, RoutedEventArgs e)
    {
        if (GetRow(sender) is { } profile)
        {
            RunOperation(
                () => ViewModel!.RemoveProfile(profile),
                "无法移除当前配置方案或最后一个配置方案。");
        }
    }

    private void ProfilesGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
    {
        if (e.EditAction != DataGridEditAction.Commit ||
            e.Column != ProfileNameColumn ||
            e.Row.Item is not ProfileRowViewModel profile ||
            GetProfileNameEditor(e.EditingElement) is not { } editor)
        {
            return;
        }

        var profileName = editor.Text;
        Dispatcher.BeginInvoke(
            System.Windows.Threading.DispatcherPriority.Background,
            new Action(() => CommitProfileRename(profile, profileName)));
    }

    private void CommitProfileRename(ProfileRowViewModel profile, string profileName)
    {
        RunOperation(
            () => ViewModel!.RenameProfile(profile, profileName),
            "无法重命名配置方案。");
    }

    private void ProfilesGrid_PreparingCellForEdit(object sender, DataGridPreparingCellForEditEventArgs e)
    {
        var editor = GetProfileNameEditor(e.EditingElement);
        editor?.Focus();
        editor?.SelectAll();
    }

    private static TextBox? GetProfileNameEditor(FrameworkElement editingElement)
    {
        if (editingElement is not ContentPresenter presenter)
        {
            return null;
        }

        presenter.ApplyTemplate();
        return presenter.ContentTemplate?.FindName("ProfileNameEditor", presenter) as TextBox;
    }

    private void ProfilesGrid_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e) =>
        DeferRefresh();

    private void DeferRefresh() =>
        Dispatcher.BeginInvoke(
            System.Windows.Threading.DispatcherPriority.Background,
            new Action(() => ViewModel?.Refresh()));

    private ProfileNameDialog CreateNameDialog(string title, string prompt, string currentName = "") =>
        new ProfileNameDialog(title, prompt, currentName)
        {
            Owner = Window.GetWindow(this),
        };

    private static ProfileRowViewModel? GetRow(object sender) =>
        (sender as FrameworkElement)?.DataContext as ProfileRowViewModel;

    private bool RunOperation(Func<bool> operation, string failureMessage)
    {
        if (ViewModel is null)
        {
            return false;
        }

        try
        {
            if (operation())
            {
                return true;
            }

            ViewModel.Refresh();
            ShowError(failureMessage);
            return false;
        }
        catch (ArgumentException exception)
        {
            ViewModel.Refresh();
            ShowError(exception.Message);
            return false;
        }
        catch (InvalidOperationException exception)
        {
            PortableLog.Append($"配置方案操作失败：{exception}");
            ViewModel.Refresh();
            ShowError(failureMessage);
            return false;
        }
        catch (IOException exception)
        {
            PortableLog.Append($"配置方案操作失败：{exception}");
            ViewModel.Refresh();
            ShowError("配置方案已在内存中更改，但无法保存便携配置。");
            return false;
        }
    }

    private void ShowError(string message)
    {
        MessageBox.Show(
            Window.GetWindow(this),
            message,
            "WinResizer",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
    }
}
