using System.Collections;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;

public class SmokeShellSkill : BattleSpell
{
    private const float Radius = 0.6f;
    private const float DurAngle = 12;

    private protected override void Prepare(SpellCast cast)
    {
        var angle = Random.Range(0, 360);
        var effect = cast.Effects;
        for (int i = 2; i >= -2; i--)
        {
            var shell = cast.Load<SmokeShell>();
            Launch(shell, cast.Origin, angle + DurAngle * i, effect.Range);
            cast.StartWith(() => shell.SetExistTime(5f));
        }
        cast.StartWith(() =>
        {
            var tower = cast.Tower;
            tower.Module.LoadController<AudioController>().PlaySpellSound(AduioConst.枪声);
            tower.StartCoroutine(StartSpawn(tower, effect));
        });
    }

    private static IEnumerator StartSpawn(MagicTower tower, SpellEffectValues effect)
    {
        var game = tower.Module.LoadController<GameController>();
        var started = Time.timeAsDouble;
        for (var wave = 1; wave < effect.Count; wave++)
        {
            double next = started + 0.5 * wave;
            while (Time.timeAsDouble + 0.000001 < next)
                yield return null;
            if (!game.IsBattleActive) yield break;

            var angle = Random.Range(0, 360);
            var origin = tower.Position2D();
            bool launched = false;
            for (int i = 2; i >= -2; i--)
            {
                var shell = SpellViewLoader.TryLoad<SmokeShell>(tower.Module, effects: effect);
                if (!shell) break;
                Launch(shell, origin, angle + DurAngle * i, effect.Range);
                shell.SetExistTime(5f);
                launched = true;
            }
            if (launched)
                tower.Module.LoadController<AudioController>().PlaySpellSound(AduioConst.枪声);
        }
    }

    private static void Launch(SmokeShell shell, Vector2 origin, float angle, float scale)
    {
        var direction = angle.AngleToDirection2D();
        shell.Position2D(origin + Radius * direction).SetMove(direction, 5f).SetScale(scale);
    }
}
