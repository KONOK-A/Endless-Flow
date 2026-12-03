using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using Games.MainModule.Scripts.Utility;

public class RollStone : MagicObject
{
    internal const string ExplosionAsset = nameof(RollStoneExplosion);
    private static readonly int AnimType = Animator.StringToHash("AnimType");
    public Animator animator;
    private float _hp;
    private float _hpMax;
    private float _remainingLifetime;
    private bool _detonated;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        if (!animator || !rigidBody) throw new System.InvalidOperationException("滚石缺少移动或动画组件。");
        _hp = Effects.Value2;
        _hpMax = _hp;
        animator.SetInteger(AnimType, 0);
        _remainingLifetime = Effects.Duration;
        _detonated = false;
    }

    internal void StartEffects() => Module.LoadController<AudioController>().PlaySpellSound(AduioConst.地震);

    private void Update()
    {
        if (!IsCastActive || !IsBattleActive) return;
        _remainingLifetime -= Time.deltaTime;
        if (_remainingLifetime <= 0f)
            TakeDamage(_hpMax);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (!IsCastActive || _detonated || !IsBattleActive) return;
        if (EnemyBase.TryGetLivingEnemy(other.collider, out var enemy))
        {
            //伤害一次敌人
            enemy.TakeDamage(Effects.Value1);
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("Map"))
            Detonate();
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
            Detonate();
    }

    private void Detonate()
    {
        _detonated = true;
        _hp = 0f;
        DisableMove();
        var position = FlightPosition;
        var scale = transform.localScale.x;
        var damage = Effects.BlastDamage;
        var explosion = SpellViewLoader.TryLoad<Explosion>(Module, ExplosionAsset);
        if (explosion)
        {
            explosion.Position2D(position).WithDamage(damage, damage).SetScale(scale);
        }
        Close();
    }
}
