

using Unity.VisualScripting;
using XFGameFramework.SkillSystem;
using Games.MainModule.Scripts.Utility;

public class PoisonFlowerSkill : SkillBase
{
    private MagicSkillData MagicSkillData => SkillData as MagicSkillData;
    protected override void OnRelease()
    {
        base.OnRelease();
        //根据数量释放数朵毒花
        var tower = Releaser as MagicTower;
        if (tower != null)
        {
            var proficiency = tower.Module.LoadController<MagicController>().GetCurMagicItem(MagicSkillData.id)
                .proficiency;
            var count = MagicSkillData.releaseCount[proficiency];
            var posList = RandomPosGenerater.GetRandomPositionsInCircle(6,tower.Position2D(), count);
            foreach (var pos in posList)
            {
                var flower = tower.Module.LoadView<PoisonFlower>(null, MagicSkillData, proficiency);
                flower.DisableMove().Position2D(pos).SetScale(MagicSkillData.range[proficiency]);
                flower.StartEffects();
            }
        }
    }
}
