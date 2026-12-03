

using Games.MainModule.Scripts.Utility;

public class SilverSwordSkill : BattleSpell
{
    internal override bool NeedsTarget => true;

    private protected override void Prepare(SpellCast cast)
    {
        var silverSword = cast.Load<SilverSword>();
        silverSword.Position2D(cast.Origin).SetScale(cast.Effects.Range)
            .SetMove(cast.Tower.DirectionTo(cast.Target), 5f);
        cast.StartWith(() => silverSword.SetExistTime(5f));
    }
}
