using System.Globalization;
using System.Windows.Data;

namespace SecondWPFProject.Converters
{
    public class PriceToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is decimal price)
            {
                if (price >= 1)
                {
                    return price.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
                }
                else
                {
                    return "$" + price.ToString("0.00########", CultureInfo.GetCultureInfo("en-US"));
                }
            }
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
