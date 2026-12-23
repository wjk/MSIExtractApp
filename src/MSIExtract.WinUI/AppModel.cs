// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.ComponentModel;

using MSIExtract.Msi;

namespace MSIExtract
{
    /// <summary>
    /// Provides the model backing the <see cref="Views.MainWindow"/>.
    /// </summary>
    public sealed partial class AppModel : INotifyPropertyChanged
    {
        private ObservableCollection<MsiFile> fileList = new();
        private ObservableCollection<MsiFile> filteredFileList = new();
        private string? msiPath;
        private string? filterText;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppModel"/> class.
        /// </summary>
        public AppModel()
        {
            string dirPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MSI Viewer");
            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }

            string persistPath = Path.Combine(dirPath, "MruCache.txt");
            this.MRUModel = MRUList.ReadFromCache(persistPath) ?? new MRUList();
        }

        /// <summary>
        /// Raised when a property on this class is changed.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raised when the MSI file specified cannot be loaded.
        /// </summary>
        public event EventHandler<FileLoadErrorEventArgs>? FileLoadError;

        /// <summary>
        /// Gets or sets the absolute path to the MSI file being read.
        /// </summary>
        [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Catch-all to avoid crashing program")]
        public string? MsiPath
        {
            get
            {
                return this.msiPath;
            }

            set
            {
                string? oldValue = this.MsiPath;
                this.msiPath = value;

                void Load(MsiDataContainer container)
                {
                    this.fileList = new ObservableCollection<MsiFile>(container.Files);
                    this.RefilterFileList();
                    this.Tables = new ObservableCollection<TableWithData>(container.Tables);

                    this.MRUModel.AddFile(this.msiPath!);
                    this.SaveMRU();
                }

                if (this.msiPath != null)
                {
                    MsiDataContainer container;

                    try
                    {
                        container = MsiDataContainer.CreateFromPath(new LessIO.Path(this.msiPath));
                        Load(container);
                    }
                    catch
                    {
                        this.FileLoadError?.Invoke(this, new(this.msiPath));

                        try
                        {
                            if (oldValue != null)
                            {
                                this.msiPath = oldValue;
                                container = MsiDataContainer.CreateFromPath(new LessIO.Path(this.msiPath));
                                Load(container);
                            }
                            else
                            {
                                this.msiPath = null;
                                this.fileList.Clear();
                                this.Tables = new ObservableCollection<TableWithData>();
                            }
                        }
                        catch
                        {
                            // Swallow the error. There's not much we can do if the old file also
                            // won't load, because firing FileLoadError again would cause a crash
                            // due to multiple open ContentDialogs.
                        }
                    }
                }
                else
                {
                    this.fileList.Clear();
                    this.Tables = new ObservableCollection<TableWithData>();
                }

                this.OnPropertyChanged(nameof(this.MsiPath));
                this.OnPropertyChanged(nameof(this.IsMsiLoaded));
                this.OnPropertyChanged(nameof(this.Files));
                this.OnPropertyChanged(nameof(this.FilteredFiles));
                this.OnPropertyChanged(nameof(this.Tables));
                this.OnPropertyChanged(nameof(this.MRUModel));
            }
        }

        /// <summary>
        /// Gets a value indicating whether there is an MSI file loaded.
        /// </summary>
        public bool IsMsiLoaded { get => !string.IsNullOrEmpty(this.msiPath); }

        /// <summary>
        /// Gets a collection of the files installed by the MSI.
        /// </summary>
        public ObservableCollection<MsiFile> Files { get => this.fileList; }

        /// <summary>
        /// Gets a collection of the files installed by the MSI, filtered by the
        /// value of the <see cref="FilterText"/> property.
        /// </summary>
        public ObservableCollection<MsiFile> FilteredFiles => this.filteredFileList;

        /// <summary>
        /// Gets or Sets the text that will be used to filter the filelist.
        /// </summary>
        public string FilterText
        {
            get
            {
                return this.filterText ?? string.Empty;
            }

            set
            {
                this.filterText = value;
                this.OnPropertyChanged(nameof(this.FilterText));

                this.RefilterFileList();
                this.OnPropertyChanged(nameof(this.FilteredFiles));
            }
        }

        /// <summary>
        /// Gets a collection of the table names from the MSI.
        /// </summary>
        public ObservableCollection<TableWithData> Tables { get; private set; } = new ObservableCollection<TableWithData>();

        /// <summary>
        /// Gets an <see cref="IMRUListViewModel"/> object that contains the list of recently opened MSI files.
        /// </summary>
        public MRUList MRUModel { get; }

        /// <summary>
        /// Removes all entries from the <see cref="MRUModel"/>.
        /// </summary>
        public void ClearMRU()
        {
            this.MRUModel.Clear();
            this.SaveMRU();

            this.OnPropertyChanged(nameof(this.MRUModel));
        }

        /// <summary>
        /// Removes a path from the <see cref="MRUModel"/>.
        /// </summary>
        /// <param name="path">
        /// The path to remove.
        /// </param>
        public void RemoveMRUItem(string path)
        {
            this.MRUModel.RemoveFile(path);
            this.SaveMRU();

            this.OnPropertyChanged(nameof(this.MRUModel));
        }

        private void SaveMRU()
        {
            string dirPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MSI Viewer");
            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }

            string persistPath = Path.Combine(dirPath, "MruCache.txt");

            try
            {
                this.MRUModel.WriteToCache(persistPath);
            }
            catch
            {
                // Inability to write the MRU list is not a fatal error.
            }
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void RefilterFileList()
        {
            this.filteredFileList.Clear();

            if (string.IsNullOrWhiteSpace(this.FilterText))
            {
                this.filteredFileList = new ObservableCollection<MsiFile>(this.fileList);
                return;
            }

            foreach (MsiFile file in this.fileList)
            {
                bool filenameMatch = file.LongFileName.Contains(this.FilterText, StringComparison.OrdinalIgnoreCase);
                bool directoryMatch = file.Directory.FullPath.Contains(this.FilterText, StringComparison.OrdinalIgnoreCase);

                if (filenameMatch || directoryMatch)
                {
                    this.filteredFileList.Add(file);
                }
            }
        }

        /// <summary>
        /// Provides data for the <see cref="FileLoadError"/> event.
        /// </summary>
        /// <param name="filePath">
        /// The path to the file that could not be loaded.
        /// </param>
        public sealed class FileLoadErrorEventArgs(string filePath) : EventArgs
        {
            /// <summary>
            /// Gets the path to the file that could not be loaded.
            /// </summary>
            public string FilePath => filePath;
        }
    }
}
