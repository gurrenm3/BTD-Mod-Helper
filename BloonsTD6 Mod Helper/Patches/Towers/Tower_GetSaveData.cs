using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Api.Internal;
using Il2CppAssets.Scripts.Models.Profile;
using Il2CppAssets.Scripts.Simulation.Towers;
namespace BTD_Mod_Helper.Patches.Towers;

[HarmonyPatch(typeof(Tower), nameof(Tower.GetSaveData))]
internal class Tower_GetSaveData
{
    [HarmonyPostfix]
    internal static void Postfix(Tower __instance, TowerSaveDataModel __result)
    {
        if (__instance == null) return;
        ModHelper.PerformHook(mod => mod.OnTowerSaved(__instance, __result));
        
        ModTowerSaveData.SaveAll(__instance, __result);
        ModHelperSimData.InvokeEntityHook(__instance, modTower => modTower.OnSaved(__instance, __result));
    }
}
