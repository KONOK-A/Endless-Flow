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
    private float _currentSeconds = 0;
    private float _waveTimer = 0;
    private readonly Queue<EnemyWave> _enemyWaveQueue = new();
    private readonly List<EnemyGenerateItem> _spawnCandidates = new();
    private bool _isStarted = false;
    private bool _isFinished = false;

    private int _waveNum = 0;
    private EnemyWave _currentWave;
    public static readonly List<EnemyBase> AllEnemiesOnScene = new();
    

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _enemyWaveQueue.Clear();
        foreach (var enemyWave in config.enemyWaves)
        {
            _enemyWaveQueue.Enqueue(enemyWave);
        }
        _waveNum = 0;
        _currentWave = null;
        _waveTimer = 0;
        _currentSeconds = 0;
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
    }

    public void Pause()
    {
        _isStarted = false;
    }

    private void Update()
    {
        if (_isFinished && AllEnemiesOnScene.Count == 0)
        {
            Module.LoadController<GameController>().SetGameState(GameState.GameEnd);
        }
        //还没有启动状态
        if (!_isStarted || _isFinished) return;
        //第一次赋值
        if (_currentWave == null)
        {
            if (_enemyWaveQueue.Count > 0)
            {
                _currentWave = _enemyWaveQueue.Dequeue();
                foreach (var item in _currentWave.GenerateItems)
                {
                    item.RemainCount = item.count;
                }
                _currentSeconds = 0f;
                _waveTimer = 0f;
                _waveNum += 1;
                //TODO 通知波次到来
            }
        }

        if (_currentWave != null)
        {
            _waveTimer += Time.deltaTime;
            if (_waveTimer >= _currentWave.Seconds)
            {
                _waveTimer = 0f;
                _currentSeconds = 0f;
                if (_enemyWaveQueue.Count == 0)
                {
                    _currentWave = null;
                    _isFinished = true;
                    return;
                }
                _currentWave = _enemyWaveQueue.Dequeue();
                foreach (var item in _currentWave.GenerateItems)
                {
                    item.RemainCount = item.count;
                }

                _waveNum += 1;
                //TODO 通知波次到来
            }

            //生成敌人
            _currentSeconds += Time.deltaTime;
            if (_currentSeconds >= _currentWave.GenerateDuration)
            {
                _currentSeconds = 0f;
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

                _spawnCandidates.Clear();
                foreach (var candidate in _currentWave.GenerateItems)
                {
                    if (candidate.RemainCount > 0)
                        _spawnCandidates.Add(candidate);
                }
                if (_spawnCandidates.Count == 0)
                    return;

                var item = _spawnCandidates[Random.Range(0, _spawnCandidates.Count)];
                EnemyBase enemy = item.enemyType switch
                {
                    EnemyType.Type1 => Module.LoadView<Enemy_1>(),
                    EnemyType.Type2 => Module.LoadView<Enemy_2>(),
                    EnemyType.Type3 => Module.LoadView<Enemy_3>(),
                    _ => null
                };
                enemy?.Position2D(pos);
                item.RemainCount -= 1;
            }
        }
    }
    

    public static List<EnemyBase> GetClosestEnemies(int count)
    {
        var enemies = AllEnemiesOnScene.Where(enemy => enemy != null && !enemy.IsDead)
            .OrderBy(enemy => (enemy.Position2D() - MagicTower.GlobalPos).sqrMagnitude)
            .Take(count).ToList();
        return enemies;
    }

    public static EnemyBase GetClosestEnemy()
    {
        var enemies = AllEnemiesOnScene.Where(enemy => enemy != null && !enemy.IsDead)
            .OrderBy(enemy => (enemy.Position2D() - MagicTower.GlobalPos).sqrMagnitude);
        return enemies.FirstOrDefault();
    }
}
