using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XFGameFramework.Overlap;

public class Enemy_1 : EnemyBase
{
    public OverlapCircle2D overlapCircle;
    private float _moveSpeed = 0.75f;
    protected override float BaseMoveSpeed => _moveSpeed;

    protected override void Attack()
    {
        
        foreach (var hit in overlapCircle.Results)
        {
            if (hit.collider.gameObject.CompareTag("Player") &&
                hit.collider.gameObject.TryGetComponent<MagicTower>(out _))
            {
                Module.LoadController<TowerController>().ReduceTowerHp(AttackPower);
            }
            else if (hit.collider.gameObject.CompareTag("Magic") &&
                     hit.collider.gameObject.TryGetComponent<MagicObject>(out var magicObject))
            {
                magicObject?.TakeDamage(AttackPower);
            }
        }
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
                AttackPower = 2;
                break;
            case 3:
                Health = 4;
                AttackPower = 3;
                break;
            case 4:
                Health = 5;
                AttackPower = 4;
                break;
            case 5:
                Health = 8;
                AttackPower = 5;
                break;
            case 6:
                Health = 10;
                AttackPower = 6;
                break;
            case 7:
                Health = 12;
                AttackPower = 7;
                break;
            case 8:
                Health = 14;
                AttackPower = 8;
                break;
            case 9:
                Health = 16;
                AttackPower = 9;
                break;
            case 10:
                Health = 20;
                AttackPower = 10;
                break;
            case 11:
                Health = 30;
                AttackPower = 12;
                break;
            case 12:
                Health = 45;
                AttackPower = 14;
                break;
            case 13:
                Health = 65;
                AttackPower = 16;
                break;
            case 14:
                Health = 90;
                AttackPower = 18;
                break;
            case 15:
                Health = 150;
                AttackPower = 20;
                break;
        }

        Health *= 2;
    }
    
}
