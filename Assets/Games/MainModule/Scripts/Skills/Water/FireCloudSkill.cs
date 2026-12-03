using Games.MainModule.Scripts.Utility;

public class FireCloudSkill : BattleSpell
{
    internal override bool NeedsTarget => true;

    private protected override void Prepare(SpellCast cast)
    {
        var cloud = cast.Load<FireCloud>().Position2D(cast.Origin);
        cloud.SetTarget(cast.Target).SetMove(cast.Tower.DirectionTo(cast.Target), 1f)
            .SetScale(cast.Effects.Range);
        cast.StartWith(cloud.StartEffects);
    }
}
