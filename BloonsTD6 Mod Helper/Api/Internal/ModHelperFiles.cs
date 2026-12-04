using System;
using System.IO;
using System.Runtime.InteropServices;
using MelonLoader.Utils;
#if !RELEASELITE
using System.Threading.Tasks;
using BTD_Mod_Helper.Api.ModMenu;
#endif

namespace BTD_Mod_Helper.Api.Internal;

internal static class ModHelperFiles
{
    public static void CreateSourcesFiles(string path)
    {
        if (!Directory.Exists(path)) return;

        var gamePath = MelonEnvironment.MelonBaseDirectory;

        if (MelonUtils.IsUnderWineOrSteamProton() && ToLinuxPath(gamePath) is { } linuxGamePath)
        {
            gamePath = linuxGamePath;
        }

        foreach (var file in new[] {"btd6.targets", "launchSettings.json"})
        {
            var text = ModHelper.MainAssembly.GetEmbeddedText(file)
                .Replace(@"C:\Program Files (x86)\Steam\steamapps\common\BloonsTD6", gamePath);
            File.WriteAllText(Path.Combine(path, file), text);
        }
    }

    [DllImport("kernel32.dll", EntryPoint = "wine_get_unix_file_name", CharSet = CharSet.Unicode)]
    private static extern IntPtr WineGetUnixFileName(string windowsPath);

    [DllImport("kernel32.dll")]
    private static extern IntPtr GetProcessHeap();

    [DllImport("kernel32.dll")]
    private static extern bool HeapFree(IntPtr heap, uint flags, IntPtr mem);

    private static string ToLinuxPath(string windowsPath)
    {
        try
        {
            var ptr = WineGetUnixFileName(Path.GetFullPath(windowsPath));
            if (ptr != IntPtr.Zero)
            {
                try
                {
                    return Marshal.PtrToStringUTF8(ptr)!.TrimEnd('/');
                }
                finally
                {
                    HeapFree(GetProcessHeap(), 0, ptr);
                }
            }
        }
        catch (Exception e)
        {
            ModHelper.Warning($"Couldn't get the Linux path for {windowsPath} from Wine");
            ModHelper.Warning(e);
        }

        var path = windowsPath.Replace('\\', '/').TrimEnd('/');
        var gameRoot = MelonEnvironment.GameRootDirectory.Replace('\\', '/').TrimEnd('/');

        if (Environment.GetEnvironmentVariable("STEAM_COMPAT_INSTALL_PATH") is {Length: > 0} installPath &&
            path.StartsWith(gameRoot, StringComparison.OrdinalIgnoreCase) &&
            (path.Length == gameRoot.Length || path[gameRoot.Length] == '/'))
        {
            return installPath.TrimEnd('/') + path[gameRoot.Length..];
        }

        return path.StartsWith("Z:/", StringComparison.OrdinalIgnoreCase) ? path[2..] : null;
    }

#if !RELEASELITE
    private static bool downloaded;

    internal static void DownloadDocumentationXml(Action onComplete = null)
    {
        if (downloaded || Environment.GetCommandLineArgs().Contains("--modhelper.offline")) return;

        const string url =
            $"https://github.com/{ModHelper.RepoOwner}/{ModHelper.RepoName}/releases/download/{ModHelper.Version}/{ModHelper.XmlName}";
        Task.Run(async () =>
        {
            try
            {
                if (await ModHelperHttp.DownloadFile(url, Path.Combine(MelonEnvironment.ModsDirectory, ModHelper.XmlName)))
                {
                    downloaded = true;
                    ModHelper.Msg($"Downloaded {ModHelper.XmlName} for v{ModHelper.Version}");
                    onComplete?.Invoke();
                }
            }
            catch (Exception e)
            {
                ModHelper.Warning(e);
            }
        });
    }
#endif
}