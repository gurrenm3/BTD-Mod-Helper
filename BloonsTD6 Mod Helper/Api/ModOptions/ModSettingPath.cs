using System;
using BTD_Mod_Helper.Api.Components;
using BTD_Mod_Helper.Api.Enums;
using BTD_Mod_Helper.Api.Helpers;
using Il2CppAssets.Scripts.Unity.UI_New.Popups;
using Il2CppTMPro;
using NfdSharp;
using UnityEngine;
namespace BTD_Mod_Helper.Api.ModOptions;

/// <summary>
/// Shared base for ModSettings that pick a path on the host computer through a native file dialog
/// </summary>
public abstract class ModSettingPath : ModSetting<string>
{
    internal ModSettingPath(string value) : base(value)
    {
    }

    internal abstract bool PathExists(string path);

    internal abstract Nfd.NfdResult Pick(string defaultPath, out string path);

    /// <inheritdoc />
    public override void SetValue(object val)
    {
        base.SetValue(val);
        if (currentOption != null)
        {
            currentOption.GetDescendent<NK_TextMeshProUGUI>(GetType().Name).SetText((string) val);
        }
    }

    /// <inheritdoc />
    internal override ModHelperOption CreateComponent()
    {
        var option = CreateBaseOption();

        var button = option.BottomRow.AddButton(
            new Info("Input", 1500, 150), VanillaSprites.BlueInsertPanelRound, new Action(() =>
            {
                if (!MelonUtils.IsUnderWineOrSteamProton())
                {
                    FileDialogHelper.PrepareNativeDlls();

                    var defaultPath = PathExists(value) ? value : "";
                    try
                    {
                        var result = Pick(defaultPath, out var path);
                        if (result == Nfd.NfdResult.NFD_OKAY)
                        {
                            SetValue(path);
                        }

                        if (result == Nfd.NfdResult.NFD_ERROR)
                        {
                            ModHelper.Warning($"Picker for {displayName} failed: {Nfd.GetError()}");
                        }
                        else return;
                    }
                    catch (Exception e)
                    {
                        ModHelper.Warning($"Picker for {displayName} failed: {e}");
                    }
                }

                PopupScreen.instance.SafelyQueue(screen =>
                {
                    screen.ShowSetNamePopup(displayName, "Enter the path:", new Action<string>(input =>
                    {
                        var path1 = input?.Trim().Trim('"');
                        if (string.IsNullOrEmpty(path1)) return;

                        if (MelonUtils.IsUnderWineOrSteamProton() && path1.StartsWith('/'))
                        {
                            path1 = "Z:" + path1.Replace('/', '\\');
                        }

                        SetValue(path1);
                    }), value);
                    screen.ModifyField(field =>
                    {
                        field.textComponent.parseCtrlCharacters = false;
                        field.characterLimit = 0;
                        field.characterValidation = TMP_InputField.CharacterValidation.None;
                    });
                });
            })
        );
        button.GetDescendent<Animator>().enabled = false;

        var text = button.AddText(new Info(GetType().Name, InfoPreset.FillParent), value);
        text.Text.parseCtrlCharacters = false;
        text.Text.AutoLocalize = false;

        option.SetResetAction(new Action(() => text.SetText(defaultValue)));

        return option;
    }
}