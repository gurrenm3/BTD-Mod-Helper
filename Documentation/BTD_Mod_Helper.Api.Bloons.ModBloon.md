#### [BloonsTD6 Mod Helper](README.md 'README')
### [BTD_Mod_Helper.Api.Bloons](README.md#BTD_Mod_Helper.Api.Bloons 'BTD_Mod_Helper.Api.Bloons')

## ModBloon Class

Class for adding in a new Bloon to the game

```csharp
public abstract class ModBloon : BTD_Mod_Helper.Api.ModEntityContent<Bloon>,
BTD_Mod_Helper.Api.Testing.IHasDefaultTest
```

Inheritance [System.Object](https://docs.microsoft.com/en-us/dotnet/api/System.Object 'System.Object') &#129106; [ModContent](BTD_Mod_Helper.Api.ModContent.md 'BTD_Mod_Helper.Api.ModContent') &#129106; [NamedModContent](BTD_Mod_Helper.Api.NamedModContent.md 'BTD_Mod_Helper.Api.NamedModContent') &#129106; [BTD_Mod_Helper.Api.ModEntityContent&lt;](BTD_Mod_Helper.Api.ModEntityContent_TEntity_.md 'BTD_Mod_Helper.Api.ModEntityContent<TEntity>')[Il2CppAssets.Scripts.Simulation.Bloons.Bloon](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Bloons.Bloon 'Il2CppAssets.Scripts.Simulation.Bloons.Bloon')[&gt;](BTD_Mod_Helper.Api.ModEntityContent_TEntity_.md 'BTD_Mod_Helper.Api.ModEntityContent<TEntity>') &#129106; ModBloon

Derived  
&#8627; [ModBloon&lt;T&gt;](BTD_Mod_Helper.Api.Bloons.ModBloon_T_.md 'BTD_Mod_Helper.Api.Bloons.ModBloon<T>')

Implements [IHasDefaultTest](BTD_Mod_Helper.Api.Testing.IHasDefaultTest.md 'BTD_Mod_Helper.Api.Testing.IHasDefaultTest')
### Properties

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.BaseBloon'></a>

## ModBloon.BaseBloon Property

The Bloon in the game that this should copy from as a base. Use BloonType.[Name]

```csharp
public abstract string BaseBloon { get; }
```

#### Property Value
[System.String](https://docs.microsoft.com/en-us/dotnet/api/System.String 'System.String')

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.BaseModBloon'></a>

## ModBloon.BaseModBloon Property

The ModBloon that this is based off of, or null if not based on a ModBloon

```csharp
protected virtual BTD_Mod_Helper.Api.Bloons.ModBloon BaseModBloon { get; }
```

#### Property Value
[ModBloon](BTD_Mod_Helper.Api.Bloons.ModBloon.md 'BTD_Mod_Helper.Api.Bloons.ModBloon')

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.Camo'></a>

## ModBloon.Camo Property

Add the necessary properties to make this a Camo Bloon

```csharp
public virtual bool Camo { get; }
```

#### Property Value
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.DamageStates'></a>

## ModBloon.DamageStates Property

The list of displays to use as DamageStates for this Bloon

```csharp
public virtual System.Collections.Generic.IEnumerable<string> DamageStates { get; }
```

#### Property Value
[System.Collections.Generic.IEnumerable&lt;](https://docs.microsoft.com/en-us/dotnet/api/System.Collections.Generic.IEnumerable-1 'System.Collections.Generic.IEnumerable`1')[System.String](https://docs.microsoft.com/en-us/dotnet/api/System.String 'System.String')[&gt;](https://docs.microsoft.com/en-us/dotnet/api/System.Collections.Generic.IEnumerable-1 'System.Collections.Generic.IEnumerable`1')

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.Fortified'></a>

## ModBloon.Fortified Property

Add the necessary properties to make this a Fortified Bloon

```csharp
public virtual bool Fortified { get; }
```

#### Property Value
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.Icon'></a>

## ModBloon.Icon Property

The Icon for the Bloon within the UI, by default looking for the same name as the file

```csharp
public virtual string Icon { get; }
```

#### Property Value
[System.String](https://docs.microsoft.com/en-us/dotnet/api/System.String 'System.String')

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.IconReference'></a>

## ModBloon.IconReference Property

If you're not going to use a custom .png for your Icon, use this to directly control its SpriteReference

```csharp
public virtual SpriteReference IconReference { get; }
```

#### Property Value
[Il2CppNinjaKiwi.Common.ResourceUtils.SpriteReference](https://docs.microsoft.com/en-us/dotnet/api/Il2CppNinjaKiwi.Common.ResourceUtils.SpriteReference 'Il2CppNinjaKiwi.Common.ResourceUtils.SpriteReference')

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.KeepBaseId'></a>

## ModBloon.KeepBaseId Property

Set this to true if you're making another version of the BaseBloon, like a Fortified Red Bloon

```csharp
public virtual bool KeepBaseId { get; }
```

#### Property Value
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.PixelsPerUnit'></a>

## ModBloon.PixelsPerUnit Property

For 2D bloons, the ratio between pixels and display units. Higher number -> smaller Bloon.

```csharp
public virtual float PixelsPerUnit { get; }
```

#### Property Value
[System.Single](https://docs.microsoft.com/en-us/dotnet/api/System.Single 'System.Single')

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.Regrow'></a>

## ModBloon.Regrow Property

Add the necessary properties to make this a Regrow Bloon

```csharp
public virtual bool Regrow { get; }
```

#### Property Value
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.RegrowRate'></a>

## ModBloon.RegrowRate Property

The regrow rate

```csharp
public virtual float RegrowRate { get; }
```

#### Property Value
[System.Single](https://docs.microsoft.com/en-us/dotnet/api/System.Single 'System.Single')

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.RegrowsTo'></a>

## ModBloon.RegrowsTo Property

The ID of the bloon that this should regrow into

```csharp
public virtual string RegrowsTo { get; }
```

#### Property Value
[System.String](https://docs.microsoft.com/en-us/dotnet/api/System.String 'System.String')

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.Scale'></a>

## ModBloon.Scale Property

For bloons with UseIconAsDisplay, the scale for the texture to use

```csharp
public virtual float Scale { get; }
```

#### Property Value
[System.Single](https://docs.microsoft.com/en-us/dotnet/api/System.Single 'System.Single')

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.UseDefaultTest'></a>

## ModBloon.UseDefaultTest Property

Allow ModHelper to automatically register a default [ModTest](BTD_Mod_Helper.Api.Testing.ModTest.md 'BTD_Mod_Helper.Api.Testing.ModTest') for this content

```csharp
public virtual bool UseDefaultTest { get; }
```

Implements [UseDefaultTest](BTD_Mod_Helper.Api.Testing.IHasDefaultTest.md#BTD_Mod_Helper.Api.Testing.IHasDefaultTest.UseDefaultTest 'BTD_Mod_Helper.Api.Testing.IHasDefaultTest.UseDefaultTest')

#### Property Value
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.UseIconAsDisplay'></a>

## ModBloon.UseIconAsDisplay Property

Whether this Bloon should use its Icon as its display

```csharp
public virtual bool UseIconAsDisplay { get; }
```

#### Property Value
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')
### Methods

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.ModifyBaseBloonModel(BloonModel)'></a>

## ModBloon.ModifyBaseBloonModel(BloonModel) Method

Apply your custom modifications to the base bloon

```csharp
public abstract void ModifyBaseBloonModel(BloonModel bloonModel);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.ModifyBaseBloonModel(BloonModel).bloonModel'></a>

`bloonModel` [Il2CppAssets.Scripts.Models.Bloons.BloonModel](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.Bloons.BloonModel 'Il2CppAssets.Scripts.Models.Bloons.BloonModel')

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.ModifyBloonModelForMatch(BloonModel,System.Collections.Generic.IReadOnlyList_ModModel_)'></a>

## ModBloon.ModifyBloonModelForMatch(BloonModel, IReadOnlyList<ModModel>) Method

Further modifies this bloon when you go into a new match.  
Useful for making conditional effects happen based on settings.

```csharp
public virtual void ModifyBloonModelForMatch(BloonModel model, System.Collections.Generic.IReadOnlyList<ModModel> gameModes);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.ModifyBloonModelForMatch(BloonModel,System.Collections.Generic.IReadOnlyList_ModModel_).model'></a>

`model` [Il2CppAssets.Scripts.Models.Bloons.BloonModel](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.Bloons.BloonModel 'Il2CppAssets.Scripts.Models.Bloons.BloonModel')

The Base bloon model

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.ModifyBloonModelForMatch(BloonModel,System.Collections.Generic.IReadOnlyList_ModModel_).gameModes'></a>

`gameModes` [System.Collections.Generic.IReadOnlyList&lt;](https://docs.microsoft.com/en-us/dotnet/api/System.Collections.Generic.IReadOnlyList-1 'System.Collections.Generic.IReadOnlyList`1')[Il2CppAssets.Scripts.Models.ModModel](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Models.ModModel 'Il2CppAssets.Scripts.Models.ModModel')[&gt;](https://docs.microsoft.com/en-us/dotnet/api/System.Collections.Generic.IReadOnlyList-1 'System.Collections.Generic.IReadOnlyList`1')

What GameModes are active for the match

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.OnLeaked(Bloon)'></a>

## ModBloon.OnLeaked(Bloon) Method

Called after this bloon leaks. The callback uses the instance captured before the leak,  
even if the bloon was destroyed during it.

```csharp
public virtual void OnLeaked(Bloon bloon);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.OnLeaked(Bloon).bloon'></a>

`bloon` [Il2CppAssets.Scripts.Simulation.Bloons.Bloon](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Bloons.Bloon 'Il2CppAssets.Scripts.Simulation.Bloons.Bloon')

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.PreLeak(Bloon)'></a>

## ModBloon.PreLeak(Bloon) Method

Called before this bloon leaks. Return false to prevent the leak.

```csharp
public virtual bool PreLeak(Bloon bloon);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.PreLeak(Bloon).bloon'></a>

`bloon` [Il2CppAssets.Scripts.Simulation.Bloons.Bloon](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Bloons.Bloon 'Il2CppAssets.Scripts.Simulation.Bloons.Bloon')

#### Returns
[System.Boolean](https://docs.microsoft.com/en-us/dotnet/api/System.Boolean 'System.Boolean')

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.Tick(int,Simulation,Bloon)'></a>

## ModBloon.Tick(int, Simulation, Bloon) Method

Runs each tick of the simulation for each bloon currently alive. Be sure to override [DoesTick](BTD_Mod_Helper.Api.ModContent.md#BTD_Mod_Helper.Api.ModContent.DoesTick 'BTD_Mod_Helper.Api.ModContent.DoesTick') to true as it is false by default.

```csharp
protected virtual void Tick(int ticks, Simulation sim, Bloon bloon);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.Tick(int,Simulation,Bloon).ticks'></a>

`ticks` [System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

The number of ticks run through the simulation (60/s)

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.Tick(int,Simulation,Bloon).sim'></a>

`sim` [Il2CppAssets.Scripts.Simulation.Simulation](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Simulation 'Il2CppAssets.Scripts.Simulation.Simulation')

The current simulation

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.Tick(int,Simulation,Bloon).bloon'></a>

`bloon` [Il2CppAssets.Scripts.Simulation.Bloons.Bloon](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Bloons.Bloon 'Il2CppAssets.Scripts.Simulation.Bloons.Bloon')

The current bloon

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.Tick(int,Simulation)'></a>

## ModBloon.Tick(int, Simulation) Method

Runs each tick of the simulation assuming [DoesTick](BTD_Mod_Helper.Api.ModContent.md#BTD_Mod_Helper.Api.ModContent.DoesTick 'BTD_Mod_Helper.Api.ModContent.DoesTick') is true (false by default).

```csharp
protected sealed override void Tick(int ticks, Simulation sim);
```
#### Parameters

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.Tick(int,Simulation).ticks'></a>

`ticks` [System.Int32](https://docs.microsoft.com/en-us/dotnet/api/System.Int32 'System.Int32')

The number of ticks run through the simulation (60/s)

<a name='BTD_Mod_Helper.Api.Bloons.ModBloon.Tick(int,Simulation).sim'></a>

`sim` [Il2CppAssets.Scripts.Simulation.Simulation](https://docs.microsoft.com/en-us/dotnet/api/Il2CppAssets.Scripts.Simulation.Simulation 'Il2CppAssets.Scripts.Simulation.Simulation')

The current simulation.