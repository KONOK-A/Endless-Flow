

using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;

public class PoisonFlowerSkill : BattleSpell
{
    private protected override void Prepare(SpellCast cast)
    {
        var positions = RandomPosGenerater.GetRandomPositionsInCircle(6, cast.Origin, cast.Effects.Count);
        foreach (var position in positions)
        {
            var flower = cast.Load<PoisonFlower>().Position2D(position);
            flower.SetScale(cast.Effects.Range);
            cast.StartWith(flower.StartEffects);
        }
        cast.StartWith(() => cast.Tower.Module.LoadController<AudioController>().PlaySpellSound(AduioConst.毒花放));
    }
}
