using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class AnchorMagic : View
{
    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        var game = Module.LoadController<GameController>();
        if (!game.TryBeginAnchorEnd())
        {
            Close();
            return;
        }
        Module.LoadController<AudioController>().PlaySound(AduioConst.法阵);
        TimerManager.DelayInvoke(gameObject, game.CompleteAnchorEnd, 1.5f, ignoreTimeScale: true);
    }
}
