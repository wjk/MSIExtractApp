// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;

using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.ApplicationModel.Resources;

namespace MSIExtract.ProgressDialogs;

/// <summary>
/// Provides the user interface for a <see cref="ProgressDialog"/>.
/// </summary>
internal sealed partial class ProgressDialogUI : ContentDialog
{
    private enum State
    {
        Running,
        Completed,
        Cancelled,
        Failed,
    }

    private bool cancellationRequested = false;
    private State currentState = State.Running;
    private CancellationTokenSource? tokenSource;
    private BackgroundTaskCallback taskCallback;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProgressDialogUI"/> class.
    /// </summary>
    /// <param name="callback">
    /// The background task delegate to invoke.
    /// </param>
    public ProgressDialogUI(BackgroundTaskCallback callback)
    {
        this.InitializeComponent();
        this.taskCallback = callback;
    }

    /// <summary>
    /// Gets or sets the value of <see cref="ProgressDialog.Title"/>.
    /// </summary>
    public string? RunningTitle { get; set; } = null;

    /// <summary>
    /// Gets or sets the value of <see cref="ProgressDialog.CompletedTitle"/>.
    /// </summary>
    public string? CompletedTitle { get; set; } = null;

    /// <summary>
    /// Gets or sets the value of <see cref="ProgressDialog.CancelledTitle"/>.
    /// </summary>
    public string? CancelledTitle { get; set; } = null;

    /// <summary>
    /// Gets or sets the value of <see cref="ProgressDialog.FailedTitle"/>.
    /// </summary>
    public string? FailedTitle { get; set; } = null;

    private void SetState(State state)
    {
        ResourceManager manager = new ResourceManager();
        ResourceMap map = manager.MainResourceMap.GetSubtree("MSIExtract.WinUI.ProgressDialog/Strings");

        switch (state)
        {
            case State.Running:
                this.Title = this.RunningTitle ?? map.GetValue("DefaultRunningTitle").ValueAsString;
                this.CloseButtonText = map.GetValue("CancelButtonText").ValueAsString;
                this.DefaultButton = ContentDialogButton.None;
                break;

            case State.Completed:
                this.progressBar.Value = this.progressBar.Maximum;
                this.statusText.Text = string.Empty;
                this.Title = this.CompletedTitle ?? map.GetValue("DefaultCompletedTitle").ValueAsString;
                this.CloseButtonText = map.GetValue("OKButtonText").ValueAsString;
                this.DefaultButton = ContentDialogButton.Close;
                break;

            case State.Cancelled:
                this.progressBar.Visibility = Microsoft.UI.Xaml.Visibility.Collapsed;
                this.statusText.Text = string.Empty;
                this.Title = this.CancelledTitle ?? map.GetValue("DefaultCancelledTitle").ValueAsString;
                this.CloseButtonText = map.GetValue("OKButtonText").ValueAsString;
                this.DefaultButton = ContentDialogButton.Close;
                break;

            case State.Failed:
                this.progressBar.Visibility = Microsoft.UI.Xaml.Visibility.Collapsed;
                this.Title = this.FailedTitle ?? map.GetValue("DefaultFailedTitle").ValueAsString;
                this.CloseButtonText = map.GetValue("CloseButtonText").ValueAsString;
                this.DefaultButton = ContentDialogButton.Close;
                break;
        }

        this.currentState = state;
    }

    private void ContentDialog_CloseButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
        if (this.currentState == State.Running)
        {
            if (this.tokenSource != null)
            {
                ResourceManager manager = new ResourceManager();
                ResourceMap map = manager.MainResourceMap.GetSubtree("MSIExtract.WinUI.ProgressDialog/Strings");

                this.progressBar.Visibility = Microsoft.UI.Xaml.Visibility.Collapsed;
                this.statusText.Text = string.Empty;
                this.Title = map.GetValue("CancellingMessage").ValueAsString;

                this.cancellationRequested = true;
                this.tokenSource.Cancel();
                args.Cancel = true;
            }
        }
    }

    private void ContentDialog_Opened(ContentDialog sender, ContentDialogOpenedEventArgs args)
    {
        void ReportProgress(int currentProgress, int maximumProgress, string? statusText)
        {
            this.DispatcherQueue.TryEnqueue(() =>
            {
                this.progressBar.Maximum = maximumProgress;
                this.progressBar.Value = currentProgress;
                this.statusText.Text = statusText;
            });
        }

        void TaskMain()
        {
            try
            {
                this.taskCallback(ReportProgress, this.tokenSource.Token);

                this.DispatcherQueue.TryEnqueue(() =>
                {
                    this.SetState(this.cancellationRequested ? State.Cancelled : State.Completed);
                });
            }
            catch (OperationCanceledException)
            {
                this.DispatcherQueue.TryEnqueue(() =>
                {
                    this.SetState(State.Cancelled);
                });
            }
            catch (Exception ex)
            {
                this.DispatcherQueue.TryEnqueue(() =>
                {
                    ResourceManager manager = new ResourceManager();
                    ResourceMap map = manager.MainResourceMap.GetSubtree("MSIExtract.WinUI.ProgressDialog/Strings");
                    string message;

                    if (ex is COMException)
                    {
                        string format = map.GetValue("ComErrorDescription").ValueAsString;
                        message = string.Format(format, ex.GetType().Name, ex.Message, ex.HResult.ToString("X8"));
                    }
                    else
                    {
                        string format = map.GetValue("ErrorDescription").ValueAsString;
                        message = string.Format(format, ex.GetType().Name, ex.Message);
                    }

                    this.statusText.Text = message;
                    this.SetState(State.Failed);
                });
            }
        }

        this.tokenSource = new CancellationTokenSource();
        this.SetState(State.Running);

        Thread thread = new Thread(TaskMain);
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
    }
}
