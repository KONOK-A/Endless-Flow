using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class SwordType3 : MagicObject
{
    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        Module.LoadController<AudioController>().PlaySound(AduioConst.剑阵);
        var castVersion = CastVersion;
        TimerManager.DelayInvoke(gameObject, () =>
        {
            if (!IsCastActive || !IsBattleActive || CastVersion != castVersion) return;
            Module.LoadView<SwordMight>(null, MagicSkillData, ProficiencyIndex).Position2D(this.Position2D())
                .SetClose(() =>
                {
                    if (IsCastActive && CastVersion == castVersion)
                        Close();
                }).DisableMove().SetScale(transform.localScale.x);
        }, 0.2f, ignoreTimeScale: false);
    }
}
