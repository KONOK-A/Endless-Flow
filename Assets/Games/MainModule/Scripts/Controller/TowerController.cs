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
            Module.LoadController<AudioController>().PlaySpellSound(AduioConst.升级);
            Publish(EventConst.TowerHpChange);
        }
        else
        {
            towerModel.CurrentExp += exp;
        }

        Publish(EventConst.TowerExpChange);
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
        var before = towerModel.Hp;
        towerModel.Hp = Mathf.Clamp(towerModel.Hp + hp, 0, ConfigConst.TowerGradeMaxHp[towerModel.Grade]);
        if (towerModel.Hp <= before) return;
        var tower = Module.GetView<MagicTower>();
        if (tower) tower.ShowHealing();
        Module.LoadController<AudioController>().PlaySpellSound(AduioConst.回生, 0.20f, 0.60f);
        //通知血量变化
        Publish(EventConst.TowerHpChange);
    }

    public void ReduceTowerHp(float hp)
    {
        if (!Game.IsBattleActive)
            return;

        var towerModel = Model;
        if (hp > 0f && towerModel.Hp > 0f)
        {
            var tower = Module.GetView<MagicTower>();
            if (tower) tower.ShowDamage();
            Module.LoadController<AudioController>().PlaySpellSound(AduioConst.建筑受伤, 0.14f);
        }
        towerModel.Hp -= hp;
        if (towerModel.Hp <= 0)
        {
            towerModel.Hp = 0;
            //调用游戏结束的流程
            Game.Defeat();
        }
        //通知血量变化
        Publish(EventConst.TowerHpChange);
    }

    private static void Publish(string eventName)
    {
        try
        {
            EventManager.TriggerEvent(eventName);
        }
        catch (System.Exception exception)
        {
            Debug.LogException(exception);
        }
    }
}
