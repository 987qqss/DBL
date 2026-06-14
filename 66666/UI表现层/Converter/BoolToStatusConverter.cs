using System;
using System.Globalization;
using System.Windows.Data;

namespace 储能集装箱电池仓数据监测系统.Converter
{
    public class BoolToStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
                return boolValue ? "打开" : "关闭";
            return "关闭";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string str)
                return str == "打开";
            return false;
        }
    }
}