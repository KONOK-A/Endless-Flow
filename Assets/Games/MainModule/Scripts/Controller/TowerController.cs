using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class TowerController : Controller
{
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
        if(exp <= 0) return false;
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
            ShowSkillReward();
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

    private void ShowSkillReward()
    {
        var magic = Module.LoadController<MagicController>();
        if (!magic.IsCanDraw())
            return;

        var choices = magic.GetDrawMagics();
        if (choices.Count > 0)
            Module.LoadPanel<DrawMagicPanel>().SetDrawMagics(choices);
    }

    public void AddTowerHp(float hp)
    {
        Debug.Log("Add HP to Tower " + hp);
        var towerModel = GetTowerModel();
        towerModel.Hp = Mathf.Clamp(towerModel.Hp + hp, 0, ConfigConst.TowerGradeMaxHp[towerModel.Grade]);
        //通知血量变化
        EventManager.TriggerEvent(EventConst.TowerHpChange);
    }

    public void ReduceTowerHp(float hp)
    {
        var towerModel = GetTowerModel();
        towerModel.Hp -= hp;
        if (towerModel.Hp <= 0)
        {
            towerModel.Hp = 0;
            //调用游戏结束的流程
            Module.LoadController<GameController>().SetGameState(GameState.GameEnd);
        }
        //通知血量变化
        EventManager.TriggerEvent(EventConst.TowerHpChange);
    }
}
