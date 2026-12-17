[CmdletBinding()]
param(
    [string]$GameDir
)

$ErrorActionPreference = "Stop"
$issues = 0
$warnings = 0

function Pass([string]$Message) {
    Write-Host "[OK]   $Message" -ForegroundColor Green
}

function Info([string]$Message) {
    Write-Host "[INFO] $Message" -ForegroundColor Cyan
}

function Warn([string]$Message) {
    $script:warnings++
    Write-Host "[WARN] $Message" -ForegroundColor Yellow
}

function Fail([string]$Message) {
    $script:issues++
    Write-Host "[FAIL] $Message" -ForegroundColor Red
}

function Get-Sha256([string]$Path) {
    return (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash.ToLowerInvariant()
}

$process = Get-Process -Name "hollow_knight" -ErrorAction SilentlyContinue |
    Sort-Object StartTime -Descending |
    Select-Object -First 1

if (-not $GameDir -and $process) {
    try {
        $GameDir = Split-Path -Parent $process.Path
        Info "Detected running game: $GameDir"
    } catch {
        Warn "A running game was found, but its path could not be read."
    }
}

if (-not $GameDir) {
    Write-Host ""
    Write-Host "Usage:"
    Write-Host "  .\diagnose.ps1"
    Write-Host "  .\diagnose.ps1 -GameDir 'D:\Hollow Knight'"
    Write-Host ""
    Write-Host "Start the modded game first and leave it on the pause menu, or pass -GameDir."
    exit 2
}

$GameDir = [IO.Path]::GetFullPath($GameDir)
$exe = Join-Path $GameDir "hollow_knight.exe"
$managed = Join-Path $GameDir "hollow_knight_Data\Managed"
$assembly = Join-Path $managed "Assembly-CSharp.dll"
$modsDir = Join-Path $managed "Mods"
$hkmp = Join-Path $modsDir "HKMP.dll"
$saveDir = Join-Path $env:USERPROFILE "AppData\LocalLow\Team Cherry\Hollow Knight"
$modLog = Join-Path $saveDir "ModLog.txt"
$apiSettings = Join-Path $saveDir "ModdingApi.GlobalSettings.json"
$hkmSettings = Join-Path $saveDir "HKMP.GlobalSettings.json"

$apiSha = "64d3d08cdc1a087a92d098ed3491aae8bce904425403b435a2f76e71c4bfdf59"
$originalSha = "52209e09379bce385473deca8689369d8843bbbca5dd93ed9140ed2ce3f48a11"
$hkmpSha = "8d9dd31dc7e0f88487e07b7962d547c7e81e52346ef4383f9720d64a384dad96"
$previousHkmpSha = "15a7e1c8586c5aa15588a60ce5bd200b3e4c1234dc5e4746c9da8c25589f5bff"
$olderLegacySha = "bb565d29e776f9ed25eea3611868497e0cbafcac820a2a7a901df94daab42ceb"

Info "Game directory: $GameDir"

if (Test-Path -LiteralPath $exe -PathType Leaf) {
    Pass "hollow_knight.exe exists"
} else {
    Fail "hollow_knight.exe was not found in this directory."
}

if (-not (Test-Path -LiteralPath $assembly -PathType Leaf)) {
    Fail "hollow_knight_Data\Managed\Assembly-CSharp.dll is missing."
} else {
    $sha = Get-Sha256 $assembly
    if ($sha -eq $apiSha) {
        Pass "Assembly-CSharp.dll matches Modding API 1.4.3.2-60"
    } elseif ($sha -eq $originalSha) {
        Fail "Assembly-CSharp.dll is still the unpatched GOG 1.4.3.2 DLL. Install Modding API 1.4.3.2-60."
    } else {
        Fail "Assembly-CSharp.dll is neither the expected GOG original nor Modding API 1.4.3.2-60 (SHA256 $sha)."
    }
}

if (Test-Path -LiteralPath $hkmp -PathType Leaf) {
    $sha = Get-Sha256 $hkmp
    if ($sha -eq $hkmpSha) {
        Pass "Mods\HKMP.dll matches release v0.5.0-legacy.2"
    } elseif ($sha -eq $previousHkmpSha) {
        Warn "Mods\HKMP.dll is v0.5.0-legacy.1. Update both players to v0.5.0-legacy.2; the two versions cannot mix."
    } elseif ($sha -eq $olderLegacySha) {
        Warn "Mods\HKMP.dll is an earlier legacy.1 build. Update both players to v0.5.0-legacy.2."
    } else {
        Warn "HKMP.dll exists but is not the verified Hollow Knight 1.4 Multiplayer release (SHA256 $sha)."
    }
} else {
    $nested = @(Get-ChildItem -LiteralPath $modsDir -Filter "HKMP.dll" -File -Recurse -ErrorAction SilentlyContinue)
    if ($nested.Count -gt 0) {
        Fail "HKMP.dll was found in a subfolder. Move it to $hkmp"
    } else {
        Fail "HKMP.dll was not found in $modsDir"
    }
}

if (Test-Path -LiteralPath $apiSettings -PathType Leaf) {
    try {
        $settings = [IO.File]::ReadAllText($apiSettings, [Text.Encoding]::UTF8) | ConvertFrom-Json
        $enabled = $settings.ModEnabledSettings.HKMP
        if ($enabled -eq $false) {
            Fail "HKMP is disabled in ModdingApi.GlobalSettings.json."
        } else {
            Pass "HKMP is enabled in ModdingApi global settings"
        }
    } catch {
        Warn "Could not parse ModdingApi.GlobalSettings.json."
    }
} else {
    Warn "ModdingApi.GlobalSettings.json does not exist yet. Launch the modded game once."
}

if (Test-Path -LiteralPath $hkmSettings -PathType Leaf) {
    try {
        $settings = [IO.File]::ReadAllText($hkmSettings, [Text.Encoding]::UTF8) | ConvertFrom-Json
        $key = $settings.HideUiKey
        if ($null -eq $key -or $key -eq 307) {
            Pass "HKMP UI toggle is Right Alt (keycode 307)"
        } else {
            Warn "HKMP UI toggle HideUiKey is $key, not Right Alt (307)."
        }
    } catch {
        Warn "Could not parse HKMP.GlobalSettings.json."
    }
}

if (-not (Test-Path -LiteralPath $modLog -PathType Leaf)) {
    Fail "ModLog.txt was not found at $modLog"
} else {
    $logItem = Get-Item -LiteralPath $modLog
    $lines = Get-Content -LiteralPath $modLog -ErrorAction SilentlyContinue
    $hkmpLoaded = @($lines | Where-Object { $_ -match "HKMP - MOD" }).Count -gt 0
    $hkmpInitialized = @($lines | Where-Object { $_ -match "\[HKMP\].*Initializing" }).Count -gt 0
    $sceneEntered = @($lines | Where-Object { $_ -match "Scene changed from .* to " }).Count -gt 0
    $errors = @($lines | Where-Object { $_ -match "\[ERROR\]|Exception" } | Select-Object -Last 8)

    if ($process) {
        if ($logItem.LastWriteTime -lt $process.StartTime.AddSeconds(-5)) {
            Warn "ModLog.txt is older than the running game. It may be from a previous launch."
        } else {
            Pass "ModLog.txt was written by the current game run"
        }
    }

    if ($hkmpLoaded) {
        Pass "ModLog shows HKMP - MOD"
    } else {
        Fail "ModLog has no HKMP - MOD entry."
    }

    if ($hkmpInitialized) {
        Pass "ModLog shows HKMP initialized"
    } else {
        Fail "ModLog has no HKMP Initializing entry."
    }

    if ($sceneEntered) {
        Pass "ModLog shows at least one scene transition"
    } else {
        Warn "ModLog has no scene transition yet. Enter a save before opening the pause menu."
    }

    if ($errors.Count -gt 0) {
        Warn "Recent error/exception lines from ModLog:"
        $errors | ForEach-Object { Write-Host "       $_" }
    }

    Info "ModLog: $modLog"
}

Write-Host ""
if ($issues -gt 0) {
    Write-Host "Result: $issues problem(s), $warnings warning(s). Fix [FAIL] items first." -ForegroundColor Red
    exit 1
}

if ($warnings -gt 0) {
    Write-Host "Result: core checks passed with $warnings warning(s)." -ForegroundColor Yellow
} else {
    Write-Host "Result: all checks passed." -ForegroundColor Green
}
exit 0

