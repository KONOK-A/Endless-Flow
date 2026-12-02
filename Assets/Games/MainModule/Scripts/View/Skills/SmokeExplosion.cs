using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;

public class SmokeExplosion : Explosion
{
    private MagicSkillData _magicSkillData;
    private int _proficiencyIndex;

    public override void OnLoaded(params object[] param)
    {
        _magicSkillData = param.Length > 0 ? param[0] as MagicSkillData : null;
        _proficiencyIndex = param.Length > 1 && param[1] is int index ? index : 0;
        base.OnLoaded(param);
    }

    protected override void OnAnimationFinished()
    {
        if (_magicSkillData == null || Module?.LoadController<GameController>().IsBattleActive != true) return;

        var smoke = Module.LoadView<Smoke>(null, _magicSkillData, _proficiencyIndex);
        smoke.DisableMove().Position2D(this.Position2D()).SetScale(_magicSkillData.range[_proficiencyIndex]);
        smoke.StartEffects();
    }
}
