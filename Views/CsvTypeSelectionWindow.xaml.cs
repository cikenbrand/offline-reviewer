using SIROffline.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SIROffline.Views
{
    /// <summary>
    /// Interaction logic for CsvTypeSelectionWindow.xaml
    /// </summary>
    public partial class CsvTypeSelectionWindow : Window
    {
        public CsvType SelectedCsvType { get; private set; }

        public CsvTypeSelectionWindow()
        {
            InitializeComponent();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataLogRadio.IsChecked == true)
                SelectedCsvType = CsvType.DataLog;
            else if (EventLogRadio.IsChecked == true)
                SelectedCsvType = CsvType.EventLog;

            DialogResult = true;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
