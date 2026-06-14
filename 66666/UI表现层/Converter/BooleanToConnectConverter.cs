using System;
using System.Globalization;
using System.Windows.Media;
using System.Windows.Data;

namespace 储能集装箱电池仓数据监测系统.Converter
{
    public class BooleanToConnectConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool state)
            {
                return state ? Brushes.LimeGreen : Brushes.Red;
            }

            return Brushes.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}