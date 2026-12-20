// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.ApplicationModel.Resources;
using Microsoft.Windows.Storage.Pickers;

namespace MSIExtract.Controls;

/// <summary>
/// Displays a control to pick a file.
/// </summary>
[TemplatePart(Name = PART_ChooseButton, Type = typeof(Button))]
[TemplatePart(Name = PART_Icon, Type = typeof(Image))]
[SuppressMessage("StyleCop.CSharp.NamingRules", "SA1310:Field names should not contain underscore", Justification = "PART_ prefix is conventional for specifying names of template parts")]
public sealed partial class FilePicker : Control
{
    private const string PART_ChooseButton = "PART_ChooseButton";
    private const string PART_Icon = "PART_Icon";

    private Button? chooseButton;
    private Image? icon;

    /// <summary>
    /// Provides identity for the <see cref="Header"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty HeaderProperty =
        DependencyProperty.Register(nameof(Header), typeof(string), typeof(FilePicker), new PropertyMetadata(null));

    /// <summary>
    /// Provides identity for the <see cref="FilePath"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty FilePathProperty =
        DependencyProperty.Register(nameof(FilePath), typeof(string), typeof(FilePicker), new PropertyMetadata(null, OnFilePathChanged));

    /// <summary>
    /// Provides identity for the <see cref="OpenDialogFilter"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty OpenDialogFilterProperty =
        DependencyProperty.Register(nameof(OpenDialogFilter), typeof(string), typeof(FilePicker), new PropertyMetadata(null));

    /// <summary>
    /// Provides identity for the <see cref="OpenDialogIdentifier"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty OpenDialogIdentifierProperty =
        DependencyProperty.Register(nameof(OpenDialogIdentifier), typeof(string), typeof(FilePicker), new PropertyMetadata(null));

    /// <summary>
    /// Initializes a new instance of the <see cref="FilePicker"/> class.
    /// </summary>
    public FilePicker()
    {
        this.DefaultStyleKey = typeof(FilePicker);
    }

    /// <summary>
    /// Gets or sets a string displayed next to the selected file path.
    /// </summary>
    public string? Header
    {
        get => (string?)this.GetValue(HeaderProperty);
        set => this.SetValue(HeaderProperty, value);
    }

    /// <summary>
    /// Gets or sets the selected file.
    /// </summary>
    public string? FilePath
    {
        get => (string?)this.GetValue(FilePathProperty);
        set => this.SetValue(FilePathProperty, value);
    }

    /// <summary>
    /// Gets or sets a string describing what kinds of files the picker can open.
    /// </summary>
    /// <value>
    /// This string has the format <c>Text Files|.txt;.md|Executable Files|.exe</c>, where the even-numbered
    /// pipe-separated substrings are the description for the file type, and the odd-numbered pipe-separated
    /// substrings are a list of extensions to enable for the file type, separated with semicolons.
    /// </value>
    public string? OpenDialogFilter
    {
        get => (string?)this.GetValue(OpenDialogFilterProperty);
        set => this.SetValue(OpenDialogFilterProperty, value);
    }

    /// <summary>
    /// Gets or sets a string that is used to save the current location of the open dialog
    /// box displayed by the receiver.
    /// </summary>
    public string? OpenDialogIdentifier
    {
        get => (string?)this.GetValue(OpenDialogIdentifierProperty);
        set => this.SetValue(OpenDialogIdentifierProperty, value);
    }

    /// <inheritdoc/>
    [WinRT.DynamicWindowsRuntimeCast(typeof(Image))]
    [WinRT.DynamicWindowsRuntimeCast(typeof(Button))]
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        this.chooseButton = (Button)this.GetTemplateChild(PART_ChooseButton);
        this.chooseButton.Click += this.ChooseButton_Click;

        this.icon = (Image)this.GetTemplateChild(PART_Icon);
        this.UpdateIcon();

        ResourceManager manager = new ResourceManager();
        this.chooseButton.Content = manager.MainResourceMap.GetSubtree("/UIStrings").GetValue("FilePickerChooseButtonText").ValueAsString;
    }

    private static void OnFilePathChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((FilePicker)d).UpdateIcon();
    }

    private void UpdateIcon()
    {
        if (this.icon != null)
        {
            if (!string.IsNullOrEmpty(this.FilePath))
            {
                int width = (int)Math.Round(this.icon.Width);
                int height = (int)Math.Round(this.icon.Height);
                int size = Math.Min(width, height);

                this.icon.Source = FileIconHelper.GetIconForFile(this.FilePath, size, this.icon.XamlRoot);
                this.icon.Visibility = Visibility.Visible;
            }
            else
            {
                this.icon.Visibility = Visibility.Collapsed;
            }
        }
    }

    private async void ChooseButton_Click(object sender, RoutedEventArgs e)
    {
        await this.ShowOpenFileDialog();
    }

    /// <summary>
    /// Shows an open-file dialog, as if the Choose button was clicked.
    /// </summary>
    /// <returns>
    /// An asynchronous <see cref="Task"/>.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown if the <see cref="OpenDialogFilter"/> is null, empty, or contains an invalid value.
    /// </exception>
    public async Task ShowOpenFileDialog()
    {
        FileOpenPicker picker = new FileOpenPicker(this.XamlRoot.ContentIslandEnvironment.AppWindowId);
        picker.SettingsIdentifier = this.OpenDialogIdentifier;

        if (string.IsNullOrWhiteSpace(this.OpenDialogFilter))
        {
            throw new InvalidOperationException("OpenDialogFilter not set");
        }

        string[] parts = this.OpenDialogFilter.Split('|');
        if (parts.Length % 2 != 0)
        {
            throw new InvalidOperationException("OpenDialogFilter must contain an even number of pipe-separated components");
        }

        for (int i = 0; i < parts.Length; i += 2)
        {
            string name = parts[i];
            string[] extensions = parts[i + 1].Split(';');

            picker.FileTypeChoices.Add(name, extensions);
        }

        PickFileResult? result = await picker.PickSingleFileAsync();
        if (result != null)
        {
            this.FilePath = result.Path;
        }
    }
}
