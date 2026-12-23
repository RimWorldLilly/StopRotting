[AI work guide](AI_WORK_GUIDE.md) | [Shared development rules](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)

# Stop Rotting

RimWorld 1.7 mod that prevents rot for things using the vanilla `CompRottable` component. Choose a method in **Options > Mod Settings > Stop Rotting**.

## Rot prevention methods

### Remove CompRottable component

- Removes `CompRottable` from the actual `ThingWithComps.AllComps` list.
- New things and things reconstructing their components while loading a save are handled after `InitializeComps`.
- Existing things are handled before the vanilla component tick loop starts. The list is never modified from inside a component tick.
- The vanilla component-type cache is rebuilt after removal, so `GetComp<CompRottable>()` does not continue returning a removed component.

Other mods that require the component may no longer find it. A component removed from an already-live thing is not recreated until that thing reconstructs its components, such as when a save is loaded again.

### Block rot ticks

- Keeps `CompRottable` attached to the thing.
- Intercepts its private `TickInterval` method, called by both regular interval ticks and rare ticks.
- Resets existing rot progress to zero so the component remains at the fresh stage.
- Does not permanently set `CompRottable.disabled`.

This mode keeps the component available to other systems, but they will continue to see fresh-stage rot progress.

## Compatibility

Only the vanilla `CompRottable` component is covered. Mods with independent rot systems need their own integration. Harmony 3.0 is required.

The default mode is **Remove CompRottable component**. The selected mode is stored in Mod Settings.

## Build

Run `Build.bat` from the mod root. The project targets .NET 10 and references the RimWorld 1.7 game-root `Assembly-CSharp.dll` and `UnityStubs.dll`, plus Harmony 3.0. The build output is `Assemblies/StopRotting.dll`.

## GitHub Actions build

Every branch push and manual workflow run builds the Release DLL on `windows-latest` with .NET SDK 10. CI uses the three reference assemblies from `RimWorldModBase/dll`. When the generated DLL differs, only `Assemblies/StopRotting.dll` is committed back to the same branch; About version and CHANGELOG are updated in that build commit.
