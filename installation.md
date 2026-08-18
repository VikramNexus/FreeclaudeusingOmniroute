# 🚀 Master Installation & Setup Guide: OmniRoute AI Gateway + Claude Code

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-blue?style=for-the-badge&logo=windows)](https://microsoft.com)
[![Node.js](https://img.shields.io/badge/Node.js-v20%2B%20LTS-brightgreen?style=for-the-badge&logo=nodedotjs)](https://nodejs.org)
[![Claude Code](https://img.shields.io/badge/Claude%20Code-CLI%20Ready-purple?style=for-the-badge&logo=anthropic)](https://anthropic.com)
[![License](https://img.shields.io/badge/License-MIT-orange?style=for-the-badge)](#)

Welcome to the **OmniRoute AI Gateway & Claude Code** installation manual! This guide provides an aesthetic, step-by-step walkthrough to clone, configure, and launch OmniRoute on any Windows PC or laptop from scratch.

> [!TIP]
> **What is OmniRoute?**
> OmniRoute is a free, high-speed local AI Gateway server that lets you route Claude Code and other local tools through free tier AI model pools without complex API key setups.

---

## 💻 1. System & Software Prerequisites

Before beginning the installation, ensure your system meets the requirements below:

### Hardware Requirements
| Resource | Minimum Requirement | Recommended |
| :--- | :--- | :--- |
| **Operating System** | Windows 10 (64-bit) | Windows 10 / 11 (64-bit) |
| **RAM (Memory)** | 4 GB | 8 GB or higher |
| **Free Disk Space** | 2 GB | 5 GB |
| **Processor (CPU)** | Dual-Core (Intel i3 / Ryzen 3) | Quad-Core (Intel i5 / Ryzen 5+) |
| **Network** | Active Internet connection | Active Wi-Fi / Ethernet |

### Required Software
1. **Node.js (LTS Version 20+)**: Runs the local gateway server.
   - 📥 **Download Link**: [https://nodejs.org](https://nodejs.org) *(Choose the Recommended LTS Installer)*
2. **Git for Windows**: Required to clone this repository.
   - 📥 **Download Link**: [https://git-scm.com/download/win](https://git-scm.com/download/win)
3. **Windows PowerShell**: Pre-installed on all Windows 10/11 systems.
4. **VS Code (Optional)**: Recommended code editor for Claude Code daily workflow.
   - 📥 **Download Link**: [https://code.visualstudio.com](https://code.visualstudio.com)

---

## 📥 2. Step-by-Step Setup from GitHub Repository

Follow these **6 simple steps** when setting up a fresh computer.

### Step 1: Clone or Download the Repository to `C:\omniroute`

Open **PowerShell** (Search "PowerShell" in Start Menu) and run:

```powershell
# Create folder and clone repository
git clone https://github.com/VikramNexus/FreeclaudeusingOmniroute.git C:\omniroute
Set-Location -Path "C:\omniroute"
```

> [!NOTE]
> If you don't have Git installed, download the repository **ZIP file** from GitHub, extract it, and place all files directly inside `C:\omniroute`.

---

### Step 2: Install & Verify Node.js

Verify that Node.js and `npm` are properly installed on your machine by running:

```powershell
node -v
npm -v
```

*(You should see version output such as `v20.18.0` and `10.8.2`).*

---

### Step 3: Install OmniRoute & Claude Code Globally

Run this single command in PowerShell to install both global dependencies:

```powershell
npm install -g omniroute @anthropic-ai/claude-code --legacy-peer-deps
```

---

### Step 4: Set Permanent Windows Environment Variables

Copy and run this PowerShell script block to permanently set system environment variables. This prevents `/login` or missing path errors forever:

```powershell
[System.Environment]::SetEnvironmentVariable('ANTHROPIC_BASE_URL', 'http://localhost:20128/v1', 'User')
[System.Environment]::SetEnvironmentVariable('ANTHROPIC_API_KEY', 'omniroute', 'User')
[System.Environment]::SetEnvironmentVariable('ANTHROPIC_AUTH_TOKEN', 'omniroute', 'User')
[System.Environment]::SetEnvironmentVariable('ANTHROPIC_MODEL', 'auto', 'User')
[System.Environment]::SetEnvironmentVariable('CLAUDE_CODE_DISABLE_UNKNOWN_MODEL_WINDOW_ENFORCEMENT', '1', 'User')
[System.Environment]::SetEnvironmentVariable('OMNIROUTE_AUTO_FREE_FALLBACK_TO_FULL_POOL', 'true', 'User')

$userPath = [System.Environment]::GetEnvironmentVariable('PATH', 'User')
$npmPath = "$env:APPDATA\npm"
if ($userPath -notlike "*$npmPath*") {
    [System.Environment]::SetEnvironmentVariable('PATH', "$userPath;$npmPath", 'User')
}
```

---

### Step 5: Generate Launcher Script (`start-omniroute.ps1`)

If `start-omniroute.ps1` is missing or you want to recreate it automatically, run this script block in PowerShell:

```powershell
New-Item -ItemType Directory -Path "C:\omniroute" -Force | Out-Null

@'
# OmniRoute Launcher & Claude Setup Script
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

Write-Host "==========================================" -ForegroundColor Cyan
Write-Host "🚀 Starting OmniRoute AI Gateway..." -ForegroundColor Green
Write-Host "==========================================" -ForegroundColor Cyan

# 1. Ensure global npm binaries folder is in PATH
$npmPath = "$env:APPDATA\npm"
if ($env:PATH -notlike "*$npmPath*") {
    $env:PATH = "$npmPath;$env:PATH"
}

# 2. Configure environment variables for Claude & OmniRoute
$env:ANTHROPIC_BASE_URL="http://localhost:20128/v1"
$env:ANTHROPIC_API_KEY="omniroute"
$env:ANTHROPIC_AUTH_TOKEN="omniroute"
$env:ANTHROPIC_MODEL="auto"
$env:CLAUDE_CODE_DISABLE_UNKNOWN_MODEL_WINDOW_ENFORCEMENT="1"
$env:OMNIROUTE_AUTO_FREE_FALLBACK_TO_FULL_POOL="true"

Write-Host "✅ Configured Environment Variables:" -ForegroundColor Yellow
Write-Host "   ANTHROPIC_BASE_URL   = http://localhost:20128/v1" -ForegroundColor Gray
Write-Host "   ANTHROPIC_API_KEY    = omniroute" -ForegroundColor Gray
Write-Host "   ANTHROPIC_AUTH_TOKEN = omniroute" -ForegroundColor Gray
Write-Host "   ANTHROPIC_MODEL      = auto" -ForegroundColor Gray
Write-Host ""
Write-Host "🌐 Launching OmniRoute Server at http://localhost:20128..." -ForegroundColor Green
Write-Host "Press Ctrl+C at any time to stop the gateway server." -ForegroundColor Gray
Write-Host ""

# 3. Set Working Directory
Set-Location -Path "C:\omniroute"

# 4. Start Server
if (Get-Command omniroute -ErrorAction SilentlyContinue) {
    omniroute serve
} else {
    npx --yes --legacy-peer-deps omniroute@latest serve
}
'@ | Out-File -FilePath "C:\omniroute\start-omniroute.ps1" -Encoding utf8
```

---

### Step 6: Generate Claude Profiles (One-Time Setup)

Start the server once using PowerShell:

```powershell
C:\omniroute\start-omniroute.ps1
```

Then, open a **second PowerShell window** and run:

```powershell
npx --yes --legacy-peer-deps omniroute setup-claude
```

*(This configures 100+ model profiles in `~/.claude/profiles` so every free model connects seamlessly).*

---

## ⚡ 3. Everyday How-To-Run Steps

### Option A: Command Line Launch
1. Open PowerShell and start the gateway:
   ```powershell
   C:\omniroute\start-omniroute.ps1
   ```
2. Open VS Code on your project folder (e.g., `D:\MyProject`).
3. Open VS Code Terminal (`Ctrl + ~`) and launch Claude Code:
   ```powershell
   npx omniroute launch --profile auto-coding
   ```

### Option B: One-Click GUI Launch
Double-click **OmniRoute Control Center** on your Desktop, wait for the status badge to turn **`🟢 ONLINE`**, and click **`🤖 Launch Claude Code`**!

---

## ⚠️ 4. Complete Troubleshooting Guide

| Problem / Error Message | Root Cause | Exact Solution |
| :--- | :--- | :--- |
| `The term 'C:\omniroute\...' is not recognized` | File does not exist or wrong path | Run **Step 5** above to auto-create `start-omniroute.ps1` |
| `running scripts is disabled on this system` | Windows PowerShell Execution Policy restriction | Run `Set-ExecutionPolicy -Scope Process Bypass` in PowerShell |
| `unknown option '--profile'` | Used `start` instead of `launch` | Use `npx omniroute launch --profile auto-coding` |
| `Not logged in · Please run /login` | Missing `ANTHROPIC_AUTH_TOKEN` variable | Run **Step 4** script block to save user environment variables |
| `listen EADDRINUSE 0.0.0.0:20128` | Gateway server is already running | Server is active! Proceed directly to run `npx omniroute launch` |
| `'claude' is not recognized` | npm global folder not in PATH | Run `& "$env:APPDATA\npm\claude"` or `npx omniroute launch` |
| `The process cannot access the file` | Background Node process locked database | Run `Get-Process -Name node \| Stop-Process -Force` in PowerShell |

---

## 🖥️ 5. How to Setup Desktop GUI Shortcut (`OmniRouteConnector.exe`)

OmniRoute comes with a built-in graphical Windows application **`OmniRouteConnector.exe`** (`OmniRoute Control Center`). It runs silently in your system tray, checks port 20128, and gives you one-click buttons to launch Claude Code or open the Web Dashboard!

```
+-------------------------------------------------------------+
| 🚀 OmniRoute AI Gateway Control Center                      |
| STATUS:  🟢 ONLINE  (http://localhost:20128)                 |
+-------------------------------------------------------------+
| [⚡ Start Gateway]        [🤖 Launch Claude Code]          |
| [🌐 Open Dashboard]       [🛑 Stop Server]                  |
+-------------------------------------------------------------+
```

### Method 1: Automated 1-Click Desktop Shortcut (Recommended)

Copy and run this command in **PowerShell** to instantly create a beautiful Desktop shortcut with custom icon:

```powershell
$WshShell = New-Object -ComObject WScript.Shell
$Shortcut = $WshShell.CreateShortcut("$env:USERPROFILE\Desktop\OmniRoute Control Center.lnk")
$Shortcut.TargetPath = "C:\omniroute\OmniRouteConnector.exe"
$Shortcut.WorkingDirectory = "C:\omniroute"
if (Test-Path "C:\omniroute\app_icon.ico") {
    $Shortcut.IconLocation = "C:\omniroute\app_icon.ico"
}
$Shortcut.Description = "OmniRoute AI Gateway & Claude Code GUI Controller"
$Shortcut.Save()
Write-Host "🎉 Desktop Shortcut 'OmniRoute Control Center' created successfully!" -ForegroundColor Green
```

---

### Method 2: Manual Desktop Shortcut Setup

1. Open Windows File Explorer and navigate to **`C:\omniroute`**.
2. Find **`OmniRouteConnector.exe`**.
3. **Right-click** on `OmniRouteConnector.exe`.
4. Select **Show more options** (on Windows 11) -> **Send to** -> **Desktop (create shortcut)**.
5. *(Optional)* Rename the shortcut on your Desktop to **`OmniRoute Control Center`**.

---

### 💡 Using the Desktop Shortcut
1. Double-click **OmniRoute Control Center** on your Desktop.
2. The application will check if OmniRoute is running. If not, it will automatically boot the server in the background.
3. Once the status shows **`🟢 ONLINE`**:
   - Click **`🤖 Launch Claude Code`** to open a ready-to-use terminal!
   - Click **`🌐 Open Dashboard`** to monitor free model requests in your browser.
4. Closing the window minimizes OmniRoute to your **System Tray** (next to the Windows clock) so it never interrupts your work.

---

<p align="center">
  <b>Built with ❤️ for AI Developers</b> • <a href="https://github.com/VikramNexus/omniroute">GitHub Repository</a>
</p>

