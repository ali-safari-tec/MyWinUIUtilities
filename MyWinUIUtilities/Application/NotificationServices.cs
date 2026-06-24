using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.UI.Windowing;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;
using MyWinUIUtilities.Application.Settings;
using Windows.Media.Devices;
using Windows.Media.Playback;
using Windows.UI.Notifications;

namespace MyWinUIUtilities.Application
{
    public static class NotificationServices
    {
        public static void ShowNotification(Func<AppNotificationBuilder, AppNotificationBuilder> builderAction)
        {
            if (!IsNotificationEnabled()) return;
            
            var builder = new AppNotificationBuilder();

            if (!CanPlaySound()) builder.MuteAudio();
            else builder.SetAudioUri(new Uri("ms-winsoundevent:Notification.Default"));

            var notification = builderAction(builder).BuildNotification();

            if (CanShowNotification()) notification.SuppressDisplay = true;

            AppNotificationManager.Default.Show(notification);
        }

        private static bool CanShowNotification()
        {
            var doNotDisturb = LocalSettingsStorage.LoadOrCreate("DoNotDisturb", false);
            var suppressFullscreen = LocalSettingsStorage.LoadOrCreate("SuppressFullscreen", false);

            var windowStatus = LocalSettingsStorage.LoadOrCreate("IsFullScreen", false);

            if ( doNotDisturb)
                return true;

            if (suppressFullscreen && windowStatus)
                return true;

            return false;
        }

        private static bool CanPlaySound()
        {
            return LocalSettingsStorage.LoadOrCreate("IsNotificationSoundOn", true);
        }

        private static bool IsNotificationEnabled()
        {
            return LocalSettingsStorage.LoadOrCreate("EnableNotifications", true);
        }
    }
}
