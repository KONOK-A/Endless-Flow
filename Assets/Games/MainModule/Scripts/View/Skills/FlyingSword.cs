using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class FlyingSword : MagicObject
{
    public TrailRenderer trailRenderer;
    public float rotateAngle;
    private double _expiresAt;
    private double _coastUntil;
    
    public FlyingSword SetTarget(EnemyBase target)
    {
        SetTrackingTarget(target);
        return this;
    }

    public override MagicObject SetMove(Vector2 dir, float speed)
    {
        base.SetMove(dir, speed);
        SetFlightAngle(Direction.ToAngle() + 90f, initial: true);
        trailRenderer.Clear();
        return this;
    }

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        if (!rigidBody || !trailRenderer) throw new System.InvalidOperationException("飞剑缺少移动或剑迹组件。");
        _expiresAt = Time.timeAsDouble + Effects.Duration;
        _coastUntil = 0;
        trailRenderer.Clear();
    }

    public void SetExistTime(float lifetime)
    {
        _expiresAt = Time.timeAsDouble + lifetime;
        TimerManager.DelayInvoke(gameObject, FinishFlight, lifetime, ignoreTimeScale: false);
    }

    protected override void Steer()
    {
        if (Time.timeAsDouble < _coastUntil) return;
        var remainingReach = Speed * (float)System.Math.Max(0, _expiresAt - Time.timeAsDouble);
        var target = FindTrackingTarget(remainingReach, preferForward: true, turnRate: rotateAngle);
        if (target && TurnTowards(target, rotateAngle, 0.18f, escapeOrbit: true))
            SetFlightAngle(Direction.ToAngle() + 90f);
    }

    protected override void FixedUpdate()
    {
        if (IsMoving && Time.fixedTimeAsDouble >= _expiresAt)
            FinishFlight();
        base.FixedUpdate();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsCastActive && IsMoving && IsBattleActive && Time.fixedTimeAsDouble < _expiresAt &&
            EnemyBase.TryGetLivingEnemy(other, out var enemy))
        {
            if (IsTracking(enemy))
            {
                // Clear the body before bending toward the next opponent.
                _coastUntil = Time.timeAsDouble + 0.21;
                DropTrackingTarget(0.21f);
            }
            enemy.TakeDamage(Effects.Value1);
            Module.LoadController<AudioController>().PlaySpellSound(AduioConst.剑声, 0.13f, 0.24f);
        }
    }

    private void FinishFlight()
    {
        if (!IsMoving) return;
        DisableMove();
        FadeField(0.13f);
    }
}
