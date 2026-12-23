using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Lilly.StopRotting
{
    internal static class StopRottingUtility
    {
        private static readonly MethodInfo RebuildCompsByType =
            AccessTools.Method(typeof(ThingWithComps), "RebuildCompsByType");

        internal static void RemoveRottableComponents(ThingWithComps thing)
        {
            if (thing == null)
                return;

            List<ThingComp> comps = thing.AllComps;
            bool removed = false;
            for (int i = comps.Count - 1; i >= 0; i--)
            {
                if (comps[i] is CompRottable)
                {
                    comps.RemoveAt(i);
                    removed = true;
                }
            }

            // GetComp<T>() uses a private type cache built by InitializeComps.
            // Rebuild it after mutating the actual component list.
            if (removed && RebuildCompsByType != null)
                RebuildCompsByType.Invoke(thing, null);
        }
    }

    [StaticConstructorOnStartup]
    internal static class StopRottingBootstrap
    {
        static StopRottingBootstrap()
        {
            new Harmony("Lilly.StopRotting").PatchAll(Assembly.GetExecutingAssembly());
            Log.Message("[Stop Rotting] Selectable rot prevention modes loaded.");
        }
    }

    // New and save-loaded things are handled as soon as their component list
    // and the vanilla component type cache have been initialized.
    [HarmonyPatch(typeof(ThingWithComps), "InitializeComps")]
    internal static class ThingWithComps_InitializeComps_StopRottingPatch
    {
        private static void Postfix(ThingWithComps __instance)
        {
            if (StopRottingMod.CurrentMode == StopRottingMode.RemoveComponent)
                StopRottingUtility.RemoveRottableComponents(__instance);
        }
    }

    // Existing things are handled before vanilla starts enumerating their
    // component list. Never remove a component from inside CompRottable's tick.
    [HarmonyPatch(typeof(ThingWithComps), "TickInterval")]
    internal static class ThingWithComps_TickInterval_StopRottingPatch
    {
        private static void Prefix(ThingWithComps __instance)
        {
            if (StopRottingMod.CurrentMode == StopRottingMode.RemoveComponent)
                StopRottingUtility.RemoveRottableComponents(__instance);
        }
    }

    [HarmonyPatch(typeof(ThingWithComps), "TickRare")]
    internal static class ThingWithComps_TickRare_StopRottingPatch
    {
        private static void Prefix(ThingWithComps __instance)
        {
            if (StopRottingMod.CurrentMode == StopRottingMode.RemoveComponent)
                StopRottingUtility.RemoveRottableComponents(__instance);
        }
    }

    // CompTickInterval and CompTickRare both call CompRottable.TickInterval.
    // This mode preserves the component but blocks only the vanilla rot logic.
    [HarmonyPatch(typeof(CompRottable), "TickInterval")]
    internal static class CompRottable_TickInterval_StopRottingPatch
    {
        private static bool Prefix(CompRottable __instance)
        {
            StopRottingMode mode = StopRottingMod.CurrentMode;
            if (mode == StopRottingMode.RemoveComponent)
                return false;
            if (mode != StopRottingMode.BlockTick)
                return true;

            if (__instance != null)
            {
                // Older releases stored disabled=true. Re-enable the vanilla
                // component so the fresh-stage inspect string stays available.
                __instance.disabled = false;
                if (__instance.RotProgress != 0f)
                    __instance.RotProgress = 0f;
            }

            return false;
        }
    }
}
