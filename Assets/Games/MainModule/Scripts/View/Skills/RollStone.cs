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
    private float _timer;
    protected override int MagicID => 1008;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        Module.LoadController<AudioController>().PlaySound(AduioConst.地震);
        _hp = MagicSkillData.skillValue2[Proficiency - 1];
        _hpMax = _hp;
        animator.SetInteger(AnimType, 0);
        _timer = 0f;
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= 1.5f)
        {
            TakeDamage(_hpMax);
            _timer = 0f;
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.CompareTag("Enemy") && other.collider.TryGetComponent<EnemyBase>(out var enemy))
        {
            //伤害一次敌人
            enemy.TakeDamage(MagicSkillData.skillValue1[Proficiency - 1]);
        }
    }
    public override void TakeDamage(float damage)
    {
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
            
            //显示一个爆炸效果 效果中造成伤害
            Module.LoadView<Explosion>("RollStoneExplosion")
                .Position2D(transform.Position2D())
                .WithDamage(MagicSkillData.skillValue1[Proficiency + 5 - 1],
                    MagicSkillData.skillValue1[Proficiency + 5 - 1])
                .SetScale(transform.localScale.x);
            _hp = 0;
            //血量为0，直接消失
            Close();
        }
    }
}
