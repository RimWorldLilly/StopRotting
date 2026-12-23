using System;
using UnityEngine;
using Verse;

namespace Lilly.StopRotting
{
    public enum StopRottingMode
    {
        RemoveComponent = 0,
        BlockTick = 1
    }

    public sealed class StopRottingSettings : ModSettings
    {
        internal StopRottingMode mode = StopRottingMode.RemoveComponent;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref mode, "mode", StopRottingMode.RemoveComponent);
            if (!Enum.IsDefined(typeof(StopRottingMode), mode))
                mode = StopRottingMode.RemoveComponent;
        }
    }

    public sealed class StopRottingMod : Mod
    {
        internal static StopRottingSettings CurrentSettings { get; private set; }

        internal static StopRottingMode CurrentMode
        {
            get
            {
                return CurrentSettings == null
                    ? StopRottingMode.RemoveComponent
                    : CurrentSettings.mode;
            }
        }

        public StopRottingMod(ModContentPack content) : base(content)
        {
            CurrentSettings = GetSettings<StopRottingSettings>();
        }

        public override string SettingsCategory()
        {
            return "Stop Rotting";
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);

            listing.Label("부패 방지 방식 / Rot prevention method");
            listing.Gap(6f);

            if (listing.RadioButtonLabeled(
                "부패 컴포넌트 제거 / Remove CompRottable component",
                CurrentMode == StopRottingMode.RemoveComponent))
                CurrentSettings.mode = StopRottingMode.RemoveComponent;

            listing.Gap(4f);
            listing.Label("CompRottable을 실제 컴포넌트 목록에서 제거합니다. 기존 물체는 다음 컴포넌트 틱 전에 제거하고, 새 물체와 불러온 물체는 초기화 중 제거합니다.");
            listing.Label("Removes CompRottable from the actual component list. Existing things are handled before their next component tick; new and loaded things are handled during initialization.");

            listing.GapLine();

            if (listing.RadioButtonLabeled(
                "부패 틱 차단 / Block rot ticks",
                CurrentMode == StopRottingMode.BlockTick))
                CurrentSettings.mode = StopRottingMode.BlockTick;

            listing.Gap(4f);
            listing.Label("컴포넌트는 유지하고 부패 계산만 차단합니다. 기존 부패 진행도는 신선한 상태로 초기화합니다.");
            listing.Label("Keeps the component and blocks rot processing. Existing rot progress is reset to the fresh stage.");

            listing.End();
        }
    }
}
