using XFGameFramework.SkillSystem;
using Games.MainModule.Scripts.Utility;

public class FireFieldSkill : SkillBase
{
    private MagicSkillData MagicSkillData => SkillData as MagicSkillData;
    protected override void OnRelease()
    {
        base.OnRelease();
        //生成一片火域
        var tower = Releaser as MagicTower;
        if (tower != null)
        {
            
            var proficiency = tower.Module.LoadController<MagicController>().GetCurMagicItem(MagicSkillData.id)
                .proficiency;
            var field = tower.Module.LoadView<FireField>(proficiency >= 3 ? "FireFieldBig" : "FireField", null,
                MagicSkillData, proficiency);

            field.DisableMove().Position2D(tower.Position2D());
            field.StartEffects();
        }
    }
}
