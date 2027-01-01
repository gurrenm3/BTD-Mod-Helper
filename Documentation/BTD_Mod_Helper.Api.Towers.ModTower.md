#### [BloonsTD6 Mod Helper](README.md 'README')
### [BTD_Mod_Helper.Api.Towers](README.md#BTD_Mod_Helper.Api.Towers 'BTD_Mod_Helper.Api.Towers')

## ModTower Class

Class for adding a custom Tower to the game. Use alongside [ModUpgrade](BTD_Mod_Helper.Api.Towers.ModUpgrade.md 'BTD_Mod_Helper.Api.Towers.ModUpgrade') to define its upgrades,  
and optionally [ModTowerDisplay](BTD_Mod_Helper.Api.Display.ModTowerDisplay.md 'BTD_Mod_Helper.Api.Display.ModTowerDisplay') to define custom displays for it.

```csharp
public abstract class ModTower : BTD_Mod_Helper.Api.ModEntityContent<Tower>,
BTD_Mod_Helper.Api.Testing.IHasDefaultTest
```

Inheritance [System.Object](https://docs.microsoft.com/en-us/dotnet/api/System.Object 'System.Object') &#129106; [ModContent](BTD_Mod_Helper.Api.ModContent.md 'BTD_Mod_Helper.Api.ModContent') &#129106; [NamedModContent](BTD_Mod_Helper.Api.NamedModContent.md 'BTD_Mod_Helper.Api.NamedModContent') &#129106; [BTD_Mod_Helper.Api.ModEntityContent&lt;](BTD_Mod_Helper.Api.ModEntityContent_TEntity_.md 'BTD_Mod_Helper.Api.ModEntityContent<TEntity>')[Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')[&gt;](BTD_Mod_Helper.Api.ModEntityContent_TEntity_.md 'BTD_Mod_Helper.Api.ModEntityContent<TEntity>') &#129106; ModTower

Derived  
&#8627; [ModFakeTower](BTD_Mod_Helper.Api.Towers.ModFakeTower.md 'BTD_Mod_Helper.Api.Towers.ModFakeTower')  
&#8627; [ModHero](BTD_Mod_Helper.Api.Towers.ModHero.md 'BTD_Mod_Helper.Api.Towers.ModHero')  
&#8627; [ModSubTower](BTD_Mod_Helper.Api.Towers.ModSubTower.md 'BTD_Mod_Helper.Api.Towers.ModSubTower')  
&#8627; [ModTower&lt;T&gt;](BTD_Mod_Helper.Api.Towers.ModTower_T_.md 'BTD_Mod_Helper.Api.Towers.ModTower<T>')  
&#8627; [ModVanillaParagon](BTD_Mod_Helper.Api.Towers.ModVanillaParagon.md 'BTD_Mod_Helper.Api.Towers.ModVanillaParagon')

Implements [IHasDefaultTest](BTD_Mod_Helper.Api.Testing.IHasDefaultTest.md 'BTD_Mod_Helper.Api.Testing.IHasDefaultTest')
### Fields

<a name='BTD_Mod_Helper.Api.Towers.ModTower.MAGIC'></a>

## ModTower.MAGIC Field

The string to use for the Magic tower set

```csharp
protected const string MAGIC = "Magic";
```

#### Field Value
[System.String](https://docs.microsoft.com/en-us/dotnet/api/System.String 'System.String')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.MILITARY'></a>

## ModTower.MILITARY Field

The string to use for the Military tower set

```csharp
protected const string MILITARY = "Military";
```

#### Field Value
[System.String](https://docs.microsoft.com/en-us/dotnet/api/System.String 'System.String')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.PRIMARY'></a>

## ModTower.PRIMARY Field

The string to use for the Primary tower set

```csharp
protected const string PRIMARY = "Primary";
```

#### Field Value
[System.String](https://docs.microsoft.com/en-us/dotnet/api/System.String 'System.String')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.SUPPORT'></a>

## ModTower.SUPPORT Field

The string to use for the Support tower set

```csharp
protected const string SUPPORT = "Support";
```

#### Field Value
[System.String](https://docs.microsoft.com/en-us/dotnet/api/System.String 'System.String')
### Properties

<a name='BTD_Mod_Helper.Api.Towers.ModTower.AlwaysIncludeInChallenge'></a>

## ModTower.AlwaysIncludeInChallenge Property

Whether to always make this tower be included in challenges / Bosses / Odysseys etc

```csharp
public virtual bool AlwaysIncludeInChallenge { get; }
```

#### Property Value
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.BaseTower'></a>

## ModTower.BaseTower Property

The id of the default BTD Tower that your Tower is going to be copied from by default.

```csharp
public abstract string BaseTower { get; }
```

#### Property Value
[System.String](https://docs.microsoft.com/en-us/dotnet/api/System.String 'System.String')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.BottomPathUpgrades'></a>

## ModTower.BottomPathUpgrades Property

The number of upgrades the tower has in it's 3rd / bottom path

```csharp
public virtual int BottomPathUpgrades { get; }
```

#### Property Value
[System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.Cost'></a>

## ModTower.Cost Property

The in game cost of this tower (on Medium difficulty)

```csharp
public abstract int Cost { get; }
```

#### Property Value
[System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.DontAddToShop'></a>

## ModTower.DontAddToShop Property

Makes this Tower not actually add itself to the shop, useful for making subtowers

```csharp
public virtual bool DontAddToShop { get; }
```

#### Property Value
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.DontApplyModUpgrades'></a>

## ModTower.DontApplyModUpgrades Property

Set to true to disable the default handling of ModUpgrades for this tower controlling its [Il2CppAssets.Scripts.Models.Towers.TowerModel.upgrades](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.Towers.TowerModel.upgrades 'Il2CppAssets.Scripts.Models.Towers.TowerModel.upgrades') and [Il2CppAssets.Scripts.Models.Towers.TowerModel.appliedUpgrades](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.Towers.TowerModel.appliedUpgrades 'Il2CppAssets.Scripts.Models.Towers.TowerModel.appliedUpgrades')

```csharp
public virtual bool DontApplyModUpgrades { get; }
```

#### Property Value
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.Hotkey'></a>

## ModTower.Hotkey Property

Hotkey to use for placing this tower from the shop

```csharp
public virtual BTD_Mod_Helper.Api.ModOptions.ModSettingHotkey Hotkey { get; }
```

#### Property Value
[ModSettingHotkey](BTD_Mod_Helper.Api.ModOptions.ModSettingHotkey.md 'BTD_Mod_Helper.Api.ModOptions.ModSettingHotkey')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.Icon'></a>

## ModTower.Icon Property

The Icon for the Tower's purchase button, by default "[Name]-Icon"  
<br/>  
(Name of .png or .jpg, not including file extension)

```csharp
public virtual string Icon { get; }
```

#### Property Value
[System.String](https://docs.microsoft.com/en-us/dotnet/api/System.String 'System.String')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.IconReference'></a>

## ModTower.IconReference Property

If you're not going to use a custom .png for your Icon, use this to directly control its SpriteReference

```csharp
public virtual SpriteReference IconReference { get; }
```

#### Property Value
[Il2CppNinjaKiwi.Common.ResourceUtils.SpriteReference](https://docs.microsoft.com/en-us/dotnet/api/Il2CppNinjaKiwi.Common.ResourceUtils.SpriteReference 'Il2CppNinjaKiwi.Common.ResourceUtils.SpriteReference')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.IncludeInMonkeyTeams'></a>

## ModTower.IncludeInMonkeyTeams Property

Whether this tower should be allowed to be included in Monkey Teams

```csharp
public virtual bool IncludeInMonkeyTeams { get; }
```

#### Property Value
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.IncludeInRogueLegends'></a>

## ModTower.IncludeInRogueLegends Property

Whether this tower should be allowed to show up as an insta in Rogue Legends

```csharp
public virtual bool IncludeInRogueLegends { get; }
```

#### Property Value
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.MiddlePathUpgrades'></a>

## ModTower.MiddlePathUpgrades Property

The number of upgrades the tower has in it's 2nd / middle path

```csharp
public virtual int MiddlePathUpgrades { get; }
```

#### Property Value
[System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.ModTowerSet'></a>

## ModTower.ModTowerSet Property

The ModTowerSet that this belongs to, if any

```csharp
public virtual BTD_Mod_Helper.Api.Towers.ModTowerSet ModTowerSet { get; }
```

#### Property Value
[ModTowerSet](BTD_Mod_Helper.Api.Towers.ModTowerSet.md 'BTD_Mod_Helper.Api.Towers.ModTowerSet')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.ParagonMode'></a>

## ModTower.ParagonMode Property

Defines whether / how this ModTower has a Paragon

```csharp
public virtual BTD_Mod_Helper.Api.Towers.ParagonMode ParagonMode { get; }
```

#### Property Value
[ParagonMode](BTD_Mod_Helper.Api.Towers.ParagonMode.md 'BTD_Mod_Helper.Api.Towers.ParagonMode')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.PixelsPerUnit'></a>

## ModTower.PixelsPerUnit Property

For 2D towers, the ratio between pixels and display units. Higher number -> smaller tower.  
<seealso cref="P:BTD_Mod_Helper.Api.Towers.ModTower.Use2DModel"/><seealso cref="M:BTD_Mod_Helper.Api.Towers.ModTower.Get2DTexture(System.Int32[])"/>

```csharp
public virtual float PixelsPerUnit { get; }
```

#### Property Value
[System.Single](https://docs.microsoft.com/en-us/dotnet/api/System.Single 'System.Single')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.Portrait'></a>

## ModTower.Portrait Property

The Portrait for the 0-0-0 tower, by default "[Name]-Portrait"  
<br/>  
(Name of .png or .jpg, not including file extension)

```csharp
public virtual string Portrait { get; }
```

#### Property Value
[System.String](https://docs.microsoft.com/en-us/dotnet/api/System.String 'System.String')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.PortraitReference'></a>

## ModTower.PortraitReference Property

If you're not going to use a custom .png for your Portrait, use this to directly control its SpriteReference

```csharp
public virtual SpriteReference PortraitReference { get; }
```

#### Property Value
[Il2CppNinjaKiwi.Common.ResourceUtils.SpriteReference](https://docs.microsoft.com/en-us/dotnet/api/Il2CppNinjaKiwi.Common.ResourceUtils.SpriteReference 'Il2CppNinjaKiwi.Common.ResourceUtils.SpriteReference')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.ShopTowerCount'></a>

## ModTower.ShopTowerCount Property

How many of this tower you can buy at once during a game. By default -1 for no limit.

```csharp
public virtual int ShopTowerCount { get; }
```

#### Property Value
[System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.TopPathUpgrades'></a>

## ModTower.TopPathUpgrades Property

The number of upgrades the tower has in it's 1st / top path

```csharp
public virtual int TopPathUpgrades { get; }
```

#### Property Value
[System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.TowerSet'></a>

## ModTower.TowerSet Property

The family of Monkeys that your Tower should be put in.  
<br/>  
For now, just use one of the default constants provided of PRIMARY, MILITARY, MAGIC, or SUPPORT.

```csharp
public abstract TowerSet TowerSet { get; }
```

#### Property Value
[Il2CppAssets.Scripts.Models.TowerSets.TowerSet](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.TowerSets.TowerSet 'Il2CppAssets.Scripts.Models.TowerSets.TowerSet')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.Use2DModel'></a>

## ModTower.Use2DModel Property

Whether this Tower should display 2-dimensionally, and search for png images  
<br/><seealso cref="P:BTD_Mod_Helper.Api.Towers.ModTower.PixelsPerUnit"/><seealso cref="M:BTD_Mod_Helper.Api.Towers.ModTower.Get2DTexture(System.Int32[])"/>

```csharp
public virtual bool Use2DModel { get; }
```

#### Property Value
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.UseDefaultTest'></a>

## ModTower.UseDefaultTest Property

Allow ModHelper to automatically register a default [ModTest](BTD_Mod_Helper.Api.Testing.ModTest.md 'BTD_Mod_Helper.Api.Testing.ModTest') for this content

```csharp
public virtual bool UseDefaultTest { get; }
```

Implements [UseDefaultTest](BTD_Mod_Helper.Api.Testing.IHasDefaultTest.md#BTD_Mod_Helper.Api.Testing.IHasDefaultTest.UseDefaultTest 'BTD_Mod_Helper.Api.Testing.IHasDefaultTest.UseDefaultTest')

#### Property Value
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')
### Methods

<a name='BTD_Mod_Helper.Api.Towers.ModTower.AddOrRemoveFromShop()'></a>

## ModTower.AddOrRemoveFromShop() Method

Synchronizes whether this tower is actually in the shop with its [DontAddToShop](BTD_Mod_Helper.Api.Towers.ModTower.md#BTD_Mod_Helper.Api.Towers.ModTower.DontAddToShop 'BTD_Mod_Helper.Api.Towers.ModTower.DontAddToShop') property

```csharp
public void AddOrRemoveFromShop();
```

<a name='BTD_Mod_Helper.Api.Towers.ModTower.Get2DScale(int[])'></a>

## ModTower.Get2DScale(int[]) Method

Gets the scale to use for a 2d tower at the given tiers  
<seealso cref="P:BTD_Mod_Helper.Api.Towers.ModTower.Use2DModel"/><seealso cref="M:BTD_Mod_Helper.Api.Towers.ModTower.Get2DTexture(System.Int32[])"/>

```csharp
public virtual float Get2DScale(params int[] tiers);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.Get2DScale(int[]).tiers'></a>

`tiers` [System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')[[]](https://docs.microsoft.com/en-us/dotnet/api/System.Array 'System.Array')

#### Returns
[System.Single](https://docs.microsoft.com/en-us/dotnet/api/System.Single 'System.Single')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.Get2DTexture(int[])'></a>

## ModTower.Get2DTexture(int[]) Method

If this is a 2D tower, gets the name of the .png to use for a given set of tiers  
<br/>  
Default Behavior Example: For CardMonkey with tiers 2-3-0, it would try (in order):  
CardMonkey-230, CardMonkey-X3X, CardMonkey-2XX, CardMonkey  
<seealso cref="P:BTD_Mod_Helper.Api.Towers.ModTower.Use2DModel"/>[Get2DScale(int[])](BTD_Mod_Helper.Api.Towers.ModTower.md#BTD_Mod_Helper.Api.Towers.ModTower.Get2DScale(int[]) 'BTD_Mod_Helper.Api.Towers.ModTower.Get2DScale(int[])')

```csharp
public virtual string Get2DTexture(params int[] tiers);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.Get2DTexture(int[]).tiers'></a>

`tiers` [System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')[[]](https://docs.microsoft.com/en-us/dotnet/api/System.Array 'System.Array')

#### Returns
[System.String](https://docs.microsoft.com/en-us/dotnet/api/System.String 'System.String')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.GetBaseTowerModel(int[])'></a>

## ModTower.GetBaseTowerModel(int[]) Method

Allows you to change the base TowerModel your tower will use at different tiers. Note that you'd need to be  
careful if you entirely changed the base tower you're working with at different tiers, as it will still attempt  
to apply all the appropriate upgrades. If you would like a ModUpgrade to only have an effect at a given tier,  
you could do something like:  
  
```csharp  
public override void ApplyUpgrade(TowerModel towerModel) {  
    if (towerModel.tiers[Path] != Tier) return;  
    ...  
}  
```

```csharp
public virtual TowerModel GetBaseTowerModel(params int[] tiers);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.GetBaseTowerModel(int[]).tiers'></a>

`tiers` [System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')[[]](https://docs.microsoft.com/en-us/dotnet/api/System.Array 'System.Array')

Length 3 array of Top/Mid/Bot tiers

#### Returns
[Il2CppAssets.Scripts.Models.Towers.TowerModel](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.Towers.TowerModel 'Il2CppAssets.Scripts.Models.Towers.TowerModel')  
The base TowerModel to use

<a name='BTD_Mod_Helper.Api.Towers.ModTower.GetPortraitReferenceForTiers(int[])'></a>

## ModTower.GetPortraitReferenceForTiers(int[]) Method

Gets the portrait reference this tower should use for the given tiers  
<br/>  
Looks for the highest tier [ModUpgrade](BTD_Mod_Helper.Api.Towers.ModUpgrade.md 'BTD_Mod_Helper.Api.Towers.ModUpgrade') this tower has that defined a  
[PortraitReference](BTD_Mod_Helper.Api.Towers.ModUpgrade.md#BTD_Mod_Helper.Api.Towers.ModUpgrade.PortraitReference 'BTD_Mod_Helper.Api.Towers.ModUpgrade.PortraitReference'),  
falling back to the tower's own base [PortraitReference](BTD_Mod_Helper.Api.Towers.ModTower.md#BTD_Mod_Helper.Api.Towers.ModTower.PortraitReference 'BTD_Mod_Helper.Api.Towers.ModTower.PortraitReference') by default.

```csharp
public SpriteReference GetPortraitReferenceForTiers(params int[] tiers);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.GetPortraitReferenceForTiers(int[]).tiers'></a>

`tiers` [System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')[[]](https://docs.microsoft.com/en-us/dotnet/api/System.Array 'System.Array')

#### Returns
[Il2CppNinjaKiwi.Common.ResourceUtils.SpriteReference](https://docs.microsoft.com/en-us/dotnet/api/Il2CppNinjaKiwi.Common.ResourceUtils.SpriteReference 'Il2CppNinjaKiwi.Common.ResourceUtils.SpriteReference')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.GetTowerIndex(System.Collections.Generic.List_TowerDetailsModel_)'></a>

## ModTower.GetTowerIndex(List<TowerDetailsModel>) Method

When adding this tower to the shop, gets the index at which to add the tower relative to the existing ones.  
<br/>  
By default, the tower will be put at the end of the TowerSet category that it's in.

```csharp
public virtual int GetTowerIndex(System.Collections.Generic.List<TowerDetailsModel> towerSet);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.GetTowerIndex(System.Collections.Generic.List_TowerDetailsModel_).towerSet'></a>

`towerSet` [System.Collections.Generic.List&lt;](https://docs.microsoft.com/en-us/dotnet/api/System.Collections.Generic.List-1 'System.Collections.Generic.List`1')[Il2CppAssets.Scripts.Models.TowerSets.TowerDetailsModel](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.TowerSets.TowerDetailsModel 'Il2CppAssets.Scripts.Models.TowerSets.TowerDetailsModel')[&gt;](https://docs.microsoft.com/en-us/dotnet/api/System.Collections.Generic.List-1 'System.Collections.Generic.List`1')

#### Returns
[System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.GetUpgradePathModel(BTD_Mod_Helper.Api.Towers.ModUpgrade,int[])'></a>

## ModTower.GetUpgradePathModel(ModUpgrade, int[]) Method

Creates an UpgradePathModel for a particular upgrade and new tiers

```csharp
public virtual UpgradePathModel GetUpgradePathModel(BTD_Mod_Helper.Api.Towers.ModUpgrade modUpgrade, int[] newTiers);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.GetUpgradePathModel(BTD_Mod_Helper.Api.Towers.ModUpgrade,int[]).modUpgrade'></a>

`modUpgrade` [ModUpgrade](BTD_Mod_Helper.Api.Towers.ModUpgrade.md 'BTD_Mod_Helper.Api.Towers.ModUpgrade')

The upgrade

<a name='BTD_Mod_Helper.Api.Towers.ModTower.GetUpgradePathModel(BTD_Mod_Helper.Api.Towers.ModUpgrade,int[]).newTiers'></a>

`newTiers` [System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')[[]](https://docs.microsoft.com/en-us/dotnet/api/System.Array 'System.Array')

The new desired tiers of the tower

#### Returns
[Il2CppAssets.Scripts.Models.Towers.Upgrades.UpgradePathModel](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.Towers.Upgrades.UpgradePathModel 'Il2CppAssets.Scripts.Models.Towers.Upgrades.UpgradePathModel')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.IsUpgradePathClosed(TowerToSimulation,int,bool)'></a>

## ModTower.IsUpgradePathClosed(TowerToSimulation, int, bool) Method

Allows you to override whether an UpgradePath should be closed or not for a tower

```csharp
public virtual System.Nullable<bool> IsUpgradePathClosed(TowerToSimulation tower, int path, bool defaultClosed);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.IsUpgradePathClosed(TowerToSimulation,int,bool).tower'></a>

`tower` [Il2CppAssets.Scripts.Unity.Bridge.TowerToSimulation](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Unity.Bridge.TowerToSimulation 'Il2CppAssets.Scripts.Unity.Bridge.TowerToSimulation')

The TowerToSimulation

<a name='BTD_Mod_Helper.Api.Towers.ModTower.IsUpgradePathClosed(TowerToSimulation,int,bool).path'></a>

`path` [System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

What path this is for

<a name='BTD_Mod_Helper.Api.Towers.ModTower.IsUpgradePathClosed(TowerToSimulation,int,bool).defaultClosed'></a>

`defaultClosed` [System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

Whether it'd be naturally closed or not

#### Returns
[System.Nullable&lt;](https://docs.microsoft.com/en-us/dotnet/api/System.Nullable-1 'System.Nullable`1')[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')[&gt;](https://docs.microsoft.com/en-us/dotnet/api/System.Nullable-1 'System.Nullable`1')  
Whether the upgrade path should be closed, or null for no change

<a name='BTD_Mod_Helper.Api.Towers.ModTower.IsValidCrosspath(int[])'></a>

## ModTower.IsValidCrosspath(int[]) Method

Another way to modify the allowable crosspaths for your tower. By default, checks that the highest tier is at  
most 5, the next highest is at most 2, and the last one is 0  
<br/>  
Used in the default implementation of [TowerTiers()](BTD_Mod_Helper.Api.Towers.ModTower.md#BTD_Mod_Helper.Api.Towers.ModTower.TowerTiers() 'BTD_Mod_Helper.Api.Towers.ModTower.TowerTiers()')

```csharp
public virtual bool IsValidCrosspath(params int[] tiers);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.IsValidCrosspath(int[]).tiers'></a>

`tiers` [System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')[[]](https://docs.microsoft.com/en-us/dotnet/api/System.Array 'System.Array')

#### Returns
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.MaxUpgradePips(TowerToSimulation,int,int)'></a>

## ModTower.MaxUpgradePips(TowerToSimulation, int, int) Method

Allows you to override how many possible Upgrade pips it should show as being possible for a tower to get

```csharp
public virtual System.Nullable<int> MaxUpgradePips(TowerToSimulation tower, int path, int defaultMax);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.MaxUpgradePips(TowerToSimulation,int,int).tower'></a>

`tower` [Il2CppAssets.Scripts.Unity.Bridge.TowerToSimulation](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Unity.Bridge.TowerToSimulation 'Il2CppAssets.Scripts.Unity.Bridge.TowerToSimulation')

The TowerToSimulation

<a name='BTD_Mod_Helper.Api.Towers.ModTower.MaxUpgradePips(TowerToSimulation,int,int).path'></a>

`path` [System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

What path this is for

<a name='BTD_Mod_Helper.Api.Towers.ModTower.MaxUpgradePips(TowerToSimulation,int,int).defaultMax'></a>

`defaultMax` [System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

The default maximum

#### Returns
[System.Nullable&lt;](https://docs.microsoft.com/en-us/dotnet/api/System.Nullable-1 'System.Nullable`1')[System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')[&gt;](https://docs.microsoft.com/en-us/dotnet/api/System.Nullable-1 'System.Nullable`1')  
The new maximum amount of upgrade pips, or null for no change

<a name='BTD_Mod_Helper.Api.Towers.ModTower.ModifyBaseTowerModel(TowerModel)'></a>

## ModTower.ModifyBaseTowerModel(TowerModel) Method

Implemented by a ModTower to modify the base tower model before applying any/all ModUpgrades  
<br/>  
Things like the TowerModel's name, cost, tier, and upgrades are already taken care of before this point

```csharp
public abstract void ModifyBaseTowerModel(TowerModel towerModel);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.ModifyBaseTowerModel(TowerModel).towerModel'></a>

`towerModel` [Il2CppAssets.Scripts.Models.Towers.TowerModel](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.Towers.TowerModel 'Il2CppAssets.Scripts.Models.Towers.TowerModel')

The Base Tower Model

<a name='BTD_Mod_Helper.Api.Towers.ModTower.ModifyTowerModelForMatch(TowerModel,GameModel)'></a>

## ModTower.ModifyTowerModelForMatch(TowerModel, GameModel) Method

Further modifies this tower when you go into a new match.  
Useful for making conditional effects happen based on settings.  
<br/>  
The normal ApplyUpgrade effects for all upgrades will have already been applied on game start,  
so this will simply modify all the TowerModels for this ModTower.

```csharp
public virtual void ModifyTowerModelForMatch(TowerModel towerModel, GameModel gameModel);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.ModifyTowerModelForMatch(TowerModel,GameModel).towerModel'></a>

`towerModel` [Il2CppAssets.Scripts.Models.Towers.TowerModel](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.Towers.TowerModel 'Il2CppAssets.Scripts.Models.Towers.TowerModel')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.ModifyTowerModelForMatch(TowerModel,GameModel).gameModel'></a>

`gameModel` [Il2CppAssets.Scripts.Models.GameModel](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.GameModel 'Il2CppAssets.Scripts.Models.GameModel')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.ModifyTowerModelForMatch(TowerModel,System.Collections.Generic.IReadOnlyList_ModModel_)'></a>

## ModTower.ModifyTowerModelForMatch(TowerModel, IReadOnlyList<ModModel>) Method

Further modifies this tower when you go into a new match.  
Useful for making conditional effects happen based on settings.  
<br/>  
The normal ApplyUpgrade effects for all upgrades will have already been applied on game start,  
so this will simply modify all the TowerModels for this ModTower.

```csharp
public virtual void ModifyTowerModelForMatch(TowerModel towerModel, System.Collections.Generic.IReadOnlyList<ModModel> gameModes);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.ModifyTowerModelForMatch(TowerModel,System.Collections.Generic.IReadOnlyList_ModModel_).towerModel'></a>

`towerModel` [Il2CppAssets.Scripts.Models.Towers.TowerModel](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.Towers.TowerModel 'Il2CppAssets.Scripts.Models.Towers.TowerModel')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.ModifyTowerModelForMatch(TowerModel,System.Collections.Generic.IReadOnlyList_ModModel_).gameModes'></a>

`gameModes` [System.Collections.Generic.IReadOnlyList&lt;](https://docs.microsoft.com/en-us/dotnet/api/System.Collections.Generic.IReadOnlyList-1 'System.Collections.Generic.IReadOnlyList`1')[Il2CppAssets.Scripts.Models.ModModel](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.ModModel 'Il2CppAssets.Scripts.Models.ModModel')[&gt;](https://docs.microsoft.com/en-us/dotnet/api/System.Collections.Generic.IReadOnlyList-1 'System.Collections.Generic.IReadOnlyList`1')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnAbilityCast(Tower,Ability)'></a>

## ModTower.OnAbilityCast(Tower, Ability) Method

Called when an ability belonging to this tower is cast.

```csharp
public virtual void OnAbilityCast(Tower tower, Ability ability);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnAbilityCast(Tower,Ability).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnAbilityCast(Tower,Ability).ability'></a>

`ability` [Il2CppAssets.Scripts.Simulation.Towers.Behaviors.Abilities.Ability](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Behaviors.Abilities.Ability 'Il2CppAssets.Scripts.Simulation.Towers.Behaviors.Abilities.Ability')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnDeselected(Tower)'></a>

## ModTower.OnDeselected(Tower) Method

Called when this tower is unhighlighted.

```csharp
public virtual void OnDeselected(Tower tower);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnDeselected(Tower).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnLoaded(Tower,TowerSaveDataModel)'></a>

## ModTower.OnLoaded(Tower, TowerSaveDataModel) Method

Called after save data is applied to this tower, including any [ModTowerSaveData](BTD_Mod_Helper.Api.Towers.ModTowerSaveData.md 'BTD_Mod_Helper.Api.Towers.ModTowerSaveData').

```csharp
public virtual void OnLoaded(Tower tower, TowerSaveDataModel saveData);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnLoaded(Tower,TowerSaveDataModel).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnLoaded(Tower,TowerSaveDataModel).saveData'></a>

`saveData` [Il2CppAssets.Scripts.Models.Profile.TowerSaveDataModel](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.Profile.TowerSaveDataModel 'Il2CppAssets.Scripts.Models.Profile.TowerSaveDataModel')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnPlaced(Tower)'></a>

## ModTower.OnPlaced(Tower) Method

Allows you to perform one-time actions in game when the tower is first placed

```csharp
public virtual void OnPlaced(Tower tower);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnPlaced(Tower).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnSaved(Tower,TowerSaveDataModel)'></a>

## ModTower.OnSaved(Tower, TowerSaveDataModel) Method

Called after this tower's save data is collected. Use the metadata to persist custom state.

```csharp
public virtual void OnSaved(Tower tower, TowerSaveDataModel saveData);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnSaved(Tower,TowerSaveDataModel).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnSaved(Tower,TowerSaveDataModel).saveData'></a>

`saveData` [Il2CppAssets.Scripts.Models.Profile.TowerSaveDataModel](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.Profile.TowerSaveDataModel 'Il2CppAssets.Scripts.Models.Profile.TowerSaveDataModel')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnSelected(Tower)'></a>

## ModTower.OnSelected(Tower) Method

Called when the local player selects this tower.

```csharp
public virtual void OnSelected(Tower tower);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnSelected(Tower).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnSold(Tower,float)'></a>

## ModTower.OnSold(Tower, float) Method

Called when this tower is sold, with the amount refunded.

```csharp
public virtual void OnSold(Tower tower, float amount);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnSold(Tower,float).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnSold(Tower,float).amount'></a>

`amount` [System.Single](https://docs.microsoft.com/en-us/dotnet/api/System.Single 'System.Single')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnUpgraded(Tower,BTD_Mod_Helper.Api.Towers.ModUpgrade)'></a>

## ModTower.OnUpgraded(Tower, ModUpgrade) Method

Allows you to perform one-time actions in game when a ModUpgrade is applied to a tower

```csharp
public virtual void OnUpgraded(Tower tower, BTD_Mod_Helper.Api.Towers.ModUpgrade upgrade);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnUpgraded(Tower,BTD_Mod_Helper.Api.Towers.ModUpgrade).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnUpgraded(Tower,BTD_Mod_Helper.Api.Towers.ModUpgrade).upgrade'></a>

`upgrade` [ModUpgrade](BTD_Mod_Helper.Api.Towers.ModUpgrade.md 'BTD_Mod_Helper.Api.Towers.ModUpgrade')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnWeaponFire(Tower,Weapon)'></a>

## ModTower.OnWeaponFire(Tower, Weapon) Method

Called when a weapon belonging to this tower fires through [Il2CppAssets.Scripts.Simulation.Towers.Weapons.Weapon.SpawnDart(System.Int32)](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Weapons.Weapon.SpawnDart#Il2CppAssets_Scripts_Simulation_Towers_Weapons_Weapon_SpawnDart_System_Int32_ 'Il2CppAssets.Scripts.Simulation.Towers.Weapons.Weapon.SpawnDart(System.Int32)').

```csharp
public virtual void OnWeaponFire(Tower tower, Weapon weapon);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnWeaponFire(Tower,Weapon).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.OnWeaponFire(Tower,Weapon).weapon'></a>

`weapon` [Il2CppAssets.Scripts.Simulation.Towers.Weapons.Weapon](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Weapons.Weapon 'Il2CppAssets.Scripts.Simulation.Towers.Weapons.Weapon')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.ShouldUnlockTower(ProfileModel)'></a>

## ModTower.ShouldUnlockTower(ProfileModel) Method

Whether this tower should be unlocked or not

```csharp
public virtual bool ShouldUnlockTower(ProfileModel profileModel);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.ShouldUnlockTower(ProfileModel).profileModel'></a>

`profileModel` [Il2CppAssets.Scripts.Models.Profile.ProfileModel](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.Profile.ProfileModel 'Il2CppAssets.Scripts.Models.Profile.ProfileModel')

#### Returns
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Api.Towers.ModTower.Tick(int,Simulation,Tower)'></a>

## ModTower.Tick(int, Simulation, Tower) Method

Runs each tick of the simulation for each tower placed down regardless of upgrades. Be sure to override [DoesTick](BTD_Mod_Helper.Api.ModContent.md#BTD_Mod_Helper.Api.ModContent.DoesTick 'BTD_Mod_Helper.Api.ModContent.DoesTick') to true as it is false by default.

```csharp
protected virtual void Tick(int ticks, Simulation sim, Tower tower);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.Tick(int,Simulation,Tower).ticks'></a>

`ticks` [System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

The number of ticks run through the simulation (60/s)

<a name='BTD_Mod_Helper.Api.Towers.ModTower.Tick(int,Simulation,Tower).sim'></a>

`sim` [Il2CppAssets.Scripts.Simulation.Simulation](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Simulation 'Il2CppAssets.Scripts.Simulation.Simulation')

The current simulation

<a name='BTD_Mod_Helper.Api.Towers.ModTower.Tick(int,Simulation,Tower).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

The current tower

<a name='BTD_Mod_Helper.Api.Towers.ModTower.Tick(int,Simulation)'></a>

## ModTower.Tick(int, Simulation) Method

Runs each tick of the simulation assuming [DoesTick](BTD_Mod_Helper.Api.ModContent.md#BTD_Mod_Helper.Api.ModContent.DoesTick 'BTD_Mod_Helper.Api.ModContent.DoesTick') is true (false by default).

```csharp
protected override void Tick(int ticks, Simulation sim);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModTower.Tick(int,Simulation).ticks'></a>

`ticks` [System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

The number of ticks run through the simulation (60/s)

<a name='BTD_Mod_Helper.Api.Towers.ModTower.Tick(int,Simulation).sim'></a>

`sim` [Il2CppAssets.Scripts.Simulation.Simulation](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Simulation 'Il2CppAssets.Scripts.Simulation.Simulation')

The current simulation.

<a name='BTD_Mod_Helper.Api.Towers.ModTower.TowerTiers()'></a>

## ModTower.TowerTiers() Method

Returns all the valid tiers for the TowerModels of this Tower

```csharp
public virtual System.Collections.Generic.IEnumerable<int[]> TowerTiers();
```

#### Returns
[System.Collections.Generic.IEnumerable&lt;](https://docs.microsoft.com/en-us/dotnet/api/System.Collections.Generic.IEnumerable-1 'System.Collections.Generic.IEnumerable`1')[System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')[[]](https://docs.microsoft.com/en-us/dotnet/api/System.Array 'System.Array')[&gt;](https://docs.microsoft.com/en-us/dotnet/api/System.Collections.Generic.IEnumerable-1 'System.Collections.Generic.IEnumerable`1')