

using System.Collections;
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
            var proficiency = tower.Module.LoadController<MagicController>().GetCurMagicItem(MagicSkillData.id)
                .proficiency;
            //生成剑阵
            tower.Module.LoadView<SwordFormation>().SetExistTime(MagicSkillData.durations[proficiency]).Position2D(tower.Position2D());
            
            var count = MagicSkillData.releaseCount[proficiency];
            tower.StartCoroutine(ReleaseCoroutine(tower, count, proficiency));
        }
    }

    private IEnumerator ReleaseCoroutine(MagicTower tower, int count, int proficiency)
    {
        
        
        for (int i = 0; i < count; i++)
        {
            var target = EnemyGenerator.GetClosestEnemy();

            if (target != null)
            {
                var sword = tower.Module.LoadView<FlyingSword>(null, MagicSkillData);
                var dir = tower.DirectionTo(target);
                if (sword != null)
                {
                    sword.Position2D(tower
                            .Position2D()).SetTarget(target).SetMove(dir, 5)
                        .SetScale(MagicSkillData.range[proficiency]);
                }
            }
            else
            {
                var sword = tower.Module.LoadView<FlyingSword>(null, MagicSkillData);
                var dir = Random.insideUnitCircle.normalized;
                if (sword != null)
                {
                    sword.Position2D(tower
                            .Position2D())
                        .SetTarget(target)
                        .SetMove(dir, 5)
                        .SetScale(MagicSkillData.range[proficiency]);
                }
            }
            yield return new WaitForSeconds(0.2f);
        }
    }
    
}
