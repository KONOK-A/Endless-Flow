
using UnityEngine;
using Games.MainModule.Scripts.Utility;
using XFGameFramework;

public class SmokeShell : MagicObject
{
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
        if (IsCastActive && IsBattleActive && EnemyBase.TryGetLivingEnemy(other.collider, out _))
        {
            //显示一个爆炸效果 效果中造成伤害
            var damage = MagicSkillData.skillValue1[ProficiencyIndex];
            var explosion = Module.LoadView<SmokeExplosion>(null, MagicSkillData, ProficiencyIndex)
                .Position2D(transform.Position2D()).WithDamage(damage, damage);
            explosion.SetScale(MagicSkillData.range[ProficiencyIndex]);
            Close();
        }
    }
    
}
