using Games.MainModule.Scripts.Utility;

public class CirrusSkill : BattleSpell
{
    private protected override void Prepare(SpellCast cast)
    {
        var cirrus = cast.Load<Cirrus>().Position2D(cast.Origin);
        cast.StartWith(cirrus.StartEffects);
    }
}
