using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.Overlap;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class FireCloud : SlowingMagicObject
{
    public OverlapCapsule2D overlapCapsule;
    private Timer _damageTimer;
    protected override OverlapBase2D SlowOverlap => overlapCapsule;

    public FireCloud SetTarget(EnemyBase target)
    {
        SetTrackingTarget(target);
        return this;
    }

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        Module.LoadController<AudioController>().PlaySound(AduioConst.岩浆流动);
        _damageTimer = TimerManager.RepeatInvoke(gameObject, HurtEnemies, 1f, ignoreTimeScale: false);
        //根据熟练度设置存在时间
        TimerManager.DelayInvoke(gameObject, Close, MagicSkillData.durations[ProficiencyIndex], ignoreTimeScale: false);
    }

    internal void StartEffects()
    {
        StartSlowing(MagicSkillData.skillValue2[ProficiencyIndex]);
        HurtEnemies();
    }

    private void HurtEnemies()
    {
        if (!IsCastActive || !IsBattleActive || !RefreshOverlap(overlapCapsule)) return;

        FireCloudExplosion burst = null;
        foreach (var hit in overlapCapsule.Results)
        {
            if (!EnemyBase.TryGetLivingEnemy(hit.collider, out var enemy)) continue;
            if (burst == null)
            {
                burst = Module.LoadView<FireCloudExplosion>(FireCloudExplosion.AssetNameInBundle);
                var damage = MagicSkillData.skillValue1[ProficiencyIndex];
                burst.WithDamage(damage, damage).SetScale(transform.localScale.x);
            }
            burst.AddCenter(enemy.Position2D());
        }
    }

    private void Update()
    {
        var target = GetTrackingTarget();
        if (target)
            Direction = this.DirectionTo(target).normalized;
    }

    public override void Close()
    {
        _damageTimer?.Abort();
        _damageTimer = null;
        base.Close();
    }
}
