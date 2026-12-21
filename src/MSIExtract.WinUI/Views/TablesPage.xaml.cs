// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Data;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;

using MSIExtract.Controls;
using MSIExtract.Msi;

using WinUI.TableView;

namespace MSIExtract.Views;

/// <summary>
/// Displays the user interface for the file extraction page.
/// </summary>
public sealed partial class TablesPage : UserControl
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TablesPage"/> class.
    /// </summary>
    public TablesPage()
    {
        this.InitializeComponent();
    }

    private void TableList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        this.tableView.ItemsSource = null;
        this.tableView.Columns.Clear();

        TableWithData? selectedTable = (TableWithData?)((TableView)sender).SelectedItem;
        if (selectedTable == null || selectedTable.IsEmpty)
        {
            this.tableView.HeadersVisibility = TableViewHeadersVisibility.None;
            return;
        }

        this.tableView.HeadersVisibility = TableViewHeadersVisibility.All;
        this.tableView.ItemsSource = selectedTable.Rows.Rows;

        DataTable data = selectedTable.Rows;
        DataTableValueConverter converter = new DataTableValueConverter();

        for (int columnIndex = 0; columnIndex < data.Columns.Count; columnIndex++)
        {
            DataColumn sourceColumn = data.Columns[columnIndex];
            if (sourceColumn.DataType == typeof(int))
            {
                TableViewNumberColumn destColumn = new TableViewNumberColumn();
                destColumn.Header = sourceColumn.Caption;
                destColumn.Width = GridLength.Auto;
                destColumn.CanSort = true;

                Binding binding = new Binding();
                binding.Mode = BindingMode.OneTime;
                binding.Converter = converter;
                binding.ConverterParameter = sourceColumn.Caption;
                destColumn.Binding = binding;

                this.tableView.Columns.Add(destColumn);
            }
            else
            {
                TableViewTextColumn destColumn = new TableViewTextColumn();
                destColumn.Header = sourceColumn.Caption;
                destColumn.Width = GridLength.Auto;
                destColumn.CanSort = false;

                Binding binding = new Binding();
                binding.Mode = BindingMode.OneTime;
                binding.Converter = converter;
                binding.ConverterParameter = sourceColumn.Caption;
                destColumn.Binding = binding;

                this.tableView.Columns.Add(destColumn);
            }
        }
    }
}
