using Games.MainModule.Scripts.Utility;

public class CobWallSkill : BattleSpell
{
    private protected override void Prepare(SpellCast cast)
    {
        var wall = cast.Load<CobWall>().Position2D(cast.Origin);
        cast.StartWith(wall.StartEffects);
    }
}
