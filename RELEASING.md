# Publishing the fork

Publish only when the maintainer has explicitly authorized a release. The
original authors retain credit and their rights in the upstream work.

## Prepare a local package

Run from the repository root:

```powershell
./Publishing/Prepare-Workshop.ps1
```

If dotnet is not on PATH, pass `-Dotnet` with the installed SDK executable.
The command builds both targets, creates a new `dist/Workshop-<timestamp>`
directory, and copies only runtime content and player documentation. It never
uploads. `dist/` is gitignored. It never changes your normal mod list or saves.

The source records this fork's item ID **3853709789** in
`About/PublishedFileId.txt`; staged updates retain it.
**2891663812 belongs to the original Music Expanded Team item and must never
be used as this fork's upload ID.**

Published listing: https://steamcommunity.com/sharedfiles/filedetails/?id=3853709789

## Publish the authorized release

1. Use the staged package, not the git checkout. Move it into a temporary/test
   Mods directory or install it as a local mod after backing up any existing
   local copy. Keep only one copy of `musicexpanded.framework` enabled.
2. In RimWorld's Mods window, select **Music Expanded Framework - Forked**
   and use **Update on Steam Workshop** for item **3853709789**. Do not update
   the original authors' listing. For a deliberately separate new item, omit
   PublishedFileId.txt from that new package only.
3. Use title **Music Expanded Framework - Forked [1.7]** and the BBCode in
   `Publishing/workshop-description.txt`. Use `Publishing/change-notes.txt`
   for the initial change notes.
4. Use `Branding/workshop-thumbnail.png` as the main preview. The staging script
   places it at `About/Preview.png`; it is below Steam's 1 MB image limit.
   `Branding/banner.png` and `Branding/icon.png` are full-resolution originals
   for the README and optional gallery use. Retain their PNG originals.
5. Add **Harmony** (Workshop **2009463077**) as the required item. Do not add
   the original framework as a required item. The framework itself requires no DLC.
6. Use Workshop tags **Mod** and **1.7**. The code retains older-version targets,
   but this new listing should not imply the legacy versions were live-tested.
   GitHub topics are separate: rimworld, rimworld-mod, rimworld-1-7, music, audio,
   modding, framework, csharp, harmony, fork.
7. Verify the credits and links, fork warning, load order, dependency, preview,
   tags, actual package contents and visibility. Accept Steam's Workshop terms
   using the publishing account if Steam requires it.
8. Record the newly assigned item ID from the uploaded package and add the new
   Workshop URL to the fork README and GitHub About homepage. Never substitute
   the original item URL as though it were this fork's listing.

GitHub build artifacts remain available from the Build workflow. Public GitHub
releases are manual through the Release workflow; merging branding or code
must not automatically publish a redistributable build without an explicit release action.

## Credit and support

Original framework: Music Expanded Team - JME, Caaz, Odeum, Pphhyy the great,
Zylle, and upstream contributors. Fork maintenance and 1.7 work: Steven.
The README and Workshop copy link both the upstream source and original item.
New banner/icon artwork was generated with the built-in imagegen tool; see
`Branding/PROMPTS.md`. No license is invented for the original framework.
