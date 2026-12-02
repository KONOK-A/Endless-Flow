using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;

public class WaterWave : MagicObject
{
    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        Module.LoadController<AudioController>().PlaySound(AduioConst.水浪掀);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (IsCastActive && EnemyBase.TryGetLivingEnemy(other.collider, out var enemy))
        {
            //伤害一次敌人
            enemy.TakeDamage(MagicSkillData.skillValue1[ProficiencyIndex]);
        }
    }
    
}
