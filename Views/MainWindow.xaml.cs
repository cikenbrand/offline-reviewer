using CsvHelper;
using MFORMATSLib;
using Microsoft.Win32;
using SIROffline.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Xml;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace SIROffline.Views
{
    /// <summary>
    /// Interaction logic for MainWIndow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MainWindowViewModel viewModel;

        private bool isStartReview;

        private MFReaderClass[] mfReader = new MFReaderClass[4];
        private MFPreviewClass mfPreview;

        private Thread thread;
        public MainWindow()
        {
            InitializeComponent();
            InitializeViewModel();

            for(int i = 0; i < mfReader.Length; i++)
            {
                mfReader[i] = new MFReaderClass();
            }
            mfPreview = new MFPreviewClass();

            //mfReader[0].ReaderOpen(@"C:\Users\SIR-MOBILE-03\Desktop\Rahman.m4v", "");
            //mfReader[1].ReaderOpen(@"C:\Users\SIR-MOBILE-03\Desktop\Rahman.m4v", "");
            //mfReader[2].ReaderOpen(@"C:\Users\SIR-MOBILE-03\Desktop\Rahman.m4v", "");
            //mfReader[3].ReaderOpen(@"C:\Users\SIR-MOBILE-03\Desktop\Rahman.m4v", "");

            mfPreview.PreviewWindowSet("", VideoPanel.Handle.ToInt32());
            //mfPreview.PreviewEnable("", 0, 1);

            thread = new Thread(ProcessFrames);
            thread.Start();
        }

        private string videoParams = "";
        private double dblPos = -1;

        MF_RECT[] overlayRect = new MF_RECT[4];

        MFFrame frameToOverlay;
        MFFrame[] frame = new MFFrame[4];
        private void ProcessFrames()
        {
            MFFactory frameFactory = new MFFactory();
            string pathToLocalFile = @"C:\Users\sirri\source\repos\OfflineReviewer\Resources\Background.png";


            overlayRect[0].dblHeight = 324;
            overlayRect[0].dblWidth = 576;
            overlayRect[0].dblPosX = 0;
            overlayRect[0].dblPosY = 0;

            overlayRect[1].dblHeight = 324;
            overlayRect[1].dblWidth = 576;
            overlayRect[1].dblPosX = 576;
            overlayRect[1].dblPosY = 0;

            overlayRect[2].dblHeight = 324;
            overlayRect[2].dblWidth = 576;
            overlayRect[2].dblPosX = 0;
            overlayRect[2].dblPosY = 324;

            overlayRect[3].dblHeight = 324;
            overlayRect[3].dblWidth = 576;
            overlayRect[3].dblPosX = 576;
            overlayRect[3].dblPosY = 324;

            double overlayTransparency = 1;

            M_AV_PROPS bgFrameProps;
            int audSamples;

            while (true)
            {
                if (isStartReview)
                {
                    frameFactory.MFFrameCreateFromFile(pathToLocalFile, out frameToOverlay, "");

                    frameToOverlay.MFAVPropsGet(out bgFrameProps, out audSamples);

                    for(int i = 0; i < viewModel.SelectedVideos.Count; i++)
                    {
                        if (viewModel.SelectedVideos[i] != null)
                        {
                            ((IMFSource)mfReader[i]).SourceFrameGetByTime(dblPos, -1, out frame[i], videoParams);
                            frameToOverlay.MFOverlayRect(frame[i], null, ref overlayRect[i], eMFOverlayFlags.eMFOF_Crop, overlayTransparency, "", "");
                        }
                    }

                    string durationAnc;
                    frame[0].MFStrGet("duration", out durationAnc);
                    viewModel.AncDuration = durationAnc;

                    for (int i = 0; i < frame.Length; i++)
                    {
                        if (frame[i] != null)
                        {
                            // Take snapshot
                            if (!String.IsNullOrEmpty(snapshots[i]))
                            {
                                frame[i].MFVideoSaveToFile(snapshots[i]);
                                snapshots[i] = String.Empty;
                            }
                        }
                    }

                    int targetIndex = viewModel.EventLogs.ToList().FindIndex(log => log.Duration.ToString(@"hh\:mm\:ss") == durationAnc);

                    // If there was a previously highlighted log, clear its IsCurrentDuration flag
                    if (viewModel.PreviouslyHighlightedIndex >= 0)
                    {
                        viewModel.EventLogs[viewModel.PreviouslyHighlightedIndex].IsCurrentDuration = false;
                        viewModel.PreviouslyHighlightedIndex = -1; // Reset the index as no log is highlighted now
                    }

                    if (targetIndex >= 0) // We found a match
                    {
                        viewModel.EventLogs[targetIndex].IsCurrentDuration = true;
                        viewModel.PreviouslyHighlightedIndex = targetIndex;
                    }


                    // send current duration to ui (anc)
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        CurrentDurationText.Content = durationAnc;
                    });

                    // actual current video duration (use first frame only as the ref)
                    M_TIME mTime;
                    frame[0].MFTimeGet(out mTime);
                    double vidPos = (double)mTime.rtStartTime / 10000000;
                    viewModel.CurrentVidDuration = vidPos;

                    // send to receiver
                    ((IMFReceiver)mfPreview).ReceiverFramePut(frameToOverlay, -1, "");

                    foreach (var f in frame)
                    {
                        if (f != null)
                        {
                            Marshal.ReleaseComObject(f);
                        }
                    }

                    if (frameToOverlay != null)
                    {
                        Marshal.ReleaseComObject(frameToOverlay);
                    }
                }
            }
        }

        private void InitializeViewModel()
        {
            DataContext = new MainWindowViewModel();
            viewModel = DataContext as MainWindowViewModel;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
        }

        private void WindowBtns_Click(object sender, RoutedEventArgs e)
        {
            switch (((Button)sender).Tag)
            {
                case "MinimizeWindowBtn":
                    WindowState = WindowState.Minimized;
                    break;
                case "CloseWindowBtn":
                    thread.Abort();
                    Application.Current.Shutdown();
                    break;
            }
        }

        private void TriggerReviewBtn_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            TextBlock tb = (TextBlock)btn.Template.FindName("ButtonText", btn);

            if (tb.Text.Contains("START"))
            {
                if(viewModel.SelectedVideos.Count > 0)
                {
                    if (viewModel.SelectedVideos[0]?.Name.StartsWith("Channel 1") == true &&
                    (viewModel.SelectedVideos.Count < 2 || viewModel.SelectedVideos[1]?.Name.StartsWith("Channel 2") == true) &&
                    (viewModel.SelectedVideos.Count < 3 || viewModel.SelectedVideos[2]?.Name.StartsWith("Channel 3") == true) &&
                    (viewModel.SelectedVideos.Count < 4 || viewModel.SelectedVideos[3]?.Name.StartsWith("Channel 4") == true))
                    {
                        if (viewModel.SelectedVideos.Any() && viewModel.EventLogCsv != null && viewModel.DataLogCsv != null)
                        {
                            mfPreview.PreviewEnable("", 1, 1);

                            tb.Text = "STOP\nREVIEW";
                            isStartReview = true;
                            EventLogDataGrid.IsReadOnly = false;

                            for (int i = 0; i < viewModel.SelectedVideos.Count; i++)
                            {
                                if (viewModel.SelectedVideos[i] != null)
                                {
                                    mfReader[i].ReaderOpen(viewModel.SelectedVideos[i].Path, "");
                                }
                            }

                            // Total duration of the playback vid
                            double duration;
                            mfReader[0].ReaderDurationGet(out duration);
                            TimeSpan time = TimeSpan.FromSeconds(duration);
                            //string durationString = time.ToString(@"hh\:mm\:ss");
                            //TotalDurationText.Content = durationString;

                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                TimeBarSlider.Maximum = duration;
                            });

                            DisabledLeftBorder.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            var errorDialogWindow = new ErrorDialogWindow();
                            errorDialogWindow.ErrorMessageTB.Text = "Please ensure a video, event log, and data log\r\nhave been added.";
                            System.Media.SystemSounds.Exclamation.Play();
                            errorDialogWindow.ShowDialog();
                        }
                    }
                    else
                    {
                        // Show error message
                        var errorDialogWindow = new ErrorDialogWindow();
                        errorDialogWindow.ErrorMessageTB.Text = "Please ensure that the videos has been added to its\r\nrespective channel.";
                        errorDialogWindow.ShowDialog();
                        return;
                    }
                }
                else
                {
                    // Show error message
                    var errorDialogWindow = new ErrorDialogWindow();
                    errorDialogWindow.ErrorMessageTB.Text = "No video found.";
                    errorDialogWindow.ShowDialog();
                    return;
                }
                
            }
            else
            {
                tb.Text = "START\nREVIEW";
                isStartReview = false;
                EventLogDataGrid.IsReadOnly = true;

                mfPreview.PreviewEnable("", 0, 0);

                DisabledLeftBorder.Visibility = Visibility.Collapsed;
            }
        }

        private void VideoControlsBtn_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            TextBlock tb = (TextBlock)btn.Template.FindName("ButtonText", btn);

            if (tb.Text.Contains("PAUSE"))
            {
                if (isStartReview)
                {
                    tb.Text = "RESUME\nVIDEO";
                    videoParams = "pause=true";
                }
            }
            else
            {
                if (isStartReview)
                {
                    tb.Text = "PAUSE\nVIDEO";
                    videoParams = "";
                }
            }
        }

        private void FileList_MouseEnter(object sender, MouseEventArgs e)
        {
            var obj = sender as StackPanel;

            switch(obj.Tag)
            {
                case "VideoList":
                    ImportedVideoList.Visibility = Visibility.Visible;
                    break;
                case "EventLog":
                    ImportedEventLog.Visibility = Visibility.Visible;
                    break;
                case "DataLog":
                    ImportedDataLog.Visibility = Visibility.Visible;
                    break;
            }
        }

        private void FileList_MouseLeave(object sender, MouseEventArgs e)
        {
            var obj = sender as StackPanel;

            switch (obj.Tag)
            {
                case "VideoList":
                    ImportedVideoList.Visibility = Visibility.Collapsed;
                    break;
                case "EventLog":
                    ImportedEventLog.Visibility = Visibility.Collapsed;
                    break;
                case "DataLog":
                    ImportedDataLog.Visibility = Visibility.Collapsed;
                    break;
            }
        }

        private void ChangeChannelButton_Click(object sender, RoutedEventArgs e)
        {
            var clickedButton = (Button)sender;
            var clickedTag = clickedButton.Tag.ToString();

            var blueBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A71A1"));
            var blackBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#272727"));

            var allChannelBtn = (Button)this.FindName("AllChannel");
            var allChannelBorder = (Border)allChannelBtn.Template.FindName("Border", allChannelBtn);

            var channel1Btn = (Button)this.FindName("Channel1");
            var channel1Border = (Border)channel1Btn.Template.FindName("Border", channel1Btn);

            var channel2Btn = (Button)this.FindName("Channel2");
            var channel2Border = (Border)channel2Btn.Template.FindName("Border", channel2Btn);

            var channel3Btn = (Button)this.FindName("Channel3");
            var channel3Border = (Border)channel3Btn.Template.FindName("Border", channel3Btn);

            var channel4Btn = (Button)this.FindName("Channel4");
            var channel4Border = (Border)channel4Btn.Template.FindName("Border", channel4Btn);

            if (clickedTag == "AllChannel")
            {
                allChannelBorder.Background = blueBrush;
                channel1Border.Background = blackBrush;
                channel2Border.Background = blackBrush;
                channel3Border.Background = blackBrush;
                channel4Border.Background = blackBrush;

                overlayRect[0].dblHeight = 324;
                overlayRect[0].dblWidth = 576;
                overlayRect[0].dblPosX = 0;
                overlayRect[0].dblPosY = 0;

                overlayRect[1].dblHeight = 324;
                overlayRect[1].dblWidth = 576;
                overlayRect[1].dblPosX = 576;
                overlayRect[1].dblPosY = 0;

                overlayRect[2].dblHeight = 324;
                overlayRect[2].dblWidth = 576;
                overlayRect[2].dblPosX = 0;
                overlayRect[2].dblPosY = 324;

                overlayRect[3].dblHeight = 324;
                overlayRect[3].dblWidth = 576;
                overlayRect[3].dblPosX = 576;
                overlayRect[3].dblPosY = 324;
            }
            else if (clickedTag == "Channel1" && viewModel.SelectedVideos.Count >= 1)
            {
                allChannelBorder.Background = blackBrush;
                channel1Border.Background = blueBrush;
                channel2Border.Background = blackBrush;
                channel3Border.Background = blackBrush;
                channel4Border.Background = blackBrush;

                overlayRect[0].dblHeight = 648;
                overlayRect[0].dblWidth = 1152;
                overlayRect[0].dblPosX = 0;
                overlayRect[0].dblPosY = 0;

                overlayRect[1].dblPosX = -5000;
                overlayRect[2].dblPosX = -5000;
                overlayRect[3].dblPosX = -5000;
            }
            else if (clickedTag == "Channel2" && viewModel.SelectedVideos.Count >= 2)
            {
                allChannelBorder.Background = blackBrush;
                channel1Border.Background = blackBrush;
                channel2Border.Background = blueBrush;
                channel3Border.Background = blackBrush;
                channel4Border.Background = blackBrush;

                overlayRect[1].dblHeight = 648;
                overlayRect[1].dblWidth = 1152;
                overlayRect[1].dblPosX = 0;
                overlayRect[1].dblPosY = 0;

                overlayRect[0].dblPosX = -5000;
                overlayRect[2].dblPosX = -5000;
                overlayRect[3].dblPosX = -5000;
            }
            else if (clickedTag == "Channel3" && viewModel.SelectedVideos.Count >= 3)
            {
                allChannelBorder.Background = blackBrush;
                channel1Border.Background = blackBrush;
                channel2Border.Background = blackBrush;
                channel3Border.Background = blueBrush;
                channel4Border.Background = blackBrush;

                overlayRect[2].dblHeight = 648;
                overlayRect[2].dblWidth = 1152;
                overlayRect[2].dblPosX = 0;
                overlayRect[2].dblPosY = 0;

                overlayRect[0].dblPosX = -5000;
                overlayRect[1].dblPosX = -5000;
                overlayRect[3].dblPosX = -5000;
            }
            else if (clickedTag == "Channel4" && viewModel.SelectedVideos.Count >= 4)
            {
                allChannelBorder.Background = blackBrush;
                channel1Border.Background = blackBrush;
                channel2Border.Background = blackBrush;
                channel3Border.Background = blackBrush;
                channel4Border.Background = blueBrush;

                overlayRect[3].dblHeight = 648;
                overlayRect[3].dblWidth = 1152;
                overlayRect[3].dblPosX = 0;
                overlayRect[3].dblPosY = 0;

                overlayRect[0].dblPosX = -5000;
                overlayRect[1].dblPosX = -5000;
                overlayRect[2].dblPosX = -5000;
            }
        }

        private void Thumb_DragCompleted(object sender, System.Windows.Controls.Primitives.DragCompletedEventArgs e)
        {
            dblPos = -1;
        }

        private void Thumb_DragDelta(object sender, System.Windows.Controls.Primitives.DragDeltaEventArgs e)
        {
            dblPos = TimeBarSlider.Value;
        }

        private void AudioThumb_DragDelta(object sender, System.Windows.Controls.Primitives.DragDeltaEventArgs e)
        {
            double audioPos = (double)AudioSlider.Value / AudioSlider.Maximum;

            if(mfPreview != null)
            mfPreview.PreviewAudioVolumeSet("", -1, -60 * (1 - audioPos));
        }

        private string[] snapshots = new string[4]; 
        private void SnapshotButton_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PNG Image|*.png";
            saveFileDialog.Title = "Save an Image File";

            string[] fileName = new string[4];

            if (saveFileDialog.ShowDialog() == true)
            {
                for(int i = 0; i < frame.Length; i++)
                {
                    if (frame[i] != null)
                    {
                        string directory = System.IO.Path.GetDirectoryName(saveFileDialog.FileName);
                        string filename = System.IO.Path.GetFileNameWithoutExtension(saveFileDialog.FileName);
                        string newFileName = $"Channel {i + 1}-{filename}.png";

                        snapshots[i] = System.IO.Path.Combine(directory, newFileName);
                    }
                }
            }
        }

        private void SaveEventLogButton_Click(object sender, RoutedEventArgs e)
        {
            var saveFileDialog = new Microsoft.Win32.SaveFileDialog
            {
                DefaultExt = ".csv",
                Filter = "CSV Files (*.csv)|*.csv"
            };

            var result = saveFileDialog.ShowDialog();

            if (result == true)
            {
                using (var writer = new StreamWriter(saveFileDialog.FileName))
                using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                {
                    csv.WriteRecords(viewModel.EventLogs);
                }
            }
        }

        private void EventLogDataGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName == "IsCurrentDuration")
            {
                e.Cancel = true;
            }
        }

        private void DataGridRow_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Prevent the event from bubbling up and triggering the selection to change.
            e.Handled = true;

            // Cast the sender as a DataGridRow
            var row = sender as DataGridRow;

            // If the row is not null, select it and show the context menu.
            if (row != null)
            {
                row.IsSelected = true;
                ContextMenu cm = this.FindResource("EventLogContextMenu") as ContextMenu;
                if (cm != null)
                {
                    cm.PlacementTarget = row;
                    cm.IsOpen = true;
                }
            }
        }

        private void DeleteRowMenuItem_Click(object sender, RoutedEventArgs e)
        {
            var selectedEvL = EventLogDataGrid.SelectedItem as SIROffline.Models.EventLog;

            viewModel.EventLogs.Remove(selectedEvL);

            // Sort the collection by duration.
            var sortedEventLogs = new ObservableCollection<SIROffline.Models.EventLog>(viewModel.EventLogs.OrderBy(el => el.Duration));
            viewModel.EventLogs = sortedEventLogs;

            // Reset the No property.
            for (int i = 0; i < viewModel.EventLogs.Count; i++)
            {
                viewModel.EventLogs[i].No = i + 1; // Assigning a 1-based index for No
            }
        }
    }
}
