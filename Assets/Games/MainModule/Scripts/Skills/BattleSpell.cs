using System;
using System.Collections.Generic;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFABManager;
using XFGameFramework;
using XFGameFramework.SkillSystem;

public abstract class BattleSpell : SkillBase
{
    internal virtual bool NeedsTarget => false;
    internal virtual bool CanReach(Vector2 origin, EnemyBase target, MagicSkillData data, int rank) => true;
    internal virtual string Commit(MagicTower tower) => null;

    protected sealed override void OnRelease() => Prepare(((MagicTower)Releaser).PendingCast);

    private protected abstract void Prepare(SpellCast cast);
}

// Everything that can fail to load is prepared before the cast changes combat or inventory.
internal sealed class SpellCast
{
    private readonly List<View> _prepared = new();
    private readonly List<Action> _start = new();
    private readonly (ElementType Type, int Count)[] _costs;
    private readonly (ElementType Type, int Count)[] _gains;

    internal SpellCast(MagicTower tower, MagicSkillData data, int rank, EnemyBase target)
    {
        Tower = tower;
        Effects = new SpellEffectValues(data, rank);
        _costs = CopyElements(data.dissipativeElements);
        _gains = CopyElements(data.generateElements);
        Target = target;
    }

    internal MagicTower Tower { get; }
    internal SpellEffectValues Effects { get; }
    internal ReadOnlySpan<(ElementType Type, int Count)> Costs => _costs;
    internal ReadOnlySpan<(ElementType Type, int Count)> Gains => _gains;
    internal EnemyBase Target { get; }
    internal Vector2 Origin => Tower.Position2D();
    internal string Error { get; set; }

    internal T Load<T>(string assetName = null) where T : View
    {
        var view = SpellViewLoader.Load<T>(Tower.Module, assetName, Effects);
        _prepared.Add(view);
        return view;
    }

    internal void StartWith(Action start) => _start.Add(start);

    internal void Start()
    {
        var game = Tower.Module.LoadController<GameController>();
        foreach (var action in _start)
        {
            if (!game.IsBattleActive) break;
            try
            {
                action();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }
    }

    internal void Cancel()
    {
        foreach (var view in _prepared)
            if (view)
                view.Close();
    }

    private static (ElementType Type, int Count)[] CopyElements(List<Element> entries)
    {
        if (entries.Count == 0) return Array.Empty<(ElementType, int)>();
        var values = new (ElementType, int)[entries.Count];
        for (int i = 0; i < entries.Count; i++)
            values[i] = (entries[i].type, entries[i].count);
        return values;
    }
}

// Shared by all effects of one release. Child loads and periodic ticks never
// need to look up the equipped skill again.
internal sealed class SpellEffectValues
{
    internal int Id { get; }
    internal int Rank { get; }
    internal float Value1 { get; }
    internal float Value2 { get; }
    internal float Duration { get; }
    internal float Range { get; }
    internal int Count { get; }
    internal float BlastDamage { get; }

    internal SpellEffectValues(MagicSkillData data, int rank)
    {
        Id = data.id;
        Rank = rank;
        Value1 = Read(data.skillValue1, rank, 0f);
        Value2 = Read(data.skillValue2, rank, 0f);
        Duration = Read(data.durations, rank, 0f);
        Range = Read(data.range, rank, 1f);
        Count = Read(data.releaseCount, rank, 1);
        BlastDamage = Read(data.skillValue1, rank + ConfigConst.MaxMagicProficiency + 1, 0f);
    }

    internal static SpellEffectValues FromViewArgs(Module module, object[] args)
    {
        if (args.Length == 0) return null;
        if (args[0] is SpellEffectValues values) return values;
        if (args[0] is not MagicSkillData data) return null;

        // Preserve direct XF view loads that provide the asset and optional rank.
        int rank = args.Length > 1 && args[1] is int index
            ? index
            : module?.LoadController<MagicController>().GetCurMagicItem(data.id)?.proficiency ?? 0;
        return new SpellEffectValues(data, rank);
    }

    private static T Read<T>(List<T> values, int index, T fallback) =>
        values != null && (uint)index < (uint)values.Count ? values[index] : fallback;
}

internal sealed class SpellViewLoader
{
    private View _loading;

    internal static void Track(View view, object[] args)
    {
        // XF has registered the View and set loaded before invoking OnLoaded.
        if (args.Length > 1 && args[1] is SpellViewLoader request)
            request._loading = view;
    }

    internal static T Load<T>(Module module, string name, SpellEffectValues effects) where T : View
    {
        var request = new SpellViewLoader();
        name ??= typeof(T).Name;
        // The legacy XF overload casts to T after running the prefab's OnLoaded.
        var prefab = AssetBundleManager.LoadAsset<GameObject>(module.ProjectName, name);
        if (!prefab || prefab.GetComponent<View>() is not T)
            throw new InvalidOperationException($"法术预制体 {name} 缺少 {typeof(T).Name}。");
        try
        {
            var view = module.LoadView<T>(prefab, null, effects, request);
            if (view && view.isActiveAndEnabled)
                return view;

            if (view)
                view.Close();
            throw new InvalidOperationException($"无法加载法术对象 {name}。");
        }
        catch
        {
            if (request._loading)
                request._loading.Close();
            throw;
        }
    }

    internal static T TryLoad<T>(Module module, string name = null, SpellEffectValues effects = null) where T : View
    {
        try
        {
            return Load<T>(module, name, effects);
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"法术后续效果 {name ?? typeof(T).Name} 无法加载：{exception.Message}");
            return null;
        }
    }
}
