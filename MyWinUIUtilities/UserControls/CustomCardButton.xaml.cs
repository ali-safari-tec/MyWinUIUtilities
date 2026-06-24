using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace MyWinUIUtilities.UserControls
{
    public enum IconsSize
    {
        Small,     // 16x16
        Standard,  // 24x24
        Big        // 32x32
    }

    public sealed partial class CustomCardButton : UserControl
    {
        public CustomCardButton()
        {
            InitializeComponent();
        }

        public event RoutedEventHandler Click;
        private void LayoutButton_Click(object sender, RoutedEventArgs e)
        {
            Click?.Invoke(this, e);
        }

        private static void IsTransParentCheck(DependencyObject obj, DependencyPropertyChangedEventArgs args)
        {
            var control = (CustomCardButton)obj;

            if (control.IsTransParent)
            {
                control.LayoutButton.Background = new SolidColorBrush(Colors.Transparent);
                control.LayoutButton.BorderBrush = new SolidColorBrush(Colors.Transparent);
            }

        }

        private static void OnSizeChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
        {
            var control = (CustomCardButton)obj;
            var size = (IconsSize)args.NewValue;
            double width, height, fontSize;

            switch (size)
            {
                case IconsSize.Small:
                    width = 16;
                    height = 16;
                    fontSize = 16;
                    break;
                case IconsSize.Standard:
                    width = 24;
                    height = 24;
                    fontSize = 20;
                    break;
                case IconsSize.Big:
                    width = 32;
                    height = 32;
                    fontSize = 28;
                    break;
                default:
                    width = 24;
                    height = 24;
                    fontSize = 20;
                    break;
            }

            if (control.ImageIcon != null)
            {
                control.ImageIcon.Width = width;
                control.ImageIcon.Height = height;
            }

            if (control.FontIcon != null)
            {
                control.FontIcon.FontSize = fontSize;
            }
        }


        public static readonly DependencyProperty CardFontFamilyProperty = DependencyProperty.Register(nameof(CardFontFamily), typeof(FontFamily), typeof(CustomCardButton), new PropertyMetadata(new FontFamily("Segoe UI")));

        public FontFamily CardFontFamily
        {
            get => (FontFamily)GetValue(CardFontFamilyProperty);
            set => SetValue(CardFontFamilyProperty, value);
        }

        // ---- Text ---- //

        public static readonly DependencyProperty TextProperty = DependencyProperty.Register(nameof(Text), typeof(string), typeof(CustomCardButton), new PropertyMetadata(string.Empty));

        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        // ---- Title ---- //

        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(nameof(Title), typeof(string), typeof(CustomCardButton), new PropertyMetadata(string.Empty));

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        // ---- Start Glyph ---- //

        public static readonly DependencyProperty StartGlyphProperty = DependencyProperty.Register(nameof(StartGlyph), typeof(string), typeof(CustomCardButton), new PropertyMetadata(null));

        public string StartGlyph
        {
            get => (string)GetValue(StartGlyphProperty);
            set => SetValue(StartGlyphProperty, value);
        }

        // ---- End Glyph ---- //

        public static readonly DependencyProperty EndGlyphProperty = DependencyProperty.Register(nameof(EndGlyph), typeof(string), typeof(CustomCardButton), new PropertyMetadata(null));

        public string EndGlyph
        {
            get => (string)GetValue(EndGlyphProperty);
            set => SetValue(EndGlyphProperty, value);
        }

        // ---- ImageSource ---- //

        public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register(nameof(ImageSource), typeof(ImageSource), typeof(CustomCardButton), new PropertyMetadata(null));

        public ImageSource ImageSource
        {
            get => (ImageSource)GetValue(ImageSourceProperty);
            set => SetValue(ImageSourceProperty, value);
        }

        // ---- IconSize ---- //

        public static readonly DependencyProperty IconSizeProperty = DependencyProperty.Register(nameof(IconSize), typeof(IconsSize), typeof(CustomCardButton), new PropertyMetadata(IconsSize.Standard, OnSizeChanged));

        public IconsSize IconSize
        {
            get => (IconsSize)GetValue(IconSizeProperty);
            set => SetValue(IconSizeProperty, value);
        }

        // ---- IsTransParen ---- //

        public static readonly DependencyProperty IsTransParentProperty = DependencyProperty.Register(nameof(IsTransParent), typeof(bool), typeof(CustomCardButton), new PropertyMetadata(false, IsTransParentCheck));

        public bool IsTransParent
        {
            get => (bool)GetValue(IsTransParentProperty);
            set => SetValue(IsTransParentProperty, value);
        }

        // ---- OptionContent ---- //

        public static readonly DependencyProperty OptionContentProperty = DependencyProperty.Register(nameof(OptionContent), typeof(UIElement), typeof(CustomCardButton), new PropertyMetadata(null));

        public UIElement OptionContent
        {
            get => (UIElement)GetValue(OptionContentProperty);
            set => SetValue(OptionContentProperty, value);
        }
    }
}
