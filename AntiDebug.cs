using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace AntiTamper
{
    public static class AntiDebug
    {
        private static readonly string[] badTools =
        {
            "ida", "idag", "idag64", "idaq", "idaq64", "ida64",
            "x64dbg", "x32dbg", "windbg", "ollydbg",
            "fiddler", "charles", "httpdebugger", "httpdebuggerpro",
            "wireshark", "mitmproxy", "burpsuite",
            "cheatengine", "procmon", "processhacker", "process hacker",
            "dnspy", "ilspy", "dotpeek", "de4dot", "simpleassembly",
            "fluxzy", "fluxzy-desktop"
        };

        [DllImport("kernel32.dll")]
        private static extern bool IsDebuggerPresent();

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CheckRemoteDebuggerPresent(IntPtr hProcess, ref bool isDebuggerPresent);

        [DllImport("ntdll.dll", SetLastError = true)]
        private static extern int NtQueryInformationProcess(IntPtr processHandle, int processInformationClass, ref ProcessDebugInfo processInformation, int processInformationLength, ref int returnLength);

        [StructLayout(LayoutKind.Sequential)]
        private struct ProcessDebugInfo
        {
            public int Reserved;
            public int Debugging;
        }

        private const int ProcessDebugPort = 7;
        private const int ProcessDebugObjectHandle = 30;
        private const int ProcessDebugFlags = 31;

        public static void StartMonitoring()
        {
            Thread t = new Thread(() =>
            {
                while (true)
                {
                    RunFullProtections();
                    Thread.Sleep(1500);
                }
            });
            t.IsBackground = true;
            t.Start();
        }

        public static void RunFullProtections()
        {
            try
            {
                if (Debugger.IsAttached)
                    ShowAlertAndKill("Managed Debugger");

                if (IsDebuggerPresent())
                    ShowAlertAndKill("Native Debugger");

                bool isRemoteDebugged = false;
                if (CheckRemoteDebuggerPresent(Process.GetCurrentProcess().Handle, ref isRemoteDebugged))
                {
                    if (isRemoteDebugged)
                        ShowAlertAndKill("Remote Debugger");
                }

                ProcessDebugInfo pdi = new ProcessDebugInfo();
                int returnLength = 0;
                int status = NtQueryInformationProcess(Process.GetCurrentProcess().Handle, ProcessDebugPort, ref pdi, Marshal.SizeOf(pdi), ref returnLength);
                if (status == 0 && pdi.Debugging != 0)
                    ShowAlertAndKill("Kernel Debugger");

                CheckDebugTools();
            }
            catch { }
        }

        public static void CheckDebugTools()
        {
            try
            {
                var procs = Process.GetProcesses();
                foreach (var p in procs)
                {
                    string name = p.ProcessName.ToLowerInvariant();
                    if (badTools.Any(tool => name.Contains(tool)))
                    {
                        ShowAlertAndKill(name);
                    }
                }
            }
            catch { }
        }

        private static void ShowAlertAndKill(string toolName)
        {
            try
            {
                Thread killer = new Thread(() =>
                {
                    try
                    {
                        Thread.Sleep(6000);
                        KillApp();
                    }
                    catch
                    {
                        try { Environment.Exit(0); } catch { }
                    }
                })
                { IsBackground = true };
                killer.Start();

                MessageBox.Show(
                    "Unauthorized Tool Detected: " + toolName,
                    "Security Alert",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch { }
            KillApp();
        }

        private static void KillApp()
        {
            try { Process.GetCurrentProcess().Kill(); }
            catch { try { Environment.Exit(0); } catch { } }
        }
    }

    public static class AntiDump
    {
        [DllImport("kernel32.dll")]
        private static extern bool VirtualProtect(IntPtr lpAddress, uint dwSize, uint flNewProtect, out uint lpflOldProtect);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetModuleHandleA(string lpModuleName);

        [DllImport("kernel32.dll")]
        private static extern bool GetModuleInformation(IntPtr hProcess, IntPtr hModule, out MODULEINFO lpmodinfo, uint cb);

        [StructLayout(LayoutKind.Sequential)]
        private struct MODULEINFO
        {
            public IntPtr lpBaseOfDll;
            public uint SizeOfImage;
            public IntPtr EntryPoint;
        }

        [DllImport("psapi.dll", SetLastError = true)]
        private static extern bool GetModuleInformation(IntPtr hProcess, IntPtr hModule, IntPtr lpmodinfo, uint cb);

        private static bool _initialized = false;

        public static void Initialize()
        {
            if (_initialized) return;
            _initialized = true;

            try
            {
                IntPtr moduleBase = GetModuleHandleA(null);
                if (moduleBase == IntPtr.Zero) return;

                MODULEINFO modInfo = new MODULEINFO();
                if (!GetModuleInformation(Process.GetCurrentProcess().Handle, moduleBase, out modInfo, (uint)Marshal.SizeOf(modInfo)))
                    return;

                byte[] originalPE = new byte[4096];
                Marshal.Copy(moduleBase, originalPE, 0, 4096);

                uint oldProtect;
                VirtualProtect(moduleBase, modInfo.SizeOfImage, 0x04, out oldProtect);

                Thread t = new Thread(() =>
                {
                    while (true)
                    {
                        try
                        {
                            byte[] currentPE = new byte[4096];
                            Marshal.Copy(moduleBase, currentPE, 0, 4096);

                            for (int i = 0; i < 4096; i++)
                            {
                                if (currentPE[i] != originalPE[i])
                                {
                                    Process.GetCurrentProcess().Kill();
                                    return;
                                }
                            }
                        }
                        catch { }
                        Thread.Sleep(3000);
                    }
                });
                t.IsBackground = true;
                t.Start();
            }
            catch { }
        }
    }
}
