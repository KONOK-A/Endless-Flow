using Games.MainModule.Scripts.Utility;
using UnityEngine;

public class RollStoneSkill : BattleSpell
{
    private const float RollSpeed = 4f;
    private const float ExplosionRadius = 2.1f;
    internal override bool NeedsTarget => true;

    internal override bool CanReach(Vector2 origin, EnemyBase target, MagicSkillData data, int rank)
    {
        var reach = RollSpeed * data.durations[rank] + ExplosionRadius * data.range[rank];
        var collider = target.GetComponent<Collider2D>();
        var near = collider ? collider.ClosestPoint(origin) : (Vector2)target.transform.position;
        return (near - origin).sqrMagnitude <= reach * reach;
    }

    private protected override void Prepare(SpellCast cast)
    {
        var stone = cast.Load<RollStone>().Position2D(cast.Origin);
        stone.SetMove(cast.Tower.DirectionTo(cast.Target), RollSpeed).SetScale(cast.Effects.Range);
        cast.StartWith(stone.StartEffects);
    }
}
