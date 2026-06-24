using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.UI.Xaml.Media;

namespace MyWinUIUtilities.Tools
{
    public enum FontLanguage
    {
        Persian,
        English
    }

    // for bigger project or senario we have many fonts we should get property from user in constructor and set them like this

    // public sealed class AppFont(string fontName, FontFamily fontFamily, FontLanguage language)
    // {
    //     public string Name { get; } = fontName;
    //     public FontFamily FontFamily { get; } = fontFamily;
    //     public FontLanguage Language { get; } = language;
    // }

    // but in this situation we have only 10 language and i rather set manualy.

    public sealed class AppFont() 
    {
        public string Name { get; set; }
        public FontFamily FontFamily { get; set; }
        public FontLanguage Language { get; set; }

        public static List<AppFont> AllFonts { get; } =
        [
            new AppFont
            {
                Name = "وزیر",
                FontFamily = new FontFamily("ms-appx:///Assets/Fonts/Vazirmatn-FD-Regular.ttf#Vazirmatn FD"),
                Language = FontLanguage.Persian
            },

            new AppFont
            {
                Name = "ساحل",
                FontFamily = new FontFamily("ms-appx:///Assets/Fonts/Sahel-FD.ttf#Sahel"),
                Language = FontLanguage.Persian
            },

            new AppFont
            {
                Name = "صمیم",
                FontFamily = new FontFamily("ms-appx:///Assets/Fonts/Samim-FD.ttf#Samim FD"),
                Language = FontLanguage.Persian
            },

            new AppFont
            {
                Name = "شبنم",
                FontFamily = new FontFamily("ms-appx:///Assets/Fonts/Shabnam-FD.ttf#Shabnam FD"),
                Language = FontLanguage.Persian
            },

            new AppFont
            {
                Name = "استعداد",
                FontFamily = new FontFamily("ms-appx:///Assets/Fonts/Estedad-FD-Regular.ttf#Estedad-FD Regular"),
                Language = FontLanguage.Persian
            },

            new AppFont
            {
                Name = "Segoe UI",
                FontFamily = new FontFamily("Segoe UI"),
                Language = FontLanguage.English
            },

            new AppFont
            {
                Name = "Inter",
                FontFamily = new FontFamily("ms-appx:///Assets/Fonts/INTER-REGULAR-SLNT=0.TTF#Inter"),
                Language = FontLanguage.English
            },

            new AppFont
            {
                Name = "IBM Plex Sans",
                FontFamily = new FontFamily("ms-appx:///Assets/Fonts/IBMPLEXSANS-REGULAR.TTF#IBM Plex Sans"),
                Language = FontLanguage.English
            },

            new AppFont
            {
                Name = "Noto Sans",
                FontFamily = new FontFamily("ms-appx:///Assets/Fonts/NOTOSANS-REGULAR.TTF#Noto Sans"),
                Language = FontLanguage.English
            },

            new AppFont
            {
                Name = "Manrope",
                FontFamily = new FontFamily("ms-appx:///Assets/Fonts/MANROPE-REGULAR.TTF#Manrope"),
                Language = FontLanguage.English
            },
        ];
    }



    public partial class FontManager : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private double _fontScale = 1.0;
        private FontFamily _currentFont;

        private static FontManager _instance;
        public static FontManager Instance => _instance ??= new FontManager();

        public FontManager()
        {
            _instance = this;
        }

        public double FontScale
        {
            get => _fontScale;
            set
            {
                if (_fontScale != value)
                {
                    _fontScale = value;
                    OnPropertyChanged();
                }
            }
        }

        public FontFamily CurrentFont
        {
            get => _currentFont;
            set
            {
                if (_currentFont != value)
                {
                    _currentFont = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CurrentFontFamily));
                }
            }
        }

        public FontFamily CurrentFontFamily => CurrentFont ?? new FontFamily("Segoe UI");


        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
