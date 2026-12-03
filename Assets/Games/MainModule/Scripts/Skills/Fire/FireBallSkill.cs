
using Games.MainModule.Scripts.Utility;

public class FireBallSkill : BattleSpell
{
    internal override bool NeedsTarget => true;

    private protected override void Prepare(SpellCast cast)
    {
        var fireBall = cast.Load<FireBall>();
        fireBall.Position2D(cast.Origin).SetTarget(cast.Target)
            .SetScale(cast.Effects.Range).SetMove(cast.Tower.DirectionTo(cast.Target), 5f);
        cast.StartWith(() => fireBall.SetExistTime(5f));
    }
}
