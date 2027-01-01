using BTD_Mod_Helper.Api.Internal;
using Il2CppAssets.Scripts.Simulation.Towers;
namespace BTD_Mod_Helper.Patches.Towers;

[HarmonyPatch(typeof(Tower), nameof(Tower.OnSold))]
internal class Tower_OnSold
{
    [HarmonyPostfix]
    internal static void Postfix(Tower __instance, float amount)
    {
        ModHelper.PerformHook(mod => mod.OnTowerSold(__instance, amount));
        ModHelperSimData.InvokeEntityHook(__instance, modTower => modTower.OnSold(__instance, amount));
    }
}
