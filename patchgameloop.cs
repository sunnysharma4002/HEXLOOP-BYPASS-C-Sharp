using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

class Furious_Memory
{
    // Process Access Rights
    const int PROCESS_ALL_ACCESS = 0x1F0FFF;
    const int PROCESS_VM_READ = 0x0010;
    const int PROCESS_VM_WRITE = 0x0020;
    const int PROCESS_VM_OPERATION = 0x0008;

    [DllImport("kernel32.dll")]
    public static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint dwSize, out int lpNumberOfBytesRead);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out int lpNumberOfBytesWritten);

    [DllImport("kernel32.dll")]
    public static extern bool VirtualProtectEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, uint flNewProtect, out uint lpflOldProtect);

    [DllImport("kernel32.dll")]
    public static extern bool CloseHandle(IntPtr hObject);
    public static byte[] StringToByteArray(string hex)
    {
        return hex.Split(' ')
                  .Select(x => Convert.ToByte(x, 16))
                  .ToArray();
    }
    public static void PatchGameMemory(string process, string address, string patchStr)
    {
        IntPtr hProcess = GetProcessHandle(process);
        if (hProcess == IntPtr.Zero)
        {
            Console.WriteLine("Failed to open process.");
            return;
        }

        // Convert hex string address (e.g., "0x0047E385") to IntPtr
        IntPtr address1 = (IntPtr)Convert.ToInt64(address, 16);

        // Convert hex string bytes (e.g., "C2 08 00") to byte array
        byte[] patchBytes = StringToByteArray(patchStr);

        // Change memory protection to allow writing
        ChangeMemoryProtection(hProcess, address1, (uint)patchBytes.Length, 0x40);

        // Write the bytes to memory
        WriteMemory(hProcess, address1, patchBytes);

        // Close handle after patching
        CloseHandle(hProcess);
    }
    public static IntPtr GetProcessHandle(string processName)
    {
        Process[] processes = Process.GetProcessesByName(processName);
        if (processes.Length > 0)
        {
            return OpenProcess(PROCESS_ALL_ACCESS, false, processes[0].Id);
        }
        return IntPtr.Zero;
    }

    public static byte[] ReadMemory(IntPtr hProcess, IntPtr address, uint size)
    {
        byte[] buffer = new byte[size];
        ReadProcessMemory(hProcess, address, buffer, size, out _);
        return buffer;
    }

    public static bool WriteMemory(IntPtr hProcess, IntPtr address, byte[] bytes)
    {
        return WriteProcessMemory(hProcess, address, bytes, (uint)bytes.Length, out _);
    }

    public static bool ChangeMemoryProtection(IntPtr hProcess, IntPtr address, uint size, uint newProtection)
    {
        return VirtualProtectEx(hProcess, address, size, newProtection, out _);
    }

}