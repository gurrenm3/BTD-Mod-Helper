#### [BloonsTD6 Mod Helper](README.md 'README')
### [BTD_Mod_Helper.Extensions](README.md#BTD_Mod_Helper.Extensions 'BTD_Mod_Helper.Extensions')

## DumpNodeExt Class

Extension for dumping textures from UnityDisplayNodes

```csharp
public static class DumpNodeExt
```

Inheritance [System.Object](https://docs.microsoft.com/en-us/dotnet/api/System.Object 'System.Object') &#129106; DumpNodeExt
### Methods

<a name='BTD_Mod_Helper.Extensions.DumpNodeExt.Dump(thisUnityDisplayNode)'></a>

## DumpNodeExt.Dump(this UnityDisplayNode) Method

Only runs when tower placed.  
Dumps any textures inside of a display node into the DumpedTextures folder within [ExportRoot](BTD_Mod_Helper.Api.Helpers.FileIOHelper.md#BTD_Mod_Helper.Api.Helpers.FileIOHelper.ExportRoot 'BTD_Mod_Helper.Api.Helpers.FileIOHelper.ExportRoot')

```csharp
public static void Dump(this UnityDisplayNode node);
```
#### Parameters

<a name='BTD_Mod_Helper.Extensions.DumpNodeExt.Dump(thisUnityDisplayNode).node'></a>

`node` [Il2CppAssets.Scripts.Unity.Display.UnityDisplayNode](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Unity.Display.UnityDisplayNode 'Il2CppAssets.Scripts.Unity.Display.UnityDisplayNode')