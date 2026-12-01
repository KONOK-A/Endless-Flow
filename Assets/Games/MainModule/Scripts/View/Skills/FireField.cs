using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.Overlap;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;


public class FireField : MagicObject
{
    public OverlapCircle2D overlapCircle;
    protected override int MagicID => 1007;
    private Timer _damageTimer;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        Module.LoadController<AudioController>().PlaySound(AduioConst.火焰);
        _damageTimer = TimerManager.RepeatInvoke(gameObject, HurtEnemies, 1f, ignoreTimeScale: false);
        TimerManager.DelayInvoke(gameObject, Close, MagicSkillData.durations[Proficiency - 1], ignoreTimeScale: false);
        //生成时就造成一次伤害
        HurtEnemies();
    }
    
    private void HurtEnemies()
    {
        foreach (var hit in overlapCircle.Results)
        {
            if (hit.collider.TryGetComponent<EnemyBase>(out var enemy))
            {
                enemy.TakeDamage(MagicSkillData.skillValue1[Proficiency - 1]);
            }
        }
    }

    public override void Close()
    {
        _damageTimer?.Abort();
        base.Close();
    }
    
}
