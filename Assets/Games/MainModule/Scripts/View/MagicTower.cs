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
    

    internal void InitializeSpells(MagicArchive archive)
    {
        SkillManager.RemoveSkills(this);
        MagicController.InitializeProgress(archive);
        foreach (var id in MagicController.GetCurrentMagics())
            EquipSpell(id);
        EventManager.TriggerEvent(EventConst.MagicListChange);
    }

    internal void EquipSpell(int id)
    {
        // XF inserts the skill before resetting it. A missing list would throw on
        // both reset and removal, preventing an incomplete round from being closed.
        if (MagicController.GetMagicInfo(id)?.canbe_released_at_the_same_time == null)
            throw new InvalidOperationException($"法术 {id} 的并行施法配置缺失。");
        SkillManager.AddSkills(this, id);
    }
    
    

    public bool IsCanRelease()
    {
        return Module?.LoadController<GameController>().CanOperateBattle == true;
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

        if (skill.Release() != ReleaseSkillStatus.Success)
            return "法术尚未就绪。";
        if (skill is AnchorMagicSkill anchor && anchor.ReleaseError != null)
            return anchor.ReleaseError;

        elements.ApplyMagicElements(info);
        Module.LoadController<AudioController>().PlaySound(AduioConst.施术);
        MagicController.AddMagicExp(id, ConfigConst.UseMagicExp);
        var game = Module.LoadController<GameController>();
        game.AddTransCount(info.dissipativeElements.Sum(element => element.count));
        game.AddReleaseMagicCount();
        return null;
    }
}
