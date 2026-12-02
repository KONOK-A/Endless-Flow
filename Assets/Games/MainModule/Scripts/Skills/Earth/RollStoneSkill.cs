using System.Linq;
using UnityEngine.SceneManagement;
using XFGameFramework;
using XFGameFramework.SkillSystem;
using Games.MainModule.Scripts.Utility;

public class RollStoneSkill : SkillBase
{
    private MagicSkillData MagicSkillData => SkillData as MagicSkillData;
    protected override void OnRelease()
    {
        base.OnRelease();
        //生成一个滚石
        var tower = Releaser as MagicTower;
        if (tower != null)
        {
            var target = EnemyGenerator.GetClosestEnemy();
            if(target == null) return;
            var dir = tower.DirectionTo(target);
            var proficiency = tower.Module.LoadController<MagicController>().GetCurMagicItem(MagicSkillData.id)
                .proficiency;
            var stone = tower.Module.LoadView<RollStone>(null, MagicSkillData, proficiency);
            stone.SetMove(dir, 4f).Position2D(tower.Position2D()).SetScale(MagicSkillData.range[proficiency]);
        }
    }
}
