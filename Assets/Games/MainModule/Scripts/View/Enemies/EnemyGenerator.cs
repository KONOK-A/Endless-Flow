using System;
using System.Collections.Generic;
using System.Linq;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework;
using Random = UnityEngine.Random;

public class EnemyGenerator : View
{
    public Transform lb;
    public Transform rt;
    public LevelConfig config;
    private readonly Queue<EnemyWave> _enemyWaveQueue = new();
    private readonly List<(EnemyType Type, int Remaining)> _spawnQuotas = new();
    private double _waveElapsed;
    private double _spawnInterval;
    private long _spawnedInWave;
    private bool _isStarted;
    private bool _isFinished;
    private EnemyWave _currentWave;
    public static readonly List<EnemyBase> AllEnemiesOnScene = new();
    

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _enemyWaveQueue.Clear();
        if (config != null && config.enemyWaves != null)
        {
            foreach (var wave in config.enemyWaves)
            {
                if (wave != null)
                    _enemyWaveQueue.Enqueue(wave);
            }
        }

        _spawnQuotas.Clear();
        _currentWave = null;
        _waveElapsed = 0d;
        _isStarted = false;
        _isFinished = false;
        ClearAllEnemies();
    }

    private static void ClearAllEnemies()
    {
        AllEnemiesOnScene.Clear();
        var es = FindObjectsByType<EnemyBase>(FindObjectsSortMode.None);
        foreach (var e in es)
        {
            if (e != null)
            {
                e.Close();
            }
        }
    }

    public void Setup()
    {
        _isStarted = true;
        _isFinished = _currentWave == null && _enemyWaveQueue.Count == 0;
    }

    public void Pause()
    {
        _isStarted = false;
    }

    private void Update()
    {
        if (Module == null)
            return;

        var game = Module.LoadController<GameController>();
        if (!game.IsBattleActive)
            return;

        // The last kill can open a reward panel and pause battle time.
        if (_isFinished)
        {
            if (!AllEnemiesOnScene.Any(enemy => enemy != null && !enemy.IsDead))
            {
                _isStarted = false;
                game.FinishBattle();
            }
            return;
        }

        var deltaTime = Time.deltaTime;
        if (!_isStarted || Time.timeScale <= 0f || deltaTime <= 0f)
            return;

        AdvanceWaves(deltaTime);
    }

    private void AdvanceWaves(float deltaTime)
    {
        _waveElapsed += deltaTime;
        while (_currentWave != null || _enemyWaveQueue.Count > 0)
        {
            if (_currentWave == null)
                StartNextWave();

            // Check scheduled spawn times so a long frame can serve every due spawn.
            while (_spawnQuotas.Count > 0 && _waveElapsed >= (_spawnedInWave + 1) * _spawnInterval)
            {
                SpawnEnemy();
                _spawnedInWave++;
            }

            if (_spawnQuotas.Count > 0)
                return;

            // Extend short waves to the last spawn, carrying excess time into the next wave.
            var waveDuration = Math.Max(_currentWave.Seconds, _spawnedInWave * _spawnInterval);
            if (_waveElapsed < waveDuration)
                return;

            _waveElapsed -= waveDuration;
            _currentWave = null;
        }

        _waveElapsed = 0d;
        _isFinished = true;
    }

    private void StartNextWave()
    {
        _currentWave = _enemyWaveQueue.Dequeue();
        _spawnInterval = Math.Max(0d, _currentWave.GenerateDuration);
        _spawnedInWave = 0;

        if (_currentWave.GenerateItems == null)
            return;

        foreach (var item in _currentWave.GenerateItems)
        {
            if (item != null && item.count > 0)
                _spawnQuotas.Add((item.enemyType, item.count));
        }
    }

    private void SpawnEnemy()
    {
        var useVerticalEdge = Random.Range(0, 2) == 0;
        var pos = Vector2.zero;
        if (useVerticalEdge)
        {
            pos.x = Random.Range(0, 2) == 0 ? lb.position.x : rt.position.x;
            pos.y = Random.Range(lb.position.y, rt.position.y);
        }
        else
        {
            pos.x = Random.Range(lb.position.x, rt.position.x);
            pos.y = Random.Range(0, 2) == 0 ? lb.position.y : rt.position.y;
        }

        var index = Random.Range(0, _spawnQuotas.Count);
        var quota = _spawnQuotas[index];
        EnemyBase enemy = quota.Type switch
        {
            EnemyType.Type1 => Module.LoadView<Enemy_1>(),
            EnemyType.Type2 => Module.LoadView<Enemy_2>(),
            EnemyType.Type3 => Module.LoadView<Enemy_3>(),
            _ => null
        };
        enemy?.Position2D(pos);

        quota.Remaining--;
        if (quota.Remaining == 0)
            _spawnQuotas.RemoveAt(index);
        else
            _spawnQuotas[index] = quota;
    }

    public static List<EnemyBase> GetClosestEnemies(int count)
    {
        var result = new List<EnemyBase>(Math.Clamp(count, 0, AllEnemiesOnScene.Count));
        GetClosestEnemies(count, result);
        return result;
    }

    internal static void GetClosestEnemies(int count, List<EnemyBase> result) =>
        GetClosestEnemies(count, result, MagicTower.GlobalPos);

    internal static void GetClosestEnemies(int count, List<EnemyBase> result, Vector2 origin)
    {
        result.Clear();
        count = Math.Min(count, AllEnemiesOnScene.Count);
        if (count <= 0) return;

        // Spells request at most ten enemies. Keep only the nearest entries, in spawn
        // order for equal distances, rather than allocating and sorting the whole wave.
        if (count > 32)
        {
            // Preserve efficient stable sorting for callers asking for a large part of the wave.
            result.AddRange(AllEnemiesOnScene.Where(enemy => enemy && enemy.IsAlive)
                .OrderBy(enemy => (enemy.Position2D() - origin).sqrMagnitude).Take(count));
            return;
        }

        Span<float> distances = stackalloc float[count];
        foreach (var enemy in AllEnemiesOnScene)
        {
            if (!enemy || !enemy.IsAlive) continue;
            float distance = (enemy.Position2D() - origin).sqrMagnitude;
            int index = result.Count;
            if (index == count)
            {
                if (distance >= distances[index - 1]) continue;
                index--;
                result.RemoveAt(index);
            }
            while (index > 0 && distance < distances[index - 1])
            {
                distances[index] = distances[index - 1];
                index--;
            }
            distances[index] = distance;
            result.Insert(index, enemy);
        }
    }

    internal static bool HasLivingEnemy()
    {
        foreach (var enemy in AllEnemiesOnScene)
            if (enemy && enemy.IsAlive)
                return true;
        return false;
    }

    public static EnemyBase GetClosestEnemy() => GetClosestEnemy(MagicTower.GlobalPos);

    internal static EnemyBase GetClosestEnemy(Vector2 origin)
    {
        EnemyBase nearest = null;
        float bestDistance = float.PositiveInfinity;
        foreach (var enemy in AllEnemiesOnScene)
        {
            if (!enemy || !enemy.IsAlive) continue;
            float distance = (enemy.Position2D() - origin).sqrMagnitude;
            if (distance >= bestDistance) continue;
            nearest = enemy;
            bestDistance = distance;
        }
        return nearest;
    }
}
