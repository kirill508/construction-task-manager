using System;
using System.Globalization;
using System.Windows.Data;
using StroyPlan.Core.Models;

namespace StroyPlan.WPF.Converters
{
    public class StageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is BuildStage stage)
            {
                return stage switch
                {
                    BuildStage.Preparation => "Подготовка",
                    BuildStage.Foundation => "Фундамент",
                    BuildStage.Walls => "Стены",
                    BuildStage.Roof => "Кровля",
                    BuildStage.Finishing => "Отделка",
                    BuildStage.Engineering => "Инженерия",
                    _ => "Неизвестно"
                };
            }
            return value?.ToString() ?? string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}