using BTD_Mod_Helper.Api.Bloons;
using BTD_Mod_Helper.Api.Internal;
using Il2CppAssets.Scripts.Simulation.Bloons;

namespace BTD_Mod_Helper.Patches.Bloons;

[HarmonyPatch(typeof(Bloon), nameof(Bloon.OnDestroy))]
internal static class Bloon_OnDestroy
{
    [HarmonyPostfix]
    internal static void Postfix(Bloon __instance)
    {
        try
        {
            ModHelperSimData.InvokeEntityHook(__instance, modBloon => modBloon.OnDestroyed(__instance));
        }
        finally
        {
            ModHelperSimData.RemoveEntityInstance<ModBloon, Bloon>(__instance);
        }
    }
}
