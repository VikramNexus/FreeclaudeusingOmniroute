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

