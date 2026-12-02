using System.Collections.Generic;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class TowerController : Controller
{
    private readonly Queue<int> _pendingSkillRewards = new();
    private DrawMagicPanel _skillRewardPanel;
    private Timer _showRewardTimer;
    private GameController Game => Module.LoadController<GameController>();
    internal bool HasSkillRewards => _skillRewardPanel != null || _pendingSkillRewards.Count > 0;

    private TowerModel GetTowerModel()
    {
        var model = Module.GetModel<TowerModel>();
        if (model != null) return model;
        model = new TowerModel()
        {
            Grade = 0,
            CurrentExp = 0,
            Hp = ConfigConst.TowerGradeMaxHp[0]
        };
        Module.AddModel(model);
        return model;
    }
    
    public int TowerGrade => GetTowerModel().Grade;
    public int CurrentExp => GetTowerModel().CurrentExp;
    public float Hp => GetTowerModel().Hp;

    public void InitTowerModel()
    {
        var model = GetTowerModel();
        model.Grade = 0;
        model.CurrentExp = 0;
        model.Hp = ConfigConst.TowerGradeMaxHp[0];
    }

    public bool AddTowerExp(int exp)
    {
        var towerModel = GetTowerModel();
        if (exp <= 0 || !Game.IsBattleActive) return false;
        if (towerModel.Grade >= ConfigConst.MaxTowerGrade)
        {
            return false;
        }
        var expGap = ConfigConst.TowerGradeExp[towerModel.Grade] - towerModel.CurrentExp;
        if (exp >= expGap)
        {
            towerModel.CurrentExp = exp - expGap;
            towerModel.Grade += 1;
            ElementType type = ConfigConst.EleTypeSort[(towerModel.Grade - 1) % 5];
            Module.LoadController<ElementController>().AddElement(type, 1);
            //等级升级血量回满
            towerModel.Hp = ConfigConst.TowerGradeMaxHp[towerModel.Grade];
            _pendingSkillRewards.Enqueue(towerModel.Grade);
            if (_skillRewardPanel == null)
            {
                Game.SetPaused(this, true);
                ScheduleSkillReward();
            }
            Module.LoadController<AudioController>().PlaySound(AduioConst.升级);
            EventManager.TriggerEvent(EventConst.TowerHpChange);
        }
        else
        {
            towerModel.CurrentExp += exp;
        }

        EventManager.TriggerEvent(EventConst.TowerExpChange);
        return true;
    }

    public void AddTowerHpByPercentage(float percentage)
    {
        var towerModel = GetTowerModel();
        AddTowerHp(ConfigConst.TowerGradeMaxHp[towerModel.Grade] * percentage);
    }

    private void ScheduleSkillReward()
    {
        // An immediate hit can level the tower before the cast grants its own proficiency.
        _showRewardTimer ??= TimerManager.DelayFrame(ShowNextSkillReward);
    }

    private void ShowNextSkillReward()
    {
        _showRewardTimer = null;
        if (!Game.CanClaimSkillReward)
            return;

        var magic = Module.LoadController<MagicController>();
        while (_pendingSkillRewards.TryPeek(out var grade) && magic.IsCanDraw())
        {
            var choices = magic.GetDrawMagics(grade);
            if (choices.Count == 0)
            {
                _pendingSkillRewards.Dequeue();
                continue;
            }

            if (_skillRewardPanel == null)
                _skillRewardPanel = Module.LoadPanel<DrawMagicPanel>();

            if (_skillRewardPanel == null)
                break;

            _skillRewardPanel.SetDrawMagics(choices, ChooseSkillReward);
            return;
        }

        ClearSkillRewards();
        Game.CompleteVictory();
    }

    private bool ChooseSkillReward(int skillId)
    {
        if (!Game.CanClaimSkillReward)
            return false;

        var magic = Module.LoadController<MagicController>();
        if (!magic.AddNewMagic(skillId) && !magic.AddMagicGrade(skillId))
        {
            ScheduleSkillReward();
            return false;
        }

        _pendingSkillRewards.Dequeue();
        // Let the click finish before reusing the card objects for the next reward.
        ScheduleSkillReward();
        return true;
    }

    internal void ClearSkillRewards()
    {
        _showRewardTimer?.Abort();
        _showRewardTimer = null;
        _pendingSkillRewards.Clear();
        var panel = _skillRewardPanel;
        _skillRewardPanel = null;
        if (panel != null)
            panel.Close();
        Game.SetPaused(this, false);
    }

    public void AddTowerHp(float hp)
    {
        if (!Game.IsBattleActive)
            return;

        var towerModel = GetTowerModel();
        towerModel.Hp = Mathf.Clamp(towerModel.Hp + hp, 0, ConfigConst.TowerGradeMaxHp[towerModel.Grade]);
        //通知血量变化
        EventManager.TriggerEvent(EventConst.TowerHpChange);
    }

    public void ReduceTowerHp(float hp)
    {
        if (!Game.IsBattleActive)
            return;

        var towerModel = GetTowerModel();
        towerModel.Hp -= hp;
        if (towerModel.Hp <= 0)
        {
            towerModel.Hp = 0;
            //调用游戏结束的流程
            Game.Defeat();
        }
        //通知血量变化
        EventManager.TriggerEvent(EventConst.TowerHpChange);
    }
}
