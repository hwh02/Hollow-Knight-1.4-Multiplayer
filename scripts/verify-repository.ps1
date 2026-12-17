[CmdletBinding()]
param()

$ErrorActionPreference = "Stop"
$root = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot ".."))
$forbidden = Get-ChildItem -LiteralPath $root -Recurse -File -Force | Where-Object {
    $_.Extension -in @(".dll", ".exe", ".pdb", ".mdb", ".assets", ".resS", ".resource")
}

if ($forbidden) {
    $forbidden | ForEach-Object { Write-Error "Forbidden proprietary/binary artifact: $($_.FullName)" }
    exit 1
}

Write-Host "Repository contains no forbidden binaries or game assets."

