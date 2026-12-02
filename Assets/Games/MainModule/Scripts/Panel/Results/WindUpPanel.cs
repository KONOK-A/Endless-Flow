using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XFGameFramework;

public class WindUpPanel : Panel
{
    
    public Text releaseCountText;
    public Text killCountText;
    public Text transCountText;
    public Text scoreText;
    public MagicPanel magicPanel;
    [SerializeField] private Button menuButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Scrollbar skillScrollbar;

    private Text _resultStatus;
    private Button _retrySaveButton;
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
        scoreText.text = (GameController.ReleaseMagicCount + GameController.KillEnemyCount + GameController.TransCount).ToString();
        RefreshResult();
        var skillIds = Module.LoadController<MagicController>().GetCurrentMagics();
        skillIds.Sort();
        //清除
        magicPanel.ClearMagicItemUI();
        //添加
        magicPanel.AddMagicItemUI(skillIds);
        GetComponent<Canvas>().sortingOrder = 1000;
    }

    private void RefreshResult()
    {
        if (_resultStatus == null)
        {
            _resultStatus = new GameObject("ResultStatus", typeof(RectTransform)).AddComponent<Text>();
            _resultStatus.transform.SetParent(scoreText.transform.parent, false);
            _resultStatus.rectTransform.anchoredPosition = new Vector2(0f, -62f);
            _resultStatus.rectTransform.sizeDelta = new Vector2(520f, 52f);
            _resultStatus.font = scoreText.font;
            _resultStatus.fontSize = 27;
            _resultStatus.alignment = TextAnchor.MiddleCenter;
            _resultStatus.color = Color.white;
            _retrySaveButton = _resultStatus.gameObject.AddComponent<Button>();
            _retrySaveButton.targetGraphic = _resultStatus;
            _retrySaveButton.onClick.AddListener(RetrySave);
        }

        var game = GameController;
        _resultStatus.text = game.EndReason switch
        {
            BattleEndReason.Victory when game.ResultSaveFailed => "胜利 · 存档失败，点击重试",
            BattleEndReason.Victory => "胜利 · 法术已保存",
            BattleEndReason.Defeat => "法塔失守 · 本局未保存",
            BattleEndReason.Anchor => "锚点结束 · 法术已保存",
            _ => "结算"
        };
        _resultStatus.raycastTarget = game.ResultSaveFailed;
        _retrySaveButton.enabled = game.ResultSaveFailed;
        var retry = game.ResultSaveFailed ? _retrySaveButton : null;
        menuButton.navigation = ResultNavigation(null, retry ? retry : restartButton);
        restartButton.navigation = ResultNavigation(retry ? retry : menuButton, null);
        _retrySaveButton.navigation = ResultNavigation(menuButton, restartButton);
        (retry ? retry : menuButton).Select();
    }

    private Navigation ResultNavigation(Button left, Button right)
    {
        return new Navigation
        {
            mode = Navigation.Mode.Explicit,
            selectOnLeft = left,
            selectOnRight = right,
            selectOnUp = skillScrollbar
        };
    }

    private void LateUpdate()
    {
        var events = EventSystem.current;
        if (!events) return;
        var selected = events.currentSelectedGameObject;
        if (selected && selected.activeInHierarchy && selected.transform.IsChildOf(transform))
            return;
        if (IsTop() && !PanelManager.GetTopPanel(UIType.DontDestroyUI))
            (_retrySaveButton.enabled ? _retrySaveButton : menuButton).Select();
    }

    private void RetrySave()
    {
        GameController.RetryResultSave();
        RefreshResult();
    }

    public void OnBtnBackMenuClick()
    {
        Close();
        Module.LoadController<GameController>().SetGameState(GameState.Start);
    }

    public void OnBtnRestartClick()
    {
        GameController.IsContinue = Module.LoadController<SaveLoadController>().LoadCurrentArchive() != null;
        Close();
        Module.LoadController<GameController>().SetGameState(GameState.Game);
    }
}
