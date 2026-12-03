using UnityEngine;
using XFGameFramework;
using XFGameFramework.Overlap;

public class Smoke : SlowingMagicObject
{
    public Animator animator;
    public OverlapCircle2D overlapCircle;
    protected override OverlapBase2D SlowOverlap => overlapCircle;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        if (!animator) throw new System.InvalidOperationException("硝烟缺少动画组件。");
    }

    internal void StartEffects()
    {
        animator.Play("Empty", 0, 0f);
        TimerManager.DelayInvoke(gameObject, Hide, Effects.Duration, ignoreTimeScale: false);
        StartSlowing(Effects.Value2);
    }

    private void Hide()
    {
        StopSlowing();
        FadeField(0.35f);
    }
}
