using System;
using System.Collections.Generic;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;

public class SwordType3Skill : BattleSpell
{
    private readonly List<EnemyBase> _targets = new();
    internal override bool NeedsTarget => true;

    private protected override void Prepare(SpellCast cast)
    {
        EnemyGenerator.GetClosestEnemies(cast.Effects.Count, _targets, cast.Origin);
        var audio = cast.Tower.Module.LoadController<AudioController>();
        bool impactPlayed = false;
        Action playImpact = () =>
        {
            if (impactPlayed) return;
            impactPlayed = true;
            audio.PlaySpellSound(AduioConst.剑击);
        };
        foreach (var enemy in _targets)
        {
            var mark = cast.Load<SwordType3>().Position2D(enemy.Position2D());
            mark.SetScale(cast.Effects.Range);
            var spawnVersion = enemy.SpawnVersion;
            cast.StartWith(() =>
            {
                if (enemy && enemy.SpawnVersion == spawnVersion)
                    enemy.SetHold(0.35f);
                mark.StartStrike(playImpact);
            });
        }
        _targets.Clear();
        cast.StartWith(() => audio.PlaySpellSound(AduioConst.剑阵));
    }
}
