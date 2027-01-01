using BTD_Mod_Helper.Api.Internal;
using Il2CppAssets.Scripts.Simulation;

namespace BTD_Mod_Helper.Patches.Sim;

[HarmonyPatch(typeof(Simulation), nameof(Simulation.Delete))]
internal static class Simulation_Delete
{
    [HarmonyPostfix]
    internal static void Postfix(Simulation __instance)
    {
        // Simulation teardown can bypass individual entity destruction callbacks.
        ModHelperSimData.Remove(__instance);
    }
}
