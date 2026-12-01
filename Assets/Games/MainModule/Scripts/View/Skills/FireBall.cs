using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class FireBall : MagicObject
{
    private EnemyBase _target;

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
        _target = target;
        return this;
    }

    private void Update()
    {
        if ((_target != null && _target.IsDead) || (_target == null))
        {
            _target = EnemyGenerator.GetClosestEnemy();
        }

        //火球追踪目标
        if (!_target) return;
        var targetDir = transform.DirectionTo(_target).normalized;
        var currentAngle = Direction.ToAngle();
        var angle = Vector2.SignedAngle(Direction, targetDir);
        var sign = Mathf.Sign(angle);
        currentAngle += sign * Time.deltaTime * 90f;
        Direction = currentAngle.AngleToDirection2D().normalized;
        transform.right = Direction;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.transform.CompareTag("Enemy") && other.collider.TryGetComponent<EnemyBase>(out _))
        {
            //显示一个爆炸效果 效果中造成伤害
            var explosion = Module.LoadView<Explosion>("FireBallExplosion").Position2D(transform.Position2D())
                .WithDamage(MagicSkillData.skillValue1[Proficiency - 1], MagicSkillData.skillValue1[Proficiency - 1]);
            explosion.SetScale(transform.localScale.x);
            Close();
        }
    }

    protected override int MagicID => 1001;
}
