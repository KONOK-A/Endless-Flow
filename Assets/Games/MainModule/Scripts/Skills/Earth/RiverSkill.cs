using XFGameFramework.SkillSystem;
using Games.MainModule.Scripts.Utility;

public class RiverSkill : SkillBase
{
    private MagicSkillData MagicSkillData => SkillData as MagicSkillData;
    protected override void OnRelease()
    {
        base.OnRelease();
        //生成一片迷雾
        var tower = Releaser as MagicTower;
        if (tower != null)
        {
            var river = tower.Module.LoadView<River>(null, MagicSkillData);
            river.DisableMove().Position2D(tower.Position2D());
            //回血
            var proficiency = tower.Module.LoadController<MagicController>().GetCurMagicItem(MagicSkillData.id)
                .proficiency;
            tower.Module.LoadController<TowerController>()
                .AddTowerHpByPercentage(MagicSkillData.skillValue2[proficiency - 1]);
        }
    }
}
