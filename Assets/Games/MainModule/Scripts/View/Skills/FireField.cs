using Games.MainModule.Scripts.Const;
using XFGameFramework;
using XFGameFramework.Overlap;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;


public class FireField : MagicObject
{
    public OverlapCircle2D overlapCircle;
    private Timer _damageTimer;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        overlapCircle.Running = false;
        Module.LoadController<AudioController>().PlaySound(AduioConst.火焰);
        _damageTimer = TimerManager.RepeatInvoke(gameObject, HurtEnemies, 1f, ignoreTimeScale: false);
        TimerManager.DelayInvoke(gameObject, Close, MagicSkillData.durations[ProficiencyIndex], ignoreTimeScale: false);
    }

    internal void StartEffects()
    {
        HurtEnemies();
    }
    
    private void HurtEnemies()
    {
        if (!IsCastActive || !IsBattleActive || !RefreshOverlap(overlapCircle)) return;

        foreach (var hit in overlapCircle.Results)
        {
            if (EnemyBase.TryGetLivingEnemy(hit.collider, out var enemy))
                enemy.TakeDamage(MagicSkillData.skillValue1[ProficiencyIndex]);
        }
    }

    public override void Close()
    {
        _damageTimer?.Abort();
        _damageTimer = null;
        if (overlapCircle)
            overlapCircle.Results.Clear();
        base.Close();
    }
    
}
