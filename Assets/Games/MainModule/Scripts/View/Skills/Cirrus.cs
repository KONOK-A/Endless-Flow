using Games.MainModule.Scripts.Const;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.Overlap;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class Cirrus : SlowingMagicObject
{
    public Animator animator;
    public OverlapArea2D overlapCircle;
    protected override OverlapBase2D SlowOverlap => overlapCircle;
    private Timer _damageTimer;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        animator.Play("Show");
        _damageTimer = TimerManager.RepeatInvoke(gameObject, HurtEnemies, 1f, ignoreTimeScale: false);
        //根据熟练度设置存在时间
        TimerManager.DelayInvoke(gameObject, Hide, MagicSkillData.durations[ProficiencyIndex], ignoreTimeScale: false);
        Module.LoadController<AudioController>().PlaySound(AduioConst.生长);
    }

    internal void StartEffects()
    {
        if (StartSlowing(MagicSkillData.skillValue2[ProficiencyIndex]))
            DamageDetectedEnemies();
    }

    private void HurtEnemies()
    {
        if (IsCastActive && IsBattleActive && RefreshOverlap(overlapCircle))
            DamageDetectedEnemies();
    }

    private void DamageDetectedEnemies()
    {
        foreach (var hit in overlapCircle.Results)
        {
            if (EnemyBase.TryGetLivingEnemy(hit.collider, out var enemy))
                enemy.TakeDamage(MagicSkillData.skillValue1[ProficiencyIndex]);
        }
    }

    private void Hide()
    {
        animator.Play("Close");
        StopSlowing();
        _damageTimer?.Abort();
        _damageTimer = null;
        TimerManager.DelayInvoke(gameObject, Close, 0.75f, ignoreTimeScale: false);
    }

    public override void Close()
    {
        _damageTimer?.Abort();
        _damageTimer = null;
        base.Close();
    }
}
