![Music Expanded Framework — Forked for RimWorld 1.7](Branding/banner.png)

# Music Expanded Framework — Forked

<img src="Branding/icon.png" alt="MEF Forked icon" width="128" align="right" />

Steven's independently maintained fork of [Music Expanded Framework](https://github.com/Music-Expanded/music-expanded-framework), updated for RimWorld 1.7.
The original framework is by the **Music Expanded Team: JME, Caaz, Odeum,
Pphhyy the great, and Zylle**. All original authors retain credit for their work.
This fork is not an official release from that team.

Choose multiple music themes, trigger tracks for events and battles, replace
theme sounds, and optionally keep music playing without vanilla silence gaps.
The framework includes a generated vanilla theme; extra soundtracks come from
separate music packs.

**Use this fork or the original framework, never both.** The package ID remains
`musicexpanded.framework` so existing packs can find their dependency. Load
[Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)
before the framework, then your music packs.

[Subscribe on Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3853709789)

## What changed in this fork

- Added a separate RimWorld 1.7/.NET 10 build while retaining the 1.5 target.
- Fixed duplicated tracks after menu restarts and repeated theme activation.
- Restored vanilla fallback when a selected sound theme is removed.
- Fixed empty menu previews and zero-weight cues.
- Preserved royal-title restrictions when converting vanilla songs.
- Simplified sound replacement while preserving first-match priority and reset behavior.

Live QA on 1.7.5028 covered menu and gameplay music, track rollover, volume/mute,
pause, custom/battle cues, sound restoration, and a real raid with the core mods
and installed DLC loaded. Networked Multiplayer and every third-party pack have
not been tested. See [PR #2](https://github.com/Steve524/music-expanded-framework/pull/2)
for the full QA evidence and benchmark limits.

## Credits and links

- [Original Workshop item — Music Expanded Team](https://steamcommunity.com/sharedfiles/filedetails/?id=2891663812)
- [Original source](https://github.com/Music-Expanded/music-expanded-framework)
- [Fork source and issue tracker](https://github.com/Steve524/music-expanded-framework)
- Original framework: JME, Caaz, Odeum, Pphhyy the great, Zylle, and upstream contributors.
- Upstream also credits Oχιά ℵ for investigating VEF compatibility, and
  Linkedx92 for the original preview artwork. That original preview is retained
  in the source; the fork banner and icon are newly generated artwork.
- Fork maintenance, 1.7 modernization, fixes, and QA: Steven.

No new license is asserted over the original work. The upstream repository has
no license file. This fork does not claim endorsement from the original team.

## Building for RimWorld 1.7

Install the .NET 10 SDK, then run `dotnet build --configuration Release`.
The build targets RimWorld 1.7.5028 and writes `1.7/Assemblies/MusicExpanded.dll`.
It also keeps the .NET Framework 4.7.2 build for RimWorld 1.5.4409 in
`1.5/Assemblies/MusicExpanded.dll`.
Game reference assemblies and Harmony are compile-time dependencies; install the
Harmony mod separately when playing. Do not copy game DLLs or `0Harmony.dll` into
this mod's assembly folder.

To install a build, use the `MusicExpandedFramework` artifact from the Build
workflow. It includes `About`, `loadFolders.xml`, shared content, and the versioned
assembly folders. Keep that folder structure intact. Older game versions use
their own folders; the .NET 10 assembly is loaded only on 1.7.

For the property checks, install RimWorld 1.7 and run
`dotnet run --project Tests/Properties.csproj --configuration Release`.
For a different game location, add `-p:RimWorldDir="/path/to/RimWorld"`.
These checks use the installed game's real types without starting its graphics
or audio engine. Live playback still needs an in-game check.

# Defs

# Logic
## General Information
Cues are used to play specific songs at specific times. There's a set list in the mod that are used for specific meanings, as well as a custom one you can use to call in your own mod.

## Cues
### None
Not all tracks require a cue, and by default a TrackDef will use `None`. This is intended for tracks that don't require a specific cue to play.

### Battle Cues
There are four battle cues, `BattleSmall`, `BattleMedium`, `BattleLarge`, and `BattleLegendary`.

Various events call these cues, such as `RaidEnemy`, `Infestation`, or `Ambush`. The gist is that these are the intense events and an intense song should immediately play for it. The "size" of the battle track to play is based on the points for those events. You can find the logic for that in [Source/Utilities.cs](/Source/Utilities.cs) from the `BattleCue` function.

### MainMenu
This cue is to identify which track to play on the Menu. Multiple tracks can have this cue, and the mod will choose one at random based on the track's commonality.

### Credits
Similar to the MainMenu cue, this is used to identify the credits song to play. Again, multiple tracks can have this cue and a random one will be chosen based on the track's commonality.

### LoneColonist
When you start a new colony with only one colonist, this cue will play.

### HasNamedColonist
This cue will play when you start a game with a specifically named colonist, or randomly in the theme when you still have that colonist. It must be paired with `cueData` with the name of the pawn.

#### Example
```xml
<MusicExpanded.TrackDef>
    <label>Daniel's song</label>
    <defName>Example_Daniel</defName>
    <clipPath>Daniel.mp3</clipPath>
    <cue>HasColonistNamed</cue>
    <cueData>Odeum</cueData>
</MusicExpanded.TrackDef>
```

### Custom
This cue isn't called in the framework itself, but is used so that modders can extend the cue feature for their own events. For example, the ManInBlack event could be patched with the `PlayCue` modExtension. Meant to be paired with `cueData` to figure out what this cue is used for.

Specifically, MusicExpanded will first match that a `cue` matches, and then that the `cueData` matches. So, given a custom cue, and we call `MusicExpanded.Utilities.PlayTrack(Cue.Custom, "Potato")` we'll play a track that matches the cue data and cue exactly.

#### Example
```xml
<MusicExpanded.TrackDef>
    <label>Daniel's song</label>
    <defName>Example_Daniel</defName>
    <clipPath>Daniel.mp3</clipPath>
    <cue>HasColonistNamed</cue>
    <cueData>Odeum</cueData>
</MusicExpanded.TrackDef>
```
