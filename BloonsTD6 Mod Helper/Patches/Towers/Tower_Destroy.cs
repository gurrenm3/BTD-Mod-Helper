using BTD_Mod_Helper.Api.Internal;
using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Simulation.Towers;
namespace BTD_Mod_Helper.Patches.Towers;

[HarmonyPatch(typeof(Tower), nameof(Tower.OnDestroy))]
internal class Tower_Destroy
{
    [HarmonyPostfix]
    internal static void Postfix(Tower __instance)
    {
        try
        {
            ModHelper.PerformHook(mod => mod.OnTowerDestroyed(__instance));
            ModHelperSimData.InvokeEntityHook(__instance, modTower => modTower.OnDestroyed(__instance));
        }
        finally
        {
            ModHelperSimData.RemoveEntityInstance<ModTower, Tower>(__instance);
        }
    }
}
