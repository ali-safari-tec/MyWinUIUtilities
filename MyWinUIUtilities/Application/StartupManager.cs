using System;
using System.Threading.Tasks;
using Windows.ApplicationModel;

namespace MyWinUIUtilities.Application
{
    public static class StartupManager
    {
        public static async Task<StartupTaskState> EnableStartupAsync(string taskId)
        {
            StartupTask startupTask = await StartupTask.GetAsync(taskId);

            return startupTask.State switch
            {
                StartupTaskState.Disabled => await startupTask.RequestEnableAsync(),

                _ => startupTask.State
            };
        }

        public static async Task DisableStartupAsync(string taskId)
        {
            StartupTask startupTask = await StartupTask.GetAsync(taskId);
            startupTask.Disable();
        }

        public static async Task<bool> IsStartupEnabledAsync(string taskId)
        {
            StartupTask startupTask = await StartupTask.GetAsync(taskId);

            return startupTask.State is StartupTaskState.Enabled or StartupTaskState.EnabledByPolicy;
        }

        public static async Task<StartupTaskState> GetStateAsync(string taskId)
        {
            StartupTask startupTask = await StartupTask.GetAsync(taskId);

            return startupTask.State;
        }
    }
}
