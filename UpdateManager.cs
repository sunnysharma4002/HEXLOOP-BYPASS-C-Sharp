using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

public static class UpdateManager
{
    private static readonly string LocalAppDataDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "sharmabypass");
    private static readonly string LocalVersionFile = Path.Combine(UpdateManager.LocalAppDataDir, "LocalVersion.txt");
    private const string CurrentEmbeddedVersion = "4.5.4"; // Current version embedded in this executable

    public static async Task CheckAndUpdateAsync()
    {
        try
        {
            if (!Directory.Exists(UpdateManager.LocalAppDataDir))
                Directory.CreateDirectory(UpdateManager.LocalAppDataDir);
            
            // Always ensure the local version reflects the current embedded version
            string localVersion = CurrentEmbeddedVersion;
            
            // Update or create the version file with current embedded version
            File.WriteAllText(UpdateManager.LocalVersionFile, localVersion);
            
            string remoteVersion = await UpdateManager.GetRemoteVersionAsync();
            
            if (string.IsNullOrWhiteSpace(remoteVersion))
            {
                MessageBox.Show("Failed to fetch remote version info. Update check skipped.", "Update Check", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            // Compare versions: Update only if local version is LESS THAN GitHub version
            int versionComparison = UpdateManager.CompareVersions(remoteVersion, localVersion);
            
            if (versionComparison > 0)
            {
                // Remote version is newer (local < remote) - UPDATE
                int result = (int)MessageBox.Show($"A new version ({remoteVersion}) is available!\nCurrent version: {localVersion}\n\nUpdating automatically...", "HEX LOOP VIP Update", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                //await UpdateManager.DownloadLibraryAsync();
                await UpdateManager.UpdateExecutableAsync();
                File.WriteAllText(UpdateManager.LocalVersionFile, remoteVersion);
            }
            else if (versionComparison == 0)
            {
                // Versions are the same (local == remote) - NO UPDATE
                // Already up-to-date, no action needed
            }
            else
            {
                // Local version is newer (local > remote) - NO UPDATE
                // User has a newer version than what's on GitHub, no action needed
            }
            
            localVersion = (string)null;
            remoteVersion = (string)null;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Update check failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
        }
    }

    private static async Task<string> GetRemoteVersionAsync()
    {
        int maxRetries = 3;
        int retryCount = 0;
        
        while (retryCount < maxRetries)
        {
            try
            {
                using (HttpClient http = new HttpClient())
                {
                    http.Timeout = TimeSpan.FromSeconds(15);
                    http.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) sharmabypass/1.0");
                    
                    string response = await http.GetStringAsync("https://pub-55a93c0fe1564096b6a3c323473ed1b9.r2.dev/versionvip.txt");
                    
                    if (string.IsNullOrWhiteSpace(response))
                    {
                        throw new Exception("Empty response from version server");
                    }
                    
                    string version = response.Trim();
                    
                    // Validate version format
                    if (!version.Contains("."))
                    {
                        throw new Exception($"Invalid version format from server: {version}");
                    }
                    
                    return version;
                }
            }
            catch (TaskCanceledException ex)
            {
                retryCount++;
                if (retryCount >= maxRetries)
                    throw new Exception($"Version check timed out after {maxRetries} retries. Network might be slow.", ex);
                await Task.Delay(1000);
            }
            catch (HttpRequestException ex)
            {
                retryCount++;
                if (retryCount >= maxRetries)
                    throw new Exception("Failed to connect to version server. Check your internet connection.", ex);
                await Task.Delay(1000);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to fetch remote version: {ex.Message}", ex);
            }
        }
        
        throw new Exception("Failed to fetch remote version after all retries");
    }

    private static int CompareVersions(string remote, string local)
    {
        try
        {
            // Normalize versions - remove any 'v' prefix and extra whitespace
            remote = remote.Trim().TrimStart('v', 'V');
            local = local.Trim().TrimStart('v', 'V');
            
            // Try to parse as Version objects
            if (!Version.TryParse(remote, out Version remoteVersion))
            {
                // Fallback: try to split by dots and create a version manually
                var remoteParts = remote.Split('.');
                if (remoteParts.Length >= 2)
                {
                    remoteVersion = new Version($"{remoteParts[0]}.{remoteParts[1]}");
                }
                else
                {
                    throw new Exception($"Invalid remote version format: '{remote}'");
                }
            }
            
            if (!Version.TryParse(local, out Version localVersion))
            {
                // Fallback: try to split by dots and create a version manually
                var localParts = local.Split('.');
                if (localParts.Length >= 2)
                {
                    localVersion = new Version($"{localParts[0]}.{localParts[1]}");
                }
                else
                {
                    throw new Exception($"Invalid local version format: '{local}'");
                }
            }
            
            // Returns: 
            // > 0 if remote > local (update needed)
            // = 0 if remote == local (no update needed)
            // < 0 if remote < local (no update needed)
            return remoteVersion.CompareTo(localVersion);
        }
        catch (Exception ex)
        {
            throw new Exception($"Version comparison failed (remote: '{remote}', local: '{local}'): {ex.Message}", ex);
        }
    }

    
    private static async Task UpdateExecutableAsync()
    {
        string currentExe = Application.ExecutablePath;
        string currentExeDir = Path.GetDirectoryName(currentExe);
        string currentExeName = Path.GetFileName(currentExe);
        string tempExe = Path.Combine(currentExeDir, "temp_update.exe");
        string oldExeBackup = Path.Combine(currentExeDir, "old_" + currentExeName);
        string str = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "sharmabypass");
        string path = Path.Combine(str, "postupdate.flag");
        
        try
        {
            using (HttpClient http = new HttpClient())
            {
                http.Timeout = TimeSpan.FromSeconds(120);
                http.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) sharmabypass/1.0");
                byte[] exeData = await http.GetByteArrayAsync("https://pub-55a93c0fe1564096b6a3c323473ed1b9.r2.dev/HEX%20LOOP%20VIP.vmp.exe");
                
                if (exeData == null || exeData.Length == 0)
                {
                    throw new Exception("Downloaded executable is empty or corrupted.");
                }
                
                File.WriteAllBytes(tempExe, exeData);
            }
            
            if (!File.Exists(tempExe))
            {
                throw new Exception("Failed to save downloaded executable to temporary file.");
            }
            
            if (!Directory.Exists(str))
                Directory.CreateDirectory(str);
            
            File.WriteAllText(path, "updated");
            
            // Create a batch script to properly replace the exe
            string batchScript = Path.Combine(str, "update.bat");
            string batchContent = $@"@echo off
timeout /t 2 /nobreak >nul
taskkill /F /IM ""{currentExeName}"" >nul 2>&1
timeout /t 1 /nobreak >nul
del /F /Q ""{currentExe}"" >nul 2>&1
if exist ""{oldExeBackup}"" del /F /Q ""{oldExeBackup}"" >nul 2>&1
move /Y ""{tempExe}"" ""{currentExe}"" >nul 2>&1
timeout /t 1 /nobreak >nul
start """" ""{currentExe}""
del /F /Q ""{batchScript}"" >nul 2>&1
exit
";
            File.WriteAllText(batchScript, batchContent);
            
            ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", $"/C \"{batchScript}\"")
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                WindowStyle = ProcessWindowStyle.Hidden
            };
            
            Process.Start(psi);
            
            // Give the batch file time to start
            await Task.Delay(500);
            
            Application.Exit();
            Environment.Exit(0);
        }
        catch (Exception ex)
        {
            try { if (File.Exists(tempExe)) File.Delete(tempExe); }
            catch { }
            
            throw new Exception("Executable update failed: " + ex.Message, ex);
        }
    }
}
