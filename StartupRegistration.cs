using System;

namespace HsFirestoneLauncher
{
    public static class StartupRegistration
    {
        private const string StartupTaskName = "HsFirestoneLauncherStartup";

        public static string BuildCommand(string executablePath)
        {
#if WINDOWS
            // MSIX paketli uygulama olduğu için registry komut satırı kullanımına gerek yoktur.
            return executablePath;
#else
            return "\"" + executablePath.Replace("\"", "\"\"") + "\"";
#endif
        }

        public static bool MatchesExecutable(string? registryValue, string executablePath)
        {
#if WINDOWS
            // MSIX'te bu metod kullanılmaz, StartupTask durumu StartupTask API'den kontrol edilir.
            return false;
#else
            if (string.IsNullOrWhiteSpace(registryValue))
                return false;

            string command = registryValue.Trim();
            string expected = executablePath.Trim();

            if (command.StartsWith("\"", StringComparison.Ordinal))
            {
                if (command.Length >= 2 &&
                    command[command.Length - 1] == '"' &&
                    command.Length == expected.Length + 2 &&
                    string.Equals(command.Substring(1, expected.Length), expected, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return string.Equals(command, expected, StringComparison.OrdinalIgnoreCase);
#endif
        }

        /// <summary>
        /// Windows.StartupTask ile başlangıç durumunu döndürür.
        /// </summary>
        public static bool IsStartupEnabled()
        {
#if WINDOWS
            try
            {
                var task = Windows.ApplicationModel.StartupTask.GetAsync(StartupTaskName).AsTask().GetAwaiter().GetResult();
                return task.State == Windows.ApplicationModel.StartupTaskState.Enabled;
            }
            catch
            {
                return false;
            }
#else
            return false;
#endif
        }

        /// <summary>
        /// Windows.StartupTask ile başlangıç durumunu ayarlar.
        /// </summary>
        public static void SetStartupEnabled(bool enabled)
        {
#if WINDOWS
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
#else
            // No-op on non-Windows platforms
#endif
        }
    }
}
