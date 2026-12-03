

using System.Collections;
using System.Collections.Generic;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;

public class FlyingSwordSkill : BattleSpell
{
    private const float LaunchInterval = 0.2f;
    private const float BladeSpeed = 5f;

    private protected override void Prepare(SpellCast cast)
    {
        var formation = cast.Load<SwordFormation>().Position2D(cast.Origin);
        var first = cast.Load<FlyingSword>();
        var targets = new HashSet<(EnemyBase, int)>();
        var effect = cast.Effects;
        PrepareBlade(first, cast.Origin, effect.Range, effect.Duration, targets);
        cast.StartWith(() =>
        {
            formation.SetExistTime((effect.Count - 1) * LaunchInterval + 0.38f);
            first.SetExistTime(effect.Duration);
            cast.Tower.StartCoroutine(ReleaseCoroutine(cast.Tower, effect, targets));
        });
    }

    private static IEnumerator ReleaseCoroutine(MagicTower tower, SpellEffectValues effect, HashSet<(EnemyBase, int)> assigned)
    {
        var game = tower.Module.LoadController<GameController>();
        var started = Time.timeAsDouble;
        for (var i = 1; i < effect.Count; i++)
        {
            double next = started + i * (double)LaunchInterval;
            while (Time.timeAsDouble + 0.000001 < next)
                yield return null;
            if (!game.IsBattleActive) yield break;
            var sword = SpellViewLoader.TryLoad<FlyingSword>(tower.Module, effects: effect);
            if (sword)
            {
                PrepareBlade(sword, tower.Position2D(), effect.Range, effect.Duration, assigned);
                sword.SetExistTime(effect.Duration);
            }
        }
    }

    private static void PrepareBlade(FlyingSword sword, Vector2 origin, float scale, float life,
        HashSet<(EnemyBase, int)> assigned)
    {
        var target = EnemyGenerator.GetClosestEnemy(origin);
        float reach = BladeSpeed * life;
        float nearest = target ? Vector2.Distance(origin, target.Position2D()) : float.PositiveInfinity;
        if (nearest <= reach)
        {
            // Prefer nearby unassigned enemies, but don't trade away the closest threat
            // for a much longer route just to make all assignments distinct.
            float best = Mathf.Pow(Mathf.Min(reach, nearest * 1.75f + 0.5f), 2f);
            foreach (var candidate in EnemyGenerator.AllEnemiesOnScene)
            {
                if (!candidate || !candidate.IsAlive || assigned.Contains((candidate, candidate.SpawnVersion)))
                    continue;
                float distance = (candidate.Position2D() - origin).sqrMagnitude;
                if (distance > best) continue;
                best = distance;
                target = candidate;
            }
            assigned.Add((target, target.SpawnVersion));
        }
        else
        {
            target = null;
        }

        var direction = target ? target.Position2D() - origin : Random.insideUnitCircle;
        sword.Position2D(origin).SetTarget(target).SetMove(direction, BladeSpeed).SetScale(scale);
    }
}
