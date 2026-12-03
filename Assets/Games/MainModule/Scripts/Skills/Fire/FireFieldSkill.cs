using Games.MainModule.Scripts.Utility;

public class FireFieldSkill : BattleSpell
{
    internal const string WideField = "FireFieldBig";

    private protected override void Prepare(SpellCast cast)
    {
        var field = cast.Load<FireField>(cast.Effects.Rank >= 3 ? WideField : nameof(FireField)).Position2D(cast.Origin);
        cast.StartWith(field.StartEffects);
    }
}
