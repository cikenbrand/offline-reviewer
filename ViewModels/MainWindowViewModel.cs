using CsvHelper;
using Prism.Commands;
using Prism.Mvvm;
using SIROffline.Interfaces;
using SIROffline.Models;
using SIROffline.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;

namespace SIROffline.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        public int PreviouslyHighlightedIndex { get; set; } = -1;

        private ObservableCollection<EventLog> _eventLogs = new ObservableCollection<EventLog>();
        public ObservableCollection<EventLog> EventLogs
        {
            get { return _eventLogs; }
            set { SetProperty(ref _eventLogs, value); }
        }

        private ObservableCollection<DataLog> _dataLog = new ObservableCollection<DataLog>();
        public ObservableCollection<DataLog> DataLogs
        {
            get { return _dataLog; }
            set { SetProperty(ref _dataLog, value); }
        }

        private double currentVidDuration;
        public double CurrentVidDuration
        {
            get { return currentVidDuration; }
            set { SetProperty(ref currentVidDuration, value); }
        }

        public string VideoStatusMessage => SelectedVideos.Any() ? "Video has been added" : "No video added";
        public string DataLogStatusMessage => DataLogCsv != null ? "Data log added" : "No data log added";
        public string EventLogStatusMessage => EventLogCsv != null ? "Event log added" : "No event log added";

        private FileModel _dataLogCsv;
        public FileModel DataLogCsv
        {
            get => _dataLogCsv;
            set => SetProperty(ref _dataLogCsv, value);
        }

        private FileModel _eventLogCsv;
        public FileModel EventLogCsv
        {
            get => _eventLogCsv;
            set => SetProperty(ref _eventLogCsv, value);
        }

        public ObservableCollection<FileModel> SelectedVideos { get; } = new ObservableCollection<FileModel>();

        private ObservableCollection<IFileSystemElement> _importedFolders;
        public ObservableCollection<IFileSystemElement> ImportedFolders
        {
            get => _importedFolders;
            set => SetProperty(ref _importedFolders, value);
        }

        public DelegateCommand ImportCommand { get; private set; }
        public DelegateCommand AddEventCommand { get; set; }

        private FolderModel _currentFolder;
        public FolderModel CurrentFolder
        {
            get => _currentFolder;
            set => SetProperty(ref _currentFolder, value);
        }

        private BreadcrumbModel _breadcrumb;
        public BreadcrumbModel Breadcrumb
        {
            get => _breadcrumb;
            set => SetProperty(ref _breadcrumb, value);
        }

        private List<FolderModel> ImportedFoldersCache { get; } = new List<FolderModel>();

        public DelegateCommand<IFileSystemElement> NavigateCommand { get; private set; }
        public DelegateCommand<BreadcrumbItemModel> NavigateToBreadcrumbItemCommand { get; private set; }

        public DelegateCommand DeleteRowCommand { get; set; }

        public string AncDuration { get; set; }


        public MainWindowViewModel()
        {
            ImportedFolders = new ObservableCollection<IFileSystemElement>();
            ImportCommand = new DelegateCommand(ImportFolder);

            Breadcrumb = new BreadcrumbModel();

            NavigateCommand = new DelegateCommand<IFileSystemElement>(Navigate);
            NavigateToBreadcrumbItemCommand = new DelegateCommand<BreadcrumbItemModel>(NavigateToBreadcrumbItem);
            AddEventCommand = new DelegateCommand(AddEvent);
        }

        private void AddEvent()
        {
            if(!String.IsNullOrEmpty(AncDuration))
            {
                // Convert the string to a TimeSpan.
                TimeSpan duration = TimeSpan.ParseExact(AncDuration, @"hh\:mm\:ss", CultureInfo.InvariantCulture);

                // Create a new EventLog with the specified duration.
                EventLog newEvent = new EventLog() { Duration = duration };

                // Find the corresponding DataLog based on the duration.
                DataLog correspondingDataLog = DataLogs.FirstOrDefault(d => d.Duration == duration);
                if (correspondingDataLog != null)
                {
                    // If found, copy the same data to the new event.
                    newEvent.File_Name = correspondingDataLog.File_Name;
                    newEvent.File_Duration = correspondingDataLog.File_Duration;
                    newEvent.Date = correspondingDataLog.Date;
                    newEvent.Time = correspondingDataLog.Time;
                    newEvent.Easting = correspondingDataLog.Easting;
                    newEvent.Northing = correspondingDataLog.Northing;
                    newEvent.Depth = correspondingDataLog.Depth;
                }

                // Add the new event to the collection.
                EventLogs.Add(newEvent);

                // Sort the collection by duration.
                var sortedEventLogs = new ObservableCollection<EventLog>(EventLogs.OrderBy(e => e.Duration));
                EventLogs = sortedEventLogs;

                // Reset the No property.
                for (int i = 0; i < EventLogs.Count; i++)
                {
                    EventLogs[i].No = i + 1; // Assigning a 1-based index for No
                }
            }
        }

        private void ImportFolder()
        {
            using (var dialog = new FolderBrowserDialog())
            {
                DialogResult result = dialog.ShowDialog();

                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
                {
                    FolderModel folder = new FolderModel { Path = dialog.SelectedPath };

                    // Populate newFolder.SubFolders
                    foreach (var directory in Directory.GetDirectories(dialog.SelectedPath))
                    {
                        folder.SubFolders.Add(new FolderModel { Path = directory, Type = FileType.Folder });
                    }

                    // Populate newFolder.Files with video and CSV files
                    foreach (var filePath in Directory.GetFiles(dialog.SelectedPath))
                    {
                        var extension = Path.GetExtension(filePath);
                        if (extension == ".csv")
                        {
                            folder.Files.Add(new FileModel { Path = filePath, Type = FileType.Csv });
                        }

                        if (extension == ".mp4")
                        {
                            folder.Files.Add(new FileModel { Path = filePath, Type = FileType.Video });
                        }
                    }

                    ImportedFolders.Add(folder);

                    if (!Breadcrumb.Items.Any())
                    {
                        Breadcrumb.Items.Add(new BreadcrumbItemModel { DisplayNameOverride = "All" });
                    }

                    ImportedFoldersCache.Add(folder);
                }
            }
        }

        private void NavigateToBreadcrumbItem(BreadcrumbItemModel item)
        {
            if (item.Element is FolderModel folder)
            {
                // Navigate to the folder.
                Navigate(folder);

                // Trim the breadcrumb items.
                var index = Breadcrumb.Items.IndexOf(item);
                Breadcrumb.Items = new ObservableCollection<BreadcrumbItemModel>(Breadcrumb.Items.Take(index + 1));
            }
            else if (item.DisplayName == "All")
            {
                // Clear the current folder and show all imported folders.
                CurrentFolder = null;
                ImportedFolders.Clear();
                foreach (var importedFolder in ImportedFoldersCache)
                {
                    ImportedFolders.Add(importedFolder);
                }

                // Trim the breadcrumb items.
                Breadcrumb.Items = new ObservableCollection<BreadcrumbItemModel>(Breadcrumb.Items.Take(1));
            }
        }

        private string _videoDirectory;

        private void Navigate(IFileSystemElement element)
        {
            if (element is FolderModel folder)
            {
                // Populate the folder if it hasn't been populated yet.
                if (!folder.SubFolders.Any() && !folder.Files.Any())
                {
                    PopulateFolder(folder);
                }

                CurrentFolder = folder;
                ImportedFolders.Clear();

                foreach (var subFolder in folder.SubFolders)
                {
                    ImportedFolders.Add(subFolder);
                }

                foreach (var file in folder.Files)
                {
                    ImportedFolders.Add(file);
                }

                Breadcrumb.Items.Add(new BreadcrumbItemModel { Element = folder });
            }
            else if (element is FileModel file1 && file1.Type == FileType.Video)
            {
                if (!file1.IsSelected && SelectedVideos.Count < 4)
                {
                    // Construct the corresponding anc file path
                    var videoFilePath = file1.Path;
                    var directory = Path.GetDirectoryName(videoFilePath);
                    var videoFileName = Path.GetFileNameWithoutExtension(videoFilePath);
                    var ancFilePath = Path.Combine(directory, videoFileName + ".anc");

                    // Check if the anc file exists
                    if (!File.Exists(ancFilePath))
                    {
                        // .anc file does not exist, show error
                        var errorDialogWindow = new ErrorDialogWindow();
                        errorDialogWindow.ErrorMessageTB.Text = $".anc file for {videoFileName} not found";
                        errorDialogWindow.ShowDialog();
                        return;
                    }

                    // Expected channel based on the number of videos already selected
                    string expectedChannel = $"Channel {SelectedVideos.Count + 1}";

                    if (!videoFileName.StartsWith(expectedChannel))
                    {
                        // Show error message
                        var errorDialogWindow = new ErrorDialogWindow();
                        errorDialogWindow.ErrorMessageTB.Text = $"Video must start with '{expectedChannel}'.";
                        errorDialogWindow.ShowDialog();
                        return;
                    }

                    // If this is the first video file selected, store the directory
                    if (_videoDirectory == null)
                    {
                        _videoDirectory = Path.GetDirectoryName(file1.Path);
                    }
                    // If this is not the first video file selected, ensure it comes from the same directory
                    else if (_videoDirectory != Path.GetDirectoryName(file1.Path))
                    {
                        // Show error message
                        var errorDialogWindow = new ErrorDialogWindow();
                        errorDialogWindow.ErrorMessageTB.Text = "All selected videos must be from the same directory.";
                        System.Media.SystemSounds.Exclamation.Play();
                        errorDialogWindow.ShowDialog();
                        return;
                    }

                    SelectedVideos.Add(file1);
                    file1.IsSelected = true;
                }
                else if (file1.IsSelected)
                {
                    SelectedVideos.Remove(file1);
                    file1.IsSelected = false;

                    // If no more videos are selected, clear the directory
                    if (SelectedVideos.Count == 0)
                    {
                        _videoDirectory = null;
                    }
                }

                RaisePropertyChanged(nameof(VideoStatusMessage));
                RaisePropertyChanged(nameof(SelectedVideos));
                return;
            }
            else if (element is FileModel file && file.Type == FileType.Csv)
            {
                if (file.IsSelected)
                {
                    // File is already selected, deselect and remove from DataLogCsv or EventLogCsv.
                    if (DataLogCsv == file)
                    {
                        DataLogCsv = null;
                        DataLogs.Clear();
                        RaisePropertyChanged(nameof(DataLogStatusMessage));
                    }
                    else if (EventLogCsv == file)
                    {
                        EventLogCsv = null;
                        EventLogs.Clear();
                        RaisePropertyChanged(nameof(EventLogStatusMessage));
                    }
                    file.IsSelected = false;
                }
                else
                {
                    // File is not selected, show CsvTypeSelectionWindow to select type.
                    var window = new CsvTypeSelectionWindow();
                    if (window.ShowDialog() == true)
                    {
                        if (window.SelectedCsvType == CsvType.DataLog)
                        {
                            string[] expectedHeaders = { "DateTime", "Duration", "File_Name", "File_Duration", "Date", "Time", "Easting", "Northing", "Depth" };

                            string firstLine = "";
                            try
                            {
                                firstLine = File.ReadLines(file.Path).FirstOrDefault();  // Read first line from file
                            }
                            catch (Exception ex)
                            {
                                // Show error message
                                var errorDialogWindow = new ErrorDialogWindow();
                                errorDialogWindow.ErrorMessageTB.Text = "Cannot access the file because it is currently being\r\nused by another application.";
                                System.Media.SystemSounds.Exclamation.Play();
                                errorDialogWindow.ShowDialog();
                                return;
                            }

                            if (string.IsNullOrEmpty(firstLine))
                            {
                                // Show error message
                                var errorDialogWindow = new ErrorDialogWindow();
                                errorDialogWindow.ErrorMessageTB.Text = "Invalid Data Log file: File is empty.";
                                System.Media.SystemSounds.Exclamation.Play();
                                errorDialogWindow.ShowDialog();
                                return;
                            }

                            string[] headers = firstLine.Split(',');  // Split into individual headers

                            if (headers.Length != expectedHeaders.Length)
                            {
                                // Show error message
                                var errorDialogWindow = new ErrorDialogWindow();
                                errorDialogWindow.ErrorMessageTB.Text = "Invalid Data Log file: Incorrect number of headers.";
                                System.Media.SystemSounds.Exclamation.Play();
                                errorDialogWindow.ShowDialog();
                                return;
                            }

                            for (int i = 0; i < headers.Length; i++)
                            {
                                if (!string.Equals(headers[i], expectedHeaders[i], StringComparison.OrdinalIgnoreCase))
                                {
                                    // Show error message
                                    var errorDialogWindow = new ErrorDialogWindow();
                                    errorDialogWindow.ErrorMessageTB.Text = $"Invalid Data Log file: Expected header '{expectedHeaders[i]}' but found '{headers[i]}'.";
                                    System.Media.SystemSounds.Exclamation.Play();
                                    errorDialogWindow.ShowDialog();
                                    return;
                                }
                            }

                            // Only select if there is no selected data log csv yet.
                            if (DataLogCsv == null)
                            {
                                DataLogCsv = file;
                                file.IsSelected = true;
                                RaisePropertyChanged(nameof(DataLogStatusMessage));

                                using (var reader = new StreamReader(DataLogCsv.Path))
                                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                                {
                                    var dataLogs = csv.GetRecords<DataLog>().ToList();

                                    DataLogs.Clear();
                                    foreach (var dataLog in dataLogs)
                                    {
                                        DataLogs.Add(dataLog);
                                    }
                                }
                            }
                        }
                        else if (window.SelectedCsvType == CsvType.EventLog)
                        {
                            string[] expectedHeaders = { "No", "Duration", "File_Name", "File_Duration", "Date", "Time", "Easting", "Northing", "Depth", "Length", "Height", "Width", "Event1", "Event2", "Event3", "DeletedAt", "Comment", "Anomaly" };

                            string firstLine = "";
                            try
                            {
                                firstLine = File.ReadLines(file.Path).FirstOrDefault();  // Read first line from file
                            }
                            catch(Exception ex)
                            {
                                // Show error message
                                var errorDialogWindow = new ErrorDialogWindow();
                                errorDialogWindow.ErrorMessageTB.Text = "Cannot access the file because it is currently being\r\nused by another application.";
                                System.Media.SystemSounds.Exclamation.Play();
                                errorDialogWindow.ShowDialog();
                                return;
                            }

                            if (string.IsNullOrEmpty(firstLine))
                            {
                                // Show error message
                                var errorDialogWindow = new ErrorDialogWindow();
                                errorDialogWindow.ErrorMessageTB.Text = "Invalid Event Log file: File is empty.";
                                System.Media.SystemSounds.Exclamation.Play();
                                errorDialogWindow.ShowDialog();
                                return;
                            }

                            string[] headers = firstLine.Split(',');  // Split into individual headers

                            if (headers.Length != expectedHeaders.Length)
                            {
                                // Show error message
                                var errorDialogWindow = new ErrorDialogWindow();
                                errorDialogWindow.ErrorMessageTB.Text = "Invalid Event Log file: Incorrect number of headers.";
                                System.Media.SystemSounds.Exclamation.Play();
                                errorDialogWindow.ShowDialog();
                                return;
                            }

                            for (int i = 0; i < headers.Length; i++)
                            {
                                if (!string.Equals(headers[i], expectedHeaders[i], StringComparison.OrdinalIgnoreCase))
                                {
                                    // Show error message
                                    var errorDialogWindow = new ErrorDialogWindow();
                                    errorDialogWindow.ErrorMessageTB.Text = $"Invalid Event Log file: Expected header '{expectedHeaders[i]}' but found '{headers[i]}'.";
                                    System.Media.SystemSounds.Exclamation.Play();
                                    errorDialogWindow.ShowDialog();
                                    return;
                                }
                            }

                            // Only select if there is no selected event log csv yet.
                            if (EventLogCsv == null)
                            {
                                EventLogCsv = file;
                                file.IsSelected = true;
                                RaisePropertyChanged(nameof(EventLogStatusMessage));

                                using (var reader = new StreamReader(file.Path))
                                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                                {
                                    var eventLogs = csv.GetRecords<EventLog>().ToList();

                                    EventLogs.Clear();
                                    foreach (var eventLog in eventLogs)
                                    {
                                        EventLogs.Add(eventLog);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private void PopulateFolder(FolderModel folder)
        {
            foreach (var directory in Directory.GetDirectories(folder.Path))
            {
                var subFolder = new FolderModel { Path = directory, Type = FileType.Folder };
                folder.SubFolders.Add(subFolder);

                // Recursively populate this subfolder.
                PopulateFolder(subFolder);
            }

            foreach (var filePath in Directory.GetFiles(folder.Path))
            {
                var extension = Path.GetExtension(filePath);
                if (extension == ".csv")
                {
                    folder.Files.Add(new FileModel { Path = filePath, Type = FileType.Csv });
                }

                if (extension == ".mp4")
                {
                    folder.Files.Add(new FileModel { Path = filePath, Type = FileType.Video });
                }
            }
        }
    }
}
