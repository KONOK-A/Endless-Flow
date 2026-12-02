

using System.Linq;
using UnityEngine.SceneManagement;
using XFGameFramework;
using XFGameFramework.SkillSystem;
using Games.MainModule.Scripts.Utility;

public class MistySkill : SkillBase
{
    private MagicSkillData MagicSkillData => SkillData as MagicSkillData;
    protected override void OnRelease()
    {
        base.OnRelease();
        //生成一片迷雾
        var tower = Releaser as MagicTower;
        if (tower != null)
        {
            var target = EnemyGenerator.GetClosestEnemy();
            if(target == null) return;
            var proficiency = tower.Module.LoadController<MagicController>().GetCurMagicItem(MagicSkillData.id)
                .proficiency;
            var misty = tower.Module.LoadView<Misty>(null, MagicSkillData, proficiency);
            misty.SetScale(MagicSkillData.range[proficiency]).DisableMove().Position2D(target.Position2D());
            misty.StartEffects();
        }
    }
}
