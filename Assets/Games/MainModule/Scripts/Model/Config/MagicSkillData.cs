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
}
