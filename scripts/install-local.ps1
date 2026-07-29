[CmdletBinding()]
param(
    [string]$Configuration = 'Release',
    [string]$JellyfinDataDirectory = 'C:\ProgramData\Jellyfin\Server'
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$projectPath = Join-Path $repoRoot 'Jellyfin.Plugin.ZllSkipIntro\Jellyfin.Plugin.ZllSkipIntro.csproj'
$outputPath = Join-Path $repoRoot "Jellyfin.Plugin.ZllSkipIntro\bin\$Configuration\net9.0"
$pluginPath = Join-Path $JellyfinDataDirectory 'plugins\ZLL Skip Intro'

$jellyfinProcess = Get-Process -Name 'jellyfin' -ErrorAction SilentlyContinue
if ($jellyfinProcess)
{
    throw 'Jellyfin 正在运行。请先停止 Jellyfin，再安装插件。'
}

dotnet build $projectPath -c $Configuration
if ($LASTEXITCODE -ne 0)
{
    throw "插件构建失败，退出码：$LASTEXITCODE"
}

New-Item -ItemType Directory -Path $pluginPath -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $outputPath 'Jellyfin.Plugin.ZllSkipIntro.dll') -Destination $pluginPath -Force
Copy-Item -LiteralPath (Join-Path $outputPath 'Jellyfin.Plugin.ZllSkipIntro.pdb') -Destination $pluginPath -Force

Write-Host "ZLL Skip Intro 已安装到：$pluginPath"
Write-Host '现在可以启动 Jellyfin。'

