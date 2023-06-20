using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace SIROffline.Converters
{
    public class MultiplyConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null || values.Length != 3 || !(values[0] is double) || !(values[1] is double) || !(values[2] is double))
            {
                return 0d;
            }

            var trackWidth = (double)values[0];
            var sliderValue = (double)values[1];
            var sliderMaxValue = (double)values[2];

            return (sliderValue / sliderMaxValue) * trackWidth;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

}
