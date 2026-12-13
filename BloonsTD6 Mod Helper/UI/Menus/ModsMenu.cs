using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using BTD_Mod_Helper.Api;
using BTD_Mod_Helper.Api.Components;
using BTD_Mod_Helper.Api.Enums;
using BTD_Mod_Helper.Api.Helpers;
using BTD_Mod_Helper.Api.Internal;
using BTD_Mod_Helper.UI.BTD6;
using Il2CppAssets.Scripts.Unity.UI_New;
using Il2CppAssets.Scripts.Unity.UI_New.ChallengeEditor;
using Il2CppAssets.Scripts.Unity.UI_New.InGame;
using Il2CppAssets.Scripts.Unity.UI_New.Popups;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI.Extensions;
using Color = UnityEngine.Color;
using Image = UnityEngine.UI.Image;
using ModHelperData = BTD_Mod_Helper.Api.Data.ModHelperData;
using Object = Il2CppSystem.Object;
using TaskScheduler = BTD_Mod_Helper.Api.TaskScheduler;
#if !RELEASELITE
using System.Threading.Tasks;
using Il2CppAssets.Scripts.Unity.Menu;
using UnityEngine.EventSystems;
#endif

namespace BTD_Mod_Helper.UI.Menus;

/// <summary>
/// The ModGameMenu for the screen showing current mods
/// </summary>
internal class ModsMenu : ModGameMenu<ExtraSettingsScreen>
{

    internal const int Padding = 50;

    internal const int MenuWidth = 3600;
    internal const int MenuHeight = 1900;

    internal const int LeftMenuWidth = 1750;
    internal const int RightMenuWidth = 1750;

    internal const int ModNameWidth = 1000;

    internal const int ModIconSize = 250;
    internal const int ModPanelHeight = 200;
    internal const int ModNameHeight = 150;
    internal const int OtherHeight = 100;

    internal const int FontSmall = 52;
    internal const int FontMedium = 69;
    internal const int FontLarge = 80;

    private static Dictionary<ModHelperData, ModsMenuMod> modPanels = new();

    private static ModHelperScrollPanel modsList;
    private static ModHelperPanel selectedModPanel;
    private static ModHelperText selectedModName;
    private static ModHelperText selectedModAuthor;
    private static ModHelperText selectedModVersion;
    private static ModHelperText selectedModDescription;
    private static ModHelperButton selectedModSettingsButton;
    private static ModHelperButton selectedModHomeButton;
    private static ModHelperImage selectedModIcon;
    private static ModHelperButton selectedModLocalization;

#if !RELEASELITE
    private static ModHelperButton selectedModUpdateButton;
    private static ModHelperButton selectedModDisableButton;
    private static ModHelperButton selectedModEnableButton;
    private static ModHelperButton selectedModDeleteButton;
    private static ModHelperButton updateAllButton;
    private static ModHelperImage selectedModLoadingSpinner;

    private static readonly string[] SortOptions =
    [
        ModHelper.Localize("AllMods", "All"),
        ModHelper.Localize("ActiveMods", "Active"),
        ModHelper.Localize("InactiveMods", "Inactive"),
        ModHelper.Localize("ModUpdates", "Updates")
    ];

    private static int currentSort;
    private static Task updateTask;
#endif

    private static ModsMenuMod modTemplate;
    private static ModHelperPanel restartPanel;

    private static Animator bottomGroupAnimator;


    internal static ModHelperData selectedMod;

    private static bool RestartRequired =>
#if !RELEASELITE
        ModHelperData.All.Any(data => data.RestartRequired) ||
#endif
        ModHelper.Mods.Any(bloonsMod =>
            bloonsMod.ModSettings.Values.Any(setting => setting.needsRestartRightNow)
        );

    internal static bool ShowHashes { get; private set; }


    private static readonly string NoDescription = ModHelper.Localize(nameof(NoDescription), "No description given");
    private static readonly string DeleteMod = ModHelper.Localize(nameof(DeleteMod), "Delete Mod");
    private static readonly string DeleteModWarning = ModHelper.Localize(nameof(DeleteModWarning),
        "Are you sure you want to delete this mod? This action cannot be undone.");
    private static readonly string CreateMod = ModHelper.Localize(nameof(CreateMod), "Create Mod");
    private static readonly string CreateModDescription = ModHelper.Localize(nameof(CreateModDescription), """
        Name of mod to create/upgrade. 
        Example: 'TitleCaseButWithoutSpaces'
        """);
    private static readonly string RestartRequiredPopup = ModHelper.Localize(nameof(RestartRequiredPopup),
        "Changes you've made will require restarting the game to take effect. Would you like to do that now?");
    private static readonly string AprilFoolsTrophies = ModHelper.Localize(nameof(AprilFoolsTrophies), "Get 100 Trophies");
    private static readonly string ConfirmUpdateAllMods = ModHelper.Localize(nameof(ConfirmUpdateAllMods),
        "Confirm Update All Mods?");
    private static readonly string UpdateAllModsBody = ModHelper.Localize(nameof(UpdateAllModsBody),
        "This will update all mods to latest versions with no further confirmation.");
    private static readonly string UpdateAll = ModHelper.Localize(nameof(UpdateAll), "Update All");
    private static readonly string BrowseMods = ModHelper.Localize(nameof(BrowseMods), "Browse Mods");
    private static readonly string ModUpdateSuccess = ModHelper.Localize(nameof(ModUpdateSuccess),
        "Successfully updated mods, remember to restart to apply changes.");
    private static readonly string DisableAll = ModHelper.Localize(nameof(DisableAll), "Disable All");
    private static readonly string EnableAll = ModHelper.Localize(nameof(EnableAll), "Enable All");
    private static readonly string Version = ModHelper.Localize(nameof(Version), "Version");
    private static readonly string ExportLocalization = ModHelper.Localize(nameof(ExportLocalization),
        "Export Localization");
    private static readonly string ExportLocalizationBody = ModHelper.Localize(nameof(ExportLocalizationBody), """
        Would you like to export this mod's current localization? 
        A file will be created that can be edited to change this mod's text for your language.
        """);
    private static readonly string LocalizationGenerated = ModHelper.Localize(nameof(LocalizationGenerated),
        "Localization Generated");
    private static readonly string LocalizationGeneratedBody =
        ModHelper.Localize(nameof(LocalizationGeneratedBody), "Would you like to view the generated file?");
    private static readonly string LocalizationFailed = ModHelper.Localize(nameof(LocalizationFailed),
        "Localization failed to generate, see console for details.");

    /// <inheritdoc />
    public override bool OnMenuOpened(Object data)
    {
        GameMenu.anim.updateMode = AnimatorUpdateMode.UnscaledTime;
        CommonForegroundHeader.SetText("Mods");

        var panelTransform = GameMenu.gameObject.GetComponentInChildrenByName<RectTransform>("Panel");
        var panel = panelTransform.gameObject;
        panel.DestroyAllChildren();

        var modsMenu = panel.AddModHelperPanel(new Info("ModsMenu", 0, 100, MenuWidth, MenuHeight));

        CreateLeftMenu(modsMenu);
        CreateRightMenu(modsMenu);
        CreateExtraButtons(GameMenu);

        selectedMod ??= ModHelper.Main.GetModHelperData();

        SetSelectedMod(selectedMod!);

        MelonCoroutines.Start(CreateModPanels());

        if (InGame.instance != null)
        {
            var clickBlock = GameMenu.gameObject.GetComponentInChildrenByName<NonDrawingGraphic>("ClickBlock").gameObject;
            clickBlock.RemoveComponent<NonDrawingGraphic>();

            TaskScheduler.ScheduleTask(() =>
            {
                var image = clickBlock.AddComponent<Image>();
                image.color = new Color(0, 0, 0, 0.25f);
                clickBlock.AddComponent<Lightbox>();
            });
        }

        return false;
    }

    private IEnumerator CreateModPanels()
    {
#if !RELEASELITE
        updateAllButton.gameObject.SetActive(modPanels.Keys.Any(data => data.UpdateAvailable));
#endif
        if (RestartRequired)
        {
            restartPanel.SetActive(true);
            restartPanel.GetComponent<Animator>().Play("PopupScaleIn");
        }

        yield return null;

        if (Closing) yield break;

        var keys = modPanels.Keys.ToList();
        for (var index = 0; index < keys.Count; index++)
        {
            var data = keys[index];
            var panel = modPanels[data] = modTemplate.Duplicate(data.Name);
            if (index > 6) yield return null;

            if (Closing) yield break;

            panel.SetMod(data, data.Mod);
            if (index > 6) yield return null;

            if (Closing) yield break;
        }

        Refresh();
    }

    private static void CreateExtraButtons(ExtraSettingsScreen gameMenu)
    {
        var bottomButtonGroup = gameMenu.gameObject.AddModHelperPanel(new Info("BottomButtonGroup")
        {
            Height = 400,
            AnchorMin = Vector2.zero,
            AnchorMax = new Vector2(1, 0),
            Pivot = new Vector2(0.5f, 0)
        });
        bottomGroupAnimator = bottomButtonGroup.AddComponent<Animator>();
        bottomGroupAnimator.runtimeAnimatorController = Animations.PopupAnim;
        bottomGroupAnimator.speed = .55f;
        bottomGroupAnimator.Play("PopupSlideIn");

#if !RELEASELITE
        var modBrowserButton = bottomButtonGroup.AddButton(new Info("ModBrowserButton", -225, Padding, 400)
        {
            Anchor = new Vector2(1, 0),
            Pivot = new Vector2(0.5f, 0)
        }, VanillaSprites.WoodenRoundButton, new Action(() => Open<ModBrowserMenu>()));
        modBrowserButton.AddImage(new Info("ComputerMonkey", InfoPreset.FillParent), VanillaSprites.BenjaminIcon);
        modBrowserButton.AddText(new Info("Text", 0, -200, 500, 150), BrowseMods, 60f);
        modBrowserButton.SetActive(InGame.instance == null);
#endif

        var createModButton = bottomButtonGroup.AddButton(new Info("CreateModButton", 225, Padding, 400)
        {
            Anchor = Vector2.zero,
            Pivot = new Vector2(0.5f, 0)
        }, VanillaSprites.EditChallengeIcon, new Action(() =>
        {
            if (!Directory.Exists(MelonMain.ModSourcesFolder))
            {
                Directory.CreateDirectory(MelonMain.ModSourcesFolder);
                ModHelperFiles.CreateSourcesFiles(MelonMain.ModSourcesFolder);
            }
            PopupScreen.instance.SafelyQueue(screen => screen.ShowSetNamePopup(CreateMod.Localize(),
                CreateModDescription.Localize(), new Action<string>(s =>
                {
                    if (string.IsNullOrEmpty(s)) return;
                    TemplateMod.CreateModButtonClicked(s);
                }), null));
            PopupScreen.instance.SafelyQueue(screen => screen.ModifyField(tmpInputField =>
            {
                tmpInputField.textComponent.font = Fonts.Btd6FontBody;
                tmpInputField.characterLimit = 50;
                tmpInputField.characterValidation = TMP_InputField.CharacterValidation.Alphanumeric;
            }));
        }));

        createModButton.AddText(new Info("Text", 0, -200, 500, 100), CreateMod, 60f);

        createModButton.SetActive(InGame.instance == null);


        restartPanel = gameMenu.gameObject.AddModHelperPanel(new Info("RestartPanel", -50, -50, 350)
        {
            Pivot = Vector2.one,
            Anchor = Vector2.one
        });
        var animator = restartPanel.AddComponent<Animator>();
        animator.runtimeAnimatorController = Animations.PopupAnim;
        animator.speed *= .7f;
        restartPanel.SetActive(false);

        restartPanel.AddButton(new Info("Restart", InfoPreset.FillParent), VanillaSprites.RestartBtn,
            new Action(() =>
            {
                PopupScreen.instance.SafelyQueue(screen => screen.ShowPopup(PopupScreen.Placement.menuCenter,
                    LocalizationHelper.RestartRequired.Localize(),
                    RestartRequiredPopup.Localize(), new Action(ProcessHelper.RestartGame),
                    "Yes", null, "No", Popup.TransitionAnim.Scale));
            }));
        restartPanel.AddText(new Info("Text", 0, -200, 500, 100), "Restart", FontMedium);


        if (DateTime.Now is {Month: 4, Day: 1})
        {
            var march32 = bottomButtonGroup.AddButton(new Info("March32ndButton")
            {
                Width = 1000, Height = 250, Y = Padding, Anchor = new Vector2(0.5f, 0), Pivot = new Vector2(0.5f, 0)
            }, VanillaSprites.GreenBtnLong, new Action(() =>
            {
                if (ModHelper.IsEpic)
                {
                    ProcessHelper.OpenURL("https://www.youtube.com/watch?v=dQw4w9WgXcQ?autoplay=1");
                }
                else
                {
                    EmbeddedBrowser.OpenURL("https://www.youtube.com/watch?v=dQw4w9WgXcQ?autoplay=1");
                }
            }));
            march32.AddText(new Info("Text", InfoPreset.FillParent), AprilFoolsTrophies, 80f);
            march32.AddImage(new Info("TrophyL", -475, 0, 300), VanillaSprites.TrophyIcon);
            march32.AddImage(new Info("TrophyR", 475, 0, 300), VanillaSprites.TrophyIcon);
        }
    }

    /// <inheritdoc />
    public override void OnMenuClosed()
    {
        bottomGroupAnimator.Play("PopupSlideOut");
        restartPanel.GetComponent<Animator>().Play("PopupScaleOut");

        modPanels.Clear();
    }

#if !RELEASELITE
    /// <inheritdoc />
    public override void OnMenuUpdate()
    {
        if (Input.GetMouseButtonUp(1))
        {
            var raycastResults = new Il2CppSystem.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current)
            {
                position = Input.mousePosition
            }, raycastResults);

            foreach (var result in raycastResults)
            {
                var parent = result.gameObject.transform.parent;
                if (parent != null && parent.gameObject.HasComponent(out ModsMenuMod modsMenuMod))
                {
                    modsMenuMod.toggleMod?.Invoke();
                    break;
                }
            }
        }
        if (selectedModLoadingSpinner != null)
        {
            selectedModLoadingSpinner.transform.Rotate(0, 0, -2);
            selectedModLoadingSpinner.SetActive(updateTask is {IsCompleted: false});
        }
    }
#endif

    internal static void SetSelectedMod(ModHelperData modSelected)
    {
        selectedMod = modSelected;

        selectedModName.Text.AutoLocalize = modSelected.DisplayNameKey != null;
        selectedModName.SetText(modSelected.DisplayNameKey ?? modSelected.DisplayName);
        selectedModAuthor.SetText(modSelected.DisplayAuthor);
        selectedModVersion.SetText("v" + modSelected.Version);
        selectedModDescription.Text.AutoLocalize = modSelected.DisplayDescriptionKey != null;
        selectedModDescription.SetText(modSelected.DisplayDescriptionKey ?? modSelected.DisplayDescription);

        selectedModAuthor.Text.SetFaceColor(BlatantFavoritism.GetColor(modSelected.RepoOwner));

        if (!modSelected.HasNoIcon && modSelected.GetIcon() is Sprite sprite)
        {
            selectedModIcon.gameObject.SetActive(true);
            selectedModIcon.Image.SetSprite(sprite);
        }
        else
        {
            selectedModIcon.gameObject.SetActive(false);
        }
        selectedModHomeButton.SetActive(selectedMod.ReadmeUrl != null);

        selectedModSettingsButton.gameObject.SetActive(modSelected.Mod is BloonsMod bloonsMod &&
                                                       bloonsMod.ModSettings.Any() ||
                                                       modSelected.IsUpdaterPlugin());

#if !RELEASELITE
        selectedModUpdateButton.gameObject.SetActive(modSelected.UpdateAvailable);


        selectedModDisableButton.SetActive(modSelected.Enabled && selectedMod.Mod is not MelonMain);
        selectedModEnableButton.SetActive(!modSelected.Enabled && selectedMod.Mod is not MelonMain);
        selectedModDeleteButton.SetActive(!modSelected.Enabled && modSelected.Mod is null);
#endif
    }

#if !RELEASELITE
    private static void SortMods(int selectedIndex)
    {
        currentSort = selectedIndex;
        foreach (var (modHelperData, modPanel) in modPanels)
        {
            if (modPanel != null)
            {
                switch (selectedIndex)
                {
                    default:
                        modPanel.gameObject.SetActive(true);
                        break;
                    case 1:
                        modPanel.gameObject.SetActive(ModHelperData.Active.Contains(modHelperData));
                        break;
                    case 2:
                        modPanel.gameObject.SetActive(ModHelperData.Inactive.Contains(modHelperData));
                        break;
                    case 3:
                        modPanel.gameObject.SetActive(modHelperData.UpdateAvailable);
                        break;
                }
            }
        }

        Refresh();
    }
#endif

    private static void CreateLeftMenu(ModHelperPanel modsMenu)
    {
        var leftMenu = modsMenu.AddPanel(
            new Info("LeftMenu", (MenuWidth - LeftMenuWidth) / -2f, 0, LeftMenuWidth, MenuHeight),
            VanillaSprites.MainBGPanelBlue, RectTransform.Axis.Vertical, Padding, Padding
        );

#if !RELEASELITE
        var topRow = leftMenu.AddScrollPanel(new Info("TopRow")
        {
            Height = ModNameHeight,
            FlexWidth = 1
        }, RectTransform.Axis.Horizontal, null, Padding);
        topRow.AddComponent<Image>();
        topRow.Mask.showMaskGraphic = false;
        topRow.Mask.enabled = false;
        topRow.ScrollContent.RectTransform.pivot = new Vector2(0, 0.5f);

        topRow.ScrollContent.AddDropdown(new Info("ModFilter", 500f, ModNameHeight), SortOptions.ToIl2CppList(),
            ModNameHeight * 4,
            new Action<int>(SortMods), VanillaSprites.BlueInsertPanelRound, FontSmall
        );

        // ReSharper disable once AsyncVoidLambda
        updateAllButton = topRow.ScrollContent.AddButton(
            new Info("UpdateAll", height: ModNameHeight, width: ModNameHeight * ModHelperButton.LongBtnRatio),
            VanillaSprites.GreenBtnLong, new Action(() =>
            {
                PopupScreen.instance.SafelyQueue(screen => screen.ShowPopup(PopupScreen.Placement.menuCenter,
                    ConfirmUpdateAllMods.Localize(),
                    UpdateAllModsBody.Localize(), new Action(async () =>
                    {
                        foreach (var (data, panel) in modPanels
                                     .Where(kvp => kvp.Key.UpdateAvailable))
                        {
                            await ModHelperGithub.DownloadLatest(data, true, null, task => updateTask = task);
                            panel.Refresh(data);
                        }

                        Refresh();
                        PopupScreen.instance.SafelyQueue(popupScreen =>
                            popupScreen.ShowOkPopup(ModUpdateSuccess.Localize()));
                    }), "Yes", null, "No", Popup.TransitionAnim.Scale));
            })
        );
        updateAllButton.SetActive(false);
        updateAllButton.AddText(new Info("UpdateAllText", InfoPreset.FillParent), UpdateAll, FontSmall);

        var disableAll = topRow.ScrollContent.AddButton(
            new Info("DisableAll", height: ModNameHeight, width: ModNameHeight * ModHelperButton.LongBtnRatio),
            VanillaSprites.RedBtnLong, new Action(() =>
            {
                foreach (var modHelperData in ModHelperData.All.Where(data =>
                             data.Enabled && data.Mod is not MelonMain))
                {
                    modHelperData.MoveToDisabledFolder(true);
                }
                SortMods(currentSort);
                MenuManager.instance.buttonClickSound.Play("ClickSounds");
            }));
        disableAll.AddText(new Info("Text", InfoPreset.FillParent), DisableAll, FontSmall);

        var enableAll = topRow.ScrollContent.AddButton(
            new Info("EnableAll", height: ModNameHeight, width: ModNameHeight * ModHelperButton.LongBtnRatio),
            VanillaSprites.GreenBtnLong, new Action(() =>
            {
                var any = false;
                foreach (var modHelperData in ModHelperData.All.Where(data =>
                             !data.Enabled && data.Mod is not MelonMain))
                {
                    modHelperData.MoveToEnabledFolder();
                    any = true;
                }
                if (any)
                {
                    SortMods(currentSort);
                    MenuManager.instance.buttonClickSound.Play("ClickSounds");
                }
            }));
        enableAll.AddText(new Info("Text", InfoPreset.FillParent), EnableAll, FontSmall);

        topRow.ScrollContent.AddButton(new Info("ResetAll", ModNameHeight), VanillaSprites.RestartBtn,
            new Action(() =>
            {
                foreach (var modHelperData in ModHelperData.All.Where(data => data.Mod is not MelonMain))
                {
                    switch (modHelperData.Enabled)
                    {
                        case true when modHelperData.Mod is null:
                            modHelperData.MoveToDisabledFolder();
                            break;
                        case false when modHelperData.Mod is not null:
                            modHelperData.MoveToEnabledFolder();
                            break;
                    }
                }
                SortMods(currentSort);
                MenuManager.instance.buttonClickSound.Play("ClickSounds");
            }));

        topRow.Mask.enabled = true;
#endif

        modsList = leftMenu.AddScrollPanel(new Info("ModListScroll", InfoPreset.Flex), RectTransform.Axis.Vertical,
            VanillaSprites.BlueInsertPanelRound, Padding, Padding);

        modPanels = new Dictionary<ModHelperData, ModsMenuMod>();
        modTemplate = ModsMenuMod.CreateTemplate();
        modsList.AddScrollContent(modTemplate);
        foreach (var modHelperData in ModHelperData.All)
        {
            modPanels[modHelperData] = null;
        }


        var hashBtn = leftMenu.AddButton(new Info("HashesButton")
        {
            Size = 100,
            X = -25,
            Y = 25,
            Anchor = new Vector2(1, 0)
        }, VanillaSprites.EnterCodeIcon2, new Action(() =>
        {
            ShowHashes = !ShowHashes;
            foreach (var modPanel in modPanels.Values)
            {
                modPanel.Hash.SetActive(ShowHashes);
            }
        }));
        hashBtn.LayoutElement.ignoreLayout = true;
    }

    private static void Refresh()
    {
        if (selectedModPanel == null) return;

        foreach (var (modHelperData, panel) in modPanels)
        {
            if (panel == null)
            {
                continue;
            }

            panel.Refresh(modHelperData);
        }

#if !RELEASELITE
        if (updateAllButton != null)
        {
            var anyModsNeedUpdates = modPanels.Any(pair =>
                pair.Key.UpdateAvailable && pair.Value is not null && pair.Value.gameObject.active);
            updateAllButton.gameObject.SetActive(anyModsNeedUpdates);
        }
#endif

        restartPanel.SetActive(
            RestartRequired
        );

        SetSelectedMod(selectedMod!);
    }

    private static void CreateRightMenu(ModHelperPanel modsMenu)
    {
        selectedModPanel = modsMenu.AddPanel(
            new Info("ModInfo", (MenuWidth - RightMenuWidth) / 2f, 0, RightMenuWidth, MenuHeight),
            VanillaSprites.MainBGPanelBlue, RectTransform.Axis.Vertical, Padding, Padding
        );

        var firstRow = selectedModPanel.AddPanel(new Info("FirstRow")
        {
            Height = ModNameHeight, FlexWidth = 1
        }, null, RectTransform.Axis.Horizontal, Padding);

        var modTitlePanel = firstRow.AddPanel(new Info("ModTitlePanel")
        {
            Flex = 1
        }, VanillaSprites.BlueInsertPanelRound);

        selectedModName = modTitlePanel.AddText(new Info("ModTitle", InfoPreset.FillParent)
        {
            Width = Padding * -2,
            Height = -Padding
        }, "Test Long Mod Name", FontLarge, TextAlignmentOptions.Left);
        selectedModName.Text.enableAutoSizing = true;


        selectedModHomeButton = firstRow.AddButton(new Info("HomePage")
        {
            Size = ModNameHeight
        }, VanillaSprites.HomeBtn, new Action(() =>
        {
            if (ModHelper.IsEpic)
            {
                ProcessHelper.OpenURL(selectedMod.ReadmeUrl!);
            }
            else
            {
                EmbeddedBrowser.OpenURL(selectedMod.ReadmeUrl!);
            }
        }));

        // ReSharper disable once AsyncVoidLambda
#if !RELEASELITE
        selectedModUpdateButton = firstRow.AddButton(
            new Info("UpdateButton", ModNameHeight), VanillaSprites.GreenBtn, new Action(async () =>
                await ModHelperGithub.DownloadLatest(selectedMod, false, _ => Refresh(), task => updateTask = task))
        );
        selectedModUpdateButton.AddImage(
            new Info("UpgradeIcon", ModNameHeight - Padding), VanillaSprites.UpgradeIcon
        );
        selectedModLoadingSpinner = selectedModUpdateButton.AddImage(
            new Info("Spinner", ModNameHeight), VanillaSprites.LoadingWheel
        );
#endif


        var secondRow = selectedModPanel.AddPanel(new Info("SecondRow")
        {
            Height = OtherHeight, FlexWidth = 1
        }, null, RectTransform.Axis.Horizontal, Padding);

        var modAuthorPanel = secondRow.AddPanel(new Info("ModAuthorPanel")
        {
            FlexWidth = 4, FlexHeight = 1
        }, VanillaSprites.BlueInsertPanelRound);

        selectedModAuthor = modAuthorPanel.AddText(new Info("Author", InfoPreset.FillParent)
        {
            Width = Padding * -2,
            Height = -Padding
        }, "Author", FontSmall, TextAlignmentOptions.Left);
        selectedModAuthor.Text.enableAutoSizing = true;
        selectedModAuthor.Text.AutoLocalize = false;

        var modVersionPanel = secondRow.AddPanel(new Info("ModVersionPanel", InfoPreset.Flex),
            VanillaSprites.BlueInsertPanelRound);
        selectedModVersion = modVersionPanel.AddText(new Info("Version", InfoPreset.FillParent)
        {
            Width = -Padding,
            Height = -Padding
        }, Version);
        selectedModVersion.Text.fontStyle = FontStyles.SmallCaps;
        selectedModVersion.Text.enableAutoSizing = true;
        selectedModVersion.Text.textWrappingMode = TextWrappingModes.NoWrap;

        selectedModLocalization = secondRow.AddButton(new Info("LocalizationButton", OtherHeight),
            VanillaSprites.BlueBtnSquareSmall, new Action(() => PopupScreen.instance.SafelyQueue(screen =>
                screen.ShowPopup(PopupScreen.Placement.inGameCenter, ExportLocalization.Localize(),
                    ExportLocalizationBody.Localize(),
                    new Action(() =>
                        {
                            var result = LocalizationHelper.ExportCurrentLocalization(selectedMod.Mod as BloonsMod);
                            if (result != null)
                            {
                                var viewFile = new Action(() => Process.Start(new ProcessStartInfo
                                {
                                    FileName = new FileInfo(result).DirectoryName,
                                    UseShellExecute = true,
                                    Verb = "open"
                                }));

                                PopupScreen.instance.SafelyQueue(s => s.ShowPopup(PopupScreen.Placement.menuCenter,
                                    LocalizationGenerated.Localize(), LocalizationGeneratedBody.Localize(),
                                    viewFile, LocalizationHelper.Yes.Localize(), null, LocalizationHelper.No.Localize(),
                                    Popup.TransitionAnim.Scale));
                            }
                            else
                            {
                                PopupScreen.instance.SafelyQueue(s => s.ShowOkPopup(LocalizationFailed.Localize()));

                            }
                        }
                    ), "Yes", null, "No", Popup.TransitionAnim.Scale))));
        selectedModLocalization.AddImage(new Info("Icon", InfoPreset.FillParent)
        {
            Width = -Padding / 2f, Height = -Padding / 2f, Y = Padding / 10f
        }, VanillaSprites.LangUniversalIcon);


        var descriptionPanel = selectedModPanel.AddScrollPanel(new Info("DescriptionPanel", InfoPreset.Flex),
            RectTransform.Axis.Vertical, VanillaSprites.BlueInsertPanelRound, Padding, Padding);

        selectedModDescription = ModHelperText.Create(new Info("DescriptionText")
        {
            Width = RightMenuWidth - Padding * 4
        }, NoDescription, FontSmall, TextAlignmentOptions.TopLeft);
        descriptionPanel.AddScrollContent(selectedModDescription);
        selectedModDescription.LayoutElement.preferredHeight = -1;
        selectedModDescription.Text.enableAutoSizing = true;
        selectedModDescription.Text.lineSpacing = Padding / 2f;
        selectedModDescription.Text.font = Fonts.Btd6FontBody;
        selectedModDescription.Text.gameObject.AddComponent<ModHelperLinkSupport>();
        selectedModDescription.Text.raycastTarget = false;

        var buttonsRow = selectedModPanel.AddPanel(new Info("ButtonRow")
        {
            Height = ModPanelHeight, FlexWidth = 1
        });

        selectedModIcon = buttonsRow.AddImage(
            new Info("ModIcon", ModIconSize / 2f, 0, ModIconSize, ModIconSize, new Vector2(0, 0.5f)),
            GetSprite<MelonMain>("Icon"));

        selectedModSettingsButton = buttonsRow.AddButton(
            new Info("SettingsButton", ModPanelHeight / -2f, 0, ModPanelHeight, ModPanelHeight, new Vector2(1, 0.5f)),
            VanillaSprites.BlueBtn, new Action(() => ModSettingsMenu.Open(selectedMod.Mod)));
        selectedModSettingsButton.AddImage(
            new Info("Gear", ModNameHeight, ModNameHeight), VanillaSprites.SettingsIcon
        );

#if !RELEASELITE
        var middleButtons = buttonsRow.AddPanel(new Info("MiddleButtons", InfoPreset.FillParent), null,
            RectTransform.Axis.Horizontal, Padding);
        middleButtons.LayoutGroup.childAlignment = TextAnchor.MiddleCenter;
        selectedModDisableButton = middleButtons.AddButton(
            new Info("DisableButton", ModPanelHeight * ModHelperButton.LongBtnRatio, ModPanelHeight),
            VanillaSprites.RedBtnLong, new Action(DisableSelectedMod));
        selectedModDisableButton.AddText(new Info("ButtonText", InfoPreset.FillParent), "Disable", FontLarge);

        selectedModEnableButton = middleButtons.AddButton(
            new Info("EnabledButton", height: ModPanelHeight, width: ModPanelHeight * ModHelperButton.LongBtnRatio),
            VanillaSprites.GreenBtnLong, new Action(EnableSelectedMod)
        );
        selectedModEnableButton.AddText(new Info("ButtonText", InfoPreset.FillParent), "Enable", FontLarge);


        selectedModDeleteButton = buttonsRow.AddButton(
            new Info("Delete", ModPanelHeight / -2f, 0, ModPanelHeight, ModPanelHeight, new Vector2(1, 0.5f)),
            VanillaSprites.CloseBtn, new Action(DeleteSelectedMod));
#endif
    }

#if !RELEASELITE
    private static void DeleteSelectedMod()
    {
        PopupScreen.instance.SafelyQueue(screen => screen.ShowPopup(PopupScreen.Placement.menuCenter,
            DeleteMod.Localize(), DeleteModWarning.Localize(), new Action(() =>
            {
                if (selectedMod.Delete())
                {
                    modPanels[selectedMod].gameObject.Destroy();
                    modPanels.Remove(selectedMod);
                    SetSelectedMod(ModHelper.Main.GetModHelperData());
                    SortMods(currentSort);
                    MenuManager.instance.buttonClickSound.Play("ClickSounds");
                }
            }), LocalizationHelper.Yes.Localize(), null, LocalizationHelper.No.Localize(), Popup.TransitionAnim.Scale));
    }

    internal static void DisableSelectedMod()
    {
        if (!selectedMod.MoveToDisabledFolder()) return;

        SetSelectedMod(selectedMod);
        SortMods(currentSort);
        MenuManager.instance.buttonClickSound.Play("ClickSounds");
        selectedMod.WarningsFromDisabling(EnableSelectedMod);

        if (selectedMod.IsUpdaterPlugin())
        {
            MelonMain.AutoUpdate.SetValueAndSave(false);
        }
    }

    internal static void EnableSelectedMod()
    {
        if (!selectedMod.MoveToEnabledFolder()) return;

        SetSelectedMod(selectedMod);
        SortMods(currentSort);
        MenuManager.instance.buttonClickSound.Play("ClickSounds");

        if (selectedMod.IsUpdaterPlugin())
        {
            MelonMain.AutoUpdate.SetValueAndSave(true);
        }
    }
#endif

}