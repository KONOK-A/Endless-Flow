using Games.MainModule.Scripts.Controller;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using XFGameFramework;

public class TeachPanel : Panel
{
    private Button _closeButton;
    protected override void OnEnable()
    {
        base.OnEnable();
        transform.SetAsLastSibling();
    }

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        Module.LoadController<GameController>().SetPaused(this, true);
        _closeButton = GetComponentInChildren<Button>();
        _closeButton.Select();
    }

    private void LateUpdate()
    {
        var events = EventSystem.current;
        if (!events) return;
        var selection = events.currentSelectedGameObject;
        if ((!selection || !selection.activeInHierarchy || !selection.transform.IsChildOf(transform)) &&
            IsTop() && !PanelManager.GetTopPanel(UIType.DontDestroyUI))
            _closeButton.Select();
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
