# Builds Better Flea (server mod and client plugin), packs the release zip and copies it into your SPT install.
#   .\build.ps1                                (uses the SPT folder in spt-path.txt)
#   .\build.ps1 -SPTPath D:\SPT
#   .\build.ps1 -NoInstall                     (build + zip only)
# The SPT folder must be SPT 5.0 and the game must have been started once, so BepInEx has made BepInEx\interop.
# Close the game and stop the server before installing: both lock their DLLs.
param(
    [string] $SPTPath,
    [switch] $NoInstall
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$serverProject = Join-Path $root 'BetterFlea.csproj'
$clientProject = Join-Path $root 'Client\BetterFlea.Client.csproj'

# spt-path.txt is gitignored, so this PC's folder stays out of the repo
if (-not $SPTPath) {
    $pathFile = Join-Path $root 'spt-path.txt'
    if (-not (Test-Path $pathFile)) { throw "Pass -SPTPath or put your SPT folder in $pathFile." }
    $SPTPath = (Get-Content $pathFile -Raw).Trim()
}

if (-not (Test-Path (Join-Path $SPTPath 'BepInEx\core\BepInEx.Unity.IL2CPP.dll'))) {
    throw "$SPTPath doesn't look like an SPT 5.0 folder (no BepInEx\core\BepInEx.Unity.IL2CPP.dll)."
}
if (-not (Test-Path (Join-Path $SPTPath 'BepInEx\interop\Assembly-CSharp.dll'))) {
    throw "$SPTPath has no BepInEx\interop yet. Start the game once so BepInEx can make it."
}

$version = ([xml](Get-Content $serverProject)).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
$clientVersion = ([xml](Get-Content $clientProject)).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
$pluginVersion = Select-String -Path (Join-Path $root 'Client\Plugin.cs') -Pattern 'BepInPlugin\("[^"]+", "[^"]+", "(.+)"\)' | ForEach-Object { $_.Matches[0].Groups[1].Value }
$metadataVersion = Select-String -Path (Join-Path $root 'ModMetadata.cs') -Pattern 'Version\.Version Version \{ get; init; \} = new\("(.+)"\)' | ForEach-Object { $_.Matches[0].Groups[1].Value }
if (@($clientVersion, $pluginVersion, $metadataVersion) | Where-Object { $_ -ne $version }) {
    throw "Version mismatch: BetterFlea.csproj $version, BetterFlea.Client.csproj $clientVersion, Plugin.cs $pluginVersion, ModMetadata.cs $metadataVersion."
}

# the SDK may be installed per-user, so it may not be on PATH
$userDotnet = Join-Path $env:LOCALAPPDATA 'Microsoft\dotnet\dotnet.exe'
$dotnet = if (Test-Path $userDotnet) { $userDotnet } else { 'dotnet' }

& $dotnet build $serverProject -c Release "-p:SPTPath=$SPTPath" --nologo
if ($LASTEXITCODE -ne 0) { throw 'Server build failed.' }
& $dotnet build $clientProject -c Release "-p:SPTPath=$SPTPath" --nologo
if ($LASTEXITCODE -ne 0) { throw 'Client build failed.' }

$serverDll = Join-Path $root 'bin\Release\BetterFlea\BetterFlea.dll'
$clientDll = Join-Path $root 'Client\bin\Release\BetterFlea.Client.dll'

# folder and zip laid out like the SPT folder, so the zip can be extracted straight over it.
# The settings files aren't shipped: the server writes them out from the DLL on first start.
$dist = Join-Path $root 'dist'
$stage = Join-Path $dist "BetterFlea-$version"
$plugins = Join-Path $stage 'BepInEx\plugins\BetterFlea'
$mods = Join-Path $stage 'SPT_Runtime\user\mods\BetterFlea'
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Force $plugins, $mods | Out-Null
Copy-Item $clientDll $plugins
Copy-Item $serverDll $mods
Copy-Item (Join-Path $root 'LICENSE') $mods

$zip = Join-Path $dist "BetterFlea-$version.zip"
if (Test-Path $zip) { Remove-Item $zip }
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
$archive = [System.IO.Compression.ZipFile]::Open($zip, 'Create')
try {
    Get-ChildItem $stage -Recurse -File | ForEach-Object {
        $entry = $_.FullName.Substring($stage.Length + 1).Replace('\', '/')
        [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $_.FullName, $entry) | Out-Null
    }
}
finally {
    $archive.Dispose()
}
Write-Host "Packed $zip"
Write-Host "SHA-256 BetterFlea.dll: $((Get-FileHash $serverDll -Algorithm SHA256).Hash)"
Write-Host "SHA-256 BetterFlea.Client.dll: $((Get-FileHash $clientDll -Algorithm SHA256).Hash)"

if (-not $NoInstall) {
    $dest = Join-Path $SPTPath 'BepInEx\plugins\BetterFlea'
    New-Item -ItemType Directory -Force $dest | Out-Null
    Copy-Item $clientDll $dest -Force
    $serverDest = Join-Path $SPTPath 'SPT_Runtime\user\mods\BetterFlea'
    New-Item -ItemType Directory -Force $serverDest | Out-Null
    Copy-Item $serverDll $serverDest -Force
    Write-Host "Installed to $dest and $serverDest"
}
