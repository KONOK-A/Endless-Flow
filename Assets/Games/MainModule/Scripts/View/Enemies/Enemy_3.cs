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

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
    }
    
    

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
    
    protected override void InitializeLevel()
    {
        switch (PlayerLevel)
        {
            case 0:
                Health = 1;
                AttackPower = 1;
                break;
            case 1:
                Health = 2;
                AttackPower = 1;
                break;
            case 2:
                Health = 3;
                AttackPower = 1;
                break;
            case 3:
                Health = 4;
                AttackPower = 2;
                break;
            case 4:
                Health = 5;
                AttackPower = 2;
                break;
            case 5:
                Health = 10;
                AttackPower = 3;
                break;
            case 6:
                Health = 12;
                AttackPower = 3;
                break;
            case 7:
                Health = 14;
                AttackPower = 4;
                break;
            case 8:
                Health = 16;
                AttackPower = 5;
                break;
            case 9:
                Health = 18;
                AttackPower = 6;
                break;
            case 10:
                Health = 25;
                AttackPower = 7;
                break;
            case 11:
                Health = 40;
                AttackPower = 8;
                break;
            case 12:
                Health = 60;
                AttackPower = 9;
                break;
            case 13:
                Health = 85;
                AttackPower = 10;
                break;
            case 14:
                Health = 115;
                AttackPower = 11;
                break;
            case 15:
                Health = 200;
                AttackPower = 12;
                break;
        }
        Health *= 2;
    }
    
}
