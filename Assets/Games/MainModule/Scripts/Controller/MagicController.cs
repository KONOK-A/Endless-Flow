using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.SkillSystem;

public class MagicController : Controller
{
    private MagicModel Model => Module.GetModel<MagicModel>();

    internal void InitializeProgress(MagicArchive archive)
    {
        var learned = Model.CurrentMagicDict;
        learned.Clear();
        if (archive == null)
        {
            foreach (var id in ConfigConst.StartingMagicIds)
                learned.Add(id, new MagicItem { magicID = id });
            return;
        }

        foreach (var item in archive.items.OrderBy(item => item.magicID))
            learned.Add(item.magicID, new MagicItem
            {
                magicID = item.magicID, proficiency = item.proficiency, currentExp = item.currentExp
            });
    }

    public List<int> GetCurrentMagics() => Model.CurrentMagicDict.Keys.ToList();
    public List<MagicItem> GetCurMagicItems() => Model.CurrentMagicDict.Values.ToList();
    public bool IsExistMagic(int id) => Model.CurrentMagicDict.ContainsKey(id);
    public MagicItem GetCurMagicItem(int id) => Model.CurrentMagicDict.GetValueOrDefault(id);
    public void SetMagicConfig(SkillsConfig config) => Model.MagicConfig = config;

    public MagicSkillData GetMagicInfo(int id)
    {
        var data = Model.MagicConfig.GetSkillConfigData(id) as MagicSkillData;
        if (data == null)
            Debug.LogError($"法术 {id} 的配置不是 MagicSkillData。");
        return data;
    }

    internal List<int> GetDrawMagics(int towerGrade)
    {
        const int maxChoices = 3;
        var model = Model;
        var learned = model.CurrentMagicDict;
        var ordinaryIds = model.MagicConfig.skills.Select(skill => skill.id).Where(id => id != 1000);
        if (towerGrade <= 10)
        {
            var newSpells = ordinaryIds.Where(id => !learned.ContainsKey(id));
            var upgrades = learned.Values.Where(CanUpgrade).Select(item => item.magicID);
            var ordered = towerGrade <= 5 ? newSpells.Concat(upgrades) : upgrades.Concat(newSpells);
            return ordered.Take(maxChoices).ToList();
        }

        var choices = new List<int>(maxChoices);
        if (towerGrade > ConfigConst.MaxTowerGrade) return choices;
        var pool = ordinaryIds.Where(id => !learned.TryGetValue(id, out var item) || CanUpgrade(item)).ToList();
        while (choices.Count < maxChoices && pool.Count > 0)
        {
            var index = Random.Range(0, pool.Count);
            choices.Add(pool[index]);
            pool.RemoveAt(index);
        }
        return choices;
    }

    public bool AddNewMagic(int id)
    {
        var learned = Model.CurrentMagicDict;
        if (learned.ContainsKey(id)) return false;
        var tower = Module.GetView<MagicTower>();
        if (!tower)
            throw new System.InvalidOperationException("没有可装备法术的法塔。");
        learned.Add(id, new MagicItem { magicID = id });
        try
        {
            tower.EquipSpell(id);
            EventManager.TriggerEvent(EventConst.MagicListChange);
        }
        catch
        {
            learned.Remove(id);
            if (tower && tower.Skills.ContainsKey(id))
                SkillManager.RemoveSkills(tower, id);
            throw;
        }
        return true;
    }

    public bool AddMagicExp(int id, int exp)
    {
        var item = GetCurMagicItem(id);
        if (!CanUpgrade(item)) return false;
        item.currentExp += exp;
        int required = ConfigConst.MagicProficiencyExp[item.proficiency];
        if (item.currentExp >= required)
        {
            item.currentExp -= required;
            IncreaseProficiency(item);
        }
        EventManager.TriggerEvent(EventConst.AddMagicExp, id);
        return true;
    }

    public bool AddMagicGrade(int id)
    {
        var item = GetCurMagicItem(id);
        if (!CanUpgrade(item)) return false;
        var previousExp = item.currentExp;
        var previousGrade = item.proficiency;
        IncreaseProficiency(item);
        try
        {
            EventManager.TriggerEvent(EventConst.AddMagicExp, id);
        }
        catch
        {
            item.proficiency = previousGrade;
            item.currentExp = previousExp;
            throw;
        }
        return true;
    }

    private static bool CanUpgrade(MagicItem item) =>
        item != null && item.magicID != 1000 && item.proficiency < ConfigConst.MaxMagicProficiency;

    private static void IncreaseProficiency(MagicItem item)
    {
        item.proficiency++;
        if (item.proficiency == ConfigConst.MaxMagicProficiency)
            item.currentExp = ConfigConst.MagicProficiencyExp[item.proficiency - 1];
    }
}
