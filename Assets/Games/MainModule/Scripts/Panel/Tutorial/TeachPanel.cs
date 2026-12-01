using UnityEngine;
using UnityEngine.SceneManagement;
using XFGameFramework;

public class TeachPanel : Panel
{
    protected override void OnEnable()
    {
        base.OnEnable();
        transform.SetAsLastSibling();
        Time.timeScale = 0;
    }

    protected override void OnDisable()
    {
        transform.SetAsFirstSibling();
        var scene = SceneManager.GetActiveScene();
        TimerManager.DelayInvoke(() =>
        {
            if (scene == SceneManager.GetActiveScene() && (this == null || !isActiveAndEnabled))
                Time.timeScale = 1;
        }, 0.2f, ignoreTimeScale: true);
        base.OnDisable();
    }
}
