using XFGameFramework.SkillSystem;
using Games.MainModule.Scripts.Utility;

public class FireCloudSkill : SkillBase
{
    private MagicSkillData MagicSkillData => SkillData as MagicSkillData;

    protected override void OnRelease()
    {
        base.OnRelease();
        var tower = Releaser as MagicTower;
        if (tower != null)
        {
            var proficiency = tower.Module.LoadController<MagicController>().GetCurMagicItem(MagicSkillData.id)
                .proficiency;
            var target = EnemyGenerator.GetClosestEnemy();
            if(target == null) return;
            var fireCloud = tower.Module.LoadView<FireCloud>(null, MagicSkillData);
            var dir = tower.DirectionTo(target);
            fireCloud.SetMove(dir, 1f).Position2D(tower.Position2D()).SetScale(MagicSkillData.range[proficiency]);
        }
    }
}
