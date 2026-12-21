// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Data;
using System.Diagnostics;

using Microsoft.UI.Xaml.Data;

namespace MSIExtract.Controls;

/// <summary>
/// Provides an <see cref="IValueConverter"/> that extracts values from <see cref="DataRow"/> instances.
/// </summary>
public sealed partial class DataTableValueConverter : IValueConverter
{
    /// <inheritdoc/>
    public object? Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is DataRow row)
        {
            if (parameter is string columnName)
            {
                DataColumn? desiredColumn = null;
                DataColumnCollection columns = row.Table.Columns;

                for (int i = 0; i < columns.Count; i++)
                {
                    DataColumn column = columns[i];
                    if (column.Caption == columnName)
                    {
                        desiredColumn = column;
                        break;
                    }
                }

                if (desiredColumn == null)
                {
                    Debug.Print($"Column name '{columnName}' was not found in table");
                    return null;
                }

                return row[desiredColumn];
            }
            else
            {
                throw new ArgumentNullException("Parameter must be specified and must be a string", nameof(parameter));
            }
        }
        else
        {
            throw new InvalidCastException("Can only convert values of type DataRow");
        }
    }

    /// <inheritdoc/>
    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}
