using System.Collections.Generic;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.Overlap;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class FireCloud :MagicObject
{
    public OverlapCapsule2D overlapCapsule;
    private EnemyBase _target;
    private Timer _damageTimer;
    protected override int MagicID => 1015;

    public FireCloud SetTarget(EnemyBase target)
    {
        _target = target;
        return this;
    }
    
    protected override void Start()
    {
        base.Start();
        overlapCapsule.onColliderEnter.AddListener(hitInfo =>
        {
            if (hitInfo.collider.gameObject.CompareTag("Enemy") &&
                hitInfo.collider.TryGetComponent<EnemyBase>(out var enemy))
            {
                enemy.AddSlowMoveFactor(MagicSkillData.skillValue2[Proficiency - 1]);
            }
        });
        overlapCapsule.onColliderExit.AddListener(hitInfo =>
        {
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
        Module.LoadController<AudioController>().PlaySound(AduioConst.岩浆流动);
        _damageTimer = TimerManager.RepeatInvoke(gameObject, HurtEnemies, 1f, ignoreTimeScale: false);
        //根据熟练度设置存在时间
        TimerManager.DelayInvoke(gameObject, Close, MagicSkillData.durations[Proficiency - 1], ignoreTimeScale: false);
        //生成时就爆一次
        HurtEnemies();
    }

    private void HurtEnemies()
    {
        var hits = new List<OverlapHit<Collider2D>>(overlapCapsule.Results);
        foreach (var hit in hits)
        {
            if (!hit.collider.gameObject.CompareTag("Enemy") ||
                !hit.collider.TryGetComponent<EnemyBase>(out var enemy)) continue;
            //显示一个爆炸效果 效果中造成伤害
            var explosion = Module.LoadView<Explosion>("CloundExplotion").Position2D(enemy.Position2D())
                .WithDamage(MagicSkillData.skillValue1[Proficiency - 1],
                    MagicSkillData.skillValue1[Proficiency - 1]);
            explosion.SetScale(transform.localScale.x);
        }
    }

    private void Update()
    {
        if (_target == null || (_target != null && _target.IsDead))
        {
            _target = EnemyGenerator.GetClosestEnemy();
        }

        if (_target != null)
        {
            var targetDir = transform.DirectionTo(_target).normalized;
            Direction = targetDir;
        }
    }

    public override void Close()
    {
        //消失时清除所有减速
        if (overlapCapsule != null)
        {
            foreach (var hit in overlapCapsule.Results)
            {
                if (hit.collider == null) continue;
                if (hit.collider.gameObject.CompareTag("Enemy") &&
                    hit.collider.TryGetComponent<EnemyBase>(out var enemy))
                {
                    enemy.RemoveSlowMoveFactor(MagicSkillData.skillValue2[Proficiency - 1]);
                }
            }
        }
        _damageTimer?.Abort();
        overlapCapsule.Results.Clear();
        base.Close();
    }
}
