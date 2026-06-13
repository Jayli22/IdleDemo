$ErrorActionPreference = 'Stop'

$manifest = 'C:\Program Files\WindowsApps\OpenAI.Codex_26.506.3741.0_x64__2p2nqsd0c76g0\AppxManifest.xml'
$log = Join-Path $PSScriptRoot 'codex-notification-repair.log'

function Write-RepairLog {
    param([string]$Message)
    $stamp = Get-Date -Format 'yyyy-MM-dd HH:mm:ss'
    Add-Content -LiteralPath $log -Encoding UTF8 -Value "[$stamp] $Message"
}

Write-RepairLog 'Waiting for Codex desktop processes to exit...'

while (Get-Process -Name Codex -ErrorAction SilentlyContinue) {
    Start-Sleep -Seconds 2
}

Start-Sleep -Seconds 3

try {
    Write-RepairLog "Registering AppX package from $manifest"
    Add-AppxPackage -DisableDevelopmentMode -Register $manifest
    Write-RepairLog 'AppX registration completed.'

    try {
        Start-Process 'shell:AppsFolder\OpenAI.Codex_2p2nqsd0c76g0!App'
        Write-RepairLog 'Codex restart requested via AppsFolder AppID.'
    }
    catch {
        Write-RepairLog "Could not restart via AppsFolder AppID: $($_.Exception.Message)"
    }
}
catch {
    Write-RepairLog "FAILED: $($_.Exception.Message)"
    throw
}
