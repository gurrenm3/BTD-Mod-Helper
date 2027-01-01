using BTD_Mod_Helper.Api.Internal;
using Il2CppAssets.Scripts.Simulation.Towers;
namespace BTD_Mod_Helper.Patches.Towers;

[HarmonyPatch(typeof(Tower), nameof(Tower.UnHighlight))]
internal class Tower_UnHighlight
{
    [HarmonyPostfix]
    internal static void Postfix(Tower __instance)
    {
        ModHelper.PerformHook(mod => mod.OnTowerDeselected(__instance));
        ModHelperSimData.InvokeEntityHook(__instance, modTower => modTower.OnDeselected(__instance));
    }
}
