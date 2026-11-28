using System;

namespace HsFirestoneLauncher
{
    public static class StartupRegistration
    {
        public static string BuildCommand(string executablePath)
        {
            return "\"" + executablePath.Replace("\"", "\"\"") + "\"";
        }

        public static bool MatchesExecutable(string? registryValue, string executablePath)
        {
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
        }

        /// <summary>
        /// Startup is managed by the MSIX manifest's windows.startupTask extension
        /// (Enabled="true" in Package.appxmanifest). Users can manage it via
               /// Windows Settings > Apps > Startup.
        /// </summary>
        public static bool IsStartupEnabled()
        {
            return true;
        }

        /// <summary>
        /// No-op: startup task enable/disable is handled by the MSIX manifest,
        /// not by runtime registry changes. The windows.startupTask extension
        /// in Package.appxmanifest controls auto-start behavior.
        /// </summary>
        public static void SetStartupEnabled(bool enabled)
        {
            // MSIX startup is controlled by the manifest, not by registry.
            // Users can toggle it in Windows Settings > Apps > Startup.
        }
    }
}
