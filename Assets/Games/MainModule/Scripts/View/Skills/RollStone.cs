using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using Games.MainModule.Scripts.Utility;

public class RollStone : MagicObject
{
    private static readonly int AnimType = Animator.StringToHash("AnimType");
    public Animator animator;
    private float _hp;
    private float _hpMax;
    private float _remainingLifetime;
    private bool _detonated;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        Module.LoadController<AudioController>().PlaySound(AduioConst.地震);
        _hp = MagicSkillData.skillValue2[ProficiencyIndex];
        _hpMax = _hp;
        animator.SetInteger(AnimType, 0);
        _remainingLifetime = MagicSkillData.durations[ProficiencyIndex];
        _detonated = false;
    }

    private void Update()
    {
        if (!IsCastActive || !IsBattleActive) return;
        _remainingLifetime -= Time.deltaTime;
        if (_remainingLifetime <= 0f)
            TakeDamage(_hpMax);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (IsCastActive && !_detonated && EnemyBase.TryGetLivingEnemy(other.collider, out var enemy))
        {
            //伤害一次敌人
            enemy.TakeDamage(MagicSkillData.skillValue1[ProficiencyIndex]);
        }
    }
    public override void TakeDamage(float damage)
    {
        if (!IsCastActive || _detonated || !IsBattleActive) return;
        _hp -= damage;
        
        if (_hp >= _hpMax * 0.7)
        {
            animator.SetInteger(AnimType,0);
        }
        else if(_hp >= _hpMax * 0.3)
        {
            animator.SetInteger(AnimType,1);
        }
        else if (_hp > 0)
        {
            animator.SetInteger(AnimType,2);
        }
        
        if (_hp <= 0)
        {
            _detonated = true;
            _hp = 0f;
            //显示一个爆炸效果 效果中造成伤害
            var explosionDamage = MagicSkillData.skillValue1[ProficiencyIndex + 5];
            Module.LoadView<Explosion>("RollStoneExplosion")
                .Position2D(transform.Position2D())
                .WithDamage(explosionDamage, explosionDamage)
                .SetScale(transform.localScale.x);
            //血量为0，直接消失
            Close();
        }
    }
}
