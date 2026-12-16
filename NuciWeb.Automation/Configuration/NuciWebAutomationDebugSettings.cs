namespace NuciWeb.Automation.Configuration
{
    /// <summary>
    /// Represents the debug settings of a web automation processor.
    /// </summary>
    public sealed class NuciWebAutomationDebugSettings
    {
        /// <summary>
        /// Gets the name of the configuration section that supplies the debug settings.
        /// </summary>
        public static string SectionName => "debugSettings";

        /// <summary>
        /// Gets or sets the file name used for a crash screenshot.
        /// </summary>
        public string CrashScreenshotFileName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the file name used for a crash page snapshot.
        /// </summary>
        public string CrashPageFileName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the processor runs in debug mode.
        /// </summary>
        public bool IsDebugMode { get; set; }

        /// <summary>
        /// Gets a value indicating whether the browser runs headless.
        /// </summary>
        public bool IsHeadless => !IsDebugMode;

        /// <summary>
        /// Gets a value indicating whether crash screenshots are enabled.
        /// </summary>
        public bool IsCrashScreenshotEnabled => !string.IsNullOrWhiteSpace(CrashScreenshotFileName);

        /// <summary>
        /// Gets a value indicating whether crash page snapshots are enabled.
        /// </summary>
        public bool IsCrashPageEnabled => !string.IsNullOrWhiteSpace(CrashPageFileName);
    }
}
