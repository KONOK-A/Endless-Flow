using XFGameFramework.SkillSystem;
using Games.MainModule.Scripts.Utility;

public class WaterWaveSkill : SkillBase
{
    private MagicSkillData MagicSkillData => SkillData as MagicSkillData;
    protected override void OnRelease()
    {
        base.OnRelease();
        //生成一个水浪
        var tower = Releaser as MagicTower;
        if (tower != null)
        {
            var proficiency = tower.Module.LoadController<MagicController>().GetCurMagicItem(MagicSkillData.id)
                .proficiency;
            var waterWave = tower.Module.LoadView<WaterWave>(null, MagicSkillData, proficiency);
            waterWave.DisableMove().Position2D(tower.Position2D()).SetScale(MagicSkillData.range[proficiency]);
        }
    }
}
