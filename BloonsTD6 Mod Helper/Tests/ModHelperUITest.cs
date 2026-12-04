#if !RELEASELITE
using System.Collections;
using BTD_Mod_Helper.Api.Testing;
using BTD_Mod_Helper.UI.Menus;
using Il2CppAssets.Scripts.Unity.Menu;
using Il2CppAssets.Scripts.Unity.UI_New.Main;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace BTD_Mod_Helper.Tests;

internal class ModHelperUITest : ModTest
{
    public override IEnumerator Test()
    {
        yield return EnsureOnMainMenuWithNoPopUps();

        var mainMenu = AssertNotNull(Object.FindObjectOfType<MainMenu>(), "MainMenu not found");
        var modsButton = AssertNotNull(mainMenu.transform.Find("BottomButtonGroup/Mods")?.GetComponentInChildren<Button>(),
            "Mods button not found");

        modsButton!.onClick.Invoke();

        yield return new WaitForSecondsRealtime(1f);

        Assert(GetInstance<ModsMenu>().IsOpen, "Mods menu didn't open");

        AssertComponentExists<Button>("ModBrowserButton").onClick.Invoke();

        yield return new WaitForSecondsRealtime(1f);

        Assert(GetInstance<ModBrowserMenu>().IsOpen, "Mod browser didn't open");
        AssertComponentExists<RectTransform>("Searching");
        AssertComponentExists<RectTransform>("Sorting");
        AssertComponentExists<RectTransform>("Filter");
        AssertComponentExists<RectTransform>("Mod 0");

        MenuManager.instance.CloseCurrentMenu();

        yield return new WaitForSecondsRealtime(1f);

        Assert(GetInstance<ModsMenu>().IsOpen, "Didn't go back to the mods menu");
    }
}
#endif