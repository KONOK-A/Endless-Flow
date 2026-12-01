using XFGameFramework.SkillSystem;
using Games.MainModule.Scripts.Utility;

public class CobWallSkill : SkillBase
{
    private MagicSkillData MagicSkillData => SkillData as MagicSkillData;
    protected override void OnRelease()
    {
        base.OnRelease();
        //生成一个土墙
        var tower = Releaser as MagicTower;
        if (tower != null)
        {
            var cobWall = tower.Module.LoadView<CobWall>(null,MagicSkillData);
            cobWall.DisableMove().Position2D(tower.Position2D());
        }
    }
}
