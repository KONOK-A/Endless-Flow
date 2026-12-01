using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class SwordType3 : MagicObject
{
    protected override int MagicID => 1014;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        Module.LoadController<AudioController>().PlaySound(AduioConst.剑阵);
        //延迟0.35s后生成剑气
        TimerManager.DelayInvoke(gameObject, () =>
        {
            Module.LoadView<SwordMight>(null, MagicSkillData).Position2D(this.Position2D())
                .SetClose(Close).DisableMove().SetScale(transform.localScale.x);
        }, 0.2f, ignoreTimeScale: false);
    }
}
