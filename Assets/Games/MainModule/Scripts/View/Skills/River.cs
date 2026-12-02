using System.Collections.Generic;
using Games.MainModule.Scripts.Const;
using XFGameFramework;
using XFGameFramework.Overlap;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class River : MagicObject
{
    public OverlapCircle2D overlapCircle;
    private Timer _holdTimer;
    private Timer _entryTimer;
    private HashSet<(EnemyBase Enemy, int SpawnVersion)> _inside = new();
    private HashSet<(EnemyBase Enemy, int SpawnVersion)> _detected = new();

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        overlapCircle.Running = false;
        Module.LoadController<AudioController>().PlaySound(AduioConst.地震);
        _holdTimer = TimerManager.RepeatInvoke(gameObject, () => TieEnemies(refreshExisting: true), 1f, ignoreTimeScale: false);
        _entryTimer = TimerManager.RepeatInvoke(gameObject, () => TieEnemies(refreshExisting: false),
            1f / overlapCircle.DetectionNumber, ignoreTimeScale: overlapCircle.UpdateMode == OverlapUpdateMode.UnscaledTime);
        //根据熟练度设置存在时间
        TimerManager.DelayInvoke(gameObject, Close, MagicSkillData.durations[ProficiencyIndex], ignoreTimeScale: false);
    }

    internal void StartEffects()
    {
        TieEnemies(refreshExisting: true);
    }

    private void TieEnemies(bool refreshExisting)
    {
        if (!IsCastActive || !IsBattleActive || !RefreshOverlap(overlapCircle)) return;

        foreach (var hit in overlapCircle.Results)
        {
            if (!EnemyBase.TryGetLivingEnemy(hit.collider, out var enemy))
                continue;

            var target = (enemy, enemy.SpawnVersion);
            if (_detected.Add(target) && (refreshExisting || !_inside.Contains(target)))
                enemy.SetHold(MagicSkillData.skillValue1[ProficiencyIndex]);
        }
        _inside.Clear();
        (_inside, _detected) = (_detected, _inside);
    }
    public override void Close()
    {
        _holdTimer?.Abort();
        _holdTimer = null;
        _entryTimer?.Abort();
        _entryTimer = null;
        _inside.Clear();
        _detected.Clear();
        if (overlapCircle)
            overlapCircle.Results.Clear();
        base.Close();
    }
}
