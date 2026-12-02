using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class SilverSword : MagicObject
{
    public TrailRenderer trailRenderer;
    public SilverSword SetExistTime(float time)
    {
        TimerManager.DelayInvoke(gameObject, Close, time, ignoreTimeScale: false);
        Module.LoadController<AudioController>().PlaySound(AduioConst.剑声);
        return this;
    }

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        trailRenderer.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsCastActive && EnemyBase.TryGetLivingEnemy(other, out var enemy))
        {
            //造成一次伤害
            enemy.TakeDamage(MagicSkillData.skillValue1[ProficiencyIndex]);
        }
    }

    public override MagicObject SetMove(Vector2 dir, float speed)
    {
        transform.up = -dir;
        return base.SetMove(dir, speed);
    }
    
    
}
