using System;

namespace HsFirestoneLauncher
{
    public static class StartupRegistration
    {
        // MSIX paketli uygulama olduğu için Windows StartupTask API'si kullanılır.
        // Manifest'teki windows.startupTask Extension'ıyla ilişkilidir.
        private const string StartupTaskName = "HsFirestoneLauncherStartup";

        public static string BuildCommand(string executablePath)
        {
            // MSIX'te registry komut satırı kullanımına gerek yoktur.
            return executablePath;
        }

        public static bool MatchesExecutable(string? registryValue, string executablePath)
        {
            // MSIX'te bu metod kullanılmaz, StartupTask durumu StartupTask API'den kontrol edilir.
            return false;
        }

        /// <summary>
        /// Windows.StartupTask ile başlangıç durumunu döndürür.
        /// </summary>
        public static bool IsStartupEnabled()
        {
            try
            {
                var task = Windows.ApplicationModel.StartupTask.GetAsync(StartupTaskName).AsTask().GetAwaiter().GetResult();
                return task.State == Windows.ApplicationModel.StartupTaskState.Enabled;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Windows.StartupTask ile başlangıç durumunu ayarlar.
        /// </summary>
        public static void SetStartupEnabled(bool enabled)
        {
            try
            {
                var task = Windows.ApplicationModel.StartupTask.GetAsync(StartupTaskName).AsTask().GetAwaiter().GetResult();
                if (enabled)
                {
                    task.RequestEnableAsync().AsTask().GetAwaiter().GetResult();
                }
                else
                {
                    task.Disable();
                }
            }
            catch { }
        }
    }
}
