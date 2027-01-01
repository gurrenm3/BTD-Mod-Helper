using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Simulation.Objects;

namespace BTD_Mod_Helper.Api;

/// <summary>
/// Named mod content that can have a separate instance for each simulation entity.
/// </summary>
/// <typeparam name="TEntity">The simulation entity type.</typeparam>
public abstract class ModEntityContent<TEntity> : NamedModContent where TEntity : RootObject
{
    /// <summary>
    /// Give each spawned entity its own mod content instance for gameplay callbacks. Defaults to false.
    /// </summary>
    /// <remarks>
    /// Each instance is a shallow copy of the registered definition. Initialize mutable reference fields
    /// that should belong to each entity in <see cref="OnCreated"/>.
    /// </remarks>
    public virtual bool InstancePerEntity => false;

    /// <summary>
    /// Called on a new per-entity instance after the simulation entity is initialized, including entities
    /// restored from a save. Only called when <see cref="InstancePerEntity"/> is true.
    /// </summary>
    protected virtual void OnCreated(TEntity entity)
    {
    }

    /// <summary>
    /// Called after the simulation entity's model changes. Use <see cref="OnCreated"/> for per-entity initialization.
    /// </summary>
    public virtual void OnModelChanged(TEntity entity, Model model)
    {
    }

    /// <summary>
    /// Called on individual entity destruction while its mod content instance is still available.
    /// Simulation teardown can discard live entities without calling this hook.
    /// </summary>
    public virtual void OnDestroyed(TEntity entity)
    {
    }

    internal ModEntityContent<TEntity> CloneForEntity() => (ModEntityContent<TEntity>) MemberwiseClone();

    internal void NotifyCreated(TEntity entity) => OnCreated(entity);
}
