using System.Linq;
using Games.MainModule.Scripts.Const;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.Overlap;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class Cirrus : MagicObject
{
    public Animator animator;
    public OverlapArea2D overlapCircle;
    protected override int MagicID => 1003;
    private Timer _damageTimer;
    private bool _loaded = false;

    protected override void Start()
    {
        base.Start();
        overlapCircle.onColliderEnter.AddListener(hitInfo =>
        {
            //对敌人添加一个减速效果
            if(hitInfo.collider.IsDestroy()) return;
            if (hitInfo.collider.gameObject.CompareTag("Enemy") &&
                hitInfo.collider.TryGetComponent<EnemyBase>(out var enemy))
            {
                enemy.AddSlowMoveFactor(MagicSkillData.skillValue2[Proficiency - 1]);
            }
        });
        overlapCircle.onColliderExit.AddListener(hitInfo =>
        {
            //取消减速效果
            if(hitInfo.collider.IsDestroy()) return;
            if (hitInfo.collider.gameObject.CompareTag("Enemy") &&
                hitInfo.collider.TryGetComponent<EnemyBase>(out var enemy))
            {
                enemy.RemoveSlowMoveFactor(MagicSkillData.skillValue2[Proficiency - 1]);
            }
        });
    }


    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        animator.Play("Show");
        _damageTimer = TimerManager.RepeatInvoke(gameObject, HurtEnemies, 1f, ignoreTimeScale: false);
        //根据熟练度设置存在时间
        TimerManager.DelayInvoke(gameObject, Hide, MagicSkillData.durations[Proficiency - 1], ignoreTimeScale: false);
        if (!_loaded)
        {
            _loaded = true;
        }
        else
        {
            //初始检测减速效果
            foreach (var hit in overlapCircle.Results)
            {
                if (hit.collider.gameObject.CompareTag("Enemy") &&
                    hit.collider.TryGetComponent<EnemyBase>(out var enemy))
                {
                    enemy.AddSlowMoveFactor(MagicSkillData.skillValue2[Proficiency - 1]);
                }
            }
        }
        //生成时就造成一次伤害
        HurtEnemies();
        Module.LoadController<AudioController>().PlaySound(AduioConst.生长);
    }

    private void HurtEnemies()
    {
        foreach (var hit in overlapCircle.Results)
        {
            if (hit.collider.gameObject.CompareTag("Enemy") &&
                hit.collider.TryGetComponent<EnemyBase>(out var enemy))
            {
                enemy.TakeDamage(MagicSkillData.skillValue1[Proficiency - 1]);
            }
        }
    }

    private void Hide()
    {
        animator.Play("Close");
        //消失时清除所有减速
        if (overlapCircle != null)
        {
            foreach (var hit in overlapCircle.Results.Where(hit => hit.collider != null))
            {
                if (hit.collider.gameObject.CompareTag("Enemy") &&
                    hit.collider.TryGetComponent<EnemyBase>(out var enemy))
                {
                    enemy.RemoveSlowMoveFactor(MagicSkillData.skillValue2[Proficiency - 1]);
                }
            }
        }
        _damageTimer?.Abort();
        TimerManager.DelayInvoke(gameObject, Close, 0.75f, ignoreTimeScale: false);
    }

    public override void Close()
    {
        _damageTimer?.Abort();
        overlapCircle.Results.Clear();
        base.Close();
    }
}
