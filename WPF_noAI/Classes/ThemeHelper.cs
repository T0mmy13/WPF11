using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WPF_noAI.Classes
{
    static class ThemeHelper
    {
        private static readonly string[] _themePath = {
        "styles/DefaultColors.xaml",
            "styles/DarkTheme.xaml"
    };

        public static string Current
        {
            get => Properties.Settings.Default.ThemePath == ""
                ? _themePath[0]
                : Properties.Settings.Default.ThemePath;
            set
            {
                Properties.Settings.Default.ThemePath = value;
                Properties.Settings.Default.Save();
            }
        }

        public static void Apply(string themePath)
        {
            var newTheme = new ResourceDictionary
            {
                Source = new Uri(themePath, UriKind.RelativeOrAbsolute)
            };

            // Находим текущую цветовую тему среди MergedDictionaries
            var app = Application.Current;
            var colorDict = app.Resources.MergedDictionaries
                .FirstOrDefault(d => d.Source?.OriginalString.Contains("DefaultColors.xaml") == true
                                  || d.Source?.OriginalString.Contains("DarkTheme.xaml") == true);

            if (colorDict != null)
            {
                int index = app.Resources.MergedDictionaries.IndexOf(colorDict);
                app.Resources.MergedDictionaries[index] = newTheme;
            }
            else
            {
                app.Resources.MergedDictionaries.Add(newTheme);
            }

            Current = themePath;
        }

        public static void ApplySaved()
        {
            var theme = Current;
            Apply(theme);
        }

        public static void Toggle()
        {
            var newTheme = Current == _themePath[0]
                ? _themePath[1]
                : _themePath[0];
            Apply(newTheme);
        }
    }
}