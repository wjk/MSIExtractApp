// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

using MSIExtract.Msi;

using WinUI.TableView;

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

    private void TableView_DataContextChanged(FrameworkElement sender, DataContextChangedEventArgs args)
    {
        this.tableView.FilterHandler = new FilterHandler(this.tableView, (AppModel)this.DataContext, this.fileColumn);
    }

    private class FilterHandler : ColumnFilterHandler
    {
        private readonly AppModel model;
        private readonly TableViewColumn sourceColumn;

        public FilterHandler(TableView tableView, AppModel model, TableViewColumn column)
            : base(tableView)
        {
            this.model = model;
            this.sourceColumn = column;
        }

        public override IList<TableViewFilterItem> GetFilterItems(TableViewColumn column, string? searchText = null)
        {
            if (searchText == null)
            {
                return this.model.Files.Select(item => new TableViewFilterItem(false, item.LongFileName)).ToList();
            }

            var existingItems = this.SelectedValues.TryGetValue(this.sourceColumn, out ICollection<object?>? values) ? values.ToArray() : [];

            bool IsSelected(object value) => !existingItems.Any() || existingItems.Contains(value);
            ObservableCollection<MsiFile> items = this.model.Files;

            return items.Where(item => item.LongFileName.Contains(searchText) || item.Directory.FullPath.Contains(searchText))
                .Select(item => new TableViewFilterItem(IsSelected(item), item.LongFileName))
                .ToList();
        }
    }
}
