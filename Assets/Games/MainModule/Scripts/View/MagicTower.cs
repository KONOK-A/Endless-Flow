using System;
using System.Collections.Generic;
using System.Linq;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.SkillSystem;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class MagicTower : View,IEquippableSkill
{
    public Dictionary<int, SkillBase> Skills { get; private set; }
    private MagicController MagicController => Module.LoadController<MagicController>();
    public static Vector2 GlobalPos { get; private set; } = Vector2.zero;

    private void Awake()
    {
        RegisterEvent<int>(EventConst.ReleaseMagic, ReleaseMagic);
        RegisterEvent<int>(EventConst.AddNewMagic, AddNewMagic);
    }

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        Skills = new Dictionary<int, SkillBase>();
        var magics = FindObjectsByType<MagicObject>(FindObjectsSortMode.None);
        foreach (var magic in magics)
        {
            magic.Close();
        }
    }

    private void Update()
    {
        GlobalPos = this.Position2D();
    }
    

    public void InitMagic(List<int> ids)
    {
        
        //添加初始的几种魔法
        MagicController.InitMagicDict();
        SkillManager.RemoveSkills(this);


        foreach (var id in ids)
        {
            SkillManager.AddSkills(this, id);
            MagicController.AddMagicToDict(id);
        }
        
        EventManager.TriggerEvent(EventConst.MagicListChange);
    }

    private void AddNewMagic(int id)
    {
        SkillManager.AddSkills(this, id);
        EventManager.TriggerEvent(EventConst.MagicListChange);
    }
    
    

    public bool IsCanRelease()
    {
        return Module?.LoadController<GameController>().CanOperateBattle == true;
    }

    private void ReleaseMagic(int id)
    {
        TryCastMagic(id);
    }

    internal string TryCastMagic(int id)
    {
        if (!IsCanRelease())
            return "当前不能施法。";
        if (!Skills.TryGetValue(id, out var skill) || skill.SkillData is not MagicSkillData info)
            return "请先选择法术。";

        if (skill.ReleaseSkillStatus != ReleaseSkillStatus.Success)
            return "法术尚未就绪。";
        var elements = Module.LoadController<ElementController>();
        if (!elements.CheckMagicCanRelease(info.dissipativeElements))
            return "元素不足，无法施法。";
        if (skill is FireBallSkill or SilverSwordSkill or MistySkill or RollStoneSkill or SwordType3Skill or FireCloudSkill &&
            !EnemyGenerator.HasLivingEnemy())
            return "没有可攻击的目标。";

        // Reject an unwritable anchor before XF starts the skill or any costs are applied.
        if (skill is AnchorMagicSkill && !Module.LoadController<SaveLoadController>().TrySaveMagicArchive())
            return "存档失败。原有存档已保留，请重试。";
        if (skill.Release() != ReleaseSkillStatus.Success)
            return "法术尚未就绪。";

        elements.ApplyMagicElements(info);
        Module.LoadController<AudioController>().PlaySound(AduioConst.施术);
        MagicController.AddMagicExp(id, ConfigConst.UseMagicExp);
        var game = Module.LoadController<GameController>();
        game.AddTransCount(info.dissipativeElements.Sum(element => element.count));
        game.AddReleaseMagicCount();
        return null;
    }
}
