#### [BloonsTD6 Mod Helper](README.md 'README')
### [BTD_Mod_Helper.Extensions](README.md#BTD_Mod_Helper.Extensions 'BTD_Mod_Helper.Extensions')

## TowerExt Class

Extensions for Towers

```csharp
public static class TowerExt
```

Inheritance [System.Object](https://docs.microsoft.com/en-us/dotnet/api/System.Object 'System.Object') &#129106; TowerExt
### Methods

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorFromParent_T_(thisTower,JToken,int,bool,bool,bool,bool,int)'></a>

## TowerExt.AddMutatorFromParent<T>(this Tower, JToken, int, bool, bool, bool, bool, int) Method

Calls [Il2CppAssets.Scripts.Simulation.Towers.Tower.AddMutatorFromParent(Il2CppAssets.Scripts.Simulation.Objects.BehaviorMutator,System.Int32,System.Boolean,System.Boolean,System.Boolean,System.Boolean,System.Int32)](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower.AddMutatorFromParent#Il2CppAssets_Scripts_Simulation_Towers_Tower_AddMutatorFromParent_Il2CppAssets_Scripts_Simulation_Objects_BehaviorMutator,System_Int32,System_Boolean,System_Boolean,System_Boolean,System_Boolean,System_Int32_ 'Il2CppAssets.Scripts.Simulation.Towers.Tower.AddMutatorFromParent(Il2CppAssets.Scripts.Simulation.Objects.BehaviorMutator,System.Int32,System.Boolean,System.Boolean,System.Boolean,System.Boolean,System.Int32)') with a [ModMutator](BTD_Mod_Helper.Api.Towers.ModMutator.md 'BTD_Mod_Helper.Api.Towers.ModMutator')

```csharp
public static void AddMutatorFromParent<T>(this Tower tower, JToken data=null, int time=-1, bool updateDuration=true, bool applyMutation=true, bool onlyTimeoutWhenActive=false, bool useRoundTime=true, int roundsRemaining=-1)
    where T : BTD_Mod_Helper.Api.Towers.ModMutator;
```
#### Type parameters

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorFromParent_T_(thisTower,JToken,int,bool,bool,bool,bool,int).T'></a>

`T`
#### Parameters

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorFromParent_T_(thisTower,JToken,int,bool,bool,bool,bool,int).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorFromParent_T_(thisTower,JToken,int,bool,bool,bool,bool,int).data'></a>

`data` [Newtonsoft.Json.Linq.JToken](https://docs.microsoft.com/en-us/dotnet/api/Newtonsoft.Json.Linq.JToken 'Newtonsoft.Json.Linq.JToken')

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorFromParent_T_(thisTower,JToken,int,bool,bool,bool,bool,int).time'></a>

`time` [System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorFromParent_T_(thisTower,JToken,int,bool,bool,bool,bool,int).updateDuration'></a>

`updateDuration` [System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorFromParent_T_(thisTower,JToken,int,bool,bool,bool,bool,int).applyMutation'></a>

`applyMutation` [System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorFromParent_T_(thisTower,JToken,int,bool,bool,bool,bool,int).onlyTimeoutWhenActive'></a>

`onlyTimeoutWhenActive` [System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorFromParent_T_(thisTower,JToken,int,bool,bool,bool,bool,int).useRoundTime'></a>

`useRoundTime` [System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorFromParent_T_(thisTower,JToken,int,bool,bool,bool,bool,int).roundsRemaining'></a>

`roundsRemaining` [System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorIncludeSubTowers_T_(thisTower,JToken,int,bool,bool,bool,bool,int)'></a>

## TowerExt.AddMutatorIncludeSubTowers<T>(this Tower, JToken, int, bool, bool, bool, bool, int) Method

Calls [Il2CppAssets.Scripts.Simulation.Towers.Tower.AddMutatorIncludeSubTowers(Il2CppAssets.Scripts.Simulation.Objects.BehaviorMutator,System.Int32,System.Boolean,System.Boolean,System.Boolean,System.Boolean,System.Int32)](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower.AddMutatorIncludeSubTowers#Il2CppAssets_Scripts_Simulation_Towers_Tower_AddMutatorIncludeSubTowers_Il2CppAssets_Scripts_Simulation_Objects_BehaviorMutator,System_Int32,System_Boolean,System_Boolean,System_Boolean,System_Boolean,System_Int32_ 'Il2CppAssets.Scripts.Simulation.Towers.Tower.AddMutatorIncludeSubTowers(Il2CppAssets.Scripts.Simulation.Objects.BehaviorMutator,System.Int32,System.Boolean,System.Boolean,System.Boolean,System.Boolean,System.Int32)') with a [ModMutator](BTD_Mod_Helper.Api.Towers.ModMutator.md 'BTD_Mod_Helper.Api.Towers.ModMutator')

```csharp
public static void AddMutatorIncludeSubTowers<T>(this Tower tower, JToken data=null, int time=-1, bool updateDuration=true, bool applyMutation=true, bool onlyTimeoutWhenActive=false, bool useRoundTime=true, int roundsRemaining=-1)
    where T : BTD_Mod_Helper.Api.Towers.ModMutator;
```
#### Type parameters

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorIncludeSubTowers_T_(thisTower,JToken,int,bool,bool,bool,bool,int).T'></a>

`T`
#### Parameters

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorIncludeSubTowers_T_(thisTower,JToken,int,bool,bool,bool,bool,int).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorIncludeSubTowers_T_(thisTower,JToken,int,bool,bool,bool,bool,int).data'></a>

`data` [Newtonsoft.Json.Linq.JToken](https://docs.microsoft.com/en-us/dotnet/api/Newtonsoft.Json.Linq.JToken 'Newtonsoft.Json.Linq.JToken')

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorIncludeSubTowers_T_(thisTower,JToken,int,bool,bool,bool,bool,int).time'></a>

`time` [System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorIncludeSubTowers_T_(thisTower,JToken,int,bool,bool,bool,bool,int).updateDuration'></a>

`updateDuration` [System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorIncludeSubTowers_T_(thisTower,JToken,int,bool,bool,bool,bool,int).applyMutation'></a>

`applyMutation` [System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorIncludeSubTowers_T_(thisTower,JToken,int,bool,bool,bool,bool,int).onlyTimeoutWhenActive'></a>

`onlyTimeoutWhenActive` [System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorIncludeSubTowers_T_(thisTower,JToken,int,bool,bool,bool,bool,int).useRoundTime'></a>

`useRoundTime` [System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Extensions.TowerExt.AddMutatorIncludeSubTowers_T_(thisTower,JToken,int,bool,bool,bool,bool,int).roundsRemaining'></a>

`roundsRemaining` [System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

<a name='BTD_Mod_Helper.Extensions.TowerExt.GetDisplayNode(thisTower)'></a>

## TowerExt.GetDisplayNode(this Tower) Method

Return the DisplayNode for this Tower

```csharp
public static DisplayNode GetDisplayNode(this Tower tower);
```
#### Parameters

<a name='BTD_Mod_Helper.Extensions.TowerExt.GetDisplayNode(thisTower).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

#### Returns
[Il2CppAssets.Scripts.Simulation.Display.DisplayNode](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Display.DisplayNode 'Il2CppAssets.Scripts.Simulation.Display.DisplayNode')

<a name='BTD_Mod_Helper.Extensions.TowerExt.GetFactory(thisTower)'></a>

## TowerExt.GetFactory(this Tower) Method

Return the Factory that creates Towers

```csharp
public static Factory<Tower> GetFactory(this Tower tower);
```
#### Parameters

<a name='BTD_Mod_Helper.Extensions.TowerExt.GetFactory(thisTower).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

#### Returns
[Il2CppAssets.Scripts.Simulation.Factory.Factory](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Factory.Factory 'Il2CppAssets.Scripts.Simulation.Factory.Factory')

<a name='BTD_Mod_Helper.Extensions.TowerExt.GetModTower(thisTower)'></a>

## TowerExt.GetModTower(this Tower) Method

Gets the tower's live [ModTower](BTD_Mod_Helper.Api.Towers.ModTower.md 'BTD_Mod_Helper.Api.Towers.ModTower') instance, or its registered definition when it uses a shared instance.  
Returns null for vanilla towers and for towers that opt into per-entity instances but have no live instance.

```csharp
public static BTD_Mod_Helper.Api.Towers.ModTower GetModTower(this Tower tower);
```
#### Parameters

<a name='BTD_Mod_Helper.Extensions.TowerExt.GetModTower(thisTower).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

#### Returns
[ModTower](BTD_Mod_Helper.Api.Towers.ModTower.md 'BTD_Mod_Helper.Api.Towers.ModTower')

<a name='BTD_Mod_Helper.Extensions.TowerExt.GetModTower_T_(thisTower)'></a>

## TowerExt.GetModTower<T>(this Tower) Method

Gets the tower's live [ModTower](BTD_Mod_Helper.Api.Towers.ModTower.md 'BTD_Mod_Helper.Api.Towers.ModTower') instance, or its registered definition when it uses a shared instance.  
Returns null for vanilla towers and for towers that opt into per-entity instances but have no live instance.

```csharp
public static T GetModTower<T>(this Tower tower)
    where T : BTD_Mod_Helper.Api.Towers.ModTower;
```
#### Type parameters

<a name='BTD_Mod_Helper.Extensions.TowerExt.GetModTower_T_(thisTower).T'></a>

`T`
#### Parameters

<a name='BTD_Mod_Helper.Extensions.TowerExt.GetModTower_T_(thisTower).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

#### Returns
[T](BTD_Mod_Helper.Extensions.TowerExt.md#BTD_Mod_Helper.Extensions.TowerExt.GetModTower_T_(thisTower).T 'BTD_Mod_Helper.Extensions.TowerExt.GetModTower<T>(this Tower).T')

<a name='BTD_Mod_Helper.Extensions.TowerExt.GetMonkeyAnimController(thisTower)'></a>

## TowerExt.GetMonkeyAnimController(this Tower) Method

Get the MonkeyAnimationController for this Tower. Needed to modify 3D models

```csharp
public static MonkeyAnimationController GetMonkeyAnimController(this Tower tower);
```
#### Parameters

<a name='BTD_Mod_Helper.Extensions.TowerExt.GetMonkeyAnimController(thisTower).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

#### Returns
[Il2CppAssets.Scripts.Unity.Display.Animation.MonkeyAnimationController](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Unity.Display.Animation.MonkeyAnimationController 'Il2CppAssets.Scripts.Unity.Display.Animation.MonkeyAnimationController')

<a name='BTD_Mod_Helper.Extensions.TowerExt.GetTowersInRange(thisTower)'></a>

## TowerExt.GetTowersInRange(this Tower) Method

Gets all other towers that are in range of this tower not including itself

```csharp
public static System.Collections.Generic.IEnumerable<Tower> GetTowersInRange(this Tower tower);
```
#### Parameters

<a name='BTD_Mod_Helper.Extensions.TowerExt.GetTowersInRange(thisTower).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

#### Returns
[System.Collections.Generic.IEnumerable&lt;](https://docs.microsoft.com/en-us/dotnet/api/System.Collections.Generic.IEnumerable-1 'System.Collections.Generic.IEnumerable`1')[Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')[&gt;](https://docs.microsoft.com/en-us/dotnet/api/System.Collections.Generic.IEnumerable-1 'System.Collections.Generic.IEnumerable`1')

<a name='BTD_Mod_Helper.Extensions.TowerExt.GetTowerToSim(thisTower)'></a>

## TowerExt.GetTowerToSim(this Tower) Method

Return the TowerToSimulation for this specific Tower

```csharp
public static TowerToSimulation GetTowerToSim(this Tower tower);
```
#### Parameters

<a name='BTD_Mod_Helper.Extensions.TowerExt.GetTowerToSim(thisTower).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

#### Returns
[Il2CppAssets.Scripts.Unity.Bridge.TowerToSimulation](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Unity.Bridge.TowerToSimulation 'Il2CppAssets.Scripts.Unity.Bridge.TowerToSimulation')

<a name='BTD_Mod_Helper.Extensions.TowerExt.GetUnityDisplayNode(thisTower)'></a>

## TowerExt.GetUnityDisplayNode(this Tower) Method

Return the UnityDisplayNode for this Tower. Is apart of DisplayNode. Needed to modify sprites

```csharp
public static UnityDisplayNode GetUnityDisplayNode(this Tower tower);
```
#### Parameters

<a name='BTD_Mod_Helper.Extensions.TowerExt.GetUnityDisplayNode(thisTower).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

#### Returns
[Il2CppAssets.Scripts.Unity.Display.UnityDisplayNode](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Unity.Display.UnityDisplayNode 'Il2CppAssets.Scripts.Unity.Display.UnityDisplayNode')

<a name='BTD_Mod_Helper.Extensions.TowerExt.SellTower(thisTower)'></a>

## TowerExt.SellTower(this Tower) Method

Sell this tower

```csharp
public static void SellTower(this Tower tower);
```
#### Parameters

<a name='BTD_Mod_Helper.Extensions.TowerExt.SellTower(thisTower).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

<a name='BTD_Mod_Helper.Extensions.TowerExt.SetTowerModel(thisTower,TowerModel)'></a>

## TowerExt.SetTowerModel(this Tower, TowerModel) Method

Change TowerModel to a different one. Will update display

```csharp
public static void SetTowerModel(this Tower tower, TowerModel towerModel);
```
#### Parameters

<a name='BTD_Mod_Helper.Extensions.TowerExt.SetTowerModel(thisTower,TowerModel).tower'></a>

`tower` [Il2CppAssets.Scripts.Simulation.Towers.Tower](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Towers.Tower 'Il2CppAssets.Scripts.Simulation.Towers.Tower')

The Simulation Tower

<a name='BTD_Mod_Helper.Extensions.TowerExt.SetTowerModel(thisTower,TowerModel).towerModel'></a>

`towerModel` [Il2CppAssets.Scripts.Models.Towers.TowerModel](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.Towers.TowerModel 'Il2CppAssets.Scripts.Models.Towers.TowerModel')

TowerModel to change to