using XFGameFramework.SkillSystem;
using Games.MainModule.Scripts.Utility;

public class CirrusSkill : SkillBase
{
    private MagicSkillData MagicSkillData => SkillData as MagicSkillData;
    protected override void OnRelease()
    {
        base.OnRelease();
        //生成的藤蔓
        var tower = Releaser as MagicTower;
        if (tower != null)
        {
            var cirrus = tower.Module.LoadView<Cirrus>(null,MagicSkillData);
            cirrus.Position2D(tower.Position2D()).DisableMove();
            cirrus.StartEffects();
        }
    }
}
