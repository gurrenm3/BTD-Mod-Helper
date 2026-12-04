using System.IO;
using NfdSharp;
namespace BTD_Mod_Helper.Api.ModOptions;

/// <summary>
/// ModSetting for selecting a specific file on the host computer
/// </summary>
public class ModSettingFile : ModSettingPath
{
    /// <summary>
    /// https://github.com/mlabbe/nativefiledialog/blob/master/README.md#file-filter-syntax
    /// </summary>
    public string filter = "";


    /// <inheritdoc />
    public ModSettingFile(string value) : base(value)
    {
    }

    /// <summary>
    /// Constructs a new ModSetting with the given value as default
    /// </summary>
    public static implicit operator ModSettingFile(string value) => new(value);

    /// <summary>
    /// Gets the current value out of a ModSetting
    /// </summary>
    public static implicit operator string(ModSettingFile modSettingFile) => modSettingFile.value;

    internal override bool PathExists(string path) => File.Exists(path) || Directory.Exists(path);

    internal override Nfd.NfdResult Pick(string defaultPath, out string path) =>
        Nfd.OpenDialog(filter, defaultPath, out path);
}