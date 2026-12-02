using Games.MainModule.Scripts.Controller;
using UnityEngine;
using UnityEngine.SceneManagement;
using XFGameFramework;

public class TeachPanel : Panel
{
    protected override void OnEnable()
    {
        base.OnEnable();
        transform.SetAsLastSibling();
    }

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        Module.LoadController<GameController>().SetPaused(this, true);
    }

    protected override void OnDisable()
    {
        transform.SetAsFirstSibling();
        var scene = SceneManager.GetActiveScene();
        var game = Module?.LoadController<GameController>();
        TimerManager.DelayInvoke(() =>
        {
            if (scene == SceneManager.GetActiveScene() && (this == null || !isActiveAndEnabled))
                game?.SetPaused(this, false);
        }, 0.2f, ignoreTimeScale: true);
        base.OnDisable();
    }
}
