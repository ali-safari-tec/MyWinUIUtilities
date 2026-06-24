using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using WinRT.Interop;

namespace MyWinUIUtilities.Application
{
    public static class WindowVisibilityManager
    {
        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hwnd, int nCmdShow);
        private const int SW_HIDE = 0;
        private const int SW_SHOW = 5;

        public static void Hide(Window window)
        {
            IntPtr hwnd = WindowNative.GetWindowHandle(window);
            ShowWindow(hwnd, SW_HIDE);
        }

        public static void Show(Window window)
        {
            IntPtr hWnd = WindowNative.GetWindowHandle(window);
            ShowWindow(hWnd, SW_SHOW);
        }

        public static void ShowWindowProperly(Window window)
        {
            var appWindow = AppWindowSetting.GetAppWindowForWindow(window);

            window.DispatcherQueue.TryEnqueue(async () =>
            {
                appWindow.Show();
                await Task.Delay(10);
            });

        }
    }
}
