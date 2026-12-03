using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class FireBall : MagicObject
{
    internal const string ExplosionAsset = "FireBallExplosion";
    private Collider2D _collision;
    private bool _finished;
    private double _expiresAt;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _collision ??= GetComponent<Collider2D>();
        if (!rigidBody || !_collision) throw new System.InvalidOperationException("团焰缺少碰撞组件。");
        _collision.enabled = true;
        _finished = false;
        _expiresAt = 0;
    }

    public FireBall SetExistTime(float time)
    {
        _expiresAt = Time.timeAsDouble + time;
        TimerManager.DelayInvoke(gameObject, Extinguish, time, ignoreTimeScale: false);
        Module.LoadController<AudioController>().PlaySpellSound(AduioConst.火焰);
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

    public override MagicObject SetMove(Vector2 direction, float speed)
    {
        base.SetMove(direction, speed);
        SetFlightAngle(Direction.ToAngle(), initial: true);
        return this;
    }

    protected override void Steer()
    {
        float remainingReach = Speed * (float)System.Math.Max(0, _expiresAt - Time.fixedTimeAsDouble);
        var target = FindTrackingTarget(remainingReach, preferForward: false);
        if (target && TurnTowards(target, 90f, 0.12f, escapeOrbit: true))
            SetFlightAngle(Direction.ToAngle());
    }

    protected override void FixedUpdate()
    {
        if (IsMoving && Time.fixedTimeAsDouble >= _expiresAt)
            Extinguish();
        base.FixedUpdate();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (!IsCastActive || !IsBattleActive || _finished || Time.fixedTimeAsDouble >= _expiresAt) return;
        if (EnemyBase.TryGetLivingEnemy(other.collider, out _))
        {
            _finished = true;
            var damage = Effects.Value1;
            var explosion = SpellViewLoader.TryLoad<Explosion>(Module, ExplosionAsset);
            if (explosion)
            {
                explosion.Position2D(FlightPosition).WithDamage(damage, damage);
                explosion.SetScale(transform.localScale.x);
            }
            Close();
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("Map"))
        {
            Extinguish();
        }
    }

    private void Extinguish()
    {
        if (_finished) return;
        _finished = true;
        _collision.enabled = false;
        DisableMove();
        FadeField(0.13f);
    }
}
