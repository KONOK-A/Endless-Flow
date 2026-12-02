using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class TowerController : Controller
{
    private TowerModel Model => Module.GetModel<TowerModel>();
    private GameController Game => Module.LoadController<GameController>();

    public int TowerGrade => Model.Grade;
    public int CurrentExp => Model.CurrentExp;
    public float Hp => Model.Hp;

    public void InitTowerModel()
    {
        var model = Model;
        model.Grade = 0;
        model.CurrentExp = 0;
        model.Hp = ConfigConst.TowerGradeMaxHp[0];
    }

    public bool AddTowerExp(int exp)
    {
        var towerModel = Model;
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
            Module.LoadController<SkillRewardController>().Enqueue(towerModel.Grade);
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
        var towerModel = Model;
        AddTowerHp(ConfigConst.TowerGradeMaxHp[towerModel.Grade] * percentage);
    }

    public void AddTowerHp(float hp)
    {
        if (!Game.IsBattleActive)
            return;

        var towerModel = Model;
        towerModel.Hp = Mathf.Clamp(towerModel.Hp + hp, 0, ConfigConst.TowerGradeMaxHp[towerModel.Grade]);
        //通知血量变化
        EventManager.TriggerEvent(EventConst.TowerHpChange);
    }

    public void ReduceTowerHp(float hp)
    {
        if (!Game.IsBattleActive)
            return;

        var towerModel = Model;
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
