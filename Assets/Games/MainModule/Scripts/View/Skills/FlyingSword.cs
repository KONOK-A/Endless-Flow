using UnityEngine;
using XFGameFramework;

public class FlyingSword : MagicObject
{
    public TrailRenderer trailRenderer;
    public float rotateAngle;
    
    public FlyingSword SetTarget(EnemyBase target)
    {
        SetTrackingTarget(target);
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
        TimerManager.DelayInvoke(gameObject, Close, MagicSkillData.durations[ProficiencyIndex], ignoreTimeScale: false);
        trailRenderer.Clear();
    }

    private void Update()
    {

        var target = GetTrackingTarget();
        if (target && TurnTowards(target, rotateAngle))
            transform.up = -Direction;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsCastActive && EnemyBase.TryGetLivingEnemy(other, out var enemy))
        {
            //造成一次伤害
            enemy.TakeDamage(MagicSkillData.skillValue1[ProficiencyIndex]);
        }
    }
}
