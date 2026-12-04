using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Il2CppAssets.Scripts.Unity.UI_New.Popups;
using MelonLoader.Utils;
using Btd6Main = Il2CppAssets.Scripts.Main;
namespace BTD_Mod_Helper.Api.Helpers;

/// <summary>
/// Helper methods for processes
/// </summary>
public static class ProcessHelper
{
    private static readonly string EpicLauncherWarning = ModHelper.Localize(nameof(EpicLauncherWarning),
        "For the Epic Games version, you need to manually rerun the game from the Epic Launcher");
    private const int WaitSeconds = 10;

    /// <summary>
    /// Exits the game and starts a new process after waiting 10 seconds, to ensure no "Another instance is already running"
    /// errors
    /// </summary>
    public static void RestartGame()
    {
        if (ModHelper.IsEpic)
        {
            PopupScreen.instance.SafelyQueue(screen => screen.ShowOkPopup(
                EpicLauncherWarning.Localize(),
                new Action(Btd6Main.QuitGame)));
            return;
        }

        var separator = MelonUtils.IsUnderWineOrSteamProton() ? "&" : "&&";
        Process.Start(new ProcessStartInfo
        {
            Arguments = $"/C ping 127.0.0.1 -n {WaitSeconds} {separator} " +
                        $"\"{MelonEnvironment.GameExecutablePath}\" " +
                        Environment.GetCommandLineArgs().Skip(1).Join(delimiter: " "),
            WindowStyle = ProcessWindowStyle.Hidden,
            CreateNoWindow = true,
            FileName = "cmd.exe",
            UseShellExecute = true
        });

        Btd6Main.QuitGame();
    }

    /// <summary>
    /// Opens a url in the default browser
    /// </summary>
    /// <param name="url">URL to open</param>
    public static void OpenURL(string url) => Open(url);

    /// <summary>
    /// Opens a file in the default app for it
    /// </summary>
    /// <param name="filePath">File path</param>
    public static void OpenFile(string filePath) => Open(filePath.Replace('/', Path.DirectorySeparatorChar));

    /// <summary>
    /// Opens a folder in the file explorer
    /// </summary>
    /// <param name="folderPath">Folder to open</param>
    public static void OpenFolder(string folderPath)
    {
        folderPath = folderPath.Replace('/', Path.DirectorySeparatorChar);
        if (!Directory.Exists(folderPath))
        {
            ModHelper.Warning($"Can't open folder {folderPath} because it doesn't exist");
            return;
        }

        Open(folderPath);
    }

    private static void Open(string target)
    {
        if (!MelonUtils.IsUnderWineOrSteamProton())
        {
            Process.Start(new ProcessStartInfo(target)
            {
                UseShellExecute = true
            });
        }
        else
        {
            try
            {
                var startInfo = new ProcessStartInfo("winebrowser.exe")
                {
                    UseShellExecute = false
                };
                startInfo.ArgumentList.Add(target);
                Process.Start(startInfo);
            }
            catch (Exception e)
            {
                ModHelper.Warning($"Failed to open {target} with winebrowser");
                ModHelper.Warning(e);
            }
        }
    }
}
