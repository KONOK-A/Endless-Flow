using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using UnityEngine.UI;
using XFGameFramework;

public class WindUpPanel : Panel
{
    
    public Text releaseCountText;
    public Text killCountText;
    public Text transCountText;
    public Text scoreText;
    public MagicPanel magicPanel;

    private GameController GameController => Module.LoadController<GameController>();

    protected override void OnEnable()
    {
        base.OnEnable();
        transform.SetAsLastSibling();
    }

    protected override void OnDisable()
    {
        transform.SetAsFirstSibling();
        base.OnDisable();
    }

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        magicPanel.Module = Module;
        magicPanel.gameObject.SetActive(true);
        magicPanel.SetMonitor(false);
        releaseCountText.text = GameController.ReleaseMagicCount.ToString();
        killCountText.text = GameController.KillEnemyCount.ToString();
        transCountText.text = GameController.TransCount.ToString();
        scoreText.text = (GameController.ReleaseMagicCount + GameController.KillEnemyCount + GameController.TransCount)
            .ToString();
        var skillIds = Module.LoadController<MagicController>().GetCurrentMagics();
        skillIds.Sort();
        //清除
        magicPanel.ClearMagicItemUI();
        //添加
        magicPanel.AddMagicItemUI(skillIds);
        GetComponent<Canvas>().sortingOrder = 1000;
    }

    public void OnBtnBackMenuClick()
    {
        Close();
        Module.LoadController<GameController>().SetGameState(GameState.Start);
    }

    public void OnBtnRestartClick()
    {
        Close();
        Module.LoadController<GameController>().SetGameState(GameState.Game);
    }
}
