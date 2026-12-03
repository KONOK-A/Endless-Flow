using Games.MainModule.Scripts.Utility;

public class RiverSkill : BattleSpell
{
    private protected override void Prepare(SpellCast cast)
    {
        var river = cast.Load<River>().Position2D(cast.Origin);
        cast.StartWith(() =>
        {
            river.StartEffects();
            cast.Tower.Module.LoadController<TowerController>().AddTowerHpByPercentage(cast.Effects.Value2);
        });
    }
}
