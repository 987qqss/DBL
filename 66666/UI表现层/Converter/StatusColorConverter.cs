using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace 储能集装箱电池仓数据监测系统.Converter
{
    /// <summary>
    /// 状态颜色转换器
    /// 将状态颜色字符串（如 "Green", "Red", "Yellow", "Blue", "Gray"）转换为Brush对象
    /// </summary>
    public class StatusColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string colorName = value as string;
            
            switch (colorName)
            {
                case "Green":
                    return new SolidColorBrush(Color.FromRgb(34, 197, 94));
                case "Red":
                    return new SolidColorBrush(Color.FromRgb(239, 68, 68));
                case "Yellow":
                    return new SolidColorBrush(Color.FromRgb(234, 179, 8));
                case "Blue":
                    return new SolidColorBrush(Color.FromRgb(59, 130, 246));
                case "Gray":
                    return new SolidColorBrush(Color.FromRgb(107, 114, 128));
                default:
                    return new SolidColorBrush(Color.FromRgb(107, 114, 128));
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}