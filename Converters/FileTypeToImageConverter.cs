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
                        return @"C:\Users\SIR-MOBILE-03\source\repos\SIROffline\Resources\Folder.png";
                    case FileType.Csv:
                        return @"C:\Users\SIR-MOBILE-03\source\repos\SIROffline\Resources\Data.png";
                    case FileType.Video:
                        return @"C:\Users\SIR-MOBILE-03\source\repos\SIROffline\Resources\Video.png";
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
