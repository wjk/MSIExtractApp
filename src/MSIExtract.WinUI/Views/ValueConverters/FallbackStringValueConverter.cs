// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Data;
using Microsoft.Windows.ApplicationModel.Resources;

namespace MSIExtract.Views.ValueConverters;

/// <summary>
/// A value converter that specifies a (possibly localized) backup
/// string if its input string is <see langword="null"/> or empty.
/// </summary>
public sealed partial class FallbackStringValueConverter : IValueConverter
{
    /// <summary>
    /// Gets or sets the string to display when the input string is <see langword="null"/> or empty.
    /// Ignored if <see cref="LocalizedFallbackStringResourceKey"/> or <see cref="LocalizedFallbackStringResourceMap"/>
    /// are non-<see langword="null"/>.
    /// </summary>
    public string? LiteralFallbackString { get; set; }

    /// <summary>
    /// Gets or sets the path to the <see cref="ResourceMap"/> that contains the <see cref="LocalizedFallbackStringResourceKey"/>.
    /// </summary>
    public string? LocalizedFallbackStringResourceMap { get; set; }

    /// <summary>
    /// Gets or sets the <see cref="ResourceMap"/> key used to look up a localized string.
    /// </summary>
    public string? LocalizedFallbackStringResourceKey { get; set; }

    /// <inheritdoc/>
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (!(value is string str))
        {
            throw new ArgumentException("Input value type mismatch", nameof(value));
        }

        if (!string.IsNullOrEmpty(str))
        {
            return str;
        }
        else
        {
            if (this.LocalizedFallbackStringResourceKey != null && this.LocalizedFallbackStringResourceMap != null)
            {
                ResourceManager manager = new ResourceManager();
                ResourceMap map = manager.MainResourceMap.GetSubtree(this.LocalizedFallbackStringResourceMap);
                return map.GetValue(this.LocalizedFallbackStringResourceKey).ValueAsString;
            }
            else if (this.LiteralFallbackString != null)
            {
                return this.LiteralFallbackString;
            }
            else
            {
                return string.Empty;
            }
        }
    }

    /// <inheritdoc/>
    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}
