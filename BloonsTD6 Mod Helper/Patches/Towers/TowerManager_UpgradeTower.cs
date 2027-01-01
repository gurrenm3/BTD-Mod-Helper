using BTD_Mod_Helper.Api.Internal;
using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Simulation.Towers;
namespace BTD_Mod_Helper.Patches.Towers;

[HarmonyPatch(typeof(TowerManager), nameof(TowerManager.UpgradeTower))]
internal class TowerManager_UpgradeTower
{
    [HarmonyPrefix]
    internal static void Prefix(ref Tower tower, ref TowerModel def, ref string __state)
    {
        __state = null;
        foreach (var upgrade in def.appliedUpgrades)
        {
            if (def.appliedUpgrades == null) return;
            if (!tower.towerModel.appliedUpgrades.Contains(upgrade))
            {
                __state = upgrade;
                var unrefTower = tower;
                var unrefDef = def;
                tower = unrefTower;
                def = unrefDef;
            }
        }
    }

    [HarmonyPostfix]
    internal static void Postfix(Tower tower, TowerModel def, string __state)
    {
        if (__state != null)
        {
            ModHelper.PerformHook(mod => mod.OnTowerUpgraded(tower, __state, def));
            if (ModUpgrade.Cache.TryGetValue(__state, out var modUpgrade))
            {
                modUpgrade.OnUpgraded(tower);
                var modTower = ModHelperSimData.GetEntityContent(tower, _ => modUpgrade.Tower);
                modTower?.OnUpgraded(tower, modUpgrade);
            }
        }
    }
}
