using DiscordRPC;
using sharmabypass;
using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace sharmabypasss
{
    internal static class Program
    {
        private static readonly DiscordRpcClient client = new DiscordRpcClient("1488585810566709369");
        public static string SelectedVersion { get; set; } = "Game Not Selected";

        [STAThread]
        private static async Task Main(string[] args)
        {
            AntiTamper.AntiDebug.StartMonitoring();
            AntiTamper.AntiDump.Initialize();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            await UpdateManager.CheckAndUpdateAsync();

            InitRPC();
            UpdateRPC();

            Application.Run(new Form1());

            // Clean up when application closes
            client.Dispose();

        }

        public static void InitRPC()
        {
            client.Initialize();
        }

        public static void UpdateRPC()
        {
            var presence = new RichPresence()
            {
                State = $"Playing {SelectedVersion}",
                Details = "Version : 4.5.4",
                Timestamps = new Timestamps()
                {
                    Start = DateTime.UtcNow
                },
                Assets = new Assets()
                {
                    LargeImageKey = "https://pub-55a93c0fe1564096b6a3c323473ed1b9.r2.dev/Wan_Video_Effect.gif",
                    SmallImageKey = "https://c.tenor.com/TgKK6YKNkm0AAAAi/verified-verificado.gif",
                    
                }
            };

            client.SetPresence(presence);
        }

        public static void DownloadFile(string url, string filePath)
        {
            using (var client = new WebClient())
            {
                client.DownloadFile(url, filePath);
            }
        }
    }
}
