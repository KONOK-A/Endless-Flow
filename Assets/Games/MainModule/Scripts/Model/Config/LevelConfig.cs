using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class LevelConfig : ScriptableObject
{
    public List<EnemyWave> enemyWaves = new();
}

public enum EnemyType
{
    Type1,Type2,Type3
}
[Serializable]
public class EnemyGenerateItem
{
    public EnemyType enemyType;
    public int count;
    public int RemainCount { get; set; }
}
    
[Serializable]
public class EnemyWave
{
    public string Name;
    public float GenerateDuration = 1;
    public List<EnemyGenerateItem> GenerateItems;
    public int Seconds = 10;
    public float HPScale = 1.0f;
    public float SpeedScale = 1.0f;
}