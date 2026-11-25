// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.ComponentModel;

using MRULib;
using MRULib.MRU.Interfaces;
using MRULib.MRU.Models.Persist;
using MSIExtract.Msi;
using MSIExtract.Views;

namespace MSIExtract
{
    /// <summary>
    /// Provides the model backing the <see cref="Views.MainWindow"/>.
    /// </summary>
    public sealed class AppModel : INotifyPropertyChanged
    {
        private MsiFile[] fileList = Array.Empty<MsiFile>();
        private readonly List<MsiFile> filteredFileList = new();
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

            string persistPath = Path.Combine(dirPath, "mru.dat");
            try
            {
                this.MRUModel = MRUEntrySerializer.Load(persistPath);
            }
            catch (FileNotFoundException)
            {
                this.MRUModel = MRU_Service.Create_List();
            }
        }

        /// <summary>
        /// Raised when a property on this class is changed.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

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
                this.msiPath = value;

                if (this.msiPath != null)
                {
                    MsiDataContainer container;

                    try
                    {
                        container = MsiDataContainer.CreateFromPath(new LessIO.Path(this.msiPath));
                    }
                    catch
                    {
                        // MainWindow.ShowInvalidFileErrorCommand.Execute(value, null);
                        return;
                    }

                    this.fileList = container.Files;
                    this.RefilterFileList();
                    this.Tables = new ObservableCollection<TableWithData>(container.Tables);

                    this.MRUModel.UpdateEntry(this.msiPath);
                    this.SaveMRU();
                }
                else
                {
                    this.fileList = Array.Empty<MsiFile>();
                    this.Tables = new ObservableCollection<TableWithData>();
                }

                this.OnPropertyChanged(nameof(this.MsiPath));
                this.OnPropertyChanged(nameof(this.IsMsiLoaded));
                this.OnPropertyChanged(nameof(this.Files));
                this.OnPropertyChanged(nameof(this.Tables));
                this.OnPropertyChanged(nameof(this.MRUModel));
                this.OnPropertyChanged(nameof(this.SortedMRUEntries));
            }
        }

        /// <summary>
        /// Gets a value indicating whether there is an MSI file loaded.
        /// </summary>
        public bool IsMsiLoaded { get => !string.IsNullOrEmpty(this.msiPath); }

        /// <summary>
        /// Gets a collection of the files installed by the MSI.
        /// </summary>
        public MsiFile[] Files { get => this.fileList; }

        /// <summary>
        /// Gets a collection of the files installed by the MSI, filtered by the
        /// value of the <see cref="FilterText"/> property.
        /// </summary>
        public MsiFile[] FilteredFiles => this.filteredFileList.ToArray();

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
        public IMRUListViewModel MRUModel { get; }

        /// <summary>
        /// Gets an array of the paths in the <see cref="MRUModel"/>, sorted by their last access time.
        /// </summary>
        public string[] SortedMRUEntries
        {
            get
            {
                IMRUEntryViewModel[] paths = this.MRUModel.Entries.Values.ToArray();
                paths.Sort((lhs, rhs) => lhs.LastUpdate.CompareTo(rhs.LastUpdate));
                return paths.Select(value => value.File.Path).ToArray();
            }
        }

        /// <summary>
        /// Removes all entries from the <see cref="MRUModel"/>.
        /// </summary>
        public void ClearMRU()
        {
            this.MRUModel.Clear();
            this.SaveMRU();

            this.OnPropertyChanged(nameof(this.MRUModel));
            this.OnPropertyChanged(nameof(this.SortedMRUEntries));
        }

        /// <summary>
        /// Removes an <see cref="IMRUEntryViewModel"/> from the <see cref="MRUModel"/>.
        /// </summary>
        /// <param name="entry">
        /// The <see cref="IMRUEntryViewModel"/> to remove.
        /// </param>
        public void RemoveMRUItem(IMRUEntryViewModel entry)
        {
            this.MRUModel.RemoveEntry(entry);
            this.SaveMRU();

            this.OnPropertyChanged(nameof(this.MRUModel));
            this.OnPropertyChanged(nameof(this.SortedMRUEntries));
        }

        private void SaveMRU()
        {
            string dirPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MSI Viewer");
            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }

            string persistPath = Path.Combine(dirPath, "mru.dat");
            MRUEntrySerializer.Save(persistPath, this.MRUModel);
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
                this.filteredFileList.AddRange(this.fileList);
                return;
            }

            foreach (MsiFile file in this.fileList)
            {
                bool filenameMatch = file.LongFileName.Contains(this.FilterText, StringComparison.OrdinalIgnoreCase);
                bool directoryMatch = file.Directory.FullPath.Contains(this.FilterText, StringComparison.OrdinalIgnoreCase);

                if (filenameMatch || directoryMatch)
                {
                    this.filteredFileList.Append(file);
                }
            }
        }
    }
}
