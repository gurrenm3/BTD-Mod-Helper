using System;
using System.IO;
using NfdSharp;
namespace BTD_Mod_Helper.Api.ModOptions;

/// <summary>
/// ModSetting for selecting a specific folder on the host computer
/// </summary>
public class ModSettingFolder : ModSettingPath
{
    /// <inheritdoc />
    public ModSettingFolder(string value) : base(value)
    {
    }


    /// <inheritdoc />
    public ModSettingFolder(Environment.SpecialFolder folder) : base(Environment.GetFolderPath(folder))
    {
    }


    /// <summary>
    /// Constructs a new ModSetting with the given value as default
    /// </summary>
    public static implicit operator ModSettingFolder(string value) => new(value);

    /// <summary>
    /// Gets the current value out of a ModSetting
    /// </summary>
    public static implicit operator string(ModSettingFolder modSettingFolder) => modSettingFolder.value;

    internal override bool PathExists(string path) => Directory.Exists(path);

    internal override Nfd.NfdResult Pick(string defaultPath, out string path) => Nfd.PickFolder(defaultPath, out path);
}