using SIROffline.Interfaces;
using SIROffline.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace SIROffline.Converters
{
    public class FileTypeToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is FileType fileType)
            {
                switch (fileType)
                {
                    case FileType.Folder:
                        return @"pack://application:,,,/Resources/Folder.png";
                    case FileType.Csv:
                        return @"pack://application:,,,/Resources/Data.png";
                    case FileType.Video:
                        return @"pack://application:,,,/Resources/Video.png";
                }
            }

            return Binding.DoNothing;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

}
