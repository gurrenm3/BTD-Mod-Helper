using System.Collections.Generic;
using System.IO;
using System.Linq;
using BTD_Mod_Helper.Api.Components;
using BTD_Mod_Helper.Api.Helpers;
using Il2CppAssets.Scripts.Unity.Display;
using UnityEngine;
namespace BTD_Mod_Helper.Extensions;

/// <summary>
/// Extensions for UnityDisplayNodes
/// </summary>
public static partial class UnityDisplayNodeExt
{
    /// <summary>
    /// Get all 3D models attached to this UnityDisplayNode.
    /// </summary>
    /// <param name="unityDisplayNode"></param>
    /// <returns></returns>
    public static List<Transform> Get3DModels(this UnityDisplayNode unityDisplayNode) =>
        unityDisplayNode.transform.parent.GetComponentsInChildren<Transform>().ToList();

    /// <summary>
    /// Gets the first generic renderer of the specified type, recalculating the renderers if need be
    /// </summary>
    /// <param name="node">The UnityDisplayNode</param>
    /// <param name="recalculate">Whether to recalculate renderers</param>
    /// <typeparam name="T">The type of Renderer you're looking for</typeparam>
    public static T GetRenderer<T>(this UnityDisplayNode node, bool recalculate = true) where T : Renderer
    {
        return node.GetRenderers<T>(recalculate).MinBy(renderer => renderer.name.StartsWith("FlatSkin") ? 0 : 1);
    }

    /// <summary>
    /// Gets all generic renderers on this UnityDisplayNode, recalculating the renderers if need be
    /// </summary>
    /// <param name="node">The UnityDisplayNode</param>
    /// <param name="recalculate">Whether to recalculate renderers</param>
    /// <returns></returns>
    public static List<Renderer> GetRenderers(this UnityDisplayNode node, bool recalculate = true)
    {
        if (recalculate && (node.genericRenderers == null || node.genericRenderers.Any(renderer => renderer == null)))
        {
            node.RecalculateGenericRenderers();
        }

        return node.genericRenderers.ToList();
    }

    /// <summary>
    /// Gets all generic renderers of the specified type, recalculating the renderers if need be
    /// </summary>
    /// <param name="node">The UnityDisplayNode</param>
    /// <param name="recalculate">Whether to recalculate renderers</param>
    /// <typeparam name="T">The type of Renderer you're looking for</typeparam>
    public static List<T> GetRenderers<T>(this UnityDisplayNode node, bool recalculate = true) where T : Renderer =>
        node.GetRenderers(recalculate).GetItemsOfType<Renderer, T>();

    /// <summary>
    /// Gets the first (or an indexed) SkinnedMeshRenderer/MeshRenderer
    /// </summary>
    /// <param name="node">The UnityDisplayNode</param>
    /// <param name="index">index of renderer to get</param>
    /// <param name="recalculate">Whether to recalculate renderers</param>
    public static Renderer GetMeshRenderer(this UnityDisplayNode node, int index = 0, bool recalculate = true) =>
        node.GetMeshRenderers(recalculate)[index];


    /// <summary>
    /// Gets the first (or an indexed) MeshRenderer
    /// </summary>
    /// <param name="node">The UnityDisplayNode</param>
    /// <param name="nameContains">string the name should contain</param>
    /// <param name="recalculate">Whether to recalculate renderers</param>
    public static Renderer GetMeshRenderer(this UnityDisplayNode node, string nameContains, bool recalculate = true) =>
        node.GetMeshRenderers(recalculate).FirstOrDefault(renderer => renderer.name.Contains(nameContains));

    /// <summary>
    /// Gets all renderers that are of type SkinnedMeshRenderer or MeshRenderer
    /// </summary>
    /// <param name="node">The UnityDisplayNode</param>
    /// <param name="recalculate">Whether to recalculate renderers</param>
    public static List<Renderer> GetMeshRenderers(this UnityDisplayNode node, bool recalculate = true)
    {
        return node.GetRenderers(recalculate)
            .Where(nodeGenericRenderer => nodeGenericRenderer.IsType<SkinnedMeshRenderer>() ||
                                          nodeGenericRenderer.IsType<MeshRenderer>()).ToList();
    }

    /// <summary>
    /// Gets the first generic renderer whose name contains the specified string, recalculating the renderers if need be
    /// </summary>
    /// <param name="node">The UnityDisplayNode</param>
    /// <param name="nameContains">String that renderer name must contain</param>
    /// <param name="recalculate">Whether to recalculate renderers</param>
    public static Renderer GetRenderer(this UnityDisplayNode node, string nameContains, bool recalculate = true)
    {
        return node.GetRenderers(recalculate).FirstOrDefault(renderer => renderer.name.Contains(nameContains));
    }

    /// <summary>
    /// Gets the first generic renderer of the specified type whose name contains the specified string, recalculating the renderers if need be
    /// </summary>
    /// <param name="node">The UnityDisplayNode</param>
    /// <param name="nameContains">String that renderer name must contain</param>
    /// <param name="recalculate">Whether to recalculate renderers</param>
    /// <typeparam name="T">The type of Renderer you're looking for</typeparam>
    public static T GetRenderer<T>(this UnityDisplayNode node, string nameContains, bool recalculate = true)
        where T : Renderer
    {
        return node.GetRenderers<T>(recalculate).FirstOrDefault(renderer => renderer.name.Contains(nameContains));
    }

    /// <summary>
    /// Gets the first (or an indexed) SpriteRenderer
    /// </summary>
    /// <param name="node">The UnityDisplayNode</param>
    /// <param name="index">index of renderer to get</param>
    /// <param name="recalculate">Whether to recalculate renderers</param>
    /// <returns></returns>
    public static SpriteRenderer GetSpriteRenderer(this UnityDisplayNode node, int index = 0, bool recalculate = true) =>
        node.GetSpriteRenderers(recalculate)[index];

    /// <summary>
    /// Gets all renderers that are of type SpriteRenderer
    /// </summary>
    /// <param name="node">The UnityDisplayNode</param>
    /// <param name="recalculate">Whether to recalculate renderers</param>
    /// <returns></returns>
    public static List<SpriteRenderer> GetSpriteRenderers(this UnityDisplayNode node, bool recalculate = true)
    {
        return node.GetRenderers(recalculate).OfIl2CppType<SpriteRenderer>().ToList();
    }

    /// <summary>
    /// Gets the first (or an indexed) SpriteRenderer
    /// </summary>
    /// <param name="node">The UnityDisplayNode</param>
    /// <param name="nameContains">string the name should contain</param>
    /// <param name="recalculate">Whether to recalculate renderers</param>
    public static SpriteRenderer
        GetSpriteRenderers(this UnityDisplayNode node, string nameContains, bool recalculate = true) =>
        node.GetSpriteRenderers(recalculate).FirstOrDefault(renderer => renderer.name.Contains(nameContains));


    /// <summary>
    /// Prints relevant info about this node to the console
    /// </summary>
    /// <param name="node"></param>
    public static void PrintInfo(this UnityDisplayNode node)
    {
        var start = $"-------------Information about UnityDisplayNode {node.name}-------------";
        ModHelper.Log(start);

        var renderers = node.GetRenderers();

        ModHelper.Log("Generic Renderers:");
        for (var i = 0; i < renderers.Count; i++)
        {
            var renderer = renderers[i];
            ModHelper.Log($"   {i}. {renderer.name} ({renderer.GetIl2CppType().Name})");
        }

        ModHelper.Log("");



        ModHelper.Log("Generic Render Layers:");
        for (var i = 0; i < node.genericRendererLayers.Count; i++)
        {
            var layer = node.genericRendererLayers[i];
            ModHelper.Log($"   {i}. {layer}");
        }


        ModHelper.Log("");

        ModHelper.Log("Component Hierarchy:");
        node.gameObject.RecursivelyLog();

        ModHelper.Log(new string('-', start.Length));
    }

    /// <summary>
    /// Removes (hides) a given bone
    /// </summary>
    public static void RemoveBone(this UnityDisplayNode unityDisplayNode, string boneName,
        bool alreadyUnbound = false)
    {
        var bone = unityDisplayNode.GetBone(boneName);
        bone.gameObject.AddComponent<ScaleOverride>();
    }

    /// <summary>
    /// Gets the transform associated with the given bone
    /// </summary>
    public static Transform GetBone(this UnityDisplayNode unityDisplayNode, string boneName) =>
        unityDisplayNode.gameObject.GetComponentInChildrenByName<Transform>(boneName);

    /// <summary>
    /// Saves the texture used for this node's mesh renderer
    /// <br />
    /// By default, this saves to <see cref="FileIOHelper.ExportRoot"/>, which unless changed in Mod Helper's settings is
    /// the local files folder, aka "C:\Users\...\AppData\LocalLow\Ninja Kiwi\BloonsTD6"
    /// </summary>
    /// <param name="node">The UnityDisplayNode</param>
    /// <param name="index"></param>
    /// <param name="path">Optional path to save to instead</param>
    public static void SaveMeshTexture(this UnityDisplayNode node, int index = 0, string path = null)
    {
        path ??= Path.Combine(FileIOHelper.ExportRoot, node.name + index + ".png");

        var meshRenderers = node.GetMeshRenderers();
        if (meshRenderers.Count == 0)
        {
            ModHelper.Error(
                "Can't save mesh texture because the node doesn't have any MeshRenderers or SkinnedMeshRenderers, you might want to call node.PrintInfo()");
        }
        else if (meshRenderers.Count <= index)
        {
            ModHelper.Error(
                $"The node doesn't have {index} total mesh renderers, you might want to call node.PrintInfo()");
        }
        else
        {
            meshRenderers[index].material.mainTexture.TrySaveToPNG(path);
        }
    }

    /// <summary>
    /// Dumps all textures for every renderer in the node
    /// </summary>
    /// <param name="node"></param>
    /// <param name="prefix"></param>
    public static void DumpTextures(this UnityDisplayNode node, string prefix)
    {
        foreach (var material in node.genericRenderers.Select(x => x.material))
        {
            if (material == null) return;

            var i = 0;
            foreach (var texture in material.GetTexturePropertyNames())
            {
                if (material.GetTexture(texture) != null)
                {
                    material.GetTexture(texture).TrySaveToPNG($"{prefix} - {texture} {i++}.png");
                }
            }
        }
    }
}