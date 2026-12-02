using Games.MainModule.Scripts.Const;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.Overlap;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class PoisonFlower : MagicObject
{
    public Animator animator;
    public OverlapCircle2D overlapCircle;
    private Timer _damageTimer;
    
    
    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        overlapCircle.Running = false;
        Module.LoadController<AudioController>().PlaySound(AduioConst.毒花放);
        animator.Play("Show");
        _damageTimer = TimerManager.RepeatInvoke(gameObject, HurtAndTieEnemies, 1f, ignoreTimeScale: false);
        //根据熟练度设置存在时间
        TimerManager.DelayInvoke(gameObject, Hide, MagicSkillData.durations[ProficiencyIndex], ignoreTimeScale: false);
    }

    internal void StartEffects()
    {
        HurtAndTieEnemies();
    }

    private void HurtAndTieEnemies()
    {
        if (!IsCastActive || !IsBattleActive || !RefreshOverlap(overlapCircle)) return;

        //造成伤害
        foreach (var hit in overlapCircle.Results)
        {
            if (EnemyBase.TryGetLivingEnemy(hit.collider, out var enemy))
                enemy.TakeDamage(MagicSkillData.skillValue1[ProficiencyIndex]);
        }
        //造成束缚
        foreach (var hit in overlapCircle.Results)
        {
            if (EnemyBase.TryGetLivingEnemy(hit.collider, out var enemy))
                enemy.SetHold(MagicSkillData.skillValue2[ProficiencyIndex]);
        }
    }

    private void Hide()
    {
        animator.Play("Hide");
        _damageTimer?.Abort();
        _damageTimer = null;
        TimerManager.DelayInvoke(gameObject, Close, 0.45f, ignoreTimeScale: false);
    }

    public override void Close()
    {
        _damageTimer?.Abort();
        _damageTimer = null;
        if (overlapCircle)
            overlapCircle.Results.Clear();
        base.Close();
    }
    
}
