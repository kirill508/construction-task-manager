using System;
using System.Globalization;
using System.Windows.Data;
using StroyPlan.Core.Models;

namespace StroyPlan.WPF.Converters
{
    public class PriorityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Priority p)
            {
                return p switch
                {
                    Priority.High => "Высокий",
                    Priority.Medium => "Средний",
                    Priority.Low => "Низкий",
                    _ => "Неизвестно"
                };
            }
            return value?.ToString() ?? string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}