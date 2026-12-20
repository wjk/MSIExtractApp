// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

namespace MSIExtract.Views;

/// <summary>
/// Displays the user interface for the file extraction page.
/// </summary>
public sealed partial class ExtractFilesPage : UserControl
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExtractFilesPage"/> class.
    /// </summary>
    public ExtractFilesPage()
    {
        this.InitializeComponent();
    }

    private void SelectAllButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        this.tableView.SelectAll();
    }

    private void DeselectAllButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        this.tableView.SelectedItems.Clear();
    }

    [WinRT.DynamicWindowsRuntimeCast(typeof(TextBox))]
    private void SearchField_TextChanged(object sender, TextChangedEventArgs e)
    {
        TextBox box = (TextBox)sender;
        string text = box.Text;

        AppModel model = (AppModel)this.DataContext;
        model.FilterText = text;

        this.searchBoxLabel.Visibility = text.Length > 0 ? Microsoft.UI.Xaml.Visibility.Collapsed : Microsoft.UI.Xaml.Visibility.Visible;
    }
}
