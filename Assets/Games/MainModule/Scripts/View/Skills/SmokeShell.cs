
using UnityEngine;
using Games.MainModule.Scripts.Utility;
using XFGameFramework;

public class SmokeShell : MagicObject
{
    protected override int MagicID => 1012;


    public SmokeShell SetExistTime(float time)
    {
        TimerManager.DelayInvoke(gameObject, Close, time, ignoreTimeScale: false);
        return this;
    }
    
    public override MagicObject SetMove(Vector2 dir, float speed)
    {
        transform.right = dir.normalized;
        return base.SetMove(dir, speed);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.transform.CompareTag("Enemy") && other.collider.TryGetComponent<EnemyBase>(out _))
        {
            //显示一个爆炸效果 效果中造成伤害
            var explosion = Module.LoadView<SmokeExplosion>()
                .SetMagicData(MagicSkillData, Proficiency).Position2D(transform.Position2D())
                .WithDamage(MagicSkillData.skillValue1[Proficiency - 1], MagicSkillData.skillValue1[Proficiency - 1]);
            explosion?.SetScale(MagicSkillData.range[Proficiency - 1]);
            Close();
        }
    }
    
}
