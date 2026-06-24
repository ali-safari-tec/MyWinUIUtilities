using System;
using WinRT.Interop;
using Microsoft.UI.Xaml;
using MUI = Microsoft.UI;
using System.ComponentModel;
using System.Threading.Tasks;
using Microsoft.UI.Windowing;
using Windows.UI.ViewManagement;
using Windows.ApplicationModel.DataTransfer;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml.Controls;
using Windows.UI;
using MyWinUIUtilities.Application.Settings;
using Windows.Graphics;
using System.Runtime.InteropServices;

namespace MyWinUIUtilities.Application
{
    public enum ThemeType
    {
        Light,
        Dark,
        System
    }

    public enum TransparencyKind
    {
        Acrylic,
        MicaBaseAlt,
        MicaBase
    }

    /// <summary>
    /// Provides utility methods for configuring and managing AppWindow properties in WinUI applications.
    /// </summary>
    public static class AppWindowSetting
    {
        private static AppWindow _appWindow;
        private static readonly UISettings _uiSettings = new();
        private static readonly DesktopAcrylicBackdrop _acrylic = new();
        private static readonly MicaBackdrop _micaBase = new() { Kind = MicaKind.Base };
        private static readonly MicaBackdrop _micaBaseAlt = new() { Kind = MicaKind.BaseAlt };
        private static readonly bool _isSupported = AppWindowTitleBar.IsCustomizationSupported();

        //------------------------------------------------------------------------------ Get AppWindow ------------------------------------------------------------------------------//

        /// <summary>
        /// Retrieves the AppWindow associated with the given WinUI Window.
        /// </summary>
        /// <param name="window">The WinUI Window instance.</param>
        /// <returns>The associated AppWindow, or null if it cannot be retrieved.</returns>
        public static AppWindow GetAppWindowForWindow(Window window)
        {
            ArgumentNullException.ThrowIfNull(window, nameof(window)); // for .NET 6 and higher version.
            // if (window is null) throw new ArgumentNullException(nameof(window)); for .NET 5 and lower version.

            IntPtr hwnd = default;

            try
            {
                if (_appWindow is not null) return _appWindow;

                hwnd = WindowNative.GetWindowHandle(window);
                MUI.WindowId windowId = MUI.Win32Interop.GetWindowIdFromWindow(hwnd);
                _appWindow = AppWindow.GetFromWindowId(windowId) ?? throw new InvalidOperationException($"Could not find AppWindow for the given window (Handle: {hwnd}).");

                return _appWindow;

            }
            catch (Win32Exception win32Ex)
            {
                string handleInfo = (hwnd != default) ? $" (Handle: {hwnd})" : "";
                throw new InvalidOperationException($"A Win32 error occurred while trying to get the AppWindow{handleInfo}. {win32Ex.Message}", win32Ex);
            }
            catch (Exception ex)
            {
                string handleInfo = (hwnd != default) ? $" (Handle: {hwnd})" : "";
                throw new InvalidOperationException($"An unexpected error occurred while retrieving the AppWindow{handleInfo}. Original error: {ex.Message}", ex);
            }
        }

        //----------------------------------------------------------------------- Set Min/Max Width ot Height -----------------------------------------------------------------------//

        /// <summary>
        /// Sets the preferred minimum width for the window.
        /// </summary>
        /// <param name="window">The WinUI Window instance.</param>
        /// <param name="minWidth">The minimum width in pixels.</param>
        public static void SetWindowMinimumWidth(Window window, int minWidth)
        {
            ArgumentNullException.ThrowIfNull(window);
            if (minWidth <= 0) throw new ArgumentOutOfRangeException(nameof(minWidth), "Minimum width must be a positive value.");

            try
            {
                var appWindow = GetAppWindowForWindow(window) ?? throw new InvalidOperationException($"Could not find AppWindow for the {window}.");

                if (appWindow.Presenter is OverlappedPresenter presenter)
                {
                    presenter.PreferredMinimumWidth = minWidth;
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"An unexpected error occurred while set minimum width for {window}. Original error: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Sets the preferred maximum width for the window.
        /// </summary>
        /// <param name="window">The WinUI Window instance.</param>
        /// <param name="maxWidth">The maximum width in pixels.</param>
        public static void SetWindowMaximumWidth(Window window, int maxWidth)
        {
            ArgumentNullException.ThrowIfNull(window);
            if (maxWidth <= 0) throw new ArgumentOutOfRangeException(nameof(maxWidth), "maximum width must be a positive value.");

            try
            {
                var appWindow = GetAppWindowForWindow(window) ?? throw new InvalidOperationException($"Could not find AppWindow for the {window}.");

                if (appWindow.Presenter is OverlappedPresenter presenter)
                {
                    presenter.PreferredMaximumWidth = maxWidth;
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"An unexpected error occurred while set maximum width for {window}. Original error: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Sets the preferred minimum height for the window.
        /// </summary>
        /// <param name="window">The WinUI Window instance.</param>
        /// <param name="minHeight">The minimum height in pixels.</param>
        public static void SetWindowMinimumHeight(Window window, int minHeight)
        {
            ArgumentNullException.ThrowIfNull(window);
            if (minHeight <= 0) throw new ArgumentOutOfRangeException(nameof(minHeight), "Minimum height must be a positive value.");

            try
            {
                var appWindow = GetAppWindowForWindow(window) ?? throw new InvalidOperationException($"Could not find AppWindow for the {window}.");

                if (appWindow.Presenter is OverlappedPresenter presenter)
                {
                    presenter.PreferredMinimumHeight = minHeight;
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"An unexpected error occurred while set minimum height for {window}. Original error: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Sets the preferred maximum height for the window.
        /// </summary>
        /// <param name="window">The WinUI Window instance.</param>
        /// <param name="maxHeight">The maximum height in pixels.</param>
        public static void SetWindowMaximumHeight(Window window, int maxHeight)
        {
            ArgumentNullException.ThrowIfNull(window);
            if (maxHeight <= 0) throw new ArgumentOutOfRangeException(nameof(maxHeight), "maximum height must be a positive value.");

            try
            {
                var appWindow = GetAppWindowForWindow(window) ?? throw new InvalidOperationException($"Could not find AppWindow for the {window}.");

                if (appWindow.Presenter is OverlappedPresenter presenter)
                {
                    presenter.PreferredMaximumHeight = maxHeight;
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"An unexpected error occurred while set maximum height for {window}. Original error: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Sets the preferred minimum and maximum width and height for the window simultaneously.
        /// </summary>
        /// <param name="window">The WinUI Window instance.</param>
        /// <param name="minWidth">The minimum width in pixels.</param>
        /// <param name="minHeight">The minimum height in pixels.</param>
        /// <param name="maxWidth">The maximum width in pixels.</param>
        /// <param name="maxHeight">The maximum height in pixels.</param>
        public static void SetWindowSizeConstraints(Window window, int minWidth, int minHeight, int maxWidth, int maxHeight)
        {
            ArgumentNullException.ThrowIfNull(window);
            if (minWidth <= 0) throw new ArgumentOutOfRangeException(nameof(minWidth), "minimum width must be a positive value.");
            if (minHeight <= 0) throw new ArgumentOutOfRangeException(nameof(minHeight), "minimum height must be a positive value.");
            if (maxWidth <= 0) throw new ArgumentOutOfRangeException(nameof(maxWidth), "maximum width must be a positive value.");
            if (maxHeight <= 0) throw new ArgumentOutOfRangeException(nameof(maxHeight), "maximum height must be a positive value.");

            try
            {
                var appWindow = GetAppWindowForWindow(window) ?? throw new InvalidOperationException($"Could not find AppWindow for the {window}.");

                if (appWindow.Presenter is OverlappedPresenter presenter)
                {
                    presenter.PreferredMinimumWidth = minWidth;
                    presenter.PreferredMinimumHeight = minHeight;
                    presenter.PreferredMaximumWidth = maxWidth;
                    presenter.PreferredMaximumHeight = maxHeight;
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"An unexpected error occurred while set window sizes for {window}. Original error: {ex.Message}", ex);
            }
        }

        //-------------------------------------------------------------------------- Set Windows Presenter --------------------------------------------------------------------------//

        /// <summary>
        /// Manages the window's presenter and title bar visibility based on the desired kind.
        /// </summary>
        /// <param name="window">The window to configure.</param>
        /// <param name="customTitleBarElement">The UI element representing the custom title bar, used for visibility control.</param>
        /// <param name="kind">The desired AppWindowPresenterKind (e.g., Default, FullScreen, Overlapped, CompactOverlay).</param>
        /// <exception cref="ArgumentNullException">Thrown if window is null.</exception>
        /// <exception cref="InvalidOperationException">Thrown if AppWindow or TitleBar cannot be found, or if other errors occur.</exception>
        public static void SetWindowPresenter(Window window, UIElement customTitleBarElement, AppWindowPresenterKind kind)
        {
            ArgumentNullException.ThrowIfNull(window);

            try
            {
                if (_isSupported)
                {
                    var appWindow = GetAppWindowForWindow(window) ?? throw new InvalidOperationException($"Could not find AppWindow for the {window}.");

                    switch (kind)
                    {
                        case AppWindowPresenterKind.Default:
                            if (customTitleBarElement is not null) customTitleBarElement.Visibility = Visibility.Visible;
                            appWindow.TitleBar.ResetToDefault();
                            break;

                        case AppWindowPresenterKind.FullScreen:
                            if (customTitleBarElement is not null) customTitleBarElement.Visibility = Visibility.Collapsed;
                            appWindow.TitleBar.ExtendsContentIntoTitleBar = true;
                            break;

                        case AppWindowPresenterKind.Overlapped:
                            if (customTitleBarElement is not null) customTitleBarElement.Visibility = Visibility.Visible;
                            appWindow.TitleBar.ExtendsContentIntoTitleBar = true;
                            SetCustomTitleBar(window, customTitleBarElement);
                            break;

                        case AppWindowPresenterKind.CompactOverlay:
                            if (customTitleBarElement is not null) customTitleBarElement.Visibility = Visibility.Collapsed;
                            appWindow.TitleBar.ResetToDefault();
                            break;

                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"An unexpected error occurred while setting window presenter kind '{kind}' for window {window}. Original error: {ex.Message}", ex);
            }
        }

        //----------------------------------------------------------------------------- Custom TitleBar -----------------------------------------------------------------------------//

        /// <summary>
        /// Configures the window to extend its content into the title bar area and sets a custom title bar element.
        /// </summary>
        /// <param name="window">The WinUI Window instance to configure.</param>
        /// <param name="customTitleBarElement">The UIElement to use as the custom title bar. (Better use TitleBar)</param>
        public static void SetCustomTitleBar(Window window, UIElement customTitleBarElement)
        {
            ArgumentNullException.ThrowIfNull(window);
            ArgumentNullException.ThrowIfNull(customTitleBarElement);

            try
            {
                window.ExtendsContentIntoTitleBar = true;
                window.SetTitleBar(customTitleBarElement);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"An unexpected error occurred while set {customTitleBarElement} for {window} title. Original error: {ex.Message}", ex);
            }

        }

        /// <summary>
        /// Sets the preferred height option for the window's title bar.
        /// </summary>
        /// <param name="window">The WinUI Window instance.</param>
        /// <param name="heightOption">The desired height option: <see cref="TitleBarHeightOption.Tall"/>, <see cref="TitleBarHeightOption.Standard"/>, or <see cref="TitleBarHeightOption.Collapsed"/>. Null collapses the title bar.</param>
        public static void SetTitleBarHeightOption(Window window, TitleBarHeightOption heightOption)
        {
            ArgumentNullException.ThrowIfNull(window);

            try
            {
                var appWindow = GetAppWindowForWindow(window) ?? throw new InvalidOperationException($"Could not find AppWindow for the {window}.");

                appWindow.TitleBar.PreferredHeightOption = heightOption;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"An unexpected error occurred while set title height. Original error: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Applies custom color settings to the title bar of the specified window.
        /// </summary>
        /// <param name="window">
        /// The <see cref="Window"/> whose title bar colors should be customized.
        /// </param>
        /// <param name="configure">
        /// A delegate that receives the <see cref="AppWindowTitleBar"/> associated with the
        /// provided <paramref name="window"/>, allowing callers to set one or more color
        /// properties such as button backgrounds, hover colors, foreground color, and more.
        /// </param>
        /// <remarks>
        /// This method verifies that title bar customization is supported on the current
        /// platform. If the feature is not supported or the underlying <see cref="AppWindow"/>
        /// cannot be retrieved, the method exits without performing any changes.
        /// <para>
        /// This API provides a flexible way to modify multiple color-related properties of
        /// the title bar with a single call.
        /// </para>
        /// <example>
        /// Here's an example of how to use this method:
        /// <code>
        /// AppWindowSetting.SetTitleBarColors(this, tb => {
        ///     tb.BackgroundColor = Colors.Transparent;
        ///     tb.ForegroundColor = Colors.White;
        ///     tb.ButtonBackgroundColor = Colors.Black;
        ///     tb.ButtonForegroundColor = Colors.White;
        ///     tb.ButtonHoverBackgroundColor = Color.FromArgb(50, 255, 255, 255); // Semi-transparent white
        ///     ...
        /// });
        /// </code>
        /// </example>
        /// </remarks>
        public static void SetTitleBarColors(Window window, Action<AppWindowTitleBar> action)
        {
            if (!_isSupported) return;

            var appWindow = GetAppWindowForWindow(window);
            if (appWindow is null) return;

            action(appWindow.TitleBar);
        }

        //-------------------------------------------------------------------------------- Clipboard --------------------------------------------------------------------------------//

        /// <summary>
        /// Sets the system clipboard content to the specified text.
        /// </summary>
        /// <param name="text">The text to copy to the clipboard.</param>
        /// <exception cref="InvalidOperationException">
        /// Thrown when an error occurs during setting the clipboard content.
        /// </exception>
        public static void SetClipboard(string text)
        {
            try
            {
                if (text is null || text == "") text = string.Empty;

                var package = new DataPackage();
                package.SetText(text);
                Clipboard.SetContent(package);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"An unexpected error occurred while set {text} to clipboard. Original error: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Gets the current text content from the system clipboard asynchronously.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains
        /// the clipboard text if available, otherwise <c>null</c>.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when an error occurs during retrieving clipboard content.
        /// </exception>
        public static async Task<string> GetClipboard()
        {
            try
            {
                var package = Clipboard.GetContent();
                if (package.Contains(StandardDataFormats.Text))
                {
                    var text = await package.GetTextAsync();
                    return text;
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"An unexpected error occurred while get content from clipboard. Original error: {ex.Message}", ex);
            }
        }

        //---------------------------------------------------------------------------------- Theme ----------------------------------------------------------------------------------//

        /// <summary>
        /// Sets the theme for the provided root element based on the specified theme type.
        /// </summary>
        /// <param name="root">The root <see cref="FrameworkElement"/> to apply the theme to.</param>
        /// <param name="theme">The theme type to set, e.g., Light, Dark, or System.</param>
        public static void SetApplicationTheme(FrameworkElement root, ThemeType theme)
        {
            switch (theme)
            {
                case ThemeType.Light:
                    root.RequestedTheme = ElementTheme.Light;
                    break;
                case ThemeType.Dark:
                    root.RequestedTheme = ElementTheme.Dark;
                    break;
                case ThemeType.System:
                    var systemTheme = GetSystemTheme();
                    root.RequestedTheme = systemTheme == ApplicationTheme.Dark ? ElementTheme.Dark : ElementTheme.Light;
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Retrieves the current system theme (light or dark).
        /// </summary>
        /// <returns>The <see cref="ApplicationTheme"/> corresponding to the OS theme setting.</returns>
        public static ApplicationTheme GetSystemTheme()
        {
            var background = _uiSettings.GetColorValue(UIColorType.Background);
            return background.R < 128 ? ApplicationTheme.Dark : ApplicationTheme.Light;
        }

        public static void ApplyTransparency(bool isTransParencyOn, Window mainWindow, Grid mainGrid, ThemeType currentTheme, TransparencyKind kind)
        {
            if (mainWindow is null) return;

            ApplicationTheme systemTheme = GetSystemTheme();
            bool isLight = systemTheme == ApplicationTheme.Light || currentTheme == ThemeType.Light;

            if (isTransParencyOn)
            {
                mainWindow.SystemBackdrop = kind switch
                {
                    TransparencyKind.Acrylic => _acrylic,
                    TransparencyKind.MicaBaseAlt => _micaBaseAlt,
                    _ => _micaBase
                };

                mainGrid.Background = null;
            }
            else
            {
                mainGrid.Background = isLight
                    ? new SolidColorBrush(Color.FromArgb(255, 232, 232, 232))  // #E8E8E8
                    : new SolidColorBrush(Color.FromArgb(255, 32, 32, 32));    // #202020

                mainWindow.SystemBackdrop = null;
            }
        }

        public static void SaveWindowPlacement(Window window, string widthTag = "WindowWidth", string heighTag = "WindowHeight", string posXTag = "WindowPosX", string posYTag = "WindowPosY", string monitorTag = "WindowMonitor")
        {
            var appWindow = GetAppWindowForWindow(window);
            var rect = appWindow.Position;
            var size = appWindow.Size;

            if (appWindow.Presenter is OverlappedPresenter presenter)
            {
                if (presenter.State == OverlappedPresenterState.Maximized || presenter.State == OverlappedPresenterState.Minimized) return;
            }

            LocalSettingsStorage.Save(widthTag, size.Width);
            LocalSettingsStorage.Save(heighTag, size.Height);
            LocalSettingsStorage.Save(posXTag, rect.X);
            LocalSettingsStorage.Save(posYTag, rect.Y);
        }

        public static void SetWindowPlacement(Window window, bool isSize, bool IsPosition, string widthTag = "WindowWidth", string heightTag = "WindowHeight", string posXTag = "WindowPosX", string posYTag = "WindowPosY")
        {
            var appWindow = GetAppWindowForWindow(window);

            var width = LocalSettingsStorage.LoadOrCreate(widthTag, 1200);
            var height = LocalSettingsStorage.LoadOrCreate(heightTag, 700);
            var posX = LocalSettingsStorage.LoadOrCreate(posXTag, 100);
            var posY = LocalSettingsStorage.LoadOrCreate(posYTag, 100);

            if (IsPosition)
            {
                appWindow.Move(new PointInt32(posX, posY));
            }
            if (isSize)
            {
                appWindow.Resize(new SizeInt32(width, height));
            }
        }

        public static void SetMaximize(Window window, bool isOn, string tag = "WindowMaximized")
        {
            var appWindow = GetAppWindowForWindow(window);
            var isMaximize = LocalSettingsStorage.LoadOrCreate(tag, true);
            if (appWindow.Presenter is OverlappedPresenter presenter)
            {
                if (isOn)
                {
                    if (isMaximize)
                    {
                        presenter.Maximize();
                    }
                    else
                    {
                        presenter.Restore();
                    }
                }
            }
        }

        public static void SaveWindowState(Window window, string tag = "WindowMaximized")
        {
            var appWindow = GetAppWindowForWindow(window);

            bool isMaximized = false;

            if (appWindow.Presenter is OverlappedPresenter presenter)
            {
                isMaximized = presenter.State == OverlappedPresenterState.Maximized;
            }

            LocalSettingsStorage.Save(tag, isMaximized);
        }

        public static void SetAlwaysOnTop(Window window, string tag = "AlwaysOnTop")
        {
            var appWindow = GetAppWindowForWindow(window);
            var isAlwaysOnTop = LocalSettingsStorage.LoadOrCreate(tag, false);

            if (appWindow.Presenter is OverlappedPresenter presenter)
            {
                presenter.IsAlwaysOnTop = isAlwaysOnTop;
            }
        }

        public static void SaveAlwaysOnTop(Window window, bool isOnTop, string tag = "AlwaysOnTop")
        {
            var appWindow = GetAppWindowForWindow(window);

            if (appWindow.Presenter is OverlappedPresenter presenter)
            {
                presenter.IsAlwaysOnTop = isOnTop;
            }

            LocalSettingsStorage.Save(tag, isOnTop);
        }
    }
}
