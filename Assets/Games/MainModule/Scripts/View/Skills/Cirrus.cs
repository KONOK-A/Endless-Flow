using Games.MainModule.Scripts.Const;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.Overlap;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class Cirrus : SlowingMagicObject
{
    public Animator animator;
    public OverlapArea2D overlapCircle;
    [SerializeField] private Sprite boundary;
    protected override OverlapBase2D SlowOverlap => overlapCircle;
    private SpellWindow _window;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _window.Stop();
        if (!animator) throw new System.InvalidOperationException("蔓生缺少动画组件。");
    }

    internal void StartEffects()
    {
        animator.Play("Show", 0, 0f);
        if (boundary) ShowFieldEdge(0f, WoodInk, boundary);
        _window.Start(Effects.Duration);
        Module.LoadController<AudioController>().PlaySpellSound(AduioConst.生长);
        if (_window.TakeTick() && StartSlowing(Effects.Value2))
            DamageDetectedEnemies();
    }

    private void Update()
    {
        if (!_window.Running || !IsCastActive || !IsBattleActive) return;
        UpdateFieldEdge();
        while (_window.TakeTick())
            HurtEnemies();
        if (_window.IsOver)
            Hide();
    }

    private void HurtEnemies()
    {
        if (IsCastActive && IsBattleActive && RefreshOverlap(overlapCircle))
            DamageDetectedEnemies();
    }

    private void DamageDetectedEnemies()
    {
        PulseFieldEdge();
        var colliders = OverlapColliders;
        for (int i = 0; i < colliders.Count; i++)
        {
            if (EnemyBase.TryGetLivingEnemy(colliders[i], out var enemy))
                enemy.TakeDamage(Effects.Value1);
        }
    }

    private void Hide()
    {
        animator.Play("Close");
        HideFieldEdge();
        StopSlowing();
        _window.Stop();
        TimerManager.DelayInvoke(gameObject, Close, 0.75f, ignoreTimeScale: false);
    }

    public override void Close()
    {
        _window.Stop();
        base.Close();
    }
}
