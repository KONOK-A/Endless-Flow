using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class AnchorMagic : View
{
    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        Module.LoadController<SaveLoadController>().SaveMagicArchive();
        Time.timeScale = 0f;
        Module.LoadController<AudioController>().PlaySound(AduioConst.法阵);
        Module.LoadController<GameController>().IsContinue = true;
        TimerManager.DelayInvoke(gameObject, () =>
        {
            Module.LoadController<GameController>().SetGameState(GameState.GameEnd);
        }, 1.5f, ignoreTimeScale: true);
    }
}
