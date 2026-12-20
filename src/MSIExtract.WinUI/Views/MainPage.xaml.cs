// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Diagnostics;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.Windows.ApplicationModel.Resources;

using MRULib.MRU.Interfaces;

namespace MSIExtract.Views;

/// <summary>
/// The main content page displayed inside the application window.
/// </summary>
public sealed partial class MainPage : Page
{
    private static readonly Lazy<string> ClearMenuItemText = new(() =>
    {
        ResourceManager manager = new ResourceManager();
        return manager.MainResourceMap.GetSubtree("UIStrings").GetValue("ClearRecentItemsMenuItemText").ValueAsString;
    });

    /// <summary>
    /// Initializes a new instance of the <see cref="MainPage"/> class.
    /// </summary>
    public MainPage()
    {
        this.InitializeComponent();

        AppModel model = new AppModel();
        this.DataContext = model;

        model.PropertyChanged += this.Model_PropertyChanged;
        this.FillOpenRecentMenu(model);
    }

    /// <inheritdoc/>
    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        if (e.Parameter is string path)
        {
            AppModel model = (AppModel)this.DataContext;
            model.MsiPath = path;
        }

        base.OnNavigatedTo(e);
    }

    private void Model_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(sender);

        AppModel model = (AppModel)sender;
        if (e.PropertyName == nameof(AppModel.MRUModel))
        {
            this.FillOpenRecentMenu(model);
        }
    }

    private void FillOpenRecentMenu(AppModel model)
    {
        this.OpenRecentMenu.Items.Clear();

        if (model.MRUModel.Entries.Any())
        {
            var entries = model.MRUModel.Entries.Values.ToList();
            entries.Sort((lhs, rhs) => lhs.LastUpdate.CompareTo(rhs.LastUpdate));
            entries.Reverse();

            int index = 1;
            foreach (IMRUEntryViewModel? entry in entries)
            {
                MenuFlyoutItem item = new MenuFlyoutItem();
                item.Text = Path.GetFileName(entry.File.Path);
                item.CommandParameter = entry.File.Path;
                item.Click += this.OpenRecentMenuFlyoutItem_Click;

                if (index < 10)
                {
                    item.AccessKey = FormattableString.Invariant($"{index++}");
                }

                this.OpenRecentMenu.Items.Add(item);
            }

            this.OpenRecentMenu.Items.Add(new MenuFlyoutSeparator());

            MenuFlyoutItem clearItem = new MenuFlyoutItem();
            clearItem.Text = ClearMenuItemText.Value;
            clearItem.AccessKey = "C";
            clearItem.Click += this.ClearRecentFilesMenuItem_Click;
            this.OpenRecentMenu.Items.Add(clearItem);

            this.OpenRecentMenu.IsEnabled = true;
        }
        else
        {
            this.OpenRecentMenu.IsEnabled = false;
        }
    }

    private void ClearRecentFilesMenuItem_Click(object sender, RoutedEventArgs e)
    {
        AppModel model = (AppModel)this.DataContext;
        model.ClearMRU();
    }

    [WinRT.DynamicWindowsRuntimeCast(typeof(MenuFlyoutItem))]
    private void OpenRecentMenuFlyoutItem_Click(object sender, RoutedEventArgs e)
    {
        MenuFlyoutItem item = (MenuFlyoutItem)sender;
        AppModel model = (AppModel)this.DataContext;

        model.MsiPath = (string)item.CommandParameter;
    }

    private async void OpenMenuFlyoutItem_Click(object sender, RoutedEventArgs e)
    {
        await this.filePicker.ShowOpenFileDialog();
    }

    private void ExitMenuFlyoutItem_Click(object sender, RoutedEventArgs e)
    {
        App.Current.Exit();
    }

    private void PrivacyPolicyMenuFlyoutItem_Click(object sender, RoutedEventArgs e)
    {
        ProcessStartInfo startInfo = new ProcessStartInfo("https://github.com/wjk/MSIExtractApp/blob/main/legal/PrivacyPolicy.md");
        startInfo.UseShellExecute = true;
        Process.Start(startInfo)?.Dispose();
    }

    private async void AboutMenuFlyoutItem_Click(object sender, RoutedEventArgs e)
    {
        AboutDialog dialog = new AboutDialog();
        dialog.XamlRoot = this.XamlRoot;
        await dialog.ShowAsync();
    }
}
