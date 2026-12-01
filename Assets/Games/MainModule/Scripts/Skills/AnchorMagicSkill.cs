using System.Reflection;
using XFGameFramework.SkillSystem;
using Games.MainModule.Scripts.Utility;

public class AnchorMagicSkill : SkillBase
{
    private MagicSkillData MagicSkillData => SkillData as MagicSkillData;
    
    protected override void OnRelease()
    {
        base.OnRelease();
        //先生成一个法阵
        var tower = Releaser as MagicTower;
        if (tower != null)
        {
            tower.Module.LoadView<AnchorMagic>().Position2D(tower.Position2D());
        }
    }
}
