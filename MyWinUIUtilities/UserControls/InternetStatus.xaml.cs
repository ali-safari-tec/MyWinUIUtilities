using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using MyWinUIUtilities.Application.Settings;
using MyWinUIUtilities.Connection;

namespace MyWinUIUtilities.UserControls
{
    public sealed partial class InternetStatus : UserControl
    {
        public NetworkStatusViewModel ViewModel { get; }

        public InternetStatus()
        {
            ViewModel = new NetworkStatusViewModel(DispatcherQueue.GetForCurrentThread());

            InitializeComponent();
            this.DataContext = ViewModel;

            Condition();

            Unloaded += (_, __) => ViewModel.Dispose();
        }

        private void Condition()
        {
            var lang = LocalSettingsStorage.Load<string>("AppLanguage");

            if (lang == "en")
            {
                fa.Visibility = Visibility.Collapsed;
                en.Visibility = Visibility.Visible;
            }

            if (lang == "fa")
            {
                fa.Visibility = Visibility.Visible;
                en.Visibility = Visibility.Collapsed;
            }
        }

        public static readonly DependencyProperty NewFontFamilyProperty = DependencyProperty.Register(nameof(NewFontFamily), typeof(FontFamily), typeof(InternetStatus), new PropertyMetadata(new FontFamily("Segoe UI")));

        public FontFamily NewFontFamily
        {
            get => (FontFamily)GetValue(NewFontFamilyProperty);
            set => SetValue(NewFontFamilyProperty, value);
        }
    }
}
