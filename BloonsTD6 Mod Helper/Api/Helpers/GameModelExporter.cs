using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BTD_Mod_Helper.Api.Internal;
using Il2CppAssets.Scripts.Data;
using Il2CppAssets.Scripts.Data.Legends;
using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Rounds;
using Il2CppAssets.Scripts.SimulationTests;
using Il2CppAssets.Scripts.Unity;
using Il2CppAssets.Scripts.Unity.Map;
using Il2CppInterop.Runtime;
using Il2CppNinjaKiwi.Common;
using Il2CppNinjaKiwi.Localization;
using Il2CppSystem;
using Il2CppSystem.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.ResourceLocations;
using Exception = System.Exception;
using Object = Il2CppSystem.Object;
using Path = System.IO.Path;
using Type = System.Type;

namespace BTD_Mod_Helper.Api.Helpers;

/// <summary>
/// Class for handily exporting elements of the GameModel to json files
/// </summary>
public static class GameModelExporter
{
    private const string BaseGitIgnore =
        """
        *
        !*/
        !.gitignore
        !README.md
        """;

    private static string gitIgnore;

    private static void AddFileToGitIgnore(string path) => gitIgnore += $"\n!{path}";

    private static void AddFolderToGitIgnore(string path, string ext = ".json") => gitIgnore += $"\n!{path}/**/*{ext}";

    internal static bool clean;
    internal static bool consistent;
    internal static bool HadErrors { get; private set; }


    /// <summary>
    /// Exports every bit of GameModel and GameData info of note to the local folder
    /// </summary>
    internal static IEnumerator ExportAll()
    {
        HadErrors = false;
        ModHelper.Msg("Exporting game data, this will take a little bit...");

        gitIgnore = BaseGitIgnore;

        var gameModel = Game.instance.model;
        var gameData = GameData.Instance;

        Export("Towers", gameModel.towers, tower => $"{tower.baseId}/{tower.name}");
        Export("Upgrades", gameModel.upgrades, upgrade => $"{upgrade.name.Replace("/", "").Replace(":", "")}");
        Export("Bloons", gameModel.bloons, bloon => $"{bloon.baseId}/{bloon.name}");
        Export("Powers", gameModel.powers, power => $"{power.name}");
        Export("Mods", gameData.mods, mod => $"{mod.name}");
        Export("Rounds", gameData.roundSets, r => r.rounds, (r, _, i) => $"{r.name}/{i + 1}", o => o.Remove("emissions"));
        Export("Maps", gameData.mapSet.Maps.items, map => $"{map.difficulty}/{map.id}");
        Export("Buffs", gameModel.buffIndicatorModels, buff => $"{buff.name}");
        Export("Skins", gameData.skinsData.SkinList.items, skin => $"{skin.baseTowerName}/{skin.name}");
        Export("Knowledge", gameModel.allKnowledge, knowledge => $"{knowledge.category}/{knowledge.name}");
        Export("GeraldoItems", gameModel.geraldoItemModels, item => $"{item.name}");
        Export("BloonOverlays", gameData.bloonOverlays.overlayTypes, (key, _) => $"{key}");
        Export("Artifacts", gameData.artifactsData.artifactDatas, (id, _) => $"{id}");
        Export("TrophyStoreItems", gameData.trophyStoreItems.storeItems, i => $"{i.storeFilter}/{i.subFilter}/{i.Id}");
        Export("Achievements", gameData.achievements.achievements, achievement => $"{achievement.name}");
        Export("IncomeSets", gameData.incomeSets, incomeSet => $"{incomeSet.name}");
        Export("Bosses", gameData.bosses.BossList.items, boss => $"{boss.id}");

        Export(LocalizationManager.Instance.textTable, "textTable.json");
        Export(gameModel.paragonDegreeDataModel, "paragonDegreeData.json");
        Export(CreateResourceMap(), "resources.json");

        Export(gameData.rogueData, "rogueData.json", o =>
        {
            o.Remove(nameof(RogueData.mapTemplates));
            o.Remove(nameof(RogueData.LegendsData));
            // o.Value<JObject>(nameof(RogueData.featsData))!.Remove(nameof(RogueData.featsData.activeFeats));
        });
        Export(gameData.frontierData, "frontierData.json", o =>
        {
            o.Remove(nameof(FrontierData.assetData));
            o.Remove(nameof(FrontierData.FrontierSaveData));
            o.Remove(nameof(FrontierData.LegendsData));
            // o.Value<JObject>(nameof(FrontierData.featsData))!.Remove(nameof(FrontierData.featsData.activeFeats));
        });

#if DEBUG
        FileIOHelper.SaveExportFile(".gitignore", gitIgnore);
#endif

        /*foreach (var map in gameData.mapSet.Maps.items)
        {
            var path = $"Maps/{map.difficulty}/{map.id}.json";
            var jobject = JObject.FromObject(map, Serializer);

            var test = ScriptableObject.CreateInstance<SimulationTest>();
            test.map = map.id;
            ModHelper.Msg($"Loading model for map {map.id}...");
            var loadEnv = SimulationTestUtilities.LoadEnvironmentForTest(test);
            yield return loadEnv.Await();
            var env = loadEnv.Result;
            jobject["model"] = JObject.FromObject(env.gameModel.map, Serializer);
            env.Dispose();
            FileIOHelper.SaveExportFile(path, jobject.ToString(Formatting.Indented));
        }*/


        yield break;
    }


    internal static readonly JsonSerializer Serializer = JsonSerializer.Create(new()
    {
        ContractResolver = new ExporterContractResolver(),
        Converters =
        {
            new Il2CppJsonConvert.Il2CppConverter(), new Il2CppJsonConvert.UnityColorConverter(),
            new Il2CppJsonConvert.NegativeZeroConverter()
        },
        TypeNameHandling = TypeNameHandling.Objects,
        SerializationBinder = new Il2CppJsonConvert.Il2CppSerializationBinder(),
        ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
        Formatting = Formatting.Indented
    });

    internal class ExporterContractResolver : Il2CppJsonConvert.ModelContractResolver
    {
        protected override bool AllowedMemberType(Type type) =>
            !type.IsAssignableTo(typeof(LegendsQuestData)) &&
            !type.IsAssignableTo(typeof(FrontierCampaignData)) &&
            !type.IsAssignableTo(typeof(FrontierBloonRushData)) &&
            !type.IsAssignableTo(typeof(FrontierGameSaveData)) &&
            !type.IsAssignableTo(typeof(LegendsData)) &&
            !type.IsAssignableTo(typeof(LegendsTileAssetData)) &&
            !type.IsAssignableTo(typeof(FrontierLevelData)) &&
            !type.IsAssignableTo(typeof(LegendsDataModel)) &&
            !type.IsAssignableTo(typeof(LocalizationManager)) &&
            !type.IsAssignableTo(typeof(FrontierGameSaveData)) &&
            base.AllowedMemberType(type);

        protected override bool AllowedMember(MemberInfo member) =>
            base.AllowedMember(member) && !member.Name.Contains("RecruitRefreshCost");
    }

    private static JObject CreateResourceMap()
    {
        var resourcesJson = new JObject();
        var resourceLocationMap = Addressables.ResourceLocators.First();
        foreach (var key in resourceLocationMap.Keys.ToArray())
        {
            if (!Guid.TryParse(key.ToString(), out _) ||
                !resourceLocationMap.Locate(key, Il2CppType.Of<Object>(), out var locations)) continue;

            var list = locations
                .Cast<Il2CppSystem.Collections.Generic.IEnumerable<IResourceLocation>>()
                .ToArray()
                .Select(location => location.InternalId)
                .Distinct()
                .Where(s => s != key.ToString())
                .ToArray();

            if (list.Length == 0) continue;

            resourcesJson[key.ToString()] = list[0];
        }
        return resourcesJson;
    }

    internal static void Export<T>(string folder, IEnumerable<T> items, System.Func<T, string> getPath,
        System.Action<JObject> modify = null)
        where T : Object =>
        Export<T, T>(folder, items, o => [o], (o, _, _) => getPath(o), modify);

    internal static void Export<T>(string folder, Il2CppSystem.Collections.Generic.List<T> items,
        System.Func<T, string> getPath, System.Action<JObject> modify = null) where T : Object =>
        Export<T, T>(folder, items.ToArray(), o => [o], (o, _, _) => getPath(o), modify);

    internal static void Export<T, R>(string folder, IEnumerable<T> items,
        System.Func<T, R> subItems, System.Func<T, R, string> getPath, System.Action<JObject> modify = null)
        where R : Object =>
        Export<T, R>(folder, items, o => [subItems(o)], (t, o, _) => getPath(t, o), modify);

    internal static void Export<T, R>(string folder, SerializableDictionary<T, R> items,
        System.Func<T, R, string> getPath, System.Action<JObject> modify = null) where R : Object =>
        Export(folder, items.keys.ToArray(), key => items[key], getPath, modify);

    internal static void Export<T, R>(string folder, Il2CppSystem.Collections.Generic.Dictionary<T, R> items,
        System.Func<T, R, string> getPath, System.Action<JObject> modify = null) where R : Object =>
        Export(folder, items.Keys(), key => items[key], getPath, modify);

    internal static void Export<T, R>(string folder, IEnumerable<T> items,
        System.Func<T, IEnumerable<R>> subItems, System.Func<T, R, int, string> getPath,
        System.Action<JObject> modify = null) where R : Object
    {
        AddFolderToGitIgnore(folder);

        var path = Path.Combine(FileIOHelper.ExportRoot, folder);

        if (clean && Directory.Exists(path)) Directory.Delete(path, true);

        var total = 0;
        var success = 0;
        var start = DateTimeOffset.Now;
        var seconds = 1;

        foreach (var item in items)
        {
            var i = 0;
            foreach (var subItem in subItems(item))
            {
                var exportPath = Path.Combine(folder, getPath(item, subItem, i) + ".json");
                if (TryExport(subItem, exportPath, modify, out var exception))
                {
                    success++;
                }
                else
                {
                    HadErrors = true;
                    ModHelper.Error("Failed to export " + Path.Combine(FileIOHelper.ExportRoot, exportPath));
                    ModHelper.Warning(exception);
                }
                total++;
                i++;
            }

            if (DateTimeOffset.Now - start > TimeSpan.FromSeconds(seconds))
            {
                ModHelper.Log($"{total} {folder} processed...");
                seconds++;
            }
        }

        ModHelper.Log($"Exported {success}/{total} {folder} to {path}");
    }

    internal static void Export(JObject jobject, string path)
    {
        AddFileToGitIgnore(path);

        try
        {
            FileIOHelper.SaveExportFile(path, jobject.ToString(Formatting.Indented));
            ModHelper.Log("Exported " + Path.Combine(FileIOHelper.ExportRoot, path));
        }
        catch (Exception e)
        {
            HadErrors = true;
            ModHelper.Error("Failed to save " + Path.Combine(FileIOHelper.ExportRoot, path));
            ModHelper.Warning(e);
        }
    }

    /// <summary>
    /// Tries to save a specific object and logs doing so
    /// </summary>
    public static void Export(Object data, string path)
    {
        AddFileToGitIgnore(path);

        try
        {
            FileIOHelper.SaveExportObject(path, data);
            ModHelper.Log("Exported " + Path.Combine(FileIOHelper.ExportRoot, path));
        }
        catch (Exception e)
        {
            HadErrors = true;
            ModHelper.Error("Failed to save " + Path.Combine(FileIOHelper.ExportRoot, path));
            ModHelper.Warning(e);
        }
    }

    internal static void Export(Object data, string path, System.Action<JObject> modify)
    {
        AddFileToGitIgnore(path);

        try
        {
            var jobject = JObject.FromObject(data, Serializer);
            modify?.Invoke(jobject);

            FileIOHelper.SaveExportFile(path, jobject.ToString(Formatting.Indented));
            ModHelper.Log("Exported " + Path.Combine(FileIOHelper.ExportRoot, path));
        }
        catch (Exception e)
        {
            HadErrors = true;
            ModHelper.Error("Failed to save " + Path.Combine(FileIOHelper.ExportRoot, path));
            ModHelper.Warning(e);
        }
    }

    /// <summary>
    /// Exports a Model to the path, returning whether it was successful. Does not log anything.
    /// </summary>
    /// <returns></returns>
    public static bool TryExport(Object data, string path) => TryExport(data, path, null);

    /// <summary>
    /// Exports a Model to the path, returning whether it was successful. Does not log anything.
    /// </summary>
    /// <returns></returns>
    public static bool TryExport(Object data, string path, System.Action<JObject> modify) =>
        TryExport(data, path, modify, out _);

    private static bool TryExport(Object data, string path, System.Action<JObject> modify, out Exception exception)
    {
        exception = null;
        try
        {
            if (consistent && data.Is(out Model model))
            {
                ModelSerializer.MakeConsistent(model);
            }

            if (modify == null)
            {
                FileIOHelper.SaveExportObject(path, data);
            }
            else
            {
                var jobject = JObject.FromObject(data, Serializer);
                modify(jobject);
                FileIOHelper.SaveExportFile(path, jobject.ToString(Formatting.Indented));
            }
            return true;
        }
        catch (Exception e)
        {
            exception = e;
            return false;
        }
    }
}
