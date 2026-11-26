using System.Collections;
using System.Linq;
using BTD_Mod_Helper.Api.Internal;
using CommandLine;

namespace BTD_Mod_Helper.Api.Commands.Create;

internal class CreateModCommand : ModCommand<CreateCommand>
{
    public override string Command => "mod";

    public override string Help => "Creates an empty mod project from the template mod in your Mod Sources folder";

    [Value(0, Required = true, MetaName = "name", HelpText = "Name of the new mod, also used for its folder and namespace")]
    public string ModName { get; set; }

    [Option("path", HelpText = "Folder to create the mod in, instead of Mod Sources/<name>")]
    public string Folder { get; set; }

    [Option('o', "open", HelpText = "Open the new project in the default IDE afterwards")]
    public bool Open { get; set; }

    public override IEnumerator Execute(Output output)
    {
        if (string.IsNullOrWhiteSpace(ModName) ||
            !char.IsLetter(ModName[0]) ||
            !ModName.All(c => char.IsLetterOrDigit(c) || c == '_'))
        {
            output.success = false;
            output.resultText = $"\"{ModName}\" is not a valid mod name; use letters, digits and underscores";
            yield break;
        }

        var path = string.IsNullOrEmpty(Folder)
            ? System.IO.Path.Combine(MelonMain.ModSourcesFolder, ModName)
            : System.IO.Path.GetFullPath(Folder);

        var task = TemplateMod.ExtractTemplate(path, ModName);
        while (!task.IsCompleted) yield return null;

        if (task.Exception != null)
        {
            output.success = false;
            output.exception = task.Exception.GetBaseException();
            output.resultText = $"Failed to create {ModName}: {output.exception.Message}";
            yield break;
        }

        if (Open) TemplateMod.OpenProject(path, ModName);
        output.resultText = $"Created {ModName} at \"{path}\"";
    }
}