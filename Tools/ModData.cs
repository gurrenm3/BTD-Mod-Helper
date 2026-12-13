using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace BTD_Mod_Helper.Tools;

/// <summary>
/// Not reusing ModHelperData.Shared.cs here to avoid needing external nuget deps and for easier testing setup
/// </summary>
internal sealed partial class ModData
{
    private static readonly HashSet<string> ModHelperData =
        ["ModHelper.cs", "ModHelperData.cs", "ModHelperData.json", "ModHelperData.txt"];

    public static bool IsDataFile(string path) => ModHelperData.Contains(Path.GetFileName(path));

    public ModData(string version, string? repoOwner, string? repoName) :
        this(version, repoOwner, repoName, SemanticVersion.Parse(version))
    {
    }

    private ModData(string version, string? repoOwner, string? repoName, SemanticVersion parsedVersion)
    {
        Version = version;
        RepoOwner = repoOwner;
        RepoName = repoName;
        ParsedVersion = parsedVersion;
    }

    public string Version { get; }
    public string? RepoOwner { get; }
    public string? RepoName { get; }
    private SemanticVersion ParsedVersion { get; }

    public bool VersionIncreasedFrom(ModData previous) => ParsedVersion.CompareTo(previous.ParsedVersion) > 0;

    public static string SiblingChangelogPath(string dataPath)
    {
        var directory = Path.GetDirectoryName(dataPath)?.Replace('\\', '/');
        return string.IsNullOrEmpty(directory) ? "CHANGELOG.md" : $"{directory}/CHANGELOG.md";
    }

    public static string? FindChangedPath(string paths, string changeState, Func<string, string?> readOld,
        Func<string, string?> readNew, Func<string, bool> exists)
    {
        var matches = paths.Split('\0', StringSplitOptions.RemoveEmptyEntries)
            .Where(IsDataFile)
            .ToArray();
        if (matches.Length <= 1) return matches.FirstOrDefault();

        var increased = matches.Where(path => VersionIncreased(path, readOld, readNew)).ToArray();
        if (increased.Length <= 1) return increased.FirstOrDefault();

        var withChangelog = increased.Where(path => exists(SiblingChangelogPath(path))).ToArray();
        if (withChangelog.Length == 1) return withChangelog[0];

        throw new InvalidOperationException(
            $"Multiple {changeState} ModHelperData version increases found: {string.Join(", ", increased)}.");
    }

    private static bool VersionIncreased(string path, Func<string, string?> readOld, Func<string, string?> readNew)
    {
        if (readOld(path) is not { } oldContent || readNew(path) is not { } newContent) return false;
        try
        {
            return Parse(newContent, path).VersionIncreasedFrom(Parse(oldContent, path));
        }
        catch (Exception e) when (e is InvalidDataException or JsonException)
        {
            return false;
        }
    }

    public static ModData Parse(string content, string path)
    {
        string? version = null;
        string? owner = null;
        string? name = null;
        if (Path.GetExtension(path).Equals(".json", StringComparison.OrdinalIgnoreCase))
        {
            using var document = JsonDocument.Parse(content);
            var root = document.RootElement;
            version = StringProperty(root, "Version");
            owner = StringProperty(root, "RepoOwner");
            name = StringProperty(root, "RepoName");
        }
        else
        {
            foreach (Match match in ValueRegex().Matches(content))
            {
                switch (match.Groups["name"].Value)
                {
                    case "Version":
                        version = match.Groups["value"].Value;
                        break;
                    case "RepoOwner":
                        owner = match.Groups["value"].Value;
                        break;
                    case "RepoName":
                        name = match.Groups["value"].Value;
                        break;
                }
            }
        }

        if (string.IsNullOrWhiteSpace(version)) throw new InvalidDataException($"No Version value found in {path}.");
        if (!SemanticVersion.TryParse(version, out var parsedVersion))
            throw new InvalidDataException($"Invalid semantic version '{version}' in {path}.");
        return new ModData(version, owner, name, parsedVersion!);
    }

    private static string? StringProperty(JsonElement root, string name) =>
        root.TryGetProperty(name, out var property) && property.ValueKind == JsonValueKind.String
            ? property.GetString()
            : null;

    [GeneratedRegex("\\b(?<name>Version|RepoOwner|RepoName)\\s*=\\s*\"(?<value>[^\"]+)\"",
        RegexOptions.CultureInvariant)]
    private static partial Regex ValueRegex();
}
