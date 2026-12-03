using Games.MainModule.Scripts.Const;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.Overlap;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class PoisonFlower : MagicObject
{
    public Animator animator;
    public OverlapCircle2D overlapCircle;
    private SpellWindow _window;
    
    
    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _window.Stop();
        if (!animator || !overlapCircle) throw new System.InvalidOperationException("毒花缺少动画或范围。");
        overlapCircle.Running = false;
    }

    internal void StartEffects()
    {
        animator.Play("Show", 0, 0f);
        _window.Start(Effects.Duration);
        ShowFieldEdge(overlapCircle.Radius, WoodInk);
        Update();
    }

    private void Update()
    {
        if (!_window.Running || !IsCastActive || !IsBattleActive) return;
        UpdateFieldEdge();
        while (_window.TakeTick())
            HurtAndTieEnemies();
        if (_window.IsOver)
            Hide();
    }

    private void HurtAndTieEnemies()
    {
        if (!IsCastActive || !IsBattleActive || !RefreshOverlap(overlapCircle)) return;
        PulseFieldEdge();
        var colliders = OverlapColliders;

        //造成伤害
        for (int i = 0; i < colliders.Count; i++)
        {
            if (EnemyBase.TryGetLivingEnemy(colliders[i], out var enemy))
                enemy.TakeDamage(Effects.Value1);
        }
        //造成束缚
        foreach (var collider in colliders)
        {
            if (EnemyBase.TryGetLivingEnemy(collider, out var enemy))
                enemy.SetHold(Effects.Value2);
        }
    }

    private void Hide()
    {
        animator.Play("Hide");
        _window.Stop();
        HideFieldEdge();
        TimerManager.DelayInvoke(gameObject, Close, 0.45f, ignoreTimeScale: false);
    }

    public override void Close()
    {
        _window.Stop();
        base.Close();
    }
    
}
