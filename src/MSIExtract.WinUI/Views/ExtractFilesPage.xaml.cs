// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.ApplicationModel.Resources;
using Microsoft.Windows.Storage.Pickers;

using MSIExtract.Msi;
using MSIExtract.ProgressDialogs;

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

    private void TableView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        this.extractButton.IsEnabled = this.tableView.SelectedItems.Count > 0;
    }

    private void ExtractButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        this.DoExtract();
    }

    private void UserControl_KeyDown(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
    {
        if (e.Key == Windows.System.VirtualKey.Enter)
        {
            this.DoExtract();
        }
    }

    private async void DoExtract()
    {
        if (this.tableView.SelectedItems.Count == 0)
        {
            return;
        }

        ResourceManager manager = new ResourceManager();
        ResourceMap map = manager.MainResourceMap.GetSubtree("UIStrings");
        AppModel model = (AppModel)this.DataContext;

        FolderPicker picker = new FolderPicker(this.XamlRoot.ContentIslandEnvironment.AppWindowId);
        picker.SettingsIdentifier = "ChooseExtractDestinationDialog";
        picker.Title = map.GetValue("SelectExtractDestinationDialogTitle").ValueAsString;

        PickFolderResult result = await picker.PickSingleFolderAsync();
        if (result.Path == null)
        {
            return;
        }

        MsiFile[] filesToExtract = new MsiFile[this.tableView.SelectedItems.Count];
        this.tableView.SelectedItems.CopyTo(filesToExtract, 0);

        void ExtractThread(ReportProgressCallback reportProgress, CancellationToken cancellationToken)
        {
            if (model.MsiPath == null)
            {
                throw new InvalidOperationException("MsiPath is not set, we should not have gotten here");
            }

            Wixtracts.ExtractFiles(new LessIO.Path(model.MsiPath), result.Path, filesToExtract, (arg) =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                var progress = (Wixtracts.ExtractionProgress)arg;

                if (progress.Activity == Wixtracts.ExtractionActivity.Initializing)
                {
                    reportProgress(0, filesToExtract.Length, map.GetValue("ExtractMessage_Preparing").ValueAsString);
                }
                else if (progress.Activity == Wixtracts.ExtractionActivity.Uncompressing)
                {
                    reportProgress(0, filesToExtract.Length, map.GetValue("ExtractMessage_Decompressing").ValueAsString);
                }
                else if (progress.Activity == Wixtracts.ExtractionActivity.ExtractingFile)
                {
                    reportProgress(progress.FilesExtractedSoFar, progress.TotalFileCount, progress.CurrentFileName);
                }
                else if (progress.Activity == Wixtracts.ExtractionActivity.Complete)
                {
                    reportProgress(progress.TotalFileCount, progress.TotalFileCount, map.GetValue("ExtractMessage_Finishing").ValueAsString);
                }
                else
                {
                    throw new ArgumentException("Invalid extraction progress activity");
                }
            });
        }

        ProgressDialog progressDialog = new ProgressDialog(ExtractThread);

        if (filesToExtract.Length > 0)
        {
            progressDialog.Title = string.Format(map.GetValue("ExtractDialogTitle_Plural").ValueAsString, filesToExtract.Length);
        }
        else
        {
            progressDialog.Title = map.GetValue("ExtractDialogTitle_Singular").ValueAsString;
        }

        progressDialog.CompletedTitle = map.GetValue("ExtractDialogTitle_Completed").ValueAsString;
        progressDialog.CancelledTitle = map.GetValue("ExtractDialogTitle_Cancelled").ValueAsString;
        progressDialog.FailedTitle = map.GetValue("ExtractDialogTitle_Failed").ValueAsString;
        await progressDialog.Show(this.XamlRoot);
    }
}
