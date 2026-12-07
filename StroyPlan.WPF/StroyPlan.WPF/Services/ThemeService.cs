using System.Windows;
using System.Windows.Media;

namespace StroyPlan.WPF.Services
{
    public class ThemeService
    {
        private bool _isDarkTheme = false;

        public void ToggleTheme()
        {
            _isDarkTheme = !_isDarkTheme;

            // Указываем полный путь к WPF Application, чтобы избежать конфликта
            var app = (System.Windows.Application)System.Windows.Application.Current;

            if (app == null) return;

            if (_isDarkTheme)
            {
                app.Resources["BgColor"] = new SolidColorBrush(Color.FromRgb(30, 30, 30));
                app.Resources["PanelColor"] = new SolidColorBrush(Color.FromRgb(37, 37, 38));
                app.Resources["ColumnColor"] = new SolidColorBrush(Color.FromRgb(45, 45, 48));
                app.Resources["BorderColor"] = new SolidColorBrush(Color.FromRgb(62, 62, 66));
                app.Resources["TextColor"] = new SolidColorBrush(Colors.White);
                app.Resources["TextMuted"] = new SolidColorBrush(Color.FromRgb(170, 170, 170));
                app.Resources["AccentColor"] = new SolidColorBrush(Color.FromRgb(59, 130, 246));
            }
            else
            {
                app.Resources["BgColor"] = new SolidColorBrush(Colors.White);
                app.Resources["PanelColor"] = new SolidColorBrush(Color.FromRgb(247, 248, 250));
                app.Resources["ColumnColor"] = new SolidColorBrush(Color.FromRgb(243, 244, 246));
                app.Resources["BorderColor"] = new SolidColorBrush(Color.FromRgb(229, 231, 235));
                app.Resources["TextColor"] = new SolidColorBrush(Color.FromRgb(30, 30, 30));
                app.Resources["TextMuted"] = new SolidColorBrush(Color.FromRgb(107, 114, 128));
                app.Resources["AccentColor"] = new SolidColorBrush(Color.FromRgb(37, 99, 235));
            }
        }
    }
}