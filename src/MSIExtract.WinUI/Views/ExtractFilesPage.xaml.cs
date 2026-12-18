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
}
