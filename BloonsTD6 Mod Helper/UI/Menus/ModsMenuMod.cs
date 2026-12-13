using System;
using System.Linq;
using BTD_Mod_Helper.Api;
using BTD_Mod_Helper.Api.Components;
using BTD_Mod_Helper.Api.Data;
using BTD_Mod_Helper.Api.Enums;
using BTD_Mod_Helper.Api.Internal;
using Il2CppAssets.Scripts.Unity.Menu;
using Il2CppAssets.Scripts.Unity.UI_New.Popups;
using Il2CppTMPro;
using MelonLoader.InternalUtils;
using UnityEngine;
#if !RELEASELITE
using UnityEngine.Events;
#endif

namespace BTD_Mod_Helper.UI.Menus;

[RegisterTypeInIl2Cpp(false)]
internal class ModsMenuMod(IntPtr ptr) : ModHelperComponent(ptr)
{
    public ModHelperButton MainButton => GetDescendent<ModHelperButton>("MainButton");
    public ModHelperImage Icon => GetDescendent<ModHelperImage>("Icon");
    public ModHelperText Name => GetDescendent<ModHelperText>("Name");
    public ModHelperText Version => GetDescendent<ModHelperText>("Version");
    public ModHelperButton Settings => GetDescendent<ModHelperButton>("Settings");
    public ModHelperButton Warning => GetDescendent<ModHelperButton>("Warning");
    public ModHelperText Hash => GetDescendent<ModHelperText>("Hash");

#if !RELEASELITE
    public UnityAction toggleMod;

    public ModHelperButton Update => GetDescendent<ModHelperButton>("Update");
    public ModHelperImage Restart => GetDescendent<ModHelperImage>("Restart");
#endif

    public static ModsMenuMod CreateTemplate()
    {
        var mod = Create<ModsMenuMod>(new Info("ModTemplate")
        {
            Height = 200,
            FlexWidth = 1
        });

        var panel = mod.AddButton(new Info("MainButton", InfoPreset.FillParent), "", null);

        panel.AddImage(new Info("Icon", ModsMenu.Padding * 2, 0, ModsMenu.ModIconSize, new Vector2(0, 0.5f)), "");

#if !RELEASELITE
        panel.AddImage(new Info("Restart", ModsMenu.Padding * 2, 0, ModsMenu.ModIconSize, ModsMenu.ModIconSize,
            new Vector2(0, 0.5f)), VanillaSprites.RestartIcon);
#endif

        var name = panel.AddText(new Info("Name", ModsMenu.ModNameWidth, ModsMenu.ModNameHeight), "Name",
            ModsMenu.FontMedium);
        name.Text.AutoLocalize = false;

        var version = panel.AddText(new Info("Version", ModsMenu.Padding * -3, 0, ModsMenu.ModNameWidth / 5f,
            ModsMenu.ModNameHeight,
            new Vector2(1, 0.5f)), "v0.0.0", ModsMenu.FontSmall);
        version.Text.fontStyle = FontStyles.SmallCaps;
        version.Text.textWrappingMode = TextWrappingModes.NoWrap;
        version.EnableAutoSizing(ModsMenu.FontSmall);

#if !RELEASELITE
        panel.AddButton(new Info("Update", ModsMenu.Padding / -2f, ModsMenu.Padding / -2f, ModsMenu.ModPanelHeight / 2f,
            new Vector2(1, 1)), VanillaSprites.UpgradeBtn, null);
#endif

        panel.AddButton(new Info("Settings", ModsMenu.Padding / -2f, ModsMenu.Padding / 2f,
            ModsMenu.ModPanelHeight / 3f, new Vector2(1, 0)), VanillaSprites.SettingsIconSmall, null);

        panel.AddButton(new Info("Warning", ModsMenu.Padding / 2f, ModsMenu.Padding / -2f, ModsMenu.ModPanelHeight / 2f,
            new Vector2(0, 1)), VanillaSprites.NoticeBtn, null);

        var hash = panel.AddText(new Info("Hash", ModsMenu.ModNameWidth, 50)
        {
            Y = -75
        }, "Hash", 25);
        hash.Text.AutoLocalize = false;

        mod.SetActive(false);

        return mod;
    }
}

internal static class ModsMenuModExt
{
    public static void SetMod(this ModsMenuMod mod, ModHelperData modHelperData, MelonBase melonMod = null)
    {
        mod.MainButton.Image.SetSprite(GetBackground(modHelperData));
        mod.MainButton.Button.SetOnClick(() =>
        {
            ModsMenu.SetSelectedMod(modHelperData);
#if !RELEASELITE
            switch (modHelperData.Enabled)
            {
                case false when Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift):
                    ModsMenu.EnableSelectedMod();
                    return;
                case true when Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt):
                    ModsMenu.DisableSelectedMod();
                    return;
            }
#endif
            MenuManager.instance.buttonClick3Sound.Play("ClickSounds");
        });

        if (!modHelperData.HasNoIcon && modHelperData.GetIcon() is Sprite sprite)
        {
            mod.Icon.Image.SetSprite(sprite);
        }

        mod.Name.SetText(modHelperData.DisplayName);
        mod.Version.SetText("v" + modHelperData.Version);
        mod.Settings.Button.SetOnClick(() => ModSettingsMenu.Open(melonMod));

#if !RELEASELITE
        // ReSharper disable once AsyncVoidLambda
        mod.Update.Button.SetOnClick(async () => await ModHelperGithub.DownloadLatest(modHelperData));
#endif

        mod.Settings.SetActive(false);
        mod.Warning.SetActive(false);

        if (melonMod is BloonsMod bloonsMod)
        {
            if (bloonsMod.ModSettings.Any())
            {
                mod.Settings.SetActive(true);
            }

            if (bloonsMod.loadErrors.Any())
            {
                mod.Warning.SetActive(true);
                mod.Warning.Button.SetOnClick(() =>
                {
                    PopupScreen.instance.SafelyQueue(screen =>
                    {
                        screen.ShowOkPopup(bloonsMod.loadErrors.Join(null, "\n"));
                        screen.MakeTextScrollable();
                    });
                });
            }
        }
        else if (modHelperData.IsUpdaterPlugin())
        {
            mod.Settings.SetActive(true);
        }

        mod.Hash.SetText(melonMod?.MelonAssembly?.Hash ?? "");

        mod.Hash.SetActive(ModsMenu.ShowHashes);

        mod.Refresh(modHelperData);

        mod.SetActive(true);

#if !RELEASELITE
        mod.toggleMod = new Action(() =>
        {
            if (modHelperData.Mod is MelonMain) return;

            switch (modHelperData.Enabled)
            {
                case false:
                    modHelperData.MoveToEnabledFolder();
                    break;
                case true:
                    modHelperData.MoveToDisabledFolder();
                    modHelperData.WarningsFromDisabling(() => modHelperData.MoveToEnabledFolder());
                    break;
            }
            mod.Refresh(modHelperData);
            MenuManager.instance.buttonClick3Sound.Play("ClickSounds");
        });
#endif
    }

    public static void Refresh(this ModsMenuMod mod, ModHelperData modHelperData)
    {
        mod.MainButton.Image.SetSprite(GetBackground(modHelperData));
#if !RELEASELITE
        mod.Update.SetActive(modHelperData.UpdateAvailable);
        mod.Restart.SetActive(modHelperData.RestartRequired);
        mod.Version.Text.color = modHelperData.OutOfDate
            ? Color.red
            : Color.white;
#endif
        mod.Version.SetText("v" + modHelperData.Version);

        mod.Icon.SetActive(!modHelperData.HasNoIcon);
        mod.Icon.RectTransform.sizeDelta = modHelperData.SquareIcon
            ? new Vector2(ModsMenu.ModPanelHeight - 4, ModsMenu.ModPanelHeight - 4)
            : new Vector2(ModsMenu.ModIconSize, ModsMenu.ModIconSize);
    }

    public static string GetBackground(ModHelperData data)
    {
#if !RELEASELITE
        if (!data.Enabled)
            return VanillaSprites.MainBGPanelGrey;
#endif
        if (data.Mod == ModContent.GetInstance<MelonMain>())
            return VanillaSprites.MainBGPanelYellow;
        if (data.Mod?.Games.Any(attribute => attribute.Name == UnityInformationHandler.GameName) == false)
            return VanillaSprites.MainBgPanelHematite;
        if (data.Mod is MelonPlugin)
            return VanillaSprites.MainBgPanelJukebox;
        if (data.Mod != null && data.Mod is not BloonsMod)
            return VanillaSprites.MainBGPanelBlueNotches;

        return VanillaSprites.MainBGPanelBlue;
    }
}