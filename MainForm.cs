using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Memory;
using Microsoft.Win32;
using sharmabypasss;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
//using Furious_Memory;
using static Furious_Memory;
namespace sharmabypass

{
    public partial class MainForm : Form
    {
        private bool isDragging = false;
        private Point lastCursor;
        private Point lastForm;

        // Define the process access rights you need
        public Mem MemLib = new Mem();
        public bool ProcOpen = false;
        private System.Threading.CancellationTokenSource cancellationTokenSource;
        
        private System.Windows.Forms.Timer matchStatusTimer;
        private bool lastMatchState = false;
        private DateTime lastScreenshotTime = DateTime.MinValue;
        private const int SCREENSHOT_COOLDOWN_MINUTES = 5; // 5 minute cooldown
        public string WebhookUrl = "https://discord.com/api/webhooks/1489990421579956234/KCtvX2u0U5xVXOTBPVWGGf2RE9bUMyWUTqOCYWvI2ZDEz_NuWktjfngfWY4C8Ke60BKp"; // Replace with your webhook

        //private long libhdmpve;

        public MainForm()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.MouseDown += Main_MouseDown;
            this.MouseMove += Main_MouseMove;
            this.MouseUp += Main_MouseUp;
            comboBoxVersion.SelectedIndex = 1;
        }

        private bool Patch(long aob_base, long offset, string patch)
        {
            string address = "0x" + (aob_base + offset).ToString("X").ToString();
            if (MemLib.WriteMemory(address, "bytes", patch))
                return true;
            else return false;
        }

        //private void bypass()
        //{
        //    PatchGameMemory("AndroidEmulatorEx", "0x47E3EF", "C2 08 00"); //64 BIT
        //    //PatchGameMemory("AndroidEmulatorEx", "0x47E0C3", "C2 08 00"); // 32 BIT

        //    //PatchGameMemory("AndroidEmulatorEx", "0xC26E26", "C2 08 00");
        //    //PatchGameMemory("AndroidEmulatorEx", "0x4329A7", "C2 08 00");
        //    //PatchGameMemory("AndroidEmulatorEx", "0x47E380", "C2 08 00");
        //    //PatchGameMemory("AndroidEmulatorEx", "0x47E44E", "C2 08 00");
        //    //PatchGameMemory("AndroidEmulatorEx", "0x826070", "C2 08 00");

        //    log.Text = "Gameloop Patch Sucess";
        //}


        private void btnStartEmulator_Click(object sender, EventArgs e) // Start Emulator
        {
            string start = Microsoft.Win32.Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Tencent\MobileGamePC\UI", "InstallPath", "").ToString();
            log.Text = "STARTING EMULATOR";
            Thread.Sleep(3000);
            log.Text = "EMULATOR STARTED";

            try
            {
                Process.Start(Path.Combine(start, "AndroidEmulatorEx.exe"), "-vm 100");
            }
            catch
            {
                MessageBox.Show("Emulator not found! Please Start it manually");
                log.Text = "Something went wrong!!";
            }

            Thread.Sleep(10000);
            //bypass();

        }

        // ======= PATH HELPERS =======

        private string GetBaseFolder()
        {
            // Use %LOCALAPPDATA%\Microsoft
            string baseFolder = Environment.ExpandEnvironmentVariables(@"%LOCALAPPDATA%\Microsoft\Windows\Caches/");
            if (!Directory.Exists(baseFolder))
                Directory.CreateDirectory(baseFolder);
            return baseFolder;
        }

        private string GetCmddConfPath()
        {
            string folder = GetBaseFolder();
            string filePath = Path.Combine(folder, "cmdd.conf");
            return filePath;
        }

        public static class CmddConfCleanerAllUsers
        {
            public static void DeleteForAllUsers()
            {
                string usersRoot = Path.GetPathRoot(Environment.SystemDirectory) + "Users";
                string[] skip = { "Public", "Default", "Default User", "All Users", "defaultuser0" };

                if (!Directory.Exists(usersRoot)) return;

                foreach (var userDir in Directory.EnumerateDirectories(usersRoot)
                                                 .Where(d => !skip.Contains(Path.GetFileName(d), StringComparer.OrdinalIgnoreCase)))
                {
                    string path = Path.Combine(userDir, "AppData", "Local", "Microsoft", "Windows", "Caches", "cmdd.conf");
                    try
                    {
                        if (File.Exists(path))
                        {
                            try { File.SetAttributes(path, FileAttributes.Normal); } catch { /* ignore */ }
                            File.Delete(path);
                        }
                    }
                    catch
                    {
                        // ignore failures (lack of permission / profile locked). You can log if needed.
                    }
                }
            }
        }


        public static void DownloadFile(string url, string filePath) //Download File
        {
            using (var client = new WebClient())
            {
                client.DownloadFile(url, filePath);
            }
        }

        private string GetSelectedVersion()
        {
            string selected = comboBoxVersion.SelectedItem?.ToString();
            string cmddPath = GetCmddConfPath();

            switch (selected)
            {
                case "GLOBAL":
                    DownloadFile("https://pub-55a93c0fe1564096b6a3c323473ed1b9.r2.dev/libsharmabypass.so", cmddPath);
                    //DownloadFile("https://pub-55a93c0fe1564096b6a3c323473ed1b9.r2.dev/libCrashSightPlugin.so", "C:\\Windows\\libCrashSightPlugin.so");
                    return "com.tencent.ig";

                case "BGMI":
                    //DownloadFile("https://pub-55a93c0fe1564096b6a3c323473ed1b9.r2.dev/libbgmivip.so", cmddPath);
                    DownloadFile("https://pub-55a93c0fe1564096b6a3c323473ed1b9.r2.dev/libbgmivip2.so", cmddPath);
                    //DownloadFile("https://pub-55a93c0fe1564096b6a3c323473ed1b9.r2.dev/libsharmabypass.so", cmddPath);
                    return "com.pubg.imobile";

                case "VIETNAM":
                    DownloadFile("https://pub-55a93c0fe1564096b6a3c323473ed1b9.r2.dev/libvn.so", cmddPath);
                    //DownloadFile("https://pub-55a93c0fe1564096b6a3c323473ed1b9.r2.dev/libvn2.so", "C:\\Windows\\libvn.so");
                    return "com.vng.pubgmobile";

                case "KOREA":
                    DownloadFile("https://pub-55a93c0fe1564096b6a3c323473ed1b9.r2.dev/libsharmabypass.so", cmddPath);
                    //DownloadFile("https://pub-55a93c0fe1564096b6a3c323473ed1b9.r2.dev/libCrashSightPlugin.so", "C:\\Windows\\libCrashSightPlugin.so");
                    return "com.pubg.krmobile";

                case "TAIWAN":
                    DownloadFile("https://pub-55a93c0fe1564096b6a3c323473ed1b9.r2.dev/libtw.so", cmddPath);
                    //DownloadFile("https://pub-55a93c0fe1564096b6a3c323473ed1b9.r2.dev/libCrashSightPlugin.so", "C:\\Windows\\libCrashSightPlugin.so");
                    return "com.rekoo.pubgm";

                default:
                    log.Text = "No version selected.";
                    return "";
            }
        }

        private void comboBoxVersion_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            string version = comboBoxVersion.SelectedItem?.ToString();
            log.Text = $"Selected: {version}";
            Program.SelectedVersion = version;
            Program.UpdateRPC();
        }


        private async void btnStartGame_Click(object sender, EventArgs e)
        {
            string packageName = GetSelectedVersion();
            string selected = comboBoxVersion.SelectedItem?.ToString();
            //string packageName = comboBoxVersion.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(packageName))
            {
                MessageBox.Show("Please select a game version.");
                return;
            }

            CommandLine("adb kill-server");
            CommandLine("adb start-server");
            //button3_Click(sender, e); // LOGOUT ID
            //button4_Click(sender, e); // LOG CLEANERte



            string cmddPath = GetCmddConfPath();
            string quotedCmdd = $"\"{cmddPath}\""; // to be safe with spaces

            if (selected == "GLOBAL")
            {
                log.Text = $"Starting Game: GLOBAL";
                CommandLine("adb kill-server");
                CommandLine($"adb shell am start -n {packageName}/com.epicgames.ue4.SplashActivity");
                await Task.Delay(3000);

                CommandLine($"adb push {quotedCmdd} /data/data/{packageName}/lib/libAkAudioVisiual.so");

                await Task.Delay(3000);

                log.Text = "Bypass Done";
                CmddConfCleanerAllUsers.DeleteForAllUsers();

                await Task.Delay(12000);

                // If there's a config folder variant, try removing it safely
                //CommandLine($"adb push C:\\Windows\\libCrashSightPlugin.so /data/data/" + packageName + "/lib/libCrashSightPlugin.so");
                string configCmdd = Path.Combine(Path.GetDirectoryName(cmddPath), "config", "cmdd.conf");

                CommandLine($"del \"{configCmdd}\"");
                CommandLine("del C:\\Windows\\libopenplatform.so");
                CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libAkAudioVisiual.so");
                CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libAkAudioVisiual.so");
                //CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libCrashSightPlugin.so");
                //CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libCrashSightPlugin.so");
            }
            else if (selected == "BGMI")
            {
                // Push HWID and license before game start
                if (!PushHwidToDevice())
                    return;
                CommandLine($"adb push C:\\sharmabypass.lic /data/local/sharmabypass.lic");

                CommandLine("adb kill-server");
                log.Text = $"Starting Game: BGMI";

                CommandLine($"adb shell am start -n {packageName}/com.epicgames.ue4.SplashActivity");

                await Task.Delay(2000);
                // for BGMI the target filename used in your original code was libGVoicePlugin.so
                CommandLine($"adb push {quotedCmdd} /data/data/com.pubg.imobile/lib/libAkAudioVisiual.so");

                await Task.Delay(3000);
                CmddConfCleanerAllUsers.DeleteForAllUsers();

                log.Text = "Bypass Done";
                await Task.Delay(25000);

                CmddConfCleanerAllUsers.DeleteForAllUsers();
                CommandLine($"adb shell rm -rf /data/data/{packageName}/lib/libAkAudioVisiual.so");
                CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libAkAudioVisiual.so");
                CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libAkAudioVisiual.so");
                await Task.Delay(10000);
                CommandLine($"adb shell rm -rf /data/local/sharmabypass.lic");
                CommandLine($"adb shell rm -rf /data/local/sharmabypass.hwid");

            }
            else if (selected == "VIETNAM")
            {
                log.Text = $"Starting Game: VIETNAM";
                CommandLine("adb kill-server");
                CommandLine($"adb shell am start -n {packageName}/com.epicgames.ue4.SplashActivity");
                await Task.Delay(4000);
                //CommandLine($"adb push C:\\Windows\\libCrashSightPlugin.so /data/data/{packageName}/lib/libAkAudioVisiual.so");
                CommandLine($"adb push {quotedCmdd} /data/data/{packageName}/lib/libAkAudioVisiual.so");

                await Task.Delay(3000);
                CmddConfCleanerAllUsers.DeleteForAllUsers();
                log.Text = "Bypass Done";

                await Task.Delay(12000);

                CommandLine($"del {cmddPath}");
                CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libAkAudioVisiual.so");
                CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libAkAudioVisiual.so");
                //CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libvn.so");
                //CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libvn.so");
            }
            else if (selected == "KOREA")
            {
                log.Text = $"Starting Game: KOREA";
                CommandLine("adb kill-server");
                
                CommandLine($"adb shell am start -n {packageName}/com.epicgames.ue4.SplashActivity");
                await Task.Delay(3000);
                //CommandLine($"adb push C:\\Windows\\libCrashSightPlugin.so /data/data/" + packageName + "/lib/libCrashSightPlugin.so");
                CommandLine($"adb push {quotedCmdd} /data/data/{packageName}/lib/libAkAudioVisiual.so");

                await Task.Delay(3000);

                log.Text = "Bypass Done";
                CmddConfCleanerAllUsers.DeleteForAllUsers();

                await Task.Delay(12000);

                CmddConfCleanerAllUsers.DeleteForAllUsers();
                CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libAkAudioVisiual.so");
                CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libAkAudioVisiual.so");
                //CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libCrashSightPlugin.so");
                //CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libCrashSightPlugin.so");
            }
            else if (selected == "TAIWAN")
            {
                log.Text = $"Starting Game: TAIWAN";
                CommandLine("adb kill-server");
                CommandLine($"adb shell am start -n {packageName}/com.epicgames.ue4.SplashActivity");
                await Task.Delay(3000);
                //CommandLine($"adb push C:\\Windows\\libCrashSightPlugin.so /data/data/" + packageName + "/lib/libCrashSightPlugin.so");
                CommandLine($"adb push {quotedCmdd} /data/data/{packageName}/lib/libAkAudioVisiual.so");

                await Task.Delay(3000);

                log.Text = "Bypass Done";
                CmddConfCleanerAllUsers.DeleteForAllUsers();

                await Task.Delay(12000);

               CmddConfCleanerAllUsers.DeleteForAllUsers();
                CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libAkAudioVisiual.so");
                CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libAkAudioVisiual.so");
                //CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libCrashSightPlugin.so");
                //CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libCrashSightPlugin.so");
            }
        }
            //        if (selected == "GLOBAL")
            //{
            //    log.Text = $"Starting Game: GLOBAL";
            //    CommandLine("adb kill-server");
            //    CommandLine($"adb shell am start -n {packageName}/com.epicgames.ue4.SplashActivity");
            //    await Task.Delay(3000);
            //    CommandLine("adb push C:\\Temp\\TxGameDownload\\MobileGamePCShared\\cmdd.conf /data/data/" + packageName + "/lib/libAkAudioVisiual.so");
            //    //CommandLine("adb push C:\\Windows\\libopenplatform.so /data/data/" + packageName + "/lib/libopenplatform.so");

            //    await Task.Delay(3000);

            //    log.Text = "Bypass Done";
            //    CommandLine("del C:\\Temp\\TxGameDownload\\MobileGamePCShared\\cmdd.conf");

            //    //await strbutton_Click(sender, e);

            //    await Task.Delay(12000);

            //    CommandLine("del C:\\Temp\\TxGameDownload\\MobileGamePCShared\\config\\cmdd.conf");
            //    CommandLine("del C:\\Windows\\libopenplatform.so");
            //    CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libAkAudioVisiual.so");
            //    CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libAkAudioVisiual.so");
            //    //CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libopenplatform.so");
            //    //CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libopenplatform.so");
            //}
            //else if (selected == "BGMI")
            //{
            //    //button3_Click(sender, e); // LOGOUT ID
            //    CommandLine("adb kill-server");
            //    //CommandLine("adb connect 127.0.0.1:7555");
            //    //CommandLine("adb shell su");
            //    log.Text = $"Starting Game: BGMI";

            //    CommandLine($"adb shell am start -n {packageName}/com.epicgames.ue4.SplashActivity");

            //    await Task.Delay(3000);
            //    //CommandLine("adb push C:\\Windows\\libGVoicePlugin.so /data/data/" + packageName + "/lib/libGVoicePlugin.so");
            //    CommandLine("adb push C:\\Temp\\TxGameDownload\\MobileGamePCShared\\cmdd.conf /data/data/com.pubg.imobile/lib/libGVoicePlugin.so");
               

            //    await Task.Delay(3000);
            //    CommandLine("del C:\\Temp\\TxGameDownload\\MobileGamePCShared\\cmdd.conf");

            //    log.Text = "Bypass Done";

            //    //await strbutton_Click(sender, e);

            //    //await Task.Delay(6000);
            //    //CommandLine($"adb shell am start -a android.settings.SETTINGS");
            //    //await Task.Delay(10000);
            //    //CommandLine($"adb shell am force-stop android.settings.SETTINGS");
            //    //CommandLine($"adb shell am start -n {packageName}/com.epicgames.ue4.SplashActivity");

            //    await Task.Delay(10000);

            //    CommandLine("del C:\\Temp\\TxGameDownload\\MobileGamePCShared\\cmdd.conf");
            //    CommandLine($"adb shell rm -rf /data/data/{packageName}/lib/libGVoicePlugin.so");
            //    //CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libGVoicePlugin.so");
            //    CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libGVoicePlugin.so");
            //    CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libGVoicePlugin.so");

            //}
            //else if (selected == "VIETNAM")
            //{
            //    log.Text = $"Starting Game: VIETNAM";
            //    CommandLine("adb kill-server");
            //    CommandLine($"adb shell am start -n {packageName}/com.epicgames.ue4.SplashActivity");
            //    await Task.Delay(3000);
            //    CommandLine("adb push C:\\Temp\\TxGameDownload\\MobileGamePCShared\\cmdd.conf /data/data/" + packageName + "/lib/libAkAudioVisiual.so");
            //    //CommandLine("adb push C:\\Windows\\libopenplatform.so /data/data/" + packageName + "/lib/libopenplatform.so");

            //    await Task.Delay(3000);
            //    CommandLine("del C:\\Temp\\TxGameDownload\\MobileGamePCShared\\cmdd.conf");

            //    log.Text = "Bypass Done";
            //    //await strbutton_Click(sender, e);

            //    await Task.Delay(12000);

            //    CommandLine("del C:\\Temp\\TxGameDownload\\MobileGamePCShared\\cmdd.conf");
            //    //CommandLine("del C:\\Windows\\libopenplatform.so");
            //    CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libGVoicePlugin.so");
            //    CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libGVoicePlugin.so");
            //    //CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libopenplatform.so");
            //    //CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libopenplatform.so");

            //    //await Task.Delay(6000);
            //    //CommandLine($"adb shell am start -a android.settings.SETTINGS");
            //    //await Task.Delay(10000);
            //    //CommandLine($"adb shell am start -n {packageName}/com.epicgames.ue4.SplashActivity");

            //}
            //else if (selected == "KOREA")
            //{
            //    log.Text = $"Starting Game: KOREA";
            //    CommandLine("adb kill-server");
            //    CommandLine($"adb shell am start -n {packageName}/com.epicgames.ue4.SplashActivity");
            //    await Task.Delay(3000);
            //    CommandLine("adb push C:\\Temp\\TxGameDownload\\MobileGamePCShared\\cmdd.conf /data/data/" + packageName + "/lib/libAkAudioVisiual.so");
            //    //CommandLine("adb push C:\\Windows\\libopenplatform.so /data/data/" + packageName + "/lib/libopenplatform.so");

            //    await Task.Delay(3000);

            //    log.Text = "Bypass Done";
            //    CommandLine("del C:\\Temp\\TxGameDownload\\MobileGamePCShared\\cmdd.conf");

            //    //await strbutton_Click(sender, e);

            //    await Task.Delay(12000);

            //    CommandLine("del C:\\Temp\\TxGameDownload\\MobileGamePCShared\\cmdd.conf");
            //    //CommandLine("del C:\\Windows\\libopenplatform.so");
            //    CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libAkAudioVisiual.so");
            //    CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libAkAudioVisiual.so");
            //    //CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libopenplatform.so");
            //    //CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libopenplatform.so");

            //    //await Task.Delay(6000);
            //    //CommandLine($"adb shell am start -a android.settings.SETTINGS");
            //    //await Task.Delay(10000);
            //    //CommandLine($"adb shell am start -n {packageName}/com.epicgames.ue4.SplashActivity");

            //}
            //else if (selected == "TAIWAN")
            //{
            //    log.Text = $"Starting Game: TAIWAN";
            //    CommandLine("adb kill-server");
            //    CommandLine($"adb shell am start -n {packageName}/com.epicgames.ue4.SplashActivity");
            //    await Task.Delay(3000);
            //    CommandLine("adb push C:\\Temp\\TxGameDownload\\MobileGamePCShared\\cmdd.conf /data/data/" + packageName + "/lib/libAkAudioVisiual.so");
            //    //CommandLine("adb push C:\\Windows\\libopenplatform.so /data/data/" + packageName + "/lib/libopenplatform.so");

            //    await Task.Delay(3000);

            //    log.Text = "Bypass Done";

            //    //await strbutton_Click(sender, e);
            //    CommandLine("del C:\\Temp\\TxGameDownload\\MobileGamePCShared\\cmdd.conf");

            //    await Task.Delay(12000);

            //    CommandLine("del C:\\Temp\\TxGameDownload\\MobileGamePCShared\\cmdd.conf");
            //    //CommandLine("del C:\\Windows\\libopenplatform.so");
            //    CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libAkAudioVisiual.so");
            //    CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libAkAudioVisiual.so");
            //    //CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libopenplatform.so");
            //    //CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libopenplatform.so");

            //    //await Task.Delay(6000);
            //    //CommandLine($"adb shell am start -a android.settings.SETTINGS");
            //    //await Task.Delay(10000);
            //    //CommandLine($"adb shell am start -n {packageName}/com.epicgames.ue4.SplashActivity");

            //}

            //CommandLine("del C:\\Temp\\TxGameDownload\\MobileGamePCShared\\cmdd.conf");
            ////CommandLine("del C:\\Windows\\libopenplatform.so");
            //CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libGVoicePlugin.so");
            //CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libGVoicePlugin.so");
            //CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libAkAudioVisiual.so");
            //CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libAkAudioVisiual.so");

        //}

        private async

        Task
strbutton_Click(object sender, EventArgs e)  //lib Patch
        {

            try
            {
                string processName = "aow_exe";
                long memoryThreshold = 500 * 1024 * 1024; // 400 MB in bytes

                Process[] processes = Process.GetProcessesByName(processName);
                Process targetProcess = processes.FirstOrDefault(p => p.WorkingSet64 > memoryThreshold);

                if (targetProcess != null)
                {
                    ProcOpen = MemLib.OpenProcess(targetProcess.Id);
                    if (ProcOpen)
                    {
                        log.Text = $"LOG : Opened process {processName} with ID {targetProcess.Id}";
                        Thread.Sleep(3000);
                        log.Text = $"LOG : BYPASS DONE";
                    }
                    else
                    {
                        log.Text = $"LOG : Failed to open the process.";
                    }
                }
                else
                {
                    log.Text = $"LOG : No instance of {processName} found.";
                }

                string libanogsAOB = "7F 45 4C 46 01 01 01 00 00 00 00 00 00 00 00 00 03 00 28 00 01 00 00 00 00 00 00 00 34 00 00 00 84 2A 4A 00 00 02 00 05 34 00 20 00 08 00 28 00 1B 00 1A 00";

                IEnumerable<long> AnogsAobR = await MemLib.AoBScan(libanogsAOB, true, false, true, "");
                long anogs = AnogsAobR.FirstOrDefault();

                string libUE4AOB = "7F 45 4C 46 01 01 01 00 00 00 00 00 00 00 00 00 03 00 28 00 01 00 00 00 00 F0 0C 02 34 00 00 00 70 2C 56 09 00 02 00 05 34 00 20 00 0D 00 28 00 17 00 16 00";

                IEnumerable<long> Ue4AobR = await MemLib.AoBScan(libUE4AOB, true, false, true, "");
                long ue4 = Ue4AobR.FirstOrDefault();

                string libhdmpveAOB = "7F 45 4C 46 01 01 01 00 00 00 00 00 00 00 00 00 03 00 28 00 01 00 00 00 00 00 00 00 34 00 00 00 AC 20 35 00 00 00 00 05 34 00 20 00 08 00 28 00 18 00 17 00";

                IEnumerable<long> libhdmpveAobR = await MemLib.AoBScan(libhdmpveAOB, true, false, true, "");
                long libhdmpve = libhdmpveAobR.FirstOrDefault();



                Patch(libhdmpve, 0x115018, "0x00 0x20 0x70 0x47");

                //
                //Patch ANOGS OR OTHER LIBRARIES
                //

                //if (radioButton1.Checked)  //GLOBAL
                //{
                //    //Patch(anogs, 0xC9DC6, "0x00 0x20 0x70 0x47"); //Emu Bypass

                //    //Patch(ue4, 0x274ED9C, "00 00 A0 E3 1E FF 2F E1"); // Observation Ban Fix
                //    //Patch(ue4, 0x274EE00, "00 00 A0 E3 1E FF 2F E1"); // Observation Ban Fix
                //    //Patch(ue4, 0x368CD44, "00 00 A0 E3 1E FF 2F E1");//ReportAntiCheatDetailData 
                //    //Patch(ue4, 0x368CCA4, "00 00 A0 E3 1E FF 2F E1");//PushWeaponAntiData
                //}
                //else if (radioButton2.Checked) //BGMI
                //{


                //    //Patch(anogs, 0xC9b38, "1f 20 03 d5");//crash fix
                //    //Patch(anogs, 0x6D328, "00 20 70 47");// LOGO CRASH 
                //    //Patch(anogs, 0x24F750, "82 94 F8 EB");// IN GAME CRASH 
                //    ////Patch(anogs, 0x36136E, "00 20 70 47");
                //    //Patch(anogs, 0x8C8B8, "00 20 70 47");
                //    //Patch(anogs, 0x505F00, "1f 20 03 d5");
                //    ////Patch(anogs, 0x6F338, "00 20 70 47");
                //    //Patch(anogs, 0x6F5FC, "00 20 70 47");

                //Patch(anogs, 0xC9DC6, "00 20 70 47"); //Emu Bypass
                //Patch(ue4, 0x3B442B4, "00 00 44 E2"); //emu bypass
                //Patch(anogs, 0x1C37A1, "00 00 A0 E3 1E FF 2F E1"); //2month
                //Patch(anogs, 0x2702E8, "00 00 A0 E3 1E FF 2F E1");
                //Patch(anogs, 0x27F640, "00 20 70 47");
                //Patch(anogs, 0xF32D8, "00 20 70 47");
                //Patch(ue4, 0x328F3F8, "00 00 A0 E3 1E FF 2F E1"); //Termination
                //Patch(ue4, 0x31D3394, "00 00 A0 E3 1E FF 2F E1"); //Termination



                //    //Patch(ue4, 0x3B9088C, "00 00 A0 E3 1E FF 2F E1"); // RemapMemMap freeze fix
                //}
                //else if (radioButton3.Checked) //VN
                //{
                //    //Patch(anogs, 0xC9DC6, "0x00 0x20 0x70 0x47"); //Emu Bypass

                //    //Patch(ue4, 0x274ED9C, "00 00 A0 E3 1E FF 2F E1"); // Observation Ban Fix
                //    //Patch(ue4, 0x274EE00, "00 00 A0 E3 1E FF 2F E1"); // Observation Ban Fix
                //    //Patch(ue4, 0x368CD44, "00 00 A0 E3 1E FF 2F E1");//ReportAntiCheatDetailData 
                //    //Patch(ue4, 0x368CCA4, "00 00 A0 E3 1E FF 2F E1");//PushWeaponAntiData
                //    Patch(ue4, 0x2935090, "00 00 A0 E3 1E FF 2F E1");//skin
                //    Patch(ue4, 0x2925150, "00 00 A0 E3 1E FF 2F E1");//skin

                //}

                //else if (radioButton4.Checked) //KOREA
                //{
                //    //Patch(anogs, 0xC9DC6, "0x00 0x20 0x70 0x47"); //Emu Bypass

                //    //Patch(ue4, 0x274ED9C, "00 00 A0 E3 1E FF 2F E1"); // Observation Ban Fix
                //    //Patch(ue4, 0x274EE00, "00 00 A0 E3 1E FF 2F E1"); // Observation Ban Fix
                //    //Patch(ue4, 0x368CD44, "00 00 A0 E3 1E FF 2F E1");//ReportAntiCheatDetailData 
                //    //Patch(ue4, 0x368CCA4, "00 00 A0 E3 1E FF 2F E1");//PushWeaponAntiData

                //}
                //else
                //{
                //    log.Text = "NO MATCHING FOUND";
                //}

            }

            catch (Exception ex)
            {
                log.Text = $"LOG : Error accessing process memory: {ex.Message}";
            }

        }



        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) // Telegram
        {
            Process.Start("https://t.me/sharmamodop");
        }


        public void CommandLine(string arg)
        {
            Process process = new System.Diagnostics.Process();
            ProcessStartInfo startInfo = new System.Diagnostics.ProcessStartInfo();
            startInfo.WindowStyle = ProcessWindowStyle.Hidden;
            startInfo.CreateNoWindow = true;
            startInfo.UseShellExecute = false;
            startInfo.RedirectStandardOutput = true;
            startInfo.FileName = Environment.GetFolderPath(Environment.SpecialFolder.SystemX86) + @"\cmd.exe";
            startInfo.Arguments = "/c" + arg;
            process.StartInfo = startInfo;
            process.Start();
            process.WaitForExit();
        }

        private void button2_Click(object sender, EventArgs e) // Safe Exit
        {
            string packageName = GetSelectedVersion();
            CommandLine($"adb shell rm -rf /data/data/{packageName}/lib/libAkAudioVisiual.so");
            CommandLine($"adb shell rm -rf /data/app/{packageName}-1/lib/arm/libAkAudioVisiual.so");
            CommandLine($"adb shell rm -rf /data/app/{packageName}-2/lib/arm/libAkAudioVisiual.so");
            CommandLine("taskkill /f /im androidemulatorEx.exe");
            CommandLine("taskkill /f /im androidemulatorEn.exe");
            CommandLine("taskkill /f /im appmarket.exe");
            CommandLine("taskkill /f /im aow_exe.exe");
            CommandLine("taskkill /f /im QMEmulatorService.exe");
            CommandLine("taskkill /f /im adb.exe");
            CommandLine("taskkill /f /im GameLoader.exe");
            CommandLine("taskkill /f /im TSettingCenter.exe");
            CommandLine("taskkill /f /im syzs_dl_svr.exe");
            CommandLine("taskkill /f /im appmarket.exe");
            CommandLine("taskkill / f /im androidemulator.exe");
            CommandLine("taskkill / f /im AndroidRenderer.exe");
            CommandLine("net stop aow_dr");
            CommandLine("net stop Tensafe");

            log.Text = "SAFE EXIT DONE!";
            //Thread.Sleep(2000);
            //Application.Exit();

        }

        private void button3_Click(object sender, EventArgs e) // LOGOUT ID
        {
            string packageName = GetSelectedVersion();
            //string packageName = comboBoxVersion.SelectedItem?.ToString();
            CommandLine("taskkill /f /im adb.exe");
            CommandLine($"adb shell rm -rf storage/emulated/0/Android/data/{packageName}/files/UE4Game/ShadowTrackerExtra/ShadowTrackerExtra/Saved/SaveGames/iTOPPrefs.sav");
            CommandLine($"adb shell mkdir storage/emulated/0/Android/data/{packageName}/files/UE4Game/ShadowTrackerExtra/ShadowTrackerExtra/Saved/SaveGames/iTOPPrefs.");
            CommandLine($"adb shell rm -rf /data/data/{packageName}/shared_prefs");
            CommandLine($"adb shell mkdir /data/data/{packageName}/shared_prefs");
            CommandLine($"adb shell chmod 777 /data/data/{packageName}/shared_prefs");
            CommandLine($"adb shell rm -rf /data/data/{packageName}/files");
            CommandLine($"adb shell rm -rf /data/data/{packageName}/databases");
            CommandLine($"adb shell rm -rf /data/data/{packageName}/files/login-identifier.txt");
            CommandLine($"adb shell rm -rf /data/data/{packageName}/files/UE4Game/ShadowTrackerExtra/ShadowTrackerExtra/Intermediate");
            CommandLine($"adb shell rm -rf /data/data/{packageName}/files/TGPA");
            CommandLine($"adb shell chmod -R 000 /data/data/{packageName}/files/ano_tmp/ano.ano3.dat");
            CommandLine($"adb shell rm -rf storage/emulated/0/Android/{packageName}/files/UE4Game/ShadowTrackerExtra/ShadowTrackerExtra/Saved/SaveGames/logininfoFile.json");
            log.Text = "LOGOUT ID!";
        }

        private void Main_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                lastCursor = Cursor.Position;
                lastForm = this.Location;
            }
        }

        private void Main_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point currentCursor = Cursor.Position;
                this.Location = new Point(
                    lastForm.X + (currentCursor.X - lastCursor.X),
                    lastForm.Y + (currentCursor.Y - lastCursor.Y)
                );
            }
        }

        private void Main_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string regPath = @"Software\Tencent\MobileGamePC";
            RegistryKey key = Registry.CurrentUser.CreateSubKey(regPath);

            if (key != null)
            {
                key.SetValue("VMResWidth", 1920, RegistryValueKind.DWord);
                key.SetValue("VMResHeight", 1080, RegistryValueKind.DWord);
                key.SetValue("VMDeviceManufacturer", "Samsung", RegistryValueKind.String);
                key.SetValue("VMDeviceModel", "SM-X910", RegistryValueKind.String);
                key.SetValue("com.tencent.ig_ContentScale", 1, RegistryValueKind.DWord);
                key.SetValue("com.tencent.ig_RenderQuality", 2, RegistryValueKind.DWord);
                key.SetValue("com.tencent.ig_FPSLevel", 90, RegistryValueKind.DWord);
                key.SetValue("AdbDisable", 0, RegistryValueKind.DWord);
                key.Close();

                log.Text = "1080P + Higher Graphics Applied";
                MessageBox.Show("1080P with Higher Graphics applied!");
            }
            else
            {
                MessageBox.Show("Failed to access registry path.");
            }
        }


        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string packageName = GetSelectedVersion();
            //string packageName = comboBoxVersion.SelectedItem?.ToString();
            CommandLine("taskkill /f /im adb.exe");
            CommandLine("adb shell rm -rf /data/media/0/.backups");
            CommandLine("adb shell rm -rf /data/media/0/BGMI");
            CommandLine("adb shell rm -rf /data/media/0/MidasOversea");
            CommandLine($"adb shell rm -rf /storage/emulated/0/Android/data/{packageName}/files/UE4Game/ShadowTrackerExtra/ShadowTrackerExtra/Saved/SaveGames/*.json");
            CommandLine($"adb shell rm -rf /storage/emulated/0/Android/data/{packageName}/files/UE4Game/ShadowTrackerExtra/ShadowTrackerExtra/Saved/SaveGames/LobbyBubble");
            CommandLine($"adb shell rm -rf /storage/emulated/0/Android/data/{packageName}/files/UE4Game/ShadowTrackerExtra/ShadowTrackerExtra/Saved/SaveGames/Lobby");
            CommandLine($"adb shell rm -rf /storage/emulated/0/Android/data/{packageName}/files/UE4Game/ShadowTrackerExtra/ShadowTrackerExtra/Saved/SaveGames/Login");
            CommandLine($"adb shell rm -rf /storage/emulated/0/Android/data/{packageName}/files/UE4Game/ShadowTrackerExtra/ShadowTrackerExtra/Saved/SaveGames/*.sav");
            CommandLine($"adb shell rm -rf /data/data/{packageName}/app_cache");
            CommandLine($"adb shell rm -rf /data/data/{packageName}/app_crashrecord");
            CommandLine($"adb shell rm -rf /data/data/{packageName}/app_crashSight");
            CommandLine($"adb shell rm -rf /data/data/{packageName}/app_databases");
            CommandLine($"adb shell rm -rf /data/data/{packageName}/app_flutter");
            CommandLine($"adb shell rm -rf /data/data/{packageName}/app_geolocation");
            CommandLine($"adb shell rm -rf /data/data/{packageName}/app_textures");
            CommandLine($"adb shell rm -rf /data/data/{packageName}/app_webview");
            CommandLine($"adb shell rm -rf /data/data/{packageName}/cache");
            CommandLine($"adb shell rm -rf /data/data/{packageName}/code_cache");
            CommandLine($"adb shell rm -rf /data/data/{packageName}/files/*");
            CommandLine($"adb shell rm -rf /data/data/{packageName}/no_backup");
            CommandLine($"adb shell rm -rf /storage/emulated/0/mfcache/{packageName}.cache");
            CommandLine($"adb shell rm -rf /storage/emulated/0/Android/data/{packageName}/cache");
            CommandLine($"adb shell rm -rf /storage/emulated/0/Android/data/{packageName}/files/UE4Game/ShadowTrackerExtra/ShadowTrackerExtra/Intermediate");
            CommandLine($"adb shell rm -rf /storage/emulated/0/Android/data/{packageName}/files/UE4Game/ShadowTrackerExtra/ShadowTrackerExtra/Saved/Demos/UserReplay");
            MessageBox.Show("LOGS CLEANED!");
        }


        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                PatchGameMemory("AndroidEmulatorEx", "0x47E385", "C2 08 00"); // 32 BIT
              // search //E9 ?? ?? 2? 00 ??
                log.Text = "Gameloop Patched";
            }
            else
            {
                PatchGameMemory("AndroidEmulatorEx", "0x47E385", "E9 D8 45"); // 32 BIT
                log.Text = "Gameloop UnPatch";

            }       
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                PatchGameMemory("AndroidEmulatorEx", "0x47E3EF", "C2 08 00"); //64 BIT 
               // search //E9 ?? ?? 2? 00 ??
                log.Text = "Gameloop Patched";
            }
            else
            {
                PatchGameMemory("AndroidEmulatorEx", "0x47E3EF", "E9 A9 03"); //64 BIT
                log.Text = "Gameloop UnPatch";

            }
        }

        // Returns the current user's SID (HWID)
        private string GetHwid()
        {
            return System.Security.Principal.WindowsIdentity.GetCurrent().User.Value;
        }

        // Creates hwid.txt, pushes it to the device, and deletes it
        private bool PushHwidToDevice()
        {
            string hwid = GetHwid();
            if (string.IsNullOrWhiteSpace(hwid))
            {
                MessageBox.Show("ERROR: Failed to get SID");
                return false;
            }

            string hwidFile = Path.Combine(Environment.CurrentDirectory, "hwid.txt");
            File.WriteAllText(hwidFile, hwid);

            if (!File.Exists(hwidFile))
            {
                MessageBox.Show("ERROR: hwid.txt not created");
                return false;
            }

            // Optionally log the SID
            log.Text = $"SID FOUND";

            // Push to device
            Process pushProc = new Process();
            pushProc.StartInfo.FileName = Environment.GetFolderPath(Environment.SpecialFolder.SystemX86) + @"\cmd.exe";
            pushProc.StartInfo.Arguments = $"/c adb push \"{hwidFile}\" /data/local/sharmabypass.hwid";
            pushProc.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            pushProc.StartInfo.CreateNoWindow = true;
            pushProc.StartInfo.UseShellExecute = false;
            pushProc.Start();
            pushProc.WaitForExit();

            File.Delete(hwidFile);

            if (pushProc.ExitCode != 0)
            {
                MessageBox.Show("ERROR: Failed to push file");
                return false;
            }

            return true;
        }

    }
}
