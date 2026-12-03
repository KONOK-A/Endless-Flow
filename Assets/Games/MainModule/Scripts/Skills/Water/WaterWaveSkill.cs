using Games.MainModule.Scripts.Utility;

public class WaterWaveSkill : BattleSpell
{
    private protected override void Prepare(SpellCast cast)
    {
        var wave = cast.Load<WaterWave>().Position2D(cast.Origin);
        wave.SetScale(cast.Effects.Range);
        cast.StartWith(wave.StartEffects);
    }
}
