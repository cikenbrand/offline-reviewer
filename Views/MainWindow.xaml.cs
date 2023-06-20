using MFORMATSLib;
using SIROffline.ViewModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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

        private void ProcessFrames()
        {
            MFFactory frameFactory = new MFFactory();
            string pathToLocalFile = @"C:\Users\SIR-MOBILE-03\source\repos\SIROffline\Resources\Background.png";

            MFFrame frameToOverlay;
            MFFrame[] frame = new MFFrame[4];

            MF_RECT[] overlayRect = new MF_RECT[4];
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
                            ((IMFSource)mfReader[i]).SourceFrameGet(-1, out frame[i], videoParams);
                            frameToOverlay.MFOverlayRect(frame[i], null, ref overlayRect[i], eMFOverlayFlags.eMFOF_Crop, overlayTransparency, "", "");
                        }
                    }
                    //((IMFSource)mfReader[0]).SourceFrameGet(-1, out frame[0], "");
                    //((IMFSource)mfReader[1]).SourceFrameGet(-1, out frame[1], "");
                    //((IMFSource)mfReader[2]).SourceFrameGet(-1, out frame[2], "");
                    //((IMFSource)mfReader[3]).SourceFrameGet(-1, out frame[3], "");

                    // video frame
                    //frameToOverlay.MFOverlayRect(frame[0], null, ref overlayRect[0], eMFOverlayFlags.eMFOF_Crop, overlayTransparency, "", "");
                    //frameToOverlay.MFOverlayRect(frame[1], null, ref overlayRect[1], eMFOverlayFlags.eMFOF_Crop, overlayTransparency, "", "");
                    //frameToOverlay.MFOverlayRect(frame[2], null, ref overlayRect[2], eMFOverlayFlags.eMFOF_Crop, overlayTransparency, "", "");
                    //frameToOverlay.MFOverlayRect(frame[3], null, ref overlayRect[3], eMFOverlayFlags.eMFOF_Crop, overlayTransparency, "", "");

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
                if(viewModel.SelectedVideos.Any() && viewModel.EventLogCsv != null && viewModel.DataLogCsv != null)
                {
                    mfPreview.PreviewEnable("", 0, 1);

                    tb.Text = "STOP\nREVIEW";
                    isStartReview = true;

                    for(int i = 0; i < viewModel.SelectedVideos.Count; i++) 
                    {
                        if (viewModel.SelectedVideos[i] != null)
                        {
                            mfReader[i].ReaderOpen(viewModel.SelectedVideos[i].Path, "");
                        }
                    }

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
                tb.Text = "START\nREVIEW";
                isStartReview = false;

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
    }
}
