using Games.MainModule.Scripts.Controller;
using Games.MainModule.UI.PausePanel;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XFGameFramework;

public class GamePanel : Panel
{
    public MagicPanel magicPanel;
    public MagicCircle magicCircle;
    public ElementStore elementStore;
    public Image lvValue;
    public Text lvText;
    public Image hpValue;
    [SerializeField] private Button pauseButton;

    private MagicController MagicController => Module?.LoadController<MagicController>();
    private TowerController TowerController => Module?.LoadController<TowerController>();

    protected override void Awake()
    {
        base.Awake();
        RegisterEvent(EventConst.MagicListChange, UpdateMagicList);
        RegisterEvent(EventConst.TowerExpChange, OnTowerExpChange);
        RegisterEvent(EventConst.TowerHpChange, OnTowerHpChange);
    }

    private void OnTowerHpChange()
    {
        var tower = Module.LoadController<TowerController>();
        hpValue.fillAmount = (float)tower.Hp / ConfigConst.TowerGradeMaxHp[tower.TowerGrade];
    }

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        magicPanel.Module = Module;
        magicCircle.Module = Module;
        magicCircle.ResetSelection();
        elementStore.Module = Module;
        magicPanel.gameObject.SetActive(true);
        magicCircle.gameObject.SetActive(true);
        elementStore.gameObject.SetActive(true);
        magicPanel.SetMonitor(true);
        UpdateMagicList();
        elementStore.UpdateView();
        OnTowerExpChange();
        OnTowerHpChange();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (magicPanel.Module == null || Module == null)
            return;

        UpdateMagicList();
        OnTowerExpChange();
        OnTowerHpChange();
    }

    public void Pause()
    {
        if (Module.LoadController<GameController>().CanOperateBattle)
            PausePanel.TryOpen(Module);
    }

    private void LateUpdate()
    {
        var events = EventSystem.current;
        if (!events) return;
        if (Input.GetKeyDown(KeyCode.Escape) && IsTop())
        {
            Pause();
            return;
        }
        var selected = events.currentSelectedGameObject;
        if ((!selected || !selected.activeInHierarchy ||
             (selected == magicCircle.releaseButton.gameObject && !magicCircle.releaseButton.IsInteractable()) ||
             (selected == elementStore.gyButton.gameObject && !elementStore.gyButton.IsInteractable())) &&
            Module.LoadController<GameController>().CanOperateBattle && IsTop())
        {
            if (magicCircle.releaseButton.IsInteractable())
                magicCircle.releaseButton.Select();
            else
                magicPanel.FocusFirstCard();
        }
    }

    private void OnTowerExpChange()
    {
        var tower = Module.LoadController<TowerController>();
        if (tower.TowerGrade < 15)
        {
            lvValue.fillAmount = (float)tower.CurrentExp / ConfigConst.TowerGradeExp[tower.TowerGrade];
        }
        else
        {
            lvValue.fillAmount = 1;
        }
        lvText.text = $"当前等级：LV.{tower.TowerGrade}";
    }
    
    public void UpdateMagicList()
    {
        if (MagicController == null || magicPanel.Module == null)
            return;
        var skillIds = MagicController.GetCurrentMagics();
        //清除
        magicPanel.ClearMagicItemUI();
        //添加
        magicPanel.AddMagicItemUI(skillIds);
        if (pauseButton)
            magicPanel.LinkCardNavigation(magicCircle.releaseButton, pauseButton, elementStore.gyButton);
        magicPanel.ShowSelection(magicCircle.SelectedSkillId);
    }
}
