using BTD_Mod_Helper.Api.Internal;
using Il2CppAssets.Scripts.Unity.UI_New.InGame.TowerSelectionMenu;
namespace BTD_Mod_Helper.Patches.Towers;

[HarmonyPatch(typeof(TowerSelectionMenu), nameof(TowerSelectionMenu.Show))]
internal class Tower_Highlight
{
    [HarmonyPostfix]
    internal static void Postfix(TowerSelectionMenu __instance)
    {
        var tower = __instance.selectedTower?.tower;
        if (tower == null) return;

        ModHelper.PerformHook(mod => mod.OnTowerSelected(tower));
        ModHelperSimData.InvokeEntityHook(tower, modTower => modTower.OnSelected(tower));
    }
}
