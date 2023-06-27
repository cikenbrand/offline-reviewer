using SIROffline.Views;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace SIROffline
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            MFormatsSDKLic.IntializeProtection();

            DateTime expiryDate = new DateTime(2024, 12, 31);

            if (DateTime.Today >= expiryDate)
            {
                MessageBox.Show("The application has expired.", "Application expired", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                Environment.Exit(0);
            }

            var window = new MainWindow();
            window.Show();
        }
    }
}
