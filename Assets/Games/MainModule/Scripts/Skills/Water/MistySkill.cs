

using Games.MainModule.Scripts.Utility;

public class MistySkill : BattleSpell
{
    internal override bool NeedsTarget => true;

    private protected override void Prepare(SpellCast cast)
    {
        var mist = cast.Load<Misty>().Position2D(cast.Target.Position2D());
        mist.SetScale(cast.Effects.Range);
        cast.StartWith(mist.StartEffects);
    }
}
