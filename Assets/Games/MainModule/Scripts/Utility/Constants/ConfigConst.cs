using System.Collections.Generic;

public static class ConfigConst
{
    public const int MaxMagicCount = 16;
    internal static readonly IReadOnlyList<int> StartingMagicIds =
        System.Array.AsReadOnly(new[] { 1000, 1001, 1002, 1003, 1004, 1005 });
    
    public static readonly List<int> MagicProficiencyExp = new() { 50, 100, 150, 250 };
    public const int UseMagicExp = 10;
    public const int MaxMagicProficiency = 4;
    public const int MaxTowerGrade = 15;
    public const int OneEnemyExp = 1;

    public static readonly List<int> TowerGradeExp = new()
    {
        5, 10, 20, 30, 50, 75, 100, 125, 150, 400, 450, 500, 550, 600, 700
    };

    public static readonly List<float> TowerGradeMaxHp = new()
    {
        50, 100, 150, 200, 250, 400, 500, 600, 700, 800, 1000, 1300, 1600, 1900, 2200, 2500
    };

    public static readonly List<ElementType> EleTypeSort = new()
    {
        ElementType.Wood, ElementType.Fire, ElementType.Earth, ElementType.Metal, ElementType.Water
    };
}
