
using UnityEngine;
using Games.MainModule.Scripts.Utility;
using XFGameFramework;

public class SmokeShell : MagicObject
{
    private bool _finished;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        if (!rigidBody) throw new System.InvalidOperationException("硝烟弹缺少移动组件。");
        _finished = false;
    }

    public SmokeShell SetExistTime(float time)
    {
        TimerManager.DelayInvoke(gameObject, Close, time, ignoreTimeScale: false);
        return this;
    }
    
    public override MagicObject SetMove(Vector2 dir, float speed)
    {
        base.SetMove(dir, speed);
        SetFlightAngle(Mathf.Atan2(Direction.y, Direction.x) * Mathf.Rad2Deg, initial: true);
        return this;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (!IsCastActive || !IsBattleActive || _finished) return;
        if (EnemyBase.TryGetLivingEnemy(other.collider, out _))
        {
            _finished = true;
            var damage = Effects.Value1;
            var explosion = SpellViewLoader.TryLoad<SmokeExplosion>(Module, effects: Effects);
            if (explosion)
            {
                explosion.Position2D(FlightPosition).WithDamage(damage, damage);
                explosion.SetScale(Effects.Range);
            }
            Close();
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("Map"))
        {
            _finished = true;
            SmokeExplosion.LeaveSmoke(Module, FlightPosition, Effects);
            Close();
        }
    }
    
}
