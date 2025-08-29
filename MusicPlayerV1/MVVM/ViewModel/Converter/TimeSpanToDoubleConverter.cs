using System;
using System.Globalization;
using System.Windows.Data;

namespace MusicPlayerV1.MVVM.ViewModel.Converter
{
    public class TimeSpanToDoubleConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values[0] is not TimeSpan time || values[1] is not TimeSpan duration)
                return null;

            return (time.TotalMilliseconds * 100) / (double)duration.TotalMilliseconds;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            if (value is not double time || parameter is not TimeSpan duration)
                return new object[] { null, null };

            return new object[] { TimeSpan.FromMilliseconds(time * duration.TotalMilliseconds / 100), Binding.DoNothing };
        }
    }
}
