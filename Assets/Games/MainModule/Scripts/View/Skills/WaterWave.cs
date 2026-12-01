using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;

public class WaterWave : MagicObject
{
    protected override int MagicID => 1010;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        Module.LoadController<AudioController>().PlaySound(AduioConst.水浪掀);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.CompareTag("Enemy") && other.collider.TryGetComponent<EnemyBase>(out var enemy))
        {
            //伤害一次敌人
            enemy.TakeDamage(MagicSkillData.skillValue1[Proficiency - 1]);
        }
    }
    
}
