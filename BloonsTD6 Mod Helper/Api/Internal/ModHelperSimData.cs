using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using BTD_Mod_Helper.Api.Bloons;
using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts;
using Il2CppAssets.Scripts.Simulation;
using Il2CppAssets.Scripts.Simulation.Bloons;
using Il2CppAssets.Scripts.Simulation.Objects;
using Il2CppAssets.Scripts.Simulation.Towers;

namespace BTD_Mod_Helper.Api.Internal;

internal sealed class ModHelperSimData
{
    private static readonly ConcurrentDictionary<IntPtr, ModHelperSimData> BySimulation = new();

    private readonly ConcurrentDictionary<ObjectId, ModTower> towerInstances = new();
    private readonly ConcurrentDictionary<ObjectId, ModBloon> bloonInstances = new();

    private ModHelperSimData()
    {
    }

    internal static ModHelperSimData Get(Simulation simulation) =>
        simulation == null ? null : BySimulation.GetValueOrDefault(simulation.Pointer);

    private static ModHelperSimData GetOrCreate(Simulation simulation) =>
        BySimulation.GetOrAdd(simulation.Pointer, _ => new());

    internal static void Remove(Simulation simulation) =>
        BySimulation.TryRemove(simulation.Pointer, out _);

    internal ConcurrentDictionary<ObjectId, TContent> GetInstances<TContent>() where TContent : ModContent
    {
        if (towerInstances is ConcurrentDictionary<ObjectId, TContent> towers) return towers;
        if (bloonInstances is ConcurrentDictionary<ObjectId, TContent> bloons) return bloons;

        throw new NotSupportedException($"No entity instance dictionary for {typeof(TContent)}.");
    }

    internal static void CreateEntityInstance<TContent, TEntity>(TEntity entity, TContent definition)
        where TContent : ModEntityContent<TEntity>
        where TEntity : RootObject
    {
        if (definition is not {InstancePerEntity: true}) return;

        var instances = GetOrCreate(entity.Sim).GetInstances<TContent>();
        var instance = (TContent) definition.CloneForEntity();
        if (!instances.TryAdd(entity.Id, instance)) return;

        InvokeEntityHook(instance, content => content.NotifyCreated(entity));
    }

    private static TContent GetEntityInstance<TContent, TEntity>(TEntity entity)
        where TContent : ModEntityContent<TEntity>
        where TEntity : RootObject => Get(entity.Sim)?.GetInstances<TContent>().GetValueOrDefault(entity.Id);

    internal static TContent GetEntityContent<TContent, TEntity>(TEntity entity, Func<TEntity, TContent> getDefinition)
        where TContent : ModEntityContent<TEntity> where TEntity : RootObject =>
        GetEntityInstance<TContent, TEntity>(entity) ??
        (getDefinition(entity) is {InstancePerEntity: false} definition ? definition : null);

    internal static void InvokeEntityHook(Tower tower, Action<ModTower> hook) =>
        InvokeEntityHook(tower.GetModTower(), hook);

    internal static void InvokeEntityHook(Bloon bloon, Action<ModBloon> hook) =>
        InvokeEntityHook(bloon.GetModBloon(), hook);

    internal static void InvokeEntityHook<TContent>(TContent content, Action<TContent> hook)
        where TContent : ModContent
    {
        if (content == null) return;

        try
        {
            hook(content);
        }
        catch (Exception e)
        {
            content.mod.LoggerInstance.Error(e);
        }
    }

    internal static void RemoveEntityInstance<TContent, TEntity>(TEntity entity)
        where TContent : ModEntityContent<TEntity>
        where TEntity : RootObject => Get(entity.Sim)?.GetInstances<TContent>().TryRemove(entity.Id, out _);
}
