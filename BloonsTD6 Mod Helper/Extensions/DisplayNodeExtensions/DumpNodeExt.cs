using System.IO;
using System.Linq;
using BTD_Mod_Helper.Api.Helpers;
using Il2CppAssets.Scripts.Unity.Display;
using UnityEngine;
namespace BTD_Mod_Helper.Extensions;

/// <summary>
/// Extension for dumping textures from UnityDisplayNodes
/// </summary>
public static partial class DumpNodeExt
{
    /// <summary>
    /// Only runs when tower placed.
    /// Dumps any textures inside of a display node into the DumpedTextures folder within <see cref="FileIOHelper.ExportRoot"/>
    /// </summary>
    public static void Dump(this UnityDisplayNode node)
    {
        var folder = Path.Combine(FileIOHelper.ExportRoot, "DumpedTextures");
        Directory.CreateDirectory(folder);
        foreach (var item in node.genericRenderers)
        {
            if (item.materials.Length > 0 && item.material.mainTexture)
            {
                item.material.mainTexture.TrySaveToPNG(Path.Combine(folder, $"{item.material.mainTexture.name}.png"));
            }
        }

        if (node.isSprite)
        {
            foreach (var texture in node.gameObject.GetComponentsInChildren<SpriteRenderer>()
                         .Select(spriteRenderer => spriteRenderer.sprite.texture))
            {
                texture.TrySaveToPNG(Path.Combine(folder, $"{texture.name}.png"));
            }
        }
    }
}