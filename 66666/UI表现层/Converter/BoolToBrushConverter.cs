using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace 储能集装箱电池仓数据监测系统.Converter
{
    public class BoolToBrushConverter : IValueConverter
    {
        // 数据 -> UI
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            //value就是绑定的bool值，根据它的状态返回不同的Brush
            //targetType是目标类型，这里应该是Brush
            if (value is bool state)
            {
                return state ? Brushes.Red : Brushes.LimeGreen;
            }

            return Brushes.Gray;
        }

        // UI -> 数据
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}