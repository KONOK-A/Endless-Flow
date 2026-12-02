using UnityEngine;
using XFGameFramework.SkillSystem;
using Games.MainModule.Scripts.Utility;

public class TreeSkill : SkillBase
{
    private MagicSkillData MagicSkillData => SkillData as MagicSkillData;
    protected override void OnRelease()
    {
        base.OnRelease();
        //根据数量释放数棵树
        var tower = Releaser as MagicTower;
        if (tower != null)
        {
            var proficiency = tower.Module.LoadController<MagicController>().GetCurMagicItem(MagicSkillData.id)
                .proficiency;
            var count = MagicSkillData.releaseCount[proficiency];

            for (int i = 0; i < count; i++)
            {
                int angle = Random.Range(0, 360);
                var tree = tower.Module.LoadView<Tree>(null, MagicSkillData, proficiency);
                var rotation = tree.transform.localEulerAngles;
                rotation.z = angle;
                tree.transform.localEulerAngles = rotation;
                tree.DisableMove().Position2D(tower.Position2D());
            }
        }
    }
}
