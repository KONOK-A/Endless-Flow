using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.Overlap;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class PoisonFlower : MagicObject
{
    public Animator animator;
    public OverlapCircle2D overlapCircle;
    protected override int MagicID => 1006;
    private Timer _damageTimer;
    
    
    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        Module.LoadController<AudioController>().PlaySound(AduioConst.毒花放);
        animator.Play("Show");
        _damageTimer = TimerManager.RepeatInvoke(gameObject, HurtAndTieEnemies, 1f, ignoreTimeScale: false);
        //根据熟练度设置存在时间
        TimerManager.DelayInvoke(gameObject, Hide, MagicSkillData.durations[Proficiency - 1], ignoreTimeScale: false);
        //生成时就造成一次伤害和束缚一次
        HurtAndTieEnemies();
        
    }

    private void HurtAndTieEnemies()
    {
        //造成伤害
        foreach (var hit in overlapCircle.Results)
        {
            Debug.Log(hit.collider.gameObject.name);
            if (hit.collider.gameObject.CompareTag("Enemy") &&
                hit.collider.TryGetComponent<EnemyBase>(out var enemy))
            {
                enemy.TakeDamage(MagicSkillData.skillValue1[Proficiency - 1]);
            }
        }
        //造成束缚
        foreach (var hit in overlapCircle.Results)
        {
            if (hit.collider.gameObject.CompareTag("Enemy") &&
                hit.collider.TryGetComponent<EnemyBase>(out var enemy))
            {
                enemy.SetHold(MagicSkillData.skillValue2[Proficiency - 1]);
            }
        }
    }

    private void Hide()
    {
        animator.Play("Hide");
        _damageTimer?.Abort();
        TimerManager.DelayInvoke(gameObject, Close, 0.45f, ignoreTimeScale: false);
    }

    public override void Close()
    {
        _damageTimer?.Abort();
        overlapCircle.Results.Clear();
        base.Close();
    }
    
}
