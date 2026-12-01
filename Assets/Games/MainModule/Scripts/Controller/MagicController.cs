


using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.SkillSystem;

public class MagicController : Controller
{
    private TowerController TowerController => Module.LoadController<TowerController>();
    private MagicModel MagicModel => GetMagicModel();
    private MagicModel GetMagicModel()
    {
        var model = Module.GetModel<MagicModel>();
        if (model != null) return model;
        model = new MagicModel();
        Module.AddModel(model);
        return model;
    }

    public void InitMagicModel()
    {
        MagicModel.CurrentMagicDict.Clear();
        MagicModel.MagicConfig = null;
    }

    public void SetCurMagicItems(List<MagicItem> items)
    {
        MagicModel.CurrentMagicDict.Clear();
        foreach (var item in items.OrderBy(i => i.magicID))
        {
            MagicModel.CurrentMagicDict.Add(item.magicID, item);
        }
        EventManager.TriggerEvent(EventConst.MagicListChange);
    }

    public List<int> GetCurrentMagics()
    {
        return MagicModel.CurrentMagicDict.Keys.ToList();
    }

    public void InitMagicDict()
    {
        var magicModel = Module.GetModel<MagicModel>();
        magicModel.CurrentMagicDict.Clear();
    }

    public bool IsCanDraw()
    {
        if (MagicModel.CurrentMagicDict.Count < ConfigConst.MaxMagicCount) return true;
        foreach (var item in MagicModel.CurrentMagicDict.Values)
        {
            if (item.proficiency < ConfigConst.MaxMagicProficiency)
            {
                return true;
            }
        }
        return false;
    }

    public List<int> GetDrawMagics()
    {
        List<int> drawMagics = new List<int>();
        int count = 3;
        if (TowerController.TowerGrade <= 5)
        {
            foreach (var skill in MagicModel.MagicConfig.skills)
            {
                if (skill.id == 1000) continue;
                if (!IsExistMagic(skill.id))
                {
                    drawMagics.Add(skill.id);
                    count -= 1;
                    if (count == 0)
                    {
                        break;
                    }
                }
            }
            if (count > 0)
            {
                foreach (var magicItem in MagicModel.CurrentMagicDict.Values)
                {
                    if (magicItem.magicID == 1000) continue;
                    if (magicItem.proficiency < ConfigConst.MaxMagicProficiency)
                    {
                        drawMagics.Add(magicItem.magicID);
                        count -= 1;
                        if (count == 0)
                        {
                            break;
                        }
                    }
                }
            }
        }
        else if (TowerController.TowerGrade <= 10)
        {
            //先获取已有熟练度未满的
            foreach (var magicItem in MagicModel.CurrentMagicDict.Values)
            {
                if (magicItem.magicID == 1000) continue;
                if (magicItem.proficiency < ConfigConst.MaxMagicProficiency)
                {
                    drawMagics.Add(magicItem.magicID);
                    count -= 1;
                    if (count == 0)
                    {
                        break;
                    }
                }
            }
            //再获取没有的魔法
            if (count > 0)
            {
                
                foreach (var skill in MagicModel.MagicConfig.skills)
                {
                    if (skill.id == 1000) continue;
                    if (!IsExistMagic(skill.id))
                    {
                        drawMagics.Add(skill.id);
                        count -= 1;
                        if (count == 0)
                        {
                            break;
                        }
                    }
                }
            }
        }
        else if(TowerController.TowerGrade <= 15)
        {
            //完全随机获取
            var canSelectMagics = MagicModel.MagicConfig.skills.Where(skill =>
                    skill.id != 1000 &&
                    (!IsExistMagic(skill.id) || (IsExistMagic(skill.id) &&
                                                GetCurMagicItem(skill.id).proficiency <
                                                ConfigConst.MaxMagicProficiency)))
                .Select(skillData => skillData.id).ToList();
            var needCount = Mathf.Min(count, canSelectMagics.Count);
            for (var i = 0; i < needCount; i++)
            {
                var index = Random.Range(0, canSelectMagics.Count);
                drawMagics.Add(canSelectMagics[index]);
                canSelectMagics.RemoveAt(index);
            }
        }

        return drawMagics;
    }

    public bool AddNewMagic(int magicID)
    {
        var magicModel = Module.GetModel<MagicModel>();
        if(magicModel.CurrentMagicDict.ContainsKey(magicID)) return false;
        AddMagicToDict(magicID);
        //触发事件
        EventManager.TriggerEvent(EventConst.AddNewMagic, magicID);
        return true;
    }

    public void AddMagicToDict(int magicID)
    {
        
        var magicModel = GetMagicModel();
        if (!magicModel.CurrentMagicDict.ContainsKey(magicID))
        {
            magicModel.CurrentMagicDict.Add(magicID,new MagicItem()
            {
                magicID = magicID,
                proficiency = 0,
                currentExp = 0
            });
        }
    }

    public bool IsExistMagic(int magicID)
    {
        var magicModel = GetMagicModel();
        return magicModel.CurrentMagicDict.ContainsKey(magicID);
    }

    public MagicItem GetCurMagicItem(int magicID)
    {
        var magicModel = GetMagicModel();
        return magicModel.CurrentMagicDict.GetValueOrDefault(magicID);
    }

    public List<MagicItem> GetCurMagicItems()
    {
        var magicModel = GetMagicModel();
        return magicModel.CurrentMagicDict.Values.ToList();
    }

    public bool AddMagicExp(int magicID, int exp)
    {
        if (magicID == 1000) return false;
        var magicModel = GetMagicModel();
        if(!magicModel.CurrentMagicDict.TryGetValue(magicID, out var magicItem)) return false;
        if(magicItem == null) return false;
        if (magicItem.proficiency >= ConfigConst.MaxMagicProficiency)
        {
            return false;
        }
        var expGap = ConfigConst.MagicProficiencyExp[magicItem.proficiency] - magicItem.currentExp;
        if (exp >= expGap)
        {
            magicItem.currentExp = exp - expGap;
            magicItem.proficiency += 1;
            if (magicItem.proficiency == ConfigConst.MaxMagicProficiency)
            {
                magicItem.currentExp = ConfigConst.MagicProficiencyExp[magicItem.proficiency - 1];
            }
        }
        else
        {
            magicItem.currentExp += exp;
        }
        EventManager.TriggerEvent(EventConst.AddMagicExp, magicID);
        return true;
    }

    public void AddMagicGrade(int magicID)
    {
        if(magicID == 1000) return;
        var magicModel = GetMagicModel();
        if(!magicModel.CurrentMagicDict.TryGetValue(magicID, out var magicItem)) return;
        if(magicItem == null) return;
        if (magicItem.proficiency >= ConfigConst.MaxMagicProficiency)
        {
            return;
        }
        magicItem.proficiency += 1;
        if (magicItem.proficiency == ConfigConst.MaxMagicProficiency)
        {
            magicItem.currentExp = ConfigConst.MagicProficiencyExp[magicItem.proficiency - 1];
        }

        EventManager.TriggerEvent(EventConst.AddMagicExp, magicID);
    }

    public MagicSkillData GetMagicInfo(int magicID)
    {
        var data = MagicModel.MagicConfig.GetSkillConfigData(magicID);
        var magicData = data as MagicSkillData;
        if (magicData != null) return magicData;
        Debug.LogError("技能的配置类型不为MagicSkill!");
        return null;
    }
    

    public void SetMagicConfig(SkillsConfig config)
    {
        if (config == null) return;
        MagicModel.MagicConfig = config;
    }
}
