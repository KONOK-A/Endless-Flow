using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class FireBall : MagicObject
{
    public FireBall SetExistTime(float time)
    {
        TimerManager.DelayInvoke(gameObject, Close, time, ignoreTimeScale: false);
        Module.LoadController<AudioController>().PlaySound(AduioConst.火焰);
        return this;
    }

    /// <summary>
    /// 当前运动方向
    /// </summary>
    public FireBall SetTarget(EnemyBase target)
    {
        SetTrackingTarget(target);
        return this;
    }

    private void Update()
    {
        var target = GetTrackingTarget();
        if (target && TurnTowards(target, 90f))
            transform.right = Direction;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (IsCastActive && IsBattleActive && EnemyBase.TryGetLivingEnemy(other.collider, out _))
        {
            //显示一个爆炸效果 效果中造成伤害
            var damage = MagicSkillData.skillValue1[ProficiencyIndex];
            var explosion = Module.LoadView<Explosion>("FireBallExplosion").Position2D(transform.Position2D())
                .WithDamage(damage, damage);
            explosion.SetScale(transform.localScale.x);
            Close();
        }
    }
}
