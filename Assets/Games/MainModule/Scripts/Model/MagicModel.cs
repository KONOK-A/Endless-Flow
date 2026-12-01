using System;
using System.Collections.Generic;
using XFGameFramework;
using XFGameFramework.SkillSystem;

[Serializable]
public class MagicItem
{
    public int magicID;
    public int proficiency;
    public int currentExp;
}

public class MagicModel : Model
{
    public SkillsConfig MagicConfig;
    public readonly Dictionary<int, MagicItem> CurrentMagicDict = new();
}