# ZLL Skip Intro

[简体中文](README.zh-CN.md) | English

ZLL Skip Intro is a manual intro and outro marker plugin for Jellyfin 10.11.
An administrator configures timestamps once for an entire TV series, a season,
or an individual episode. The resulting rules are published as Jellyfin native
media segments and shared by every user.

The plugin does not scan audio, run FFmpeg, fingerprint media, or modify media
files.

## Features

- Shared, administrator-managed intro and outro rules
- Rules for an entire series, a season, or an individual episode
- Searchable series selector
- Independent inheritance and overrides for intro and outro markers
- Explicit opt-out rules for specials or episodes without an intro or outro
- Outro timestamps measured either from the start or relative to the end
- Immediate refresh of affected Jellyfin media segments after saving
- No scheduled analysis or background media processing

Rule precedence:

```text
Episode > Season > Series
```

Intro and outro rules are resolved independently. For example, a season can
inherit the series intro while providing its own outro, and a single episode can
explicitly disable either marker.

## Requirements

- Jellyfin Server 10.11.x
- A Jellyfin client that supports native intro/outro media segments
- .NET 9 SDK when building from source

Client behavior, including whether a skip button is shown or a segment is
skipped automatically, depends on the Jellyfin client and its settings.

## Installation

### Build from source

```powershell
dotnet build .\Jellyfin.Plugin.ZllSkipIntro.slnx -c Release
```

The plugin assembly is generated at:

```text
Jellyfin.Plugin.ZllSkipIntro\bin\Release\net9.0\Jellyfin.Plugin.ZllSkipIntro.dll
```

Stop Jellyfin, create a `ZLL Skip Intro` directory under the server's plugin
directory, and copy the DLL into it. Start Jellyfin again after copying the
file.

On a default Windows installation, the included helper performs the build and
copy steps:

```powershell
.\scripts\install-local.ps1
```

Its default destination is:

```text
C:\ProgramData\Jellyfin\Server\plugins\ZLL Skip Intro
```

The helper accepts a different Jellyfin data directory when required:

```powershell
.\scripts\install-local.ps1 -JellyfinDataDirectory 'D:\Jellyfin'
```

## Configuration

1. Sign in to Jellyfin with an administrator account.
2. Open **Dashboard > Plugins > ZLL Skip Intro**.
3. Choose whether the rule applies to a series, season, or episode.
4. Search for and select the TV series.
5. Configure the intro and/or outro timestamps using `HH:MM:SS`.
6. Save the rule. The plugin immediately refreshes all affected episodes.

For an outro, the configured start can be interpreted as either:

- an absolute timestamp measured from the beginning of the episode; or
- a duration measured backward from the end of each episode.

The second option is useful when episode runtimes vary but the credits have a
consistent duration.

## Development

Build and run the tests:

```powershell
dotnet build .\Jellyfin.Plugin.ZllSkipIntro.slnx -c Release
$env:DOTNET_ROLL_FORWARD = 'Major'
dotnet test .\Jellyfin.Plugin.ZllSkipIntro.slnx -c Release --no-build
```

The project treats compiler warnings as errors.

## Notes

- Configuration is server-wide and is not personalized per user.
- Existing media files are never changed.
- Saving or deleting a rule regenerates native media segments for the affected
  episodes.
- The current build targets Jellyfin 10.11 and references Jellyfin 10.11.11
  packages.
