using System.Collections;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework.SkillSystem;

public class SmokeShellSkill  : SkillBase
{
    private const float Radius = 0.6f;
    private const float DurAngle = 12;


    private MagicSkillData MagicSkillData => SkillData as MagicSkillData;
    
    protected override void OnRelease()
    {
        base.OnRelease();
        if (Releaser is MagicTower tower && tower != null)
            tower.StartCoroutine(StartSpawn(tower));
    }

    private IEnumerator StartSpawn(MagicTower tower)
    {
        var proficiency = tower.Module.LoadController<MagicController>().GetCurMagicItem(MagicSkillData.id)
            .proficiency;
        var count = MagicSkillData.releaseCount[proficiency];
        for (var j = 0; j < count; j++)
        {
            //射击误差，随便偏移点角度
            var angle = Random.Range(0, 360);
            var originPos = tower.Position2D();
            for (var i = 5 / 2; i >= -5 / 2; i--)
            {
                var angle1 = angle + DurAngle * i;
                var dir1 = angle1.AngleToDirection2D().normalized;
                var pos1 = originPos + Radius * dir1;
                var smokeShell = tower.Module.LoadView<SmokeShell>(null, MagicSkillData);
                smokeShell.SetExistTime(5).SetMove(dir1, 5).Position2D(pos1)
                    .SetScale(MagicSkillData.range[proficiency]);
            }
            tower.Module.LoadController<AudioController>().PlaySound(AduioConst.枪声);
            yield return new WaitForSeconds(0.5f);
        }
    }
}
