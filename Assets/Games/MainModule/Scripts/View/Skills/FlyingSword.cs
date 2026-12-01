using UnityEngine;
using Games.MainModule.Scripts.Utility;
using XFGameFramework;

public class FlyingSword : MagicObject
{
    public TrailRenderer trailRenderer;
    public float rotateAngle;
    private EnemyBase _target;
    protected override int MagicID => 1009;
    
    public FlyingSword SetTarget(EnemyBase target)
    {
        _target = target;
        return this;
    }

    public override MagicObject SetMove(Vector2 dir, float speed)
    {
        transform.up = -dir.normalized;
        return base.SetMove(dir, speed);
    }

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        //根据熟练度设置存在时间
        TimerManager.DelayInvoke(gameObject, Close, MagicSkillData.durations[Proficiency - 1], ignoreTimeScale: false);
        trailRenderer.Clear();
    }

    private void Update()
    {

        if (_target == null || (_target != null && _target.IsDead))
        {
            _target = EnemyGenerator.GetClosestEnemy();
        }

        if (!_target) return;
        var targetDir = transform.DirectionTo(_target).normalized;
        var currentAngle = Direction.ToAngle();
        var angle = Vector2.SignedAngle(Direction, targetDir);
        var sign = Mathf.Sign(angle);
        currentAngle += sign * Time.deltaTime * rotateAngle;
        Direction = currentAngle.AngleToDirection2D().normalized;
        transform.up = -Direction;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") && other.TryGetComponent<EnemyBase>(out var enemy))
        {
            //造成一次伤害
            enemy.TakeDamage(MagicSkillData.skillValue1[Proficiency - 1]);
        }
    }
}
