[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$ManagedDir,

    [string]$ModsDirectory,

    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",

    [string]$DotnetPath = "dotnet"
)

$ErrorActionPreference = "Stop"

$managed = [System.IO.Path]::GetFullPath($ManagedDir)
if (-not (Test-Path -LiteralPath (Join-Path $managed "Assembly-CSharp.dll") -PathType Leaf)) {
    throw "Assembly-CSharp.dll was not found under $managed"
}
if (-not (Test-Path -LiteralPath (Join-Path $managed "UnityEngine.dll") -PathType Leaf)) {
    throw "UnityEngine.dll was not found under $managed"
}

$project = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot "..\HKMP\HKMP.csproj"))
$arguments = @(
    "build",
    $project,
    "-c", $Configuration,
    "--nologo",
    "-p:HollowKnightManagedDir=$managed"
)

if ($ModsDirectory) {
    $mods = [System.IO.Path]::GetFullPath($ModsDirectory)
    New-Item -ItemType Directory -Force -Path $mods | Out-Null
    $arguments += "-p:ModsDirectory=$mods"
}

& $DotnetPath @arguments
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

$output = Join-Path $PSScriptRoot "..\HKMP\bin\$Configuration\HKMP.dll"
Write-Host "Built: $([System.IO.Path]::GetFullPath($output))"

