using BepInEx;
using BepInEx.Unity.IL2CPP;
using UnityEngine;

namespace ShowMeTheStats
{
    [BepInPlugin("com.moddingstatshelper.spt", "Modding Stats Helper", "2.0.0")]
    [BepInDependency("com.sptushonka.core")]
    public class ShowMeTheStatsPlugin : BasePlugin
    {
        public override void Load()
        {
            PluginRunner.Start(this, update: Update);

            new ItemShowTooltipPatch().Enable();
            new ShowTooltipPatch().Enable();
            new WeaponUpdatePatch().Enable();
            new DropDownSlotContextPatch().Enable();
            new SlotViewPatch().Enable();
            new ScreenTypePatch().Enable();
            new DropDownSlotContextClosePatch().Enable();
        }

        // CTRL을 누르거나 떼면 떠 있는 부품 툴팁을 다시 그려 스탯 보기와 비교 보기를 바꾼다
        private static void Update()
        {
            if (!Globals.isWeaponModding) return;

            bool isKeyDown = Input.GetKey(KeyCode.LeftControl);
            if (isKeyDown == Globals.isKeyPressed) return;
            Globals.isKeyPressed = isKeyDown;

            // 툴팁이 떠 있을 때만 — 마우스가 부품을 떠난 뒤에 다시 나타나지 않게 한다
            if (Globals.simpleTooltip == null || !Globals.simpleTooltip.isActiveAndEnabled) return;
            Globals.showingItem = true;
            try
            {
                Globals.simpleTooltip.Show(Globals.lastTooltipText, new Il2CppSystem.Nullable<Vector2>(), 0.1f, new Il2CppSystem.Nullable<float>());
            }
            finally
            {
                Globals.showingItem = false;
            }
        }
    }
}
