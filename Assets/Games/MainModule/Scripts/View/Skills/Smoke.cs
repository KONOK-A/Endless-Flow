using UnityEngine;
using XFGameFramework;
using XFGameFramework.Overlap;

public class Smoke : SlowingMagicObject
{
    private static readonly int Hide1 = Animator.StringToHash("Hide");
    public Animator animator;
    public OverlapCircle2D overlapCircle;
    protected override OverlapBase2D SlowOverlap => overlapCircle;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        //根据熟练度设置存在时间
        TimerManager.DelayInvoke(gameObject, Hide, MagicSkillData.durations[ProficiencyIndex], ignoreTimeScale: false);
    }

    internal void StartEffects()
    {
        StartSlowing(MagicSkillData.skillValue2[ProficiencyIndex]);
    }

    private void Hide()
    {
        animator.SetTrigger(Hide1);
        StopSlowing();
        TimerManager.DelayInvoke(gameObject, Close, 0.35f, ignoreTimeScale: false);
    }
}
