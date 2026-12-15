using System.Text.Json;

namespace BakerScaleConnect
{
    /// <summary>
    /// Simple settings manager for application configuration.
    /// Stores settings in a JSON file in the user's AppData folder.
    /// </summary>
    public class AppSettings
    {
        private static readonly string SettingsFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "BakerScaleConnect",
            "settings.json"
        );

        public PaxTerminalConfig PaxTerminal { get; set; } = new();
        public AriesConfig Aries { get; set; } = new();
        public CashDrawerConfig CashDrawer { get; set; } = new();
        public ScannerConfig Scanner { get; set; } = new();
        public WebServerConfig WebServer { get; set; } = new();

        public class PaxTerminalConfig
        {
            public string ConnectionMethod { get; set; } = "TCP";
            public string IpAddress { get; set; } = "127.0.0.1";
            public int Port { get; set; } = 10009;
            public int Timeout { get; set; } = 60000;
            public string SerialPort { get; set; } = "";
        }

        public class AriesConfig
        {
            // No IP here: the customer display is on the payment terminal, so it
            // always uses PaxTerminal.IpAddress (see PhoneCollectService).
            public int PhonePort { get; set; } = 9999;
        }

        public class CashDrawerConfig
        {
            /// <summary>
            /// Windows printer the drawer is wired to; the kick goes through its print queue as a raw
            /// job. Used instead of SerialPort when set.
            /// </summary>
            public string PrinterName { get; set; } = "";
            public string SerialPort { get; set; } = "";
        }

        public class ScannerConfig
        {
            /// <summary>
            /// Serial number of the Zebra scanner/scale to use when several are
            /// connected. Empty = use the first one discovered.
            /// </summary>
            public string SerialNumber { get; set; } = "";
        }

        public class WebServerConfig
        {
            public const int DefaultPort = 5000;

            /// <summary>
            /// Port the local HTTP API listens on (http://localhost:{Port}). Set in
            /// settings.json only; there is no UI for it. Read at startup, so a change
            /// needs an app restart.
            /// </summary>
            public int Port { get; set; } = DefaultPort;
        }

        /// <summary>
        /// Load settings from file, or return defaults if file doesn't exist.
        /// </summary>
        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(SettingsFilePath))
                {
                    string json = File.ReadAllText(SettingsFilePath);
                    var settings = JsonSerializer.Deserialize<AppSettings>(json);
                    return settings ?? new AppSettings();
                }
            }
            catch (Exception ex)
            {
                // Log error but continue with defaults
                System.Diagnostics.Debug.WriteLine($"Error loading settings: {ex.Message}");
            }

            return new AppSettings();
        }

        /// <summary>
        /// Save current settings to file.
        /// </summary>
        public void Save()
        {
            try
            {
                string directory = Path.GetDirectoryName(SettingsFilePath)!;
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(this, options);
                File.WriteAllText(SettingsFilePath, json);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save settings: {ex.Message}", ex);
            }
        }
    }
}
