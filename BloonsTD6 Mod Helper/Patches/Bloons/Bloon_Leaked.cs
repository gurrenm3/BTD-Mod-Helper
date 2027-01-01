using System;
using System.Collections.Generic;
using BTD_Mod_Helper.Api.Bloons;
using BTD_Mod_Helper.Api.Internal;
using Il2CppAssets.Scripts.Simulation.Bloons;
namespace BTD_Mod_Helper.Patches.Bloons;

[HarmonyPatch(typeof(Bloon), nameof(Bloon.Leaked))]
internal class Blooon_Leaked
{
    [HarmonyPrefix]
    internal static bool Prefix(Bloon __instance, out (ModBloon Content, List<Bloon> Leaks) __state)
    {
        var result = true;
        var modBloon = __instance.IsDestroyed ? null : __instance.GetModBloon();
        var leaks = SessionData.Instance.LeakedBloons;
        leaks.Add(__instance);
        ModHelper.PerformHook(mod => result &= mod.PreBloonLeaked(__instance));
        if (modBloon != null)
        {
            try
            {
                result &= modBloon.PreLeak(__instance);
            }
            catch (Exception e)
            {
                modBloon.mod.LoggerInstance.Error(e);
            }
        }
        __state = (__instance.IsDestroyed ? null : modBloon, leaks);
        return result;
    }

    [HarmonyPostfix]
    internal static void Postfix(Bloon __instance, (ModBloon Content, List<Bloon> Leaks) __state, bool __runOriginal)
    {
        var leaked = __runOriginal && __instance.IsDestroyed;
        if (!leaked)
        {
            __state.Leaks?.Remove(__instance);
        }

        ModHelper.PerformHook(mod => mod.PostBloonLeaked(__instance));
        if (leaked)
        {
            ModHelperSimData.InvokeEntityHook(__state.Content, modBloon => modBloon.OnLeaked(__instance));
        }
    }
}
