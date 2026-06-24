using System;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace MyWinUIUtilities.UserControls
{
    public sealed partial class CustomCardExpanderUnClickable : UserControl
    {
        public CustomCardExpanderUnClickable()
        {
            InitializeComponent();
        }

        public event RoutedEventHandler Expanded;
        public event RoutedEventHandler Collapsed;

        private static void OnStatusChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
        {
            var control = (CustomCardExpanderUnClickable)obj;

            if (control.Grid_2 is null) return;

            bool open = (bool)args.NewValue;

            control.Grid_2.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
            control.Grid_1.CornerRadius = open ? new CornerRadius(4, 4, 0, 0) : new CornerRadius(4);

            if (open) control.Expanded?.Invoke(control, new RoutedEventArgs());
            else control.Collapsed?.Invoke(control, new RoutedEventArgs());
        }

        public static readonly DependencyProperty IsEnableProperty = DependencyProperty.Register(nameof(IsEnable), typeof(bool), typeof(CustomCardExpanderUnClickable), new PropertyMetadata(true, IsGridEnable));

        public bool IsEnable
        {
            get => (bool)GetValue(IsEnableProperty);
            set => SetValue(IsEnableProperty, value);
        }

        public static readonly DependencyProperty IsGridTransparentProperty = DependencyProperty.Register(nameof(IsGridTransparent), typeof(bool), typeof(CustomCardExpanderUnClickable), new PropertyMetadata(false, IsGridTransparentEnable));

        private static void IsGridTransparentEnable(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CustomCardExpanderUnClickable)d;

            if (control.IsGridTransparent)
            {
                control.Grid_2.Background = new SolidColorBrush(Colors.Transparent);
            }
        }

        public bool IsGridTransparent
        {
            get => (bool)GetValue(IsGridTransparentProperty);
            set => SetValue(IsGridTransparentProperty, value);
        }

        private static void IsGridEnable(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CustomCardExpanderUnClickable)d;

            var check = control.IsEnable;

            control.Grid_1.Opacity = check ? 1 : 0.85;
            control.ButtonTitle.Opacity = check ? 1 : 0.5;
            control.ButtonText.Opacity = check ? 1 : 0.5;
            control.ButtonImageIcon.Opacity = check ? 1 : 0.5;
            control.ButtonFontIcon.Opacity = check ? 1 : 0.5;
        }

        public static readonly DependencyProperty CardFontFamilyProperty = DependencyProperty.Register(nameof(CardFontFamily), typeof(FontFamily), typeof(CustomCardExpanderUnClickable), new PropertyMetadata(new FontFamily("Segoe UI")));

        public FontFamily CardFontFamily
        {
            get => (FontFamily)GetValue(CardFontFamilyProperty);
            set => SetValue(CardFontFamilyProperty, value);
        }

        // ---- Text ---- //

        public static readonly DependencyProperty TextProperty = DependencyProperty.Register(nameof(Text), typeof(string), typeof(CustomCardExpanderUnClickable), new PropertyMetadata(string.Empty));
        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        // ---- Title ---- //

        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(nameof(Title), typeof(string), typeof(CustomCardExpanderUnClickable), new PropertyMetadata(string.Empty));
        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        // ---- Glyph ---- //

        public static readonly DependencyProperty GlyphProperty = DependencyProperty.Register(nameof(Glyph), typeof(string), typeof(CustomCardExpanderUnClickable), new PropertyMetadata(null));
        public string Glyph
        {
            get => (string)GetValue(GlyphProperty);
            set => SetValue(GlyphProperty, value);
        }

        // ---- ImageSource ---- //

        public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register(nameof(ImageSource), typeof(ImageSource), typeof(CustomCardExpanderUnClickable), new PropertyMetadata(null));
        public ImageSource ImageSource
        {
            get => (ImageSource)GetValue(ImageSourceProperty);
            set => SetValue(ImageSourceProperty, value);
        }

        // ---- ExpanderGridMinHeight ---- //

        public static readonly DependencyProperty GridMinHeightProperty = DependencyProperty.Register(nameof(GridMinHeight), typeof(double), typeof(CustomCardExpanderUnClickable), new PropertyMetadata(66));
        public double GridMinHeight
        {
            get => (double)GetValue(GridMinHeightProperty);
            set => SetValue(GridMinHeightProperty, value);
        }

        // ---- ExpanderGridMaxHeight ---- //

        public static readonly DependencyProperty GridMaxHeightProperty = DependencyProperty.Register(nameof(GridMaxHeight), typeof(double), typeof(CustomCardExpanderUnClickable), new PropertyMetadata(500));
        public double GridMaxHeight
        {
            get => (double)GetValue(GridMaxHeightProperty);
            set => SetValue(GridMaxHeightProperty, value);
        }

        // ---- OptionContent ---- //

        public static readonly DependencyProperty OptionContentProperty = DependencyProperty.Register(nameof(OptionContent), typeof(UIElement), typeof(CustomCardExpanderUnClickable), new PropertyMetadata(null));
        public UIElement OptionContent
        {
            get => (UIElement)GetValue(OptionContentProperty);
            set => SetValue(OptionContentProperty, value);
        }

        public static readonly DependencyProperty GridOptionContentProperty = DependencyProperty.Register(nameof(GridOptionContent), typeof(UIElement), typeof(CustomCardExpanderUnClickable), new PropertyMetadata(null));
        public UIElement GridOptionContent
        {
            get => (UIElement)GetValue(GridOptionContentProperty);
            set => SetValue(GridOptionContentProperty, value);
        }

        // ---- IsOpen ---- //

        public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(nameof(IsOpen), typeof(bool), typeof(CustomCardExpanderUnClickable), new PropertyMetadata(false, OnStatusChanged));
        public bool IsOpen
        {
            get => (bool)GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, value);
        }
    }
}
