using Games.MainModule.Scripts.Const;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.Overlap;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class Misty : SlowingMagicObject
{
    public Animator animator;
    public OverlapCircle2D overlapCircle;
    protected override OverlapBase2D SlowOverlap => overlapCircle;
    private double _endsAt;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _endsAt = 0;
        if (!animator) throw new System.InvalidOperationException("迷雾缺少动画组件。");
    }

    internal void StartEffects()
    {
        _endsAt = Time.timeAsDouble + Effects.Duration;
        ShowFieldEdge(overlapCircle.Radius, WaterInk);
        animator.Play("Show", 0, 0f);
        Module.LoadController<AudioController>().PlaySpellSound(AduioConst.迷雾);
        StartSlowing(Effects.Value1, scanPeriodically: false);
    }

    protected override void FixedUpdate()
    {
        if (_endsAt == 0) return;
        if (Time.fixedTimeAsDouble < _endsAt)
            RefreshSlows();
        else
            StopSlowing();
    }

    private void Update()
    {
        if (_endsAt > 0 && Time.timeAsDouble >= _endsAt)
            Hide();
    }

    private void Hide()
    {
        _endsAt = 0;
        animator.Play("Hide");
        StopSlowing();
        HideFieldEdge();
        TimerManager.DelayInvoke(gameObject, Close, 0.45f, ignoreTimeScale: false);
    }
}
