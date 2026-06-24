using System;
using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using MyWinUIUtilities.Navigation;

namespace MyWinUIUtilities.UserControls
{
    public sealed partial class CustomBreadcrumb : UserControl
    {

        public static readonly DependencyProperty ItemsProperty = DependencyProperty.Register(nameof(Items), typeof(ObservableCollection<BreadcrumbItem>), typeof(CustomBreadcrumb), new PropertyMetadata(null));

        public ObservableCollection<BreadcrumbItem> Items
        {
            get => (ObservableCollection<BreadcrumbItem>)GetValue(ItemsProperty);
            set => SetValue(ItemsProperty, value);
        }

        public static readonly DependencyProperty ItemFontFamilyProperty = DependencyProperty.Register(nameof(ItemFontFamily), typeof(FontFamily), typeof(CustomBreadcrumb), new PropertyMetadata(new FontFamily("Segoe UI")));

        public FontFamily ItemFontFamily
        {
            get => (FontFamily)GetValue(ItemFontFamilyProperty);
            set => SetValue(ItemFontFamilyProperty, value);
        }

        public event EventHandler<BreadcrumbItem> ItemClicked;

        public CustomBreadcrumb()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is BreadcrumbItem item)
            {
                ItemClicked?.Invoke(this, item);
            }
        }
    }
}
