namespace BTD_Mod_Helper.Api.Commands;

/// <summary>
/// Root command for creating new things for mod development
/// </summary>
public class CreateCommand : ModCommand
{
    /// <inheritdoc />
    public override string Command => "create";

    /// <inheritdoc />
    public override string Help => "Creates new files for Mod Helper development";

    /// <inheritdoc />
    public override bool Execute(ref string resultText) => ExplainSubcommands(out resultText);
}
