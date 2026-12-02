

using System.Collections;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework.SkillSystem;

public class FlyingSwordSkill : SkillBase
{
    private MagicSkillData MagicSkillData => SkillData as MagicSkillData;
    protected override void OnRelease()
    {
        base.OnRelease();
        //根据数量释放数把剑
        var tower = Releaser as MagicTower;
        if (tower != null)
        {
            var skillData = MagicSkillData;
            var proficiency = tower.Module.LoadController<MagicController>().GetCurMagicItem(skillData.id).proficiency;
            //生成剑阵
            tower.Module.LoadView<SwordFormation>().SetExistTime(skillData.durations[proficiency]).Position2D(tower.Position2D());
            tower.StartCoroutine(ReleaseCoroutine(tower, skillData, proficiency));
        }
    }

    private IEnumerator ReleaseCoroutine(MagicTower tower, MagicSkillData skillData, int proficiency)
    {
        var game = tower.Module.LoadController<GameController>();
        var count = skillData.releaseCount[proficiency];
        for (var i = 0; i < count; i++)
        {
            if (!game.IsBattleActive) yield break;

            var target = EnemyGenerator.GetClosestEnemy();
            if (target && !target.IsAlive)
                target = null;
            var sword = tower.Module.LoadView<FlyingSword>(null, skillData, proficiency);

            if (sword)
            {
                var dir = target ? tower.DirectionTo(target) : Random.insideUnitCircle.normalized;
                sword.Position2D(tower.Position2D()).SetTarget(target).SetMove(dir, 5)
                    .SetScale(skillData.range[proficiency]);
            }
            yield return new WaitForSeconds(0.2f);
        }
    }
    
}
