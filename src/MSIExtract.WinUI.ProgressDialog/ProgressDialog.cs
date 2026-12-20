// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace MSIExtract.ProgressDialogs;

/// <summary>
/// Displays a <see cref="ContentDialog"/> during a long-running operation,
/// which is performed on a background thread.
/// </summary>
public sealed class ProgressDialog
{
    private readonly BackgroundTaskCallback taskCallback;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProgressDialog"/> class.
    /// </summary>
    /// <param name="taskCallback">
    /// The long-running operation to perform. This delegate will be invoked on a background thread.
    /// </param>
    public ProgressDialog(BackgroundTaskCallback taskCallback)
    {
        this.taskCallback = taskCallback;
    }

    /// <summary>
    /// Starts the background operation and displays the <see cref="ContentDialog"/>.
    /// </summary>
    /// <param name="targetRoot">
    /// A <see cref="XamlRoot"/> indicating the window to which the <see cref="ContentDialog"/> will be attached.
    /// </param>
    /// <returns>
    /// An asynchronous <see cref="Task"/>.
    /// </returns>
    public async Task Show(XamlRoot targetRoot)
    {
        ProgressDialogUI dialogUI = new ProgressDialogUI(this.taskCallback);
        dialogUI.RunningTitle = this.Title;
        dialogUI.CompletedTitle = this.CompletedTitle;
        dialogUI.CancelledTitle = this.CancelledTitle;
        dialogUI.FailedTitle = this.FailedTitle;

        dialogUI.XamlRoot = targetRoot;
        await dialogUI.ShowAsync();
    }

    /// <summary>
    /// Gets or sets the title of the <see cref="ContentDialog"/> to be displayed when the
    /// background operation is ongoing.
    /// </summary>
    public string? Title { get; set; } = null;

    /// <summary>
    /// Gets or sets the title of the <see cref="ContentDialog"/> to be displayed when the
    /// background operation is complete.
    /// </summary>
    public string? CompletedTitle { get; set; } = null;

    /// <summary>
    /// Gets or sets the title of the <see cref="ContentDialog"/> to be displayed when the
    /// background operation has thrown an exception.
    /// </summary>
    public string? FailedTitle { get; set; } = null;

    /// <summary>
    /// Gets or sets the title of the <see cref="ContentDialog"/> to be displayed when the
    /// background operation has been cancelled.
    /// </summary>
    /// <remarks>
    /// This is needed because a <see cref="ContentDialog"/> cannot be closed programmatically,
    /// so the user must click the Cancel button themself.
    /// </remarks>
    public string? CancelledTitle { get; set; } = null;
}
