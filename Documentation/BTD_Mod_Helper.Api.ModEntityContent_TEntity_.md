#### [BloonsTD6 Mod Helper](README.md 'README')
### [BTD_Mod_Helper.Api](README.md#BTD_Mod_Helper.Api 'BTD_Mod_Helper.Api')

## ModEntityContent<TEntity> Class

Named mod content that can have a separate instance for each simulation entity.

```csharp
public abstract class ModEntityContent<TEntity> : BTD_Mod_Helper.Api.NamedModContent
    where TEntity : RootObject
```
#### Type parameters

<a name='BTD_Mod_Helper.Api.ModEntityContent_TEntity_.TEntity'></a>

`TEntity`

The simulation entity type.

Inheritance [System.Object](https://docs.microsoft.com/en-us/dotnet/api/System.Object 'System.Object') &#129106; [ModContent](BTD_Mod_Helper.Api.ModContent.md 'BTD_Mod_Helper.Api.ModContent') &#129106; [NamedModContent](BTD_Mod_Helper.Api.NamedModContent.md 'BTD_Mod_Helper.Api.NamedModContent') &#129106; ModEntityContent<TEntity>

Derived  
&#8627; [ModBloon](BTD_Mod_Helper.Api.Bloons.ModBloon.md 'BTD_Mod_Helper.Api.Bloons.ModBloon')  
&#8627; [ModTower](BTD_Mod_Helper.Api.Towers.ModTower.md 'BTD_Mod_Helper.Api.Towers.ModTower')
### Properties

<a name='BTD_Mod_Helper.Api.ModEntityContent_TEntity_.InstancePerEntity'></a>

## ModEntityContent<TEntity>.InstancePerEntity Property

Give each spawned entity its own mod content instance for gameplay callbacks. Defaults to false.

```csharp
public virtual bool InstancePerEntity { get; }
```

#### Property Value
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

### Remarks
Each instance is a shallow copy of the registered definition. Initialize mutable reference fields  
that should belong to each entity in [OnCreated(TEntity)](BTD_Mod_Helper.Api.ModEntityContent_TEntity_.md#BTD_Mod_Helper.Api.ModEntityContent_TEntity_.OnCreated(TEntity) 'BTD_Mod_Helper.Api.ModEntityContent<TEntity>.OnCreated(TEntity)').
### Methods

<a name='BTD_Mod_Helper.Api.ModEntityContent_TEntity_.OnCreated(TEntity)'></a>

## ModEntityContent<TEntity>.OnCreated(TEntity) Method

Called on a new per-entity instance after the simulation entity is initialized, including entities  
restored from a save. Only called when [InstancePerEntity](BTD_Mod_Helper.Api.ModEntityContent_TEntity_.md#BTD_Mod_Helper.Api.ModEntityContent_TEntity_.InstancePerEntity 'BTD_Mod_Helper.Api.ModEntityContent<TEntity>.InstancePerEntity') is true.

```csharp
protected virtual void OnCreated(TEntity entity);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.ModEntityContent_TEntity_.OnCreated(TEntity).entity'></a>

`entity` [TEntity](BTD_Mod_Helper.Api.ModEntityContent_TEntity_.md#BTD_Mod_Helper.Api.ModEntityContent_TEntity_.TEntity 'BTD_Mod_Helper.Api.ModEntityContent<TEntity>.TEntity')

<a name='BTD_Mod_Helper.Api.ModEntityContent_TEntity_.OnDestroyed(TEntity)'></a>

## ModEntityContent<TEntity>.OnDestroyed(TEntity) Method

Called on individual entity destruction while its mod content instance is still available.  
Simulation teardown can discard live entities without calling this hook.

```csharp
public virtual void OnDestroyed(TEntity entity);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.ModEntityContent_TEntity_.OnDestroyed(TEntity).entity'></a>

`entity` [TEntity](BTD_Mod_Helper.Api.ModEntityContent_TEntity_.md#BTD_Mod_Helper.Api.ModEntityContent_TEntity_.TEntity 'BTD_Mod_Helper.Api.ModEntityContent<TEntity>.TEntity')

<a name='BTD_Mod_Helper.Api.ModEntityContent_TEntity_.OnModelChanged(TEntity,Model)'></a>

## ModEntityContent<TEntity>.OnModelChanged(TEntity, Model) Method

Called after the simulation entity's model changes. Use [OnCreated(TEntity)](BTD_Mod_Helper.Api.ModEntityContent_TEntity_.md#BTD_Mod_Helper.Api.ModEntityContent_TEntity_.OnCreated(TEntity) 'BTD_Mod_Helper.Api.ModEntityContent<TEntity>.OnCreated(TEntity)') for per-entity initialization.

```csharp
public virtual void OnModelChanged(TEntity entity, Model model);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.ModEntityContent_TEntity_.OnModelChanged(TEntity,Model).entity'></a>

`entity` [TEntity](BTD_Mod_Helper.Api.ModEntityContent_TEntity_.md#BTD_Mod_Helper.Api.ModEntityContent_TEntity_.TEntity 'BTD_Mod_Helper.Api.ModEntityContent<TEntity>.TEntity')

<a name='BTD_Mod_Helper.Api.ModEntityContent_TEntity_.OnModelChanged(TEntity,Model).model'></a>

`model` [Il2CppAssets.Scripts.Models.Model](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.Model 'Il2CppAssets.Scripts.Models.Model')