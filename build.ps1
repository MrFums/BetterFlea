# Builds Better Flea (server mod and client plugin), packs the release zips and copies the mod into your SPT installs.
# One codebase for SPT 5.0 and 4.1: it builds both, or the one asked for. The zips end up in dist\5.0 and dist\4.1.
#   .\build.ps1                                (both, each with the SPT folder in its path file, see below)
#   .\build.ps1 -Spt 4.1                       (only that one)
#   .\build.ps1 -Spt 5.0 -SPTPath D:\SPT
#   .\build.ps1 -NoInstall                     (build + zip only)
# The SPT folders: spt-path.txt for 5.0, spt41-path.txt for 4.1, next to this script. The plugin is built against the
# game's own DLLs, so both are needed. SPT 5.0's game must have been started once, so BepInEx has made BepInEx\interop.
# Close the game and stop the server before installing: both lock their DLLs.
param(
    [ValidateSet('5.0', '4.1')] [string[]] $Spt = @('5.0', '4.1'),
    [string] $SPTPath,
    [switch] $NoInstall
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$serverProject = Join-Path $root 'BetterFlea.csproj'
$clientProject = Join-Path $root 'Client\BetterFlea.Client.csproj'

# both: this script again for each
if ($Spt.Count -gt 1) {
    if ($SPTPath) { throw '-SPTPath is one version''s folder: say which with -Spt 5.0 or -Spt 4.1.' }
    foreach ($one in $Spt) {
        Write-Host "SPT $one"
        & $PSCommandPath -Spt $one -NoInstall:$NoInstall
    }
    return
}
$sptFor = $Spt[0]
$spt5 = $sptFor -eq '5.0'

# the path files are gitignored, so this PC's folders stay out of the repo
if (-not $SPTPath) {
    $pathFile = Join-Path $root $(if ($spt5) { 'spt-path.txt' } else { 'spt41-path.txt' })
    if (-not (Test-Path $pathFile)) { throw "Pass -Spt $sptFor -SPTPath, or put your SPT $sptFor folder in $pathFile." }
    $SPTPath = (Get-Content $pathFile -Raw).Trim()
}

$isFive = Test-Path (Join-Path $SPTPath 'BepInEx\core\BepInEx.Unity.IL2CPP.dll')
if ($spt5 -and -not $isFive) { throw "$SPTPath doesn't look like an SPT 5.0 folder (no BepInEx\core\BepInEx.Unity.IL2CPP.dll)." }
if ($spt5 -and -not (Test-Path (Join-Path $SPTPath 'BepInEx\interop\Assembly-CSharp.dll'))) {
    throw "$SPTPath has no BepInEx\interop yet. Start the game once so BepInEx can make it."
}
if (-not $spt5 -and ($isFive -or -not (Test-Path (Join-Path $SPTPath 'EscapeFromTarkov_Data\Managed\Assembly-CSharp.dll')))) {
    throw "$SPTPath doesn't look like an SPT 4.1 folder (no EscapeFromTarkov_Data\Managed\Assembly-CSharp.dll)."
}

# the versions: Directory.Build.props has them for the DLLs, ModMetadata.cs and Client\Plugin.cs in the code (5.0's first)
$is = if ($spt5) { 'SptIs5' } else { 'SptIs41' }
$nth = if ($spt5) { 0 } else { 1 }
$props = Get-Content (Join-Path $root 'Directory.Build.props') -Raw
$version = [regex]::Match($props, "'\$\($is\)' == 'true'`">([^<]+)</Version>").Groups[1].Value
$clientVersion = [regex]::Match($props, "'\$\($is\)' == 'true' And [^>]+>([^<]+)</Version>").Groups[1].Value
if (-not $clientVersion) { $clientVersion = $version }
$metadataVersion = [regex]::Matches((Get-Content (Join-Path $root 'ModMetadata.cs') -Raw), 'SemanticVersioning\.Version Version \{ get; init; \} = new\("(.+)"\)')[$nth].Groups[1].Value
$pluginVersion = [regex]::Match((Get-Content (Join-Path $root 'Client\Plugin.cs') -Raw), 'const string Version = "(.+)"').Groups[1].Value
if (-not $version -or $metadataVersion -ne $version -or $pluginVersion -ne $clientVersion) {
    throw "Version mismatch for SPT ${sptFor}: Directory.Build.props $version (plugin $clientVersion), ModMetadata.cs $metadataVersion, Plugin.cs $pluginVersion."
}
if ($clientVersion -ne $version) { Write-Warning "The plugin is $clientVersion and the server mod $version. Make them the same before a release." }

# the SDK may be installed per-user, so it may not be on PATH
$userDotnet = Join-Path $env:LOCALAPPDATA 'Microsoft\dotnet\dotnet.exe'
$dotnet = if (Test-Path $userDotnet) { $userDotnet } else { 'dotnet' }

& $dotnet build $serverProject -c Release "-p:Spt=$sptFor" "-p:SPTPath=$SPTPath" --nologo
if ($LASTEXITCODE -ne 0) { throw 'Server build failed.' }
& $dotnet build $clientProject -c Release "-p:Spt=$sptFor" "-p:SPTPath=$SPTPath" --nologo
if ($LASTEXITCODE -ne 0) { throw 'Client build failed.' }

$serverDll = Join-Path $root "bin\$sptFor\BetterFlea.dll"
$clientDll = Join-Path $root "Client\bin\$sptFor\BetterFlea.Client.dll"

# folder and zip laid out like the SPT folder, so the zip can be extracted straight over it.
# The settings files aren't shipped: the server writes them out from the DLL on first start.
$dist = Join-Path $root "dist\$sptFor"
$name = "BetterFlea-$version$(if ($spt5) { '-spt5' })"
$stage = Join-Path $dist $name
$plugins = Join-Path $stage 'BepInEx\plugins\BetterFlea'
$mods = Join-Path $stage 'SPT_Runtime\user\mods\BetterFlea'
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Force $plugins, $mods | Out-Null
Copy-Item $clientDll $plugins
Copy-Item $serverDll $mods
Copy-Item (Join-Path $root 'LICENSE') $mods

$zip = Join-Path $dist "$name.zip"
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
