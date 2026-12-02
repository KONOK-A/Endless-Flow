using System.Collections.Generic;
using XFGameFramework.SkillSystem;
using Games.MainModule.Scripts.Utility;

public class SwordType3Skill : SkillBase
{
    private readonly List<EnemyBase> _targets = new();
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
            var count = MagicSkillData.releaseCount[proficiency];
            EnemyGenerator.GetClosestEnemies(count, _targets);
            foreach (var enemy in _targets)
            {
                enemy?.SetHold(0.35f);
                tower.Module.LoadView<SwordType3>(null, MagicSkillData, proficiency).DisableMove()
                    .Position2D(enemy.Position2D()).SetScale(MagicSkillData.range[proficiency]);
            }
            _targets.Clear();
        }
    }
}
