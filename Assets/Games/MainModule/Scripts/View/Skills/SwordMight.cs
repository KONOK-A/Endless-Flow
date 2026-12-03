using System;
using System.Collections.Generic;
using UnityEngine;
using XFGameFramework;

public class SwordMight : MagicObject
{
    private Action _action;
    private readonly HashSet<(EnemyBase, int)> _hits = new();
    private Action _onFirstHit;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _action = null;
        _onFirstHit = null;
        _hits.Clear();
    }

    internal void BeginStrike(Action callback, Action onFirstHit)
    {
        _action = callback;
        _onFirstHit = onFirstHit;
        TimerManager.DelayInvoke(gameObject, Close, 0.52f, ignoreTimeScale: false);
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsCastActive && IsBattleActive && EnemyBase.TryGetLivingEnemy(other, out var enemy) &&
            _hits.Add((enemy, enemy.SpawnVersion)))
        {
            enemy.SetHold(0.2f);
            enemy.TakeDamage(Effects.Value1);
            var onHit = _onFirstHit;
            _onFirstHit = null;
            onHit?.Invoke();
        }
    }

    public override void Close()
    {
        var callback = _action;
        _action = null;
        _onFirstHit = null;
        base.Close();
        callback?.Invoke();
    }
}
