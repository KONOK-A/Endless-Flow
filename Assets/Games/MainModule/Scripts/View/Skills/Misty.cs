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

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        animator.Play("Show");
        Module.LoadController<AudioController>().PlaySound(AduioConst.迷雾);
        //根据熟练度设置存在时间
        TimerManager.DelayInvoke(gameObject, Hide, MagicSkillData.durations[ProficiencyIndex], ignoreTimeScale: false);
    }

    internal void StartEffects()
    {
        StartSlowing(MagicSkillData.skillValue1[ProficiencyIndex]);
    }

    private void Hide()
    {
        animator.Play("Hide");
        StopSlowing();
        TimerManager.DelayInvoke(gameObject, Close, 0.45f, ignoreTimeScale: false);
    }
}
