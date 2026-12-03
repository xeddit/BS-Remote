<div align="center">

# BADSECTOR - BS-Remote Studio

### Cloud-Hosted Workstation Management, Remote IT Support & Fleet Automation

[![Hosting](https://img.shields.io/badge/Hosted%20On-Badsector%20Private%20Cloud-0a0a0a?style=for-the-badge&logo=icloud&logoColor=D0FE01)](https://badsector.cc)
[![Zero Trace](https://img.shields.io/badge/Network-Zero--Trace%20%7C%20No%20Port%20Forwarding-0a0a0a?style=for-the-badge&logo=bitwarden&logoColor=D0FE01)](https://badsector.cc)
[![Platform](https://img.shields.io/badge/Platform-Windows%20Desktop-0a0a0a?style=for-the-badge&logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCIgZmlsbD0iI0QwRkUwMSI%2BPHBhdGggZD0iTTIgMmg5LjV2OS41SDJWMnptMTAuNSAwSDIydjkuNWgtOS41VjJ6TTIgMTIuNWg5LjVWMjJIMnYtOS41em0xMC41IDBIMjJWMjJoLTkuNXYtOS41eiIvPjwvc3ZnPg%3D%3D)](https://badsector.cc)
[![Agent](https://img.shields.io/badge/Agent%20Size-~55%20KB%20Lightweight%20.EXE-D0FE01?style=for-the-badge&logo=fastapi&logoColor=D0FE01)](https://badsector.cc)

<p align="center">
  <b>Control, support, and maintain Windows computers from anywhere, with zero router setup.</b><br/>
  Hosted on <b>Badsector's private cloud</b> for <b>zero-trace operation</b> and <b>no port forwarding</b>. Manage multiple workstation clouds, stream live screens, transfer files, talk via voice intercom, deploy software, recover credentials, run programs in memory, compile snippets in the built-in IDE, and automate maintenance from one clean dashboard.
</p>

<p align="center">
  <a href="#why-bs-remote">Why BS-Remote</a> &bull;
  <a href="#cloud-fleet--team-access">Cloud Fleet</a> &bull;
  <a href="#4-step-agent-builder">Agent Builder</a> &bull;
  <a href="#all-features--tools">All Features</a> &bull;
  <a href="#add-on-modules--quick-tasks">Plugins &amp; Quick Tasks</a> &bull;
  <a href="#privacy--safety">Privacy &amp; Safety</a>
</p>

<br/>

<img src="bs_remote_demo.gif" alt="BS-Remote Studio - Main Dashboard" width="100%" />

</div>

---

## Why BS-Remote?

Most remote management tools force you to open ports on your router, configure dynamic DNS, expose your home or office IP address, or deal with bloated installers.

**BS-Remote Studio** is built to work out of the box anywhere:

- **Hosted on Badsector's Private Cloud:** All connections between your dashboard and managed computers are relayed through Badsector's private cloud servers. Your own IP address and local network stay completely hidden (**zero-trace**).
- **No Port Forwarding Required:** Works instantly behind home routers, company firewalls, VPNs, and mobile hotspots. No firewall rules, no router changes, and no local server setup needed.
- **Ultra-Light Agent (~55 KB):** Builds a tiny `.exe` agent tailored to your cloud. Heavy diagnostic tools are downloaded only when you actually need them, keeping every workstation fast and clean.
- **Everything in One Place:** Live desktop viewing & control, two-way file transfer, remote terminal, voice intercom, software deployment, credential recovery, in-memory execution, a built-in C# IDE compiler, hardware/license checks, and scheduled fleet automation in one dark Obsidian + Neon Lime interface.

---

## Cloud Fleet & Team Access

Organize your computers into separate **Clouds** (for example: *Office*, *Developers*, *Reception*, or *Home Lab*):

- **Up to 10 Isolated Clouds:** Create dedicated cloud workspaces (`CLD-XXXXXX`), each with its own unique access token, department tag, and description.
- **Team Sharing (Cloud ID + Password):** Optionally enable Shared Access so other trusted admins can join a cloud using its Cloud ID and password to manage the same computers together.
- **Instant Alerts (Discord & Telegram):** Get notified automatically whenever a workstation connects or goes offline.
- **Online & Offline Overview:** See live status, username, PC name, Windows version, IP address, group tag, CPU/RAM usage, and free disk space at a glance. Select one computer, multiple computers, or **All** at once.
- **Cloud Telemetry & History:** Built-in charts and event logs showing executed actions, network reconnects, and automatic recovery events over the last 4 hours.

<!-- Optional Cloud Fleet Screenshot:
<div align="center">
  <img src="https://i.imgur.com/YOUR_CLOUD_FLEET_IMAGE.png" alt="BS-Remote Cloud Fleet" width="90%" />
</div>
-->

---

## 4-Step Agent Builder

Create a custom agent `.exe` for any cloud in under a minute, with no coding required:

1. **Identity & Presets:** Pick a ready-made preset (*Stealth Background*, *Fast 2s Support*, or *Developer Debug Console*) and customize the app name, company, version, description, and `.exe` filename with a live desktop icon preview.
2. **Behavior & Custom Icon:** Choose how the agent behaves:
   - Run silently in the background or show a live diagnostic console window.
   - Auto-start when Windows logs in and copy itself into a clean local folder.
   - Request Administrator rights (required for locking USB storage).
   - Set sync speed (`2-60s`), startup delay (`0-60s`), and embed any `.ico` or `.png`/`.jpg` image as the app icon (automatically converted to `.ico`).
3. **Updates & Add-On Plugins:** Decide whether built-in tasks run completely offline or auto-update from the cloud, and choose which optional add-on modules the agent is allowed to download when needed (either **on demand** or **preloaded at startup**).
4. **One-Click Build:** Compiles your ready-to-run `~55 KB` agent `.exe` and links it to your selected cloud automatically.

<!-- Optional Stub Builder Screenshot:
<div align="center">
  <img src="https://i.imgur.com/YOUR_STUB_BUILDER_IMAGE.png" alt="BS-Remote 4-Step Agent Builder" width="90%" />
</div>
-->

---

## All Features & Tools

Every feature is cleanly organized into **7 workstation categories** plus a **Built-In IDE Compiler**. Tools that support scheduling can run **once**, **after a delay**, **a set number of times**, or **in a loop**.

### 1. Visuals & Screen Control
| Feature | What It Does |
| :--- | :--- |
| **Live Screen & Remote Control** | Watch the workstation screen in real time with adjustable quality (`Fast 35%`, `Balanced 55%`, `Ultra 80%`) or high-FPS **Instant Stream**, switch between monitors, save snapshots, and optionally take control of mouse clicks, scroll, and keyboard typing (plus quick shortcuts like `Win`, `Alt+F4`, `Ctrl+C/V`, `Alt+Tab`). |
| **Screen Lock** | Covers the workstation screen with a fullscreen lock overlay showing your custom title, message, and an optional emergency unlock PIN. |
| **Opener** | Opens any app, folder, website URL, or pre-filled Notepad message on the computer. Includes a **Scan Installed Apps** button to browse and launch any installed program. |
| **Taskbar Control Studio** | Hide or show the Windows taskbar, switch icon alignment (left or center), and restart `explorer.exe`. |
| **Desktop Icons & Clean Desk** | Temporarily hide or restore desktop icons for clean presentations without deleting any files. |
| **Theme & Transparency Sync** | Switch Windows between Dark Mode and Light Mode and toggle window transparency effects remotely. |
| **Corporate Wallpaper Studio** | Set a custom desktop wallpaper across selected computers using any PNG/JPG image URL. |
| **Window Manager** | List all open application windows and minimize, maximize, restore, or close frozen programs. |
| **Multi-Monitor & Display Control** | Scan connected screens (resolution, layout, primary monitor) and put monitors to sleep or wake them up. |
| **Brightness Control** | Adjust screen brightness (`10%-100%`) remotely with quick preset buttons. |
| **Cursor & Window Animations** | Switch to a large presentation cursor (`64px` / `32px`) and toggle Windows UI animations on or off. |
| **Remote Laser Pointer** | Click anywhere on a live screen preview to flash a glowing Neon Lime target ring on the user's screen during support, without taking over their mouse. |
| **Kiosk / Focus Mode** | Open a fullscreen Microsoft Edge kiosk page (great for dashboards, reception screens, or status monitors). |
| **Quick Snapshot & Pixel Inspector** | Grab a full-resolution PNG screenshot or inspect the exact screen coordinates and `HEX`/`RGB` color under the remote cursor. |

### 2. Hardware, System Info & Fleet Ops
| Feature | What It Does |
| :--- | :--- |
| **Hardware & Info** | Shows OS edition, decoded **Windows Product Key** (one-click copy), CPU model, live CPU/RAM/Disk meters, uptime, HWID, IP geolocation, local user accounts, and active network connections (`netstat`), with `.txt`/`.json` report export. |
| **Native Process Manager** | Live searchable list of running programs showing `PID` and RAM usage (`MB`), allowing you to close frozen processes or restart `explorer.exe`. |
| **Task Manager Launcher** | Opens Windows Task Manager and System Information (`msinfo32`) directly on the workstation. |
| **BitLocker & Disk Health** | Checks drive free space, BitLocker encryption status, and physical drive S.M.A.R.T. health, temperature, and wear level. |
| **Managed Functions** | Run ready-made corporate maintenance tasks (offline built-in or synced dynamically from Badsector Cloud). |
| **On-Demand Modules** | Run specialized diagnostic add-on plugins on the workstation without bloating the base agent file. |
| **Groups & Broadcast** | Assign custom group tags to PCs (e.g., `Office`, `Dev`, `Reception`) and send commands to an entire group in one click. |
| **Task Scheduler (Fleet)** | Schedule recurring tasks to run automatically across a group or cloud on a set minute interval. |
| **Audit Log** | View the last 100 actions across your cloud: who ran what command, when, and on which workstation. |
| **Resource Alerts** | Set automatic warning thresholds for low disk space, high RAM, high CPU, or offline PCs, with optional Discord Webhook notifications. |
| **OTA Agent Update** | Publish a new verified agent version (`SHA-256`) and push updates remotely to selected computers or the whole cloud. |
| **Ping Sync** | Instantly verify cloud connection latency and refresh live workstation status. |

### 3. Notifications, Chat & Voice
| Feature | What It Does |
| :--- | :--- |
| **Live Chat** | Opens a real-time two-way chat window between you and the person sitting at the computer. |
| **Toast Alert** | Sends a sleek corner notification popup with custom sender, title, message, color theme (`Lime`, `Cyan`, `Critical Red`), and a live preview before sending. |
| **Screen Notice** | Displays a centered alert card on the user's screen with an **Acknowledge** button and color themes (`Lime`, `Amber Warning`, `Critical Red`). |
| **Audio Studio** | Plays built-in alert sounds (*Dual-Tone*, *Office Bell*, *Rising Chime*, *Retro Ping*, *Pulse Alarm*, *Two-Tone Siren*) or any custom `.wav`/`.mp3` URL with volume control. |
| **IT Voice Intercom** | **Push-to-Talk:** record your microphone and play the message directly on the workstation. **Remote Mic Reply:** record audio from the workstation microphone (`15s-2m`) and play or save the reply in the studio, with microphone device selection. |

### 4. System & Power
| Feature | What It Does |
| :--- | :--- |
| **Remote Shell** | Run `CMD` or `PowerShell` commands silently with live output (or open a visible terminal on the PC). Includes 23 one-click presets (network config, Wi-Fi profiles, services, startup apps, DNS flush, etc.), command history, and quick URL launch. |
| **Lock Session** | Locks the Windows user screen immediately (or after a delay/schedule). |
| **Minimize Windows** | Scans open windows so you can minimize a specific app, or minimize the entire desktop (`Win+D`). |
| **Power Control** | Reboot, shut down (with a 5-second countdown), or abort a pending shutdown (`shutdown /a`). |
| **Agent Control** | Push a new `.exe` self-update directly to the agent, restart the agent, disconnect it, or permanently remove the PC from the cloud. |
| **Scheduled Tasks Manager** | View Windows Scheduled Tasks on the target PC, manually run, enable, disable, or create new startup tasks. |
| **Local User Manager** | View local Windows accounts and Administrators, create/delete accounts, reset passwords, or grant/remove Administrator access. |

### 5. Files, Software & USB
| Feature | What It Does |
| :--- | :--- |
| **Dual-Pane File Manager** | Side-by-side browser (`Your PC <-> Remote PC`) with pane swap, folder navigation, file upload/download, remote text file editor (up to 512 KB), remote launch, and file deletion. |
| **Software Deployer** | Send `.exe`, `.msi`, `.ps1`, or `.bat` installers from a URL or your own computer (with one-click silent install flags like `/quiet`, `/S`, `/VERYSILENT`) and run them silently. |
| **USB Control** | Scan connected USB drives, safely eject all removable USB sticks, or lock/unlock USB mass storage ports (requires Admin rights). |
| **Clean Cache** | Clears temporary `%TEMP%` files and flushes the Windows DNS cache in the background. |

### 6. Credentials & Data
| Feature | What It Does |
| :--- | :--- |
| **Password, Cookie & Token Recovery** | Extracts saved passwords, browser cookies, FTP server logins, and session tokens from Chrome, Edge, Brave, Vivaldi, Opera / Opera GX, Firefox, Thunderbird, FileZilla, and other compatible browsers, with quick search, filtering by browser or type, one-click copying, and CSV export. |

### 7. Memory & Execution
| Feature | What It Does |
| :--- | :--- |
| **In-Memory Execution (RunPE)** | Runs `.exe` or `.dll` programs directly inside RAM without saving or running them normally from disk. Supports `.NET` in-memory loading, launching inside a host process (such as `RuntimeBroker.exe`, `svchost.exe`, `notepad.exe`, or `cmd.exe`), or native DLL loading with custom launch arguments and live output. |

### 8. Built-In IDE Compiler
| Feature | What It Does |
| :--- | :--- |
| **IDE Compiler** | Built-in code studio directly inside BS-Remote. Write and name custom **C#** snippets (with syntax highlighting), load ready-made **Templates**, browse **API Docs** and the **API Panel**, sync **Cloud Configs**, and click **Compile & Run** to test or execute code immediately with a live output bar at the bottom. |

<!-- Optional Live Tools Screenshot:
<div align="center">
  <img src="https://i.imgur.com/YOUR_LIVE_TOOLS_IMAGE.png" alt="Live Screen & Dual-Pane File Bridge" width="90%" />
</div>
-->

---

## Add-On Modules & Quick Tasks

### On-Demand Add-On Modules
To keep the agent tiny (`~55 KB`), these 11 modules stay on the Badsector server and are only loaded into memory when used (or preloaded if you enable them in Step 3 of the Builder):

| Module ID | Name | What It Does |
| :--- | :--- | :--- |
| `sysdiag` | **System Diagnostics Pro** | Checks disk health, installed drivers, and environment telemetry |
| `netaudit` | **Network Audit Pro** | Inspects open TCP ports, active listeners, and network adapters |
| `filemgr` | **File Manager** | Fast directory listing and config/log reading & editing (up to 256 KB) |
| `procmon` | **Process & Services** | Top memory processes, kill by PID/name, and Windows services status/restart |
| `inventory` | **Hardware Inventory** | Full workstation hardware, storage, and installed software audit |
| `eventlog` | **Event Viewer Log** | Pulls recent Windows Application & System errors and warnings |
| `landiscover` | **LAN Discovery** | Scans local office network devices (ARP neighbors) and IPv4 interfaces |
| `patchcheck` | **Patch Compliance** | Lists installed Windows KB updates and checks if a reboot is pending |
| `licaudit` | **License & Certs** | Checks Windows/Office activation status and expiring SSL certificates |
| `visualshell` | **Visual Shell Studio** | Powers Taskbar, Desktop Icons, Dark/Light Theme, Wallpaper, and Window Manager |
| `visualpro` | **Visual Pro & Dev** | Powers Multi-Monitor, Brightness, Cursor, PNG Snapshot, Laser Pointer, Kiosk, and Pixel Inspector |

<details>
<summary><b>15 Built-In / Cloud Quick Tasks (Click to expand)</b></summary>
<br/>

| Task ID | What It Does |
| :--- | :--- |
| `sys_health_check` | Checks RAM load, free `C:` space, and uptime |
| `hardware_info` | Reads PC name, Windows version, total RAM, and CPU cores |
| `process_list` | Lists sample running processes and total process count |
| `screen_info` | Lists connected monitors and screen resolutions |
| `net_latency_probe` | Tests DNS connectivity to Badsector Cloud |
| `startup_audit` | Lists programs configured to run at Windows login |
| `disk_cleanup_audit` | Counts temporary files in `%TEMP%` without deleting them |
| `clean_cache` | Deletes old `%TEMP%` files and flushes DNS cache |
| `usb_list` | Lists currently plugged-in removable USB drives |
| `lock_session` | Locks the active Windows user session immediately |
| `minimize_windows` | Minimizes all open desktop windows |
| `power_abort` | Cancels a scheduled shutdown or reboot |
| `restart_explorer` | Restarts Windows Explorer (`explorer.exe`) |
| `toast_notice` | Shows an IT department maintenance notice |
| `audio_chime` | Plays a standard system notification sound |

</details>

<br/>

<div align="center">
  <img src="bs_remote_prev.png" alt="BS-Remote Studio - Preview" width="100%" />
</div>

---

## Privacy & Safety

- **Zero-Trace Cloud Relay:** Because everything routes through **Badsector's private cloud**, there are no direct peer-to-peer connections exposing your personal IP and **no port forwarding** needed on any router.
- **Per-Cloud Security Tokens:** Every cloud and agent signs its communication with a dedicated cloud secret token, and all downloadable add-on modules and updates verify `SHA-256` checksums before running.

---

<div align="center">

### Want to see BS-Remote Studio in action?

Explore the full **BADSECTOR** suite, live previews, and more tools on our website.

<br/>

[![Explore BS-Remote at badsector.cc](https://img.shields.io/badge/EXPLORE%20FULL%20SUITE%20AT-BADSECTOR.CC-D0FE01?style=for-the-badge&labelColor=0a0a0a&logo=rocket&logoColor=D0FE01)](https://badsector.cc)

<br/><br/>

<sub>&copy; BADSECTOR &bull; <a href="https://badsector.cc">badsector.cc</a> &bull; BS-Remote Studio</sub>

</div>
