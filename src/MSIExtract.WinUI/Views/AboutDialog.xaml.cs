// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Diagnostics;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace MSIExtract.Views;

/// <summary>
/// The application's About dialog.
/// </summary>
public sealed partial class AboutDialog : ContentDialog
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AboutDialog"/> class.
    /// </summary>
    public AboutDialog()
    {
        this.InitializeComponent();
    }

    private void ContentDialog_Opened(ContentDialog sender, ContentDialogOpenedEventArgs args)
    {
        string versionString = ThisAssembly.AssemblyVersion;

        if (versionString.EndsWith(".0.0", StringComparison.InvariantCulture))
        {
            versionString = versionString.Substring(0, versionString.Length - 4);
        }
        else if (versionString.EndsWith(".0", StringComparison.InvariantCulture))
        {
            versionString = versionString.Substring(0, versionString.Length - 2);
        }

        this.VersionTextBlock.Text = ThisAssembly.AssemblyTitle + " " + versionString;
        this.BuildTextBlock.Text = ThisAssembly.AssemblyInformationalVersion;
    }

    private void ShowGitHubHyperlinkButton_Click(object sender, RoutedEventArgs e)
    {
        ProcessStartInfo startInfo = new ProcessStartInfo("https://github.com/wjk/MSIExtractApp");
        startInfo.UseShellExecute = true;
        Process.Start(startInfo)?.Dispose();
    }

    private void ThirdPartyNoticesHyperlinkButton_Click(object sender, RoutedEventArgs e)
    {
        ProcessStartInfo startInfo = new ProcessStartInfo("https://github.com/wjk/MSIExtractApp/blob/main/legal/ThirdPartyNotices.md");
        startInfo.UseShellExecute = true;
        Process.Start(startInfo)?.Dispose();
    }
}
