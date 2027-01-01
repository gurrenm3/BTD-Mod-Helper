#### [BloonsTD6 Mod Helper](README.md 'README')
### [BTD_Mod_Helper.Api.Towers](README.md#BTD_Mod_Helper.Api.Towers 'BTD_Mod_Helper.Api.Towers')

## ModVanillaParagon Class

Dummy ModTower that can be used to make a Paragon for a base tower.

```csharp
public abstract class ModVanillaParagon : BTD_Mod_Helper.Api.Towers.ModTower
```

Inheritance [System.Object](https://docs.microsoft.com/en-us/dotnet/api/System.Object 'System.Object') &#129106; [ModContent](BTD_Mod_Helper.Api.ModContent.md 'BTD_Mod_Helper.Api.ModContent') &#129106; [NamedModContent](BTD_Mod_Helper.Api.NamedModContent.md 'BTD_Mod_Helper.Api.NamedModContent') &#129106; [BTD_Mod_Helper.Api.ModEntityContent&lt;](BTD_Mod_Helper.Api.ModEntityContent_TEntity_.md 'BTD_Mod_Helper.Api.ModEntityContent<TEntity>')[Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')[&gt;](BTD_Mod_Helper.Api.ModEntityContent_TEntity_.md 'BTD_Mod_Helper.Api.ModEntityContent<TEntity>') &#129106; [ModTower](BTD_Mod_Helper.Api.Towers.ModTower.md 'BTD_Mod_Helper.Api.Towers.ModTower') &#129106; ModVanillaParagon
### Properties

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.BottomPathUpgrades'></a>

## ModVanillaParagon.BottomPathUpgrades Property

No upgrades for the paragon

```csharp
public sealed override int BottomPathUpgrades { get; }
```

#### Property Value
[System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.Cost'></a>

## ModVanillaParagon.Cost Property

Handled by upgrade cost

```csharp
public sealed override int Cost { get; }
```

#### Property Value
[System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.Description'></a>

## ModVanillaParagon.Description Property

Controlled by the ModParagonUpgrade

```csharp
public sealed override string Description { get; }
```

#### Property Value
[System.String](https://docs.microsoft.com/en-us/dotnet/api/System.String 'System.String')

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.DontAddToShop'></a>

## ModVanillaParagon.DontAddToShop Property

No paragons in shop

```csharp
public sealed override bool DontAddToShop { get; }
```

#### Property Value
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.Icon'></a>

## ModVanillaParagon.Icon Property

Controlled by the ModParagonUpgrade

```csharp
public sealed override string Icon { get; }
```

#### Property Value
[System.String](https://docs.microsoft.com/en-us/dotnet/api/System.String 'System.String')

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.IconReference'></a>

## ModVanillaParagon.IconReference Property

Controlled by the ModParagonUpgrade

```csharp
public sealed override SpriteReference IconReference { get; }
```

#### Property Value
[Il2CppNinjaKiwi.Common.ResourceUtils.SpriteReference](https://docs.microsoft.com/en-us/dotnet/api/Il2CppNinjaKiwi.Common.ResourceUtils.SpriteReference 'Il2CppNinjaKiwi.Common.ResourceUtils.SpriteReference')

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.MiddlePathUpgrades'></a>

## ModVanillaParagon.MiddlePathUpgrades Property

No upgrades for the paragon

```csharp
public sealed override int MiddlePathUpgrades { get; }
```

#### Property Value
[System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.ModTowerSet'></a>

## ModVanillaParagon.ModTowerSet Property

The ModTowerSet that this belongs to, if any

```csharp
public sealed override BTD_Mod_Helper.Api.Towers.ModTowerSet ModTowerSet { get; }
```

#### Property Value
[ModTowerSet](BTD_Mod_Helper.Api.Towers.ModTowerSet.md 'BTD_Mod_Helper.Api.Towers.ModTowerSet')

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.Name'></a>

## ModVanillaParagon.Name Property

Name override

```csharp
public sealed override string Name { get; }
```

#### Property Value
[System.String](https://docs.microsoft.com/en-us/dotnet/api/System.String 'System.String')

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.Order'></a>

## ModVanillaParagon.Order Property

Order doesn't apply here

```csharp
protected sealed override int Order { get; }
```

#### Property Value
[System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.ParagonMode'></a>

## ModVanillaParagon.ParagonMode Property

Not using the custom tower paragon mode

```csharp
public sealed override BTD_Mod_Helper.Api.Towers.ParagonMode ParagonMode { get; }
```

#### Property Value
[ParagonMode](BTD_Mod_Helper.Api.Towers.ParagonMode.md 'BTD_Mod_Helper.Api.Towers.ParagonMode')

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.Portrait'></a>

## ModVanillaParagon.Portrait Property

Controlled by the ModParagonUpgrade

```csharp
public sealed override string Portrait { get; }
```

#### Property Value
[System.String](https://docs.microsoft.com/en-us/dotnet/api/System.String 'System.String')

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.PortraitReference'></a>

## ModVanillaParagon.PortraitReference Property

Controlled by the ModParagonUpgrade

```csharp
public sealed override SpriteReference PortraitReference { get; }
```

#### Property Value
[Il2CppNinjaKiwi.Common.ResourceUtils.SpriteReference](https://docs.microsoft.com/en-us/dotnet/api/Il2CppNinjaKiwi.Common.ResourceUtils.SpriteReference 'Il2CppNinjaKiwi.Common.ResourceUtils.SpriteReference')

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.TopPathUpgrades'></a>

## ModVanillaParagon.TopPathUpgrades Property

No upgrades for the paragon

```csharp
public sealed override int TopPathUpgrades { get; }
```

#### Property Value
[System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.TowerSet'></a>

## ModVanillaParagon.TowerSet Property

Same towerSet as base tower

```csharp
public sealed override TowerSet TowerSet { get; }
```

#### Property Value
[Il2CppAssets.Scripts.Models.TowerSets.TowerSet](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.TowerSets.TowerSet 'Il2CppAssets.Scripts.Models.TowerSets.TowerSet')

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.UseDefaultTest'></a>

## ModVanillaParagon.UseDefaultTest Property

Allow ModHelper to automatically register a default [ModTest](BTD_Mod_Helper.Api.Testing.ModTest.md 'BTD_Mod_Helper.Api.Testing.ModTest') for this content

```csharp
public override bool UseDefaultTest { get; }
```

Implements [UseDefaultTest](BTD_Mod_Helper.Api.Testing.IHasDefaultTest.md#BTD_Mod_Helper.Api.Testing.IHasDefaultTest.UseDefaultTest 'BTD_Mod_Helper.Api.Testing.IHasDefaultTest.UseDefaultTest')

#### Property Value
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')
### Methods

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.GetTowerIndex(System.Collections.Generic.List_TowerDetailsModel_)'></a>

## ModVanillaParagon.GetTowerIndex(List<TowerDetailsModel>) Method

Tower index doesn't apply

```csharp
public sealed override int GetTowerIndex(System.Collections.Generic.List<TowerDetailsModel> towerSet);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.GetTowerIndex(System.Collections.Generic.List_TowerDetailsModel_).towerSet'></a>

`towerSet` [System.Collections.Generic.List&lt;](https://docs.microsoft.com/en-us/dotnet/api/System.Collections.Generic.List-1 'System.Collections.Generic.List`1')[Il2CppAssets.Scripts.Models.TowerSets.TowerDetailsModel](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.TowerSets.TowerDetailsModel 'Il2CppAssets.Scripts.Models.TowerSets.TowerDetailsModel')[&gt;](https://docs.microsoft.com/en-us/dotnet/api/System.Collections.Generic.List-1 'System.Collections.Generic.List`1')

#### Returns
[System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.ModifyBaseTowerModel(TowerModel)'></a>

## ModVanillaParagon.ModifyBaseTowerModel(TowerModel) Method

Tower gets modified in the Paragon upgrade

```csharp
public sealed override void ModifyBaseTowerModel(TowerModel towerModel);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.ModifyBaseTowerModel(TowerModel).towerModel'></a>

`towerModel` [Il2CppAssets.Scripts.Models.Towers.TowerModel](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.Towers.TowerModel 'Il2CppAssets.Scripts.Models.Towers.TowerModel')

<a name='BTD_Mod_Helper.Api.Towers.ModVanillaParagon.TowerTiers()'></a>

## ModVanillaParagon.TowerTiers() Method

Doesn't generate any of the tower on its own

```csharp
public sealed override System.Collections.Generic.IEnumerable<int[]> TowerTiers();
```

#### Returns
[System.Collections.Generic.IEnumerable&lt;](https://docs.microsoft.com/en-us/dotnet/api/System.Collections.Generic.IEnumerable-1 'System.Collections.Generic.IEnumerable`1')[System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')[[]](https://docs.microsoft.com/en-us/dotnet/api/System.Array 'System.Array')[&gt;](https://docs.microsoft.com/en-us/dotnet/api/System.Collections.Generic.IEnumerable-1 'System.Collections.Generic.IEnumerable`1')