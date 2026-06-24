using System;
using System.Numerics;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace MyWinUIUtilities.Application
{
    public static class AccentPaletteBuilder
    {
        public static void ApplyAccentPalette(Color baseColor, ResourceDictionary target)
        {
            var palette = GeneratePalette(baseColor);

            var primaryText = GetBestTextColor(baseColor);
            var secondaryText = primaryText == Colors.White
                ? Color.FromArgb(180, 255, 255, 255)
                : Color.FromArgb(180, 0, 0, 0);

            // Base app resources
            UpdateBrush(target, "AppAccent", baseColor);
            UpdateBrush(target, "AppAccentLight1", palette.Light1);
            UpdateBrush(target, "AppAccentLight2", palette.Light2);
            UpdateBrush(target, "AppAccentLight3", palette.Light3);
            UpdateBrush(target, "AppAccentDark1", palette.Dark1);
            UpdateBrush(target, "AppAccentDark2", palette.Dark2);
            UpdateBrush(target, "AppAccentDark3", palette.Dark3);

            UpdateBrush(target, "AppPrimaryText", primaryText);
            UpdateBrush(target, "AppSecondaryText", secondaryText);

            // Also expose raw Color resources where some templates expect color keys
            UpdateColor(target, "SystemAccentColor", baseColor);
            UpdateColor(target, "SystemAccentColorLight1", palette.Light1);
            UpdateColor(target, "SystemAccentColorLight2", palette.Light2);
            UpdateColor(target, "SystemAccentColorLight3", palette.Light3);
            UpdateColor(target, "SystemAccentColorDark1", palette.Dark1);
            UpdateColor(target, "SystemAccentColorDark2", palette.Dark2);
            UpdateColor(target, "SystemAccentColorDark3", palette.Dark3);

            // Brush aliases for WinUI / Fluent usage
            UpdateBrush(target, "SystemAccentColorBrush", baseColor);
            UpdateBrush(target, "SystemAccentColorLight1Brush", palette.Light1);
            UpdateBrush(target, "SystemAccentColorLight2Brush", palette.Light2);
            UpdateBrush(target, "SystemAccentColorLight3Brush", palette.Light3);
            UpdateBrush(target, "SystemAccentColorDark1Brush", palette.Dark1);
            UpdateBrush(target, "SystemAccentColorDark2Brush", palette.Dark2);
            UpdateBrush(target, "SystemAccentColorDark3Brush", palette.Dark3);

            // Accent fill brushes
            UpdateBrush(target, "AccentFillColorDefaultBrush", baseColor);
            UpdateBrush(target, "AccentFillColorSecondaryBrush", palette.Light1);
            UpdateBrush(target, "AccentFillColorTertiaryBrush", palette.Light2);
            UpdateBrush(target, "AccentFillColorDisabledBrush", palette.Light3);

            // Accent text brushes
            UpdateBrush(target, "AccentTextFillColorPrimaryBrush", baseColor);
            UpdateBrush(target, "AccentTextFillColorSecondaryBrush", palette.Dark1);
            UpdateBrush(target, "AccentTextFillColorTertiaryBrush", palette.Dark2);
            UpdateBrush(target, "AccentTextFillColorDisabledBrush", palette.Dark3);

            // On-accent content brushes
            UpdateBrush(target, "TextOnAccentFillColorPrimaryBrush", primaryText);
            UpdateBrush(target, "TextOnAccentFillColorSecondaryBrush", secondaryText);
            UpdateBrush(target, "TextOnAccentFillColorDisabledBrush", Color.FromArgb(110, primaryText.R, primaryText.G, primaryText.B));

            UpdateBrush(target, "ControlFillColorOnAccentDefaultBrush", baseColor);
            UpdateBrush(target, "ControlFillColorOnAccentSecondaryBrush", palette.Light1);
            UpdateBrush(target, "ControlFillColorOnAccentTertiaryBrush", palette.Light2);
            UpdateBrush(target, "ControlFillColorOnAccentDisabledBrush", palette.Light3);

            UpdateBrush(target, "ControlStrokeColorOnAccentDefaultBrush", palette.Dark1);
            UpdateBrush(target, "ControlStrokeColorOnAccentSecondaryBrush", palette.Dark2);
            UpdateBrush(target, "ControlStrokeColorOnAccentTertiaryBrush", palette.Dark3);
            UpdateBrush(target, "ControlStrokeColorOnAccentDisabledBrush", palette.Light3);

            // Focus visuals
            UpdateBrush(target, "FocusStrokeColorOuterBrush", baseColor);
            UpdateBrush(target, "FocusStrokeColorInnerBrush", palette.Light1);

            // Hyperlinks / common accent foregrounds
            UpdateBrush(target, "AccentHyperlinkForeground", baseColor);
            UpdateBrush(target, "AccentHyperlinkForegroundPointerOver", palette.Light1);
            UpdateBrush(target, "AccentHyperlinkForegroundPressed", palette.Dark1);
            UpdateBrush(target, "AccentHyperlinkForegroundDisabled", palette.Light3);

            // Progress / slider aliases
            UpdateBrush(target, "ProgressBarForeground", baseColor);
            UpdateBrush(target, "ProgressRingForeground", baseColor);
            UpdateBrush(target, "SliderTrackValueFill", baseColor);
            UpdateBrush(target, "SliderTrackFill", palette.Light2);

            // Optional extra aliases for app usage
            UpdateBrush(target, "AppAccentForeground", primaryText);
            UpdateBrush(target, "AppAccentBorder", palette.Dark1);
            UpdateBrush(target, "AppAccentHover", palette.Light1);
            UpdateBrush(target, "AppAccentPressed", palette.Dark1);
            UpdateBrush(target, "AppAccentDisabled", palette.Light3);
        }

        public static void ForceThemeRefresh(FrameworkElement root)
        {
            if (root is null)
                return;

            var current = root.RequestedTheme;

            switch (current)
            {
                case ElementTheme.Light:
                    root.RequestedTheme = ElementTheme.Dark;
                    root.UpdateLayout();
                    root.RequestedTheme = ElementTheme.Light;
                    break;

                case ElementTheme.Dark:
                    root.RequestedTheme = ElementTheme.Light;
                    root.UpdateLayout();
                    root.RequestedTheme = ElementTheme.Dark;
                    break;

                default:
                    // اگر Default باشد، یکی را موقتاً ست می‌کنیم و برمی‌گردانیم
                    root.RequestedTheme = ElementTheme.Dark;
                    root.UpdateLayout();
                    root.RequestedTheme = ElementTheme.Default;
                    break;
            }

            root.UpdateLayout();
        }

        private static AccentPalette GeneratePalette(Color baseColor)
        {
            return new AccentPalette(
                Light1: Blend(baseColor, Colors.White, 0.18),
                Light2: Blend(baseColor, Colors.White, 0.34),
                Light3: Blend(baseColor, Colors.White, 0.52),
                Dark1: Blend(baseColor, Colors.Black, 0.16),
                Dark2: Blend(baseColor, Colors.Black, 0.30),
                Dark3: Blend(baseColor, Colors.Black, 0.46)
            );
        }

        private static void UpdateBrush(ResourceDictionary target, string key, Color color)
        {
            if (target.TryGetValue(key, out var value) && value is SolidColorBrush brush)
            {
                brush.Color = color;
            }
            else
            {
                target[key] = new SolidColorBrush(color);
            }
        }

        private static void UpdateColor(ResourceDictionary target, string key, Color color)
        {
            target[key] = color;
        }

        private static Color Blend(Color from, Color to, double amount)
        {
            amount = Math.Clamp(amount, 0.0, 1.0);

            byte a = (byte)Math.Round(from.A + (to.A - from.A) * amount);
            byte r = (byte)Math.Round(from.R + (to.R - from.R) * amount);
            byte g = (byte)Math.Round(from.G + (to.G - from.G) * amount);
            byte b = (byte)Math.Round(from.B + (to.B - from.B) * amount);

            return Color.FromArgb(a, r, g, b);
        }

        private record AccentPalette(
            Color Light1,
            Color Light2,
            Color Light3,
            Color Dark1,
            Color Dark2,
            Color Dark3);

        public static double GetContrastRatio(Color c1, Color c2)
        {
            double l1 = GetRelativeLuminance(c1);
            double l2 = GetRelativeLuminance(c2);

            double lighter = Math.Max(l1, l2);
            double darker = Math.Min(l1, l2);

            return (lighter + 0.05) / (darker + 0.05);
        }

        public static double GetRelativeLuminance(Color color)
        {
            double r = Linearize(color.R / 255.0);
            double g = Linearize(color.G / 255.0);
            double b = Linearize(color.B / 255.0);

            return 0.2126 * r + 0.7152 * g + 0.0722 * b;
        }

        private static double Linearize(double channel)
        {
            return channel <= 0.04045
                ? channel / 12.92
                : Math.Pow((channel + 0.055) / 1.055, 2.4);
        }

        public static Color GetBestTextColor(Color background)
        {
            var white = Colors.White;
            var black = Colors.Black;

            double contrastWithWhite = GetContrastRatio(background, white);
            double contrastWithBlack = GetContrastRatio(background, black);

            return contrastWithWhite >= contrastWithBlack ? white : black;
        }
    }
}