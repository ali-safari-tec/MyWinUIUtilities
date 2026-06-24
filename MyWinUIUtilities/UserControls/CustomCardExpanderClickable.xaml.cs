using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MyWinUIUtilities.UserControls
{
    public sealed partial class CustomCardExpanderClickable : UserControl
    {
        public CustomCardExpanderClickable()
        {
            InitializeComponent();
        }

        public event RoutedEventHandler Expanded;
        public event RoutedEventHandler Collapsed;

        private static void OnStatusChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
        {
            var control = (CustomCardExpanderClickable)obj;

            if (control.Grid is null) return;

            bool open = (bool)args.NewValue;

            control.Grid.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
            control.ButtonFontIconArrow.Glyph = open ? "\uE70E" : "\uE70D";
            control.Button.CornerRadius = open ? new CornerRadius(4, 4, 0, 0) : new CornerRadius(4);

            if (open) control.Expanded?.Invoke(control, new RoutedEventArgs());
            else control.Collapsed?.Invoke(control, new RoutedEventArgs());
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            IsOpen = !IsOpen;
        }

        private void ExpanderLayout_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            e.Handled = true;
        }

        public static readonly DependencyProperty CardFontFamilyProperty = DependencyProperty.Register(nameof(CardFontFamily), typeof(FontFamily), typeof(CustomCardExpanderClickable), new PropertyMetadata(new FontFamily("Segoe UI")));

        public FontFamily CardFontFamily
        {
            get => (FontFamily)GetValue(CardFontFamilyProperty);
            set => SetValue(CardFontFamilyProperty, value);
        }

        // ---- Text ---- //

        public static readonly DependencyProperty TextProperty = DependencyProperty.Register(nameof(Text), typeof(string), typeof(CustomCardExpanderClickable), new PropertyMetadata(string.Empty));
        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        // ---- Title ---- //

        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(nameof(Title), typeof(string), typeof(CustomCardExpanderClickable), new PropertyMetadata(string.Empty));
        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        // ---- Glyph ---- //

        public static readonly DependencyProperty GlyphProperty = DependencyProperty.Register(nameof(Glyph), typeof(string), typeof(CustomCardExpanderClickable), new PropertyMetadata(null));
        public string Glyph
        {
            get => (string)GetValue(GlyphProperty);
            set => SetValue(GlyphProperty, value);
        }

        // ---- ImageSource ---- //

        public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register(nameof(ImageSource), typeof(ImageSource), typeof(CustomCardExpanderClickable), new PropertyMetadata(null));
        public ImageSource ImageSource
        {
            get => (ImageSource)GetValue(ImageSourceProperty);
            set => SetValue(ImageSourceProperty, value);
        }

        // ---- ExpanderGridMinHeight ---- //

        public static readonly DependencyProperty GridMinHeightProperty = DependencyProperty.Register(nameof(GridMinHeight), typeof(double), typeof(CustomCardExpanderClickable), new PropertyMetadata(66));
        public double GridMinHeight
        {
            get => (double)GetValue(GridMinHeightProperty);
            set => SetValue(GridMinHeightProperty, value);
        }

        // ---- ExpanderGridMaxHeight ---- //

        public static readonly DependencyProperty GridMaxHeightProperty = DependencyProperty.Register(nameof(GridMaxHeight), typeof(double), typeof(CustomCardExpanderClickable), new PropertyMetadata(500));
        public double GridMaxHeight
        {
            get => (double)GetValue(GridMaxHeightProperty);
            set => SetValue(GridMaxHeightProperty, value);
        }

        // ---- OptionContent ---- //

        public static readonly DependencyProperty OptionContentProperty = DependencyProperty.Register(nameof(OptionContent), typeof(UIElement), typeof(CustomCardExpanderClickable), new PropertyMetadata(null));
        public UIElement OptionContent
        {
            get => (UIElement)GetValue(OptionContentProperty);
            set => SetValue(OptionContentProperty, value);
        }

        public static readonly DependencyProperty GridOptionContentProperty = DependencyProperty.Register(nameof(GridOptionContent), typeof(UIElement), typeof(CustomCardExpanderClickable), new PropertyMetadata(null));
        public UIElement GridOptionContent
        {
            get => (UIElement)GetValue(GridOptionContentProperty);
            set => SetValue(GridOptionContentProperty, value);
        }

        // ---- IsOpen ---- //

        public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(nameof(IsOpen), typeof(bool), typeof(CustomCardExpanderClickable), new PropertyMetadata(false, OnStatusChanged));
        public bool IsOpen
        {
            get => (bool)GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, value);
        }
    }
}
