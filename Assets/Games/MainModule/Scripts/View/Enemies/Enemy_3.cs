using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using XFGameFramework.Overlap;
using Games.MainModule.Scripts.Utility;

public class Enemy_3 : EnemyBase
{
    public OverlapCircle2D overlapCircle;
    private const float _moveSpeed = 0.45f;
    public Transform bulletSpawn; // 攻击范围半径
    public float bulletSpeed = 5f;     // 子弹的速度
    protected override float BaseMoveSpeed => _moveSpeed;

    private bool IsCanAttack
    {
        get
        {
            if (!overlapCircle || !overlapCircle.isActiveAndEnabled) return false;

            foreach (var hit in overlapCircle.Results)
            {
                var collider = hit.collider;
                if (collider && collider.isActiveAndEnabled && collider.CompareTag("Player") &&
                    collider.TryGetComponent<MagicTower>(out var tower) && tower.isActiveAndEnabled)
                    return true;
            }
            
            return false;
        }
    }


    protected override void Update()
    {
        IsMoving = !IsCanAttack;
        base.Update();
    }

    protected override void Attack()
    {
        if (!IsBattleActive || !overlapCircle || !overlapCircle.isActiveAndEnabled) return;
        Physics2D.SyncTransforms();
        overlapCircle.CheckOverlap();
        if (!IsCanAttack) return;
        var dir = (MagicTower.GlobalPos - transform.Position2D()).normalized;
        var bullet = Module.LoadView<EnemyBullet>();
        bullet.Position2D(bulletSpawn.Position2D()).InitBullet(dir, bulletSpeed, AttackPower);
        Module.LoadController<AudioController>().PlaySound(AduioConst.怪物弹幕);
    }
    
    private static readonly (int Health, int Attack)[] StatsByGrade =
    {
        (2, 1), (4, 1), (6, 1), (8, 2),
        (10, 2), (20, 3), (24, 3), (28, 4),
        (32, 5), (36, 6), (50, 7), (80, 8),
        (120, 9), (170, 10), (230, 11), (400, 12),
    };

    protected override void InitializeLevel()
    {
        (Health, AttackPower) = StatsByGrade[PlayerLevel];
    }
    
}
