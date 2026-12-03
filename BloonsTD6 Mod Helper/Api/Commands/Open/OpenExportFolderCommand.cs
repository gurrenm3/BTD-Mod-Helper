using BTD_Mod_Helper.Api.Helpers;
namespace BTD_Mod_Helper.Api.Commands.Open;

internal class OpenExportFolderCommand : ModCommand<OpenFolderCommand>
{
    public override string Command => "exports";
    public override string Help => "Opens the Export Folder from Mod Helper's settings, where exported game data goes";

    public override bool Execute(ref string resultText)
    {
        ProcessHelper.OpenFolder(FileIOHelper.ExportRoot);
        return true;
    }
}
