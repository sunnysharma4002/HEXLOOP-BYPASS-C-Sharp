using KeyAuth;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace sharmabypass
{
    public partial class Form1 : Form
    {
        private bool isDragging = false;
        private Point lastCursor;
        private Point lastForm;

        private System.Windows.Forms.Timer expiryTimer; // 🔹 Timer for license expiry check
        private DateTime expiryDate; // 🔹 Store expiry date globally

        public Form1()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.MouseDown += Form1_MouseDown;
            this.MouseMove += Form1_MouseMove;
            this.MouseUp += Form1_MouseUp;

            string basePath = AppDomain.CurrentDomain.BaseDirectory;

            File.WriteAllBytes("adb.exe", SHARMABYPASS.Properties.Resources.adb);
            File.WriteAllBytes("AdbWinApi.dll", SHARMABYPASS.Properties.Resources.AdbWinApi);

            string exePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "adb.exe");
            string dllPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "AdbWinApi.dll");
        }



        public static api KeyAuthApp = new api(
            name: "SHARMA BYPASS",
            ownerid: "TwUnt4nq1l",
            secret: "c15a2f70b0a997d80350683658cb07a08244b9cbb64bab0eb784e47670094b4f",
            version: "2.4"

        );

    //public static api KeyAuthApp = new api(
    //name: "SHARMA BYPASS\"",
    //ownerid: "TwUnt4nq1l",
    //secret: "abc78f2187ca61c4139e570842eff250e410e0ef9705fe9d8bebed0b93bf0296",
    //version: "1.0"

//);

        private void Form1_Load(object sender, EventArgs e)
        {

            KeyAuthApp.init();

            // CHECK IF INIT SUCCEEDED - CRITICAL!
            if (!KeyAuthApp.response.success)
            {
                MessageBox.Show(
                    "Failed to connect to license server!\n\n" +
                    "Error: " + KeyAuthApp.response.message + "\n\n" +
                    "Please check your internet connection and try again.",
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                Application.Exit();
                return;
            }


            string licenseFilePath = "C:/sharmabypass.lic";

            if (System.IO.File.Exists(licenseFilePath))
            {
                try
                {
                    string savedKey = System.IO.File.ReadAllText(licenseFilePath).Trim();
                    textBox1.Text = savedKey; // Set the textbox when form loads
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not read license file: " + ex.Message, "Read Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string licenseFilePath = "C:/sharmabypass.lic";
            string newKey = textBox1.Text.Trim();

            try
            {
                System.IO.File.WriteAllText(licenseFilePath, newKey);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving key: " + ex.Message, "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string licenseFilePath = "C:/sharmabypass.lic";
            string key;

            if (System.IO.File.Exists(licenseFilePath))
            {
                key = System.IO.File.ReadAllText(licenseFilePath).Trim();
            }
            else
            {
                key = textBox1.Text.Trim();
            }

            KeyAuthApp.license(key);

            if (KeyAuthApp.response.success)
            {
                // Save if it was manually entered
                if (!System.IO.File.Exists(licenseFilePath))
                {
                    try
                    {
                        System.IO.File.WriteAllText(licenseFilePath, key);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error saving key: " + ex.Message, "File Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                long expiryUnix = long.Parse(KeyAuthApp.user_data.subscriptions[0].expiry);
                expiryDate = DateTimeOffset.FromUnixTimeSeconds(expiryUnix).LocalDateTime;

                if (DateTime.Now >= expiryDate)
                {
                    MessageBox.Show("Your license has expired. The application will now close.", "License Expired", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ExitEmulatorAndApp();
                    Application.Exit();
                    



                    return;
                }

                MessageBox.Show($"License activated!\nExpires on: {expiryDate}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 🔹 Start expiry timer
                expiryTimer = new System.Windows.Forms.Timer();
                expiryTimer.Interval = 60000; // check every 60 seconds
                expiryTimer.Tick += (s, ev) =>
                {
                    if (DateTime.Now >= expiryDate)
                    {
                        MessageBox.Show("Your license has expired. The application will now close.", "License Expired", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        ExitEmulatorAndApp();
                        Application.Exit();
                    }
                };
                expiryTimer.Start();

                MainForm Main = new MainForm();
                this.Hide();
                Main.Show();
            }
            else
            {
                Thread.Sleep(2000);
                MessageBox.Show("Obtain the Key by Clicking the GET KEY Button", "Wrong KEY", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                lastCursor = Cursor.Position;
                lastForm = this.Location;
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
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

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
            }
        }

        private void label4_Click(object sender, EventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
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

        public void ExitEmulatorAndApp()
        {
            CommandLine("taskkill /f /im androidemulatorEx.exe");
            CommandLine("taskkill /f /im androidemulatorEn.exe");
            CommandLine("taskkill /f /im appmarket.exe");
            CommandLine("taskkill /f /im aow_exe.exe");
            CommandLine("taskkill /f /im QMEmulatorService.exe");
            CommandLine("taskkill /f /im RuntimeBroker.exe");
            CommandLine("taskkill /f /im adb.exe");
            CommandLine("taskkill /f /im GameLoader.exe");
            CommandLine("taskkill /f /im TSettingCenter.exe");
            CommandLine("taskkill /f /im syzs_dl_svr.exe");
            CommandLine("taskkill /f /im appmarket.exe");
            CommandLine("taskkill / f /im androidemulator.exe");
            CommandLine("taskkill / f /im AndroidRenderer.exe");
            CommandLine("net stop aow_dr");
            CommandLine("net stop Tensafe");
        }
    }
}