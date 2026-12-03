using System.Collections.Generic;
using Games.MainModule.Scripts.Const;
using XFGameFramework;
using XFGameFramework.Overlap;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class River : MagicObject
{
    public OverlapCircle2D overlapCircle;
    private Timer _entryTimer;
    private HashSet<(EnemyBase Enemy, int SpawnVersion)> _inside = new();
    private HashSet<(EnemyBase Enemy, int SpawnVersion)> _detected = new();

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        if (!overlapCircle || overlapCircle.DetectionNumber <= 0f)
            throw new System.InvalidOperationException("护城河缺少控制范围。");
        overlapCircle.Running = false;
    }

    internal void StartEffects()
    {
        ShowFieldEdge(overlapCircle.Radius, WaterInk);
        Module.LoadController<AudioController>().PlaySpellSound(AduioConst.地震);
        _entryTimer = TimerManager.RepeatInvoke(gameObject, HoldInside,
            1f / overlapCircle.DetectionNumber, ignoreTimeScale: false);
        TimerManager.DelayInvoke(gameObject, Finish, Effects.Duration, ignoreTimeScale: false);
        HoldInside();
    }

    private void HoldInside()
    {
        if (!IsCastActive || !IsBattleActive || !RefreshOverlap(overlapCircle)) return;

        foreach (var collider in OverlapColliders)
        {
            if (!EnemyBase.TryGetLivingEnemy(collider, out var enemy))
                continue;

            var target = (enemy, enemy.SpawnVersion);
            if (_detected.Add(target) && !_inside.Contains(target))
                enemy.SetRiverHold(this, true);
        }
        foreach (var target in _inside)
            if (target.Enemy && target.Enemy.SpawnVersion == target.SpawnVersion && !_detected.Contains(target))
                target.Enemy.SetRiverHold(this, false);
        _inside.Clear();
        (_inside, _detected) = (_detected, _inside);
    }
    private void Finish()
    {
        RemoveHolds();
        FadeField(0.22f);
    }

    private void RemoveHolds()
    {
        _entryTimer?.Abort();
        _entryTimer = null;
        foreach (var target in _inside)
            if (target.Enemy && target.Enemy.SpawnVersion == target.SpawnVersion)
                target.Enemy.SetRiverHold(this, false);
        _inside.Clear();
        _detected.Clear();
    }

    protected override void OnDisable()
    {
        RemoveHolds();
        base.OnDisable();
    }
}
