# HEXLOOP BYPASS

Advanced emulator bypass tool for PUBG Mobile written in C#.

## Features

- **Multi-Version Support**: Global, BGMI, Vietnam, Korea, Taiwan
- **Anti-Cheat Bypass**: Bypasses emulator detection via ADB library injection
- **HWID Spoofer**: Automatic HWID push for BGMI
- **Memory Patching**: AoB scan and patch running processes
- **Log Cleaner**: Removes traces from emulator and device
- **ID Logout**: Clears saved login data
- **Graphics Config**: 1080P + higher graphics registry patch
- **Safe Exit**: Kills all emulator processes and services
- **Discord RPC**: Rich presence integration
- **Auto-Update**: Checks for updates on startup
- **Anti-Debug/Anti-Dump**: Protection against reverse engineering

## Supported Games

| Version | Package Name |
|---------|-------------|
| GLOBAL | `com.tencent.ig` |
| BGMI | `com.pubg.imobile` |
| VIETNAM | `com.vng.pubgmobile` |
| KOREA | `com.pubg.krmobile` |
| TAIWAN | `com.rekoo.pubgm` |

## Requirements

- Windows 10/11
- .NET Framework 4.7.2
- Gameloop Emulator installed
- Administrator privileges

## Usage

1. Select game version from dropdown
2. Click **Start Emulator** to launch Gameloop
3. Click **Start Game** to inject bypass and launch PUBG Mobile
4. Use **Safe Exit** to cleanly close all processes

### Additional Tools

- **LIB Patch**: Memory scan and patch `aow_exe` process
- **LOGOUT ID**: Clear saved account data
- **LOG CLEANER**: Remove all traces and cache
- **1080P Config**: Apply high-res registry settings
- **Gameloop Patch**: Patch emulator executable (32-bit/64-bit)

## Project Structure

```
HEXLOOP BYPASS C#/
├── MainForm.cs          # Main UI and bypass logic
├── AntiDebug.cs         # Anti-debugging and anti-dump protection
├── KeyAuth.cs           # License authentication
├── UpdateManager.cs     # Auto-update system
├── Memory.cs            # Memory reading/writing utilities
├── AoB.cs               # Array of Bytes scanner
├── CryptoHelper.cs      # Encryption utilities
├── Ed25519.cs           # Digital signature verification
├── patchgameloop.cs     # Gameloop executable patcher
├── Program.cs           # Entry point with Discord RPC
├── Resources/
│   ├── adb.exe          # Android Debug Bridge
│   └── AdbWinApi.dll    # ADB Windows API
└── README.md
```

## Technical Details

### Bypass Method
1. Downloads region-specific `.so` library from CDN
2. Pushes to `%LOCALAPPDATA%\Microsoft\Windows\Caches\cmdd.conf`
3. Uses ADB to push file to `/data/data/<package>/lib/libAkAudioVisiual.so`
4. Game loads modified library on startup, bypassing anti-cheat
5. Cleanup removes injected files after game launch

### Protection Features
- `IsDebuggerPresent()` check
- `CheckRemoteDebuggerPresent()` check
- `NtQueryInformationProcess` kernel debugger detection
- Debug tool process monitoring (IDA, x64dbg, WinDbg, etc.)
- PE header integrity check (anti-dump)

## Disclaimer

This tool is for educational purposes only. Use at your own risk. The authors are not responsible for any bans or consequences.

## License

Private - All Rights Reserved
