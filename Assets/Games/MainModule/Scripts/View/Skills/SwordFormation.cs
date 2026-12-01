using Games.MainModule.Scripts.Const;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class SwordFormation : View
{
    public SwordFormation SetExistTime(float time)
    {
        TimerManager.DelayInvoke(gameObject, Close, time, ignoreTimeScale: false);
        Module.LoadController<AudioController>().PlaySound(AduioConst.剑阵);
        return this;
    }
}
