using System;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MyWinUIUtilities.UserControls
{
    public sealed partial class CustomCardGrid : UserControl
    {
        public CustomCardGrid()
        {
            InitializeComponent();
        }
        private static void IsTransParentCheck(DependencyObject obj, DependencyPropertyChangedEventArgs args)
        {
            var control = (CustomCardGrid)obj;

            if (control.IsTransParent)
            {
                control.LayoutGrid.Background = new SolidColorBrush(Colors.Transparent);
                control.LayoutGrid.BorderBrush = new SolidColorBrush(Colors.Transparent);
            }

        }

        private static void IsIconExistCheck(DependencyObject obj, DependencyPropertyChangedEventArgs args)
        {
            var control = (CustomCardGrid)obj;

            bool isIconExist = control.IsIconExist;

            control.ImageIcon.Visibility = isIconExist ? Visibility.Visible : Visibility.Collapsed;
            control.FontIcon.Visibility = isIconExist ? Visibility.Visible : Visibility.Collapsed;
            control.txtTitle.Margin = isIconExist ? new Thickness(15, 0, 15, 0) : new Thickness(5, 0, 5, 0);
            control.txtText.Margin = isIconExist ? new Thickness(15, 0, 15, 0) : new Thickness(5, 0, 5, 0);

        }

        private static void OnSizeChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
        {
            var control = (CustomCardGrid)obj;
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

        public static readonly DependencyProperty IsEnableProperty = DependencyProperty.Register(nameof(IsEnable), typeof(bool), typeof(CustomCardGrid), new PropertyMetadata(true, IsGridEnable));

        public bool IsEnable
        {
            get => (bool)GetValue(IsEnableProperty);
            set => SetValue(IsEnableProperty, value);
        }

        public static readonly DependencyProperty CornerSharpProperty = DependencyProperty.Register(nameof(CornerSharp), typeof(CornerRadius), typeof(CustomCardGrid), new PropertyMetadata(new CornerRadius(4)));

        public CornerRadius CornerSharp
        {
            get => (CornerRadius)GetValue(CornerSharpProperty);
            set => SetValue(CornerSharpProperty, value);
        }

        public static readonly DependencyProperty IsBorderTransparentProperty = DependencyProperty.Register(nameof(IsBorderTransparent), typeof(bool), typeof(CustomCardGrid), new PropertyMetadata(false, IsBorderTransparentEnable));

        private static void IsBorderTransparentEnable(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CustomCardGrid)d;
            var check = control.IsBorderTransparent;

            control.LayoutGrid.BorderThickness = check ? new Thickness(0) : new Thickness(1);
        }

        public bool IsBorderTransparent
        {
            get => (bool)GetValue(IsBorderTransparentProperty);
            set => SetValue(IsBorderTransparentProperty, value);
        }

        private static void IsGridEnable(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CustomCardGrid)d;

            var check = control.IsEnable;

            control.LayoutGrid.Opacity = check ? 1 : 0.85;
            control.ImageIcon.Opacity = check ? 1 : 0.5;
            control.FontIcon.Opacity = check ? 1 : 0.5;
            control.txtTitle.Opacity = check ? 1 : 0.5;
            control.txtText.Opacity = check ? 1 : 0.5;
        }

        public static readonly DependencyProperty CardFontFamilyProperty = DependencyProperty.Register(nameof(CardFontFamily), typeof(FontFamily), typeof(CustomCardGrid), new PropertyMetadata(new FontFamily("Segoe UI")));

        public FontFamily CardFontFamily
        {
            get => (FontFamily)GetValue(CardFontFamilyProperty);
            set => SetValue(CardFontFamilyProperty, value);
        }

        // ---- Text ---- //

        public static readonly DependencyProperty TextProperty = DependencyProperty.Register(nameof(Text), typeof(string), typeof(CustomCardGrid), new PropertyMetadata(string.Empty));

        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        // ---- Title ---- //

        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(nameof(Title), typeof(string), typeof(CustomCardGrid), new PropertyMetadata(string.Empty));

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        // ---- Glyph ---- //

        public static readonly DependencyProperty GlyphProperty = DependencyProperty.Register(nameof(Glyph), typeof(string), typeof(CustomCardGrid), new PropertyMetadata(null));

        public string Glyph
        {
            get => (string)GetValue(GlyphProperty);
            set => SetValue(GlyphProperty, value);
        }

        // ---- ImageSource ---- //

        public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register(nameof(ImageSource), typeof(ImageSource), typeof(CustomCardGrid), new PropertyMetadata(null));

        public ImageSource ImageSource
        {
            get => (ImageSource)GetValue(ImageSourceProperty);
            set => SetValue(ImageSourceProperty, value);
        }

        // ---- IconSize ---- //

        public static readonly DependencyProperty IconSizeProperty = DependencyProperty.Register(nameof(IconSize), typeof(IconsSize), typeof(CustomCardGrid), new PropertyMetadata(IconsSize.Standard, OnSizeChanged));

        public IconsSize IconSize
        {
            get => (IconsSize)GetValue(IconSizeProperty);
            set => SetValue(IconSizeProperty, value);
        }

        // ---- IsTransParen ---- //

        public static readonly DependencyProperty IsTransParentProperty = DependencyProperty.Register(nameof(IsTransParent), typeof(bool), typeof(CustomCardGrid), new PropertyMetadata(false, IsTransParentCheck));

        public bool IsTransParent
        {
            get => (bool)GetValue(IsTransParentProperty);
            set => SetValue(IsTransParentProperty, value);
        }

        // ---- IsIconExist ---- //

        public static readonly DependencyProperty IsIconExistProperty = DependencyProperty.Register(nameof(IsIconExist), typeof(bool), typeof(CustomCardGrid), new PropertyMetadata(true, IsIconExistCheck));

        public bool IsIconExist
        {
            get => (bool)GetValue(IsIconExistProperty);
            set => SetValue(IsIconExistProperty, value);
        }

        // ---- OptionContent ---- //

        public static readonly DependencyProperty OptionContentProperty = DependencyProperty.Register(nameof(OptionContent), typeof(UIElement), typeof(CustomCardGrid), new PropertyMetadata(null));

        public UIElement OptionContent
        {
            get => (UIElement)GetValue(OptionContentProperty);
            set => SetValue(OptionContentProperty, value);
        }
    }
}
