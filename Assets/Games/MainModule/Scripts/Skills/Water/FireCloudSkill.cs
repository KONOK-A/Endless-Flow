using XFGameFramework.SkillSystem;
using Games.MainModule.Scripts.Utility;
using XFABManager;

public class FireCloudSkill : SkillBase
{
    private MagicSkillData MagicSkillData => SkillData as MagicSkillData;

    protected override void OnAdd()
    {
        base.OnAdd();
        if (Releaser is MagicTower tower)
        {
            // Queue the two prefab loads when learned or restored, without spawning effects.
            var project = tower.Module.ProjectName;
            GameObjectLoader.Preload(project, nameof(FireCloud));
            GameObjectLoader.Preload(project, FireCloudExplosion.AssetNameInBundle);
        }
    }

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
            var fireCloud = tower.Module.LoadView<FireCloud>(null, MagicSkillData, proficiency);
            var dir = tower.DirectionTo(target);
            fireCloud.SetTarget(target).SetMove(dir, 1f).Position2D(tower.Position2D())
                .SetScale(MagicSkillData.range[proficiency]);
            fireCloud.StartEffects();
        }
    }
}
