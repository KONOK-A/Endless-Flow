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
        return true;
    }

    private void ReleaseMagic(int id)
    {
        if (!Skills.TryGetValue(id, out var skill) || skill.SkillData is not MagicSkillData info)
            return;

        var elements = Module.LoadController<ElementController>();
        if (!elements.CheckMagicCanRelease(info.dissipativeElements) ||
            skill.Release() != ReleaseSkillStatus.Success)
            return;

        elements.ApplyMagicElements(info);
        Module.LoadController<AudioController>().PlaySound(AduioConst.施术);
        MagicController.AddMagicExp(id, ConfigConst.UseMagicExp);
        var game = Module.LoadController<GameController>();
        game.AddTransCount(info.dissipativeElements.Sum(element => element.count));
        game.AddReleaseMagicCount();
    }
}
