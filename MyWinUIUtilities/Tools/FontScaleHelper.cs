using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace MyWinUIUtilities.Tools
{
    public static class FontScaleHelper
    {
        public static readonly DependencyProperty EnableProperty = DependencyProperty.RegisterAttached("Enable", typeof(bool), typeof(FontScaleHelper), new PropertyMetadata(false, OnEnableChanged));

        private static readonly DependencyProperty BaseFontSizeProperty = DependencyProperty.RegisterAttached("BaseFontSize", typeof(double), typeof(FontScaleHelper), new PropertyMetadata(0d));

        public static bool GetEnable(DependencyObject obj)
        {
            return (bool)obj.GetValue(EnableProperty);
        }

        public static void SetEnable(DependencyObject obj, bool value)
        {
            obj.SetValue(EnableProperty, value);
        }

        private static void OnEnableChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Control control && (bool)e.NewValue)
            {
                ApplyScale(control);

                FontManager.Instance.PropertyChanged += (_, args) =>
                {
                    if (args.PropertyName == nameof(FontManager.FontScale))
                    {
                        ApplyScale(control);
                    }
                };
            }

            if (d is TextBlock textBlock && (bool)e.NewValue)
            {
                ApplyScale(textBlock);

                FontManager.Instance.PropertyChanged += (_, args) =>
                {
                    if (args.PropertyName == nameof(FontManager.FontScale))
                    {
                        ApplyScale(textBlock);
                    }
                };
            }

            if (d is FontIcon fontIcon && (bool)e.NewValue)
            {
                ApplyScale(fontIcon);

                FontManager.Instance.PropertyChanged += (_, args) =>
                {
                    if (args.PropertyName == nameof(FontManager.FontScale))
                    {
                        ApplyScale(fontIcon);
                    }
                };
            }
        }

        private static void ApplyScale(Control control)
        {
            double baseSize = (double)control.GetValue(BaseFontSizeProperty);
            if (baseSize == 0.0)
            {
                baseSize = control.FontSize;

                control.SetValue(BaseFontSizeProperty, baseSize);
            }

            control.FontSize = baseSize * FontManager.Instance.FontScale;
        }

        private static void ApplyScale(TextBlock textBlock)
        {
            double baseSize = (double)textBlock.GetValue(BaseFontSizeProperty);

            if (baseSize == 0)
            {
                baseSize = textBlock.FontSize;

                textBlock.SetValue(BaseFontSizeProperty, baseSize);
            }

            textBlock.FontSize = baseSize * FontManager.Instance.FontScale;
        }

        private static void ApplyScale(FontIcon fontIcon)
        {
            double baseSize = (double)fontIcon.GetValue(BaseFontSizeProperty);

            if (baseSize == 0)
            {
                baseSize = fontIcon.FontSize;

                fontIcon.SetValue(BaseFontSizeProperty, baseSize);
            }

            fontIcon.FontSize = baseSize * FontManager.Instance.FontScale;
        }
    }
}
