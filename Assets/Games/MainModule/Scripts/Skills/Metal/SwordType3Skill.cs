using XFGameFramework.SkillSystem;
using Games.MainModule.Scripts.Utility;

public class SwordType3Skill : SkillBase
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
            var count = MagicSkillData.releaseCount[proficiency];
            var targets = EnemyGenerator.GetClosestEnemies(count);
            if (targets is not { Count: > 0 }) return;
            foreach (var enemy in targets)
            {
                enemy?.SetHold(0.35f);
                tower.Module.LoadView<SwordType3>(null, MagicSkillData).DisableMove()
                    .Position2D(enemy.Position2D()).SetScale(MagicSkillData.range[proficiency]);
            }
        }
    }
}
