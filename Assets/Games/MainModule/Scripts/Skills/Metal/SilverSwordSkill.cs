

using System.Linq;
using UnityEngine.SceneManagement;
using XFGameFramework;
using XFGameFramework.SkillSystem;
using Games.MainModule.Scripts.Utility;

public class SilverSwordSkill : SkillBase
{
    private MagicSkillData MagicSkillData => SkillData as MagicSkillData;
    
    protected override void OnRelease()
    {
        base.OnRelease();
        //生成一个银剑
        var tower = Releaser as MagicTower;
        if (tower != null)
        {
            var target = EnemyGenerator.GetClosestEnemy();
            if(target == null) return;
            var dir = tower.DirectionTo(target);
            var proficiency = tower.Module.LoadController<MagicController>().GetCurMagicItem(MagicSkillData.id)
                .proficiency;
            var fireBall = tower.Module.LoadView<SilverSword>(null, MagicSkillData, proficiency);
            fireBall.SetExistTime(5)
                .SetScale(MagicSkillData.range[proficiency])
                .SetMove(dir, 5)
                .Position2D(tower.Position2D());
        }
    }
}
