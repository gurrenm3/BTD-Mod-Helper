using System;
using System.Collections.Generic;
using System.Linq;
using BTD_Mod_Helper.Api;
using BTD_Mod_Helper.Api.Internal;
using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Profile;
using Il2CppAssets.Scripts.Simulation.Towers;
namespace BTD_Mod_Helper.Patches.Towers;

[HarmonyPatch(typeof(Tower), nameof(Tower.SetSaveData))]
internal class Tower_SetSaveData
{
    [HarmonyPostfix]
    internal static void Postfix(Tower __instance, TowerSaveDataModel towerData)
    {
        if (__instance == null) return;
        ModHelper.PerformHook(mod => mod.OnTowerLoaded(__instance, towerData));

        ModTowerSaveData.LoadAll(__instance, towerData);
        ModHelperSimData.InvokeEntityHook(__instance, modTower => modTower.OnLoaded(__instance, towerData));
    }
}
