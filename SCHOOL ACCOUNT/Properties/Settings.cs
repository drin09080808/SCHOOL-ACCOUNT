using System;

namespace SCHOOL_ACCOUNT.Properties
{
    /// <summary>
    /// Minimal replacement for Visual Studio-generated Properties.Settings.
    /// This provides Default.StudentId/StudentPassword/StudentName and a Save() method.
    /// Replace this with the auto-generated Settings if you add a Settings.settings file.
    /// </summary>
    internal sealed class Settings
    {
        private Settings() { }

        private static readonly Settings _default = new Settings();
        public static Settings Default => _default;

        public string StudentId { get; set; } = string.Empty;
        public string StudentPassword { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;

        // Simple Save placeholder — implement persistence if you need it
        public void Save()
        {
            // e.g. write to file, registry, or use application settings infrastructure
        }
    }
}