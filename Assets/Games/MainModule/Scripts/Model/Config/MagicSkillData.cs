using System;
using System.Collections.Generic;
using UnityEngine;
using XFGameFramework.SkillSystem;


public enum ElementType
{
    Metal, Wood, Water, Fire,Earth
}
[Serializable]
public class Element
{
    public ElementType type;
    public int count;
}
[Serializable]
public class MagicSkillData : SkillConfigData
{
    public ElementType elementType;
    [Tooltip("技能数值 1：根据不同效果的技能，该数值有不同的含义")]
    public List<float> skillValue1;
    [Tooltip("技能数值 2：根据不同效果的技能，该数值有不同的含义")]
    public List<float> skillValue2;
    [Tooltip("持续时间")]
    public List<float> durations;
    [Tooltip("释放数量")]
    public List<int> releaseCount;
    [Tooltip("范围缩放")]
    public List<float> range;
    [Tooltip("消耗元素")]
    public List<Element> dissipativeElements = new();
    [Tooltip("生成元素")]
    public List<Element> generateElements = new();

    internal bool IsCastConfigurationValid()
    {
        if (!ValidElements(dissipativeElements) || !ValidElements(generateElements))
            return false;
        if (id == 1000)
            return true;

        return Values(skillValue1, id == 1008 ? 10 : 5) &&
               (id is not (1003 or 1004 or 1005 or 1006 or 1007 or 1008 or 1009 or 1011 or 1012 or 1013 or 1015)
                || Values(durations, positive: true)) &&
               (id is not (1003 or 1006 or 1008 or 1011 or 1012 or 1013 or 1015) || Values(skillValue2)) &&
               (id is not (1001 or 1002 or 1005 or 1006 or 1008 or 1009 or 1010 or 1012 or 1014 or 1015)
                || Values(range, positive: true)) &&
               (id is not (1006 or 1009 or 1011 or 1012 or 1014) || ValidCounts(releaseCount));
    }

    private static bool Values(List<float> values, int count = 5, bool positive = false)
    {
        if (values == null || values.Count < count) return false;
        for (var i = 0; i < count; i++)
            if (!float.IsFinite(values[i]) || values[i] < 0 || (positive && values[i] == 0))
                return false;
        return true;
    }

    private static bool ValidCounts(List<int> counts)
    {
        if (counts == null || counts.Count < 5) return false;
        for (var i = 0; i < 5; i++)
            if (counts[i] <= 0) return false;
        return true;
    }

    private static bool ValidElements(List<Element> elements)
    {
        if (elements == null) return false;
        int types = 0;
        foreach (var element in elements)
        {
            if (element == null || element.count < 0 || (uint)element.type > (uint)ElementType.Earth)
                return false;
            int bit = 1 << (int)element.type;
            if ((types & bit) != 0) return false;
            types |= bit;
        }
        return true;
    }
}
