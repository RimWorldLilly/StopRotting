# AI_WORK_GUIDE.md

## Project overview

- Mod: Stop Rotting
- Package ID: `Lilly.StopRotting`
- Target game: RimWorld 1.7
- Purpose: prevent rot from vanilla `CompRottable` using component removal or tick blocking.
- Dependency: Harmony 3.0.

## Project layout

- `About/About.xml`: mod metadata, icon, dependency and version.
- `Source/StopRotting.csproj`: .NET 10 project.
- `Source/StopRotting.cs`: Harmony bootstrap, removal helper and patches.
- `Source/StopRottingMod.cs`: persistent mode setting and Mod Settings UI using Listing_Standard.RadioButton.
- `Build.bat`: root Release build script.
- `Assemblies/StopRotting.dll`: game build output.
- `Textures/Lilly_64.png`: Mod Settings icon.
- `README.md`: user-facing behavior and build notes.

## Implementation details

- `StopRottingMode.RemoveComponent` is the default.
- The `ThingWithComps.InitializeComps` Postfix removes `CompRottable` after vanilla builds the component list. It then calls the private `RebuildCompsByType` method through reflection to refresh the type cache.
- The `ThingWithComps.TickInterval` and `TickRare` Prefixes remove components from existing things before vanilla iterates the component list. Do not mutate the list inside `CompRottable.TickInterval`.
- `StopRottingMode.BlockTick` keeps the component. A Prefix on private `CompRottable.TickInterval` resets nonzero progress, clears legacy `disabled=true`, and skips vanilla rot processing. Both interval and rare component ticks route through this method in RimWorld 1.7.
- If a component was removed from a live thing, changing modes does not recreate it immediately. A later component reconstruction, such as loading a save, does so.

## Build

- Project: `Source/StopRotting.csproj`
- Target framework: `net10.0`
- References: game-root `Assembly-CSharp.dll`, game-root `UnityStubs.dll`, Harmony 3.0.
- Output: `Assemblies/StopRotting.dll`
- Run `Build.bat` from the repository root.

## Work notes

Preserve package ID `Lilly.StopRotting` and Harmony ID `Lilly.StopRotting`. Update this guide whenever behavior or project structure changes.

## GitHub Actions

`.github/workflows/build.yml` checks out `RimWorldModBase/dll`, installs .NET SDK 10, and builds `Source/StopRotting.csproj` with `GameRoot` and `HarmonyPath` pointing to those reference files. A changed Release DLL is committed to `Assemblies/StopRotting.dll`; unchanged output creates no commit. The build commit updates `About/About.xml` and `CHANGELOG.txt` and includes `[skip ci]`.
