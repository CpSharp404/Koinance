using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SecondWPFProject.Converters
{
    public class PercentToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is decimal percent)
            {
                if (percent >= 0)
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#26A69A"));
                }
                else
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF5350"));
                }
            }
            return Brushes.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
