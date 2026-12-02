using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.TowerSets;
using Il2CppNinjaKiwi.Common.ResourceUtils;
namespace BTD_Mod_Helper.Patches.UI;

/// <remarks>
/// The string and ChallengeCustomTowers overloads both resolve a TowerModel and delegate to this one,
/// which is where the background sprite actually gets set
/// </remarks>
[HarmonyPatch(typeof(TowerImageLoader), nameof(TowerImageLoader.Load),
    typeof(TowerModel), typeof(bool), typeof(bool), typeof(bool), typeof(bool), typeof(bool))]
internal static class TowerImageLoader_Load
{
    [HarmonyPostfix]
    private static void Postfix(TowerImageLoader __instance, TowerModel towerModel, bool useRoundBg)
    {
        if (towerModel != null &&
            ModTowerHelper.ModTowerCache.TryGetValue(TowerFamilyModel.SourceNameOf(towerModel.name),
                out var modTower) &&
            modTower.ModTowerSet is { } modTowerSet &&
            __instance.bg != null)
        {
            ResourceLoader.LoadSpriteFromSpriteReferenceAsync(
                useRoundBg ? modTowerSet.SeatReference : modTowerSet.ContainerReference, __instance.bg);
        }
    }
}