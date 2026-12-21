// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

using WinRT;

namespace MSIExtract.Controls;

/// <summary>
/// Converts a <see cref="bool"/> to a <see cref="Visibility"/> value.
/// </summary>
public sealed partial class BooleanToVisibilityConverter : IValueConverter
{
    /// <summary>
    /// Gets or sets a value indicating how a <see langword="true"/> input will be mapped.
    /// </summary>
    /// <value>
    /// If <see langword="true"/>, a <see langword="true"/> input will be mapped to <see cref="Visibility.Collapsed"/>.
    /// If <see langword="false"/> (the default), a <see langword="true"/> input will be mapped to <see cref="Visibility.Visible"/>.
    /// </value>
    [SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1623:Property summary documentation should match accessors", Justification = "Suggestion creates sentence with incorrect grammar.")]
    public bool Invert { get; set; } = false;

    /// <inheritdoc/>
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is bool flag)
        {
            if (this.Invert)
            {
                return flag ? Visibility.Collapsed : Visibility.Visible;
            }
            else
            {
                return flag ? Visibility.Visible : Visibility.Collapsed;
            }
        }
        else
        {
            throw new InvalidCastException("Can only convert boolean values");
        }
    }

    /// <inheritdoc/>
    [DynamicWindowsRuntimeCast(typeof(Visibility))]
    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        if (value is Visibility vis)
        {
            if (this.Invert)
            {
                return vis == Visibility.Collapsed;
            }
            else
            {
                return vis == Visibility.Visible;
            }
        }
        else
        {
            throw new InvalidCastException("Can only convert Visibility values");
        }
    }
}
