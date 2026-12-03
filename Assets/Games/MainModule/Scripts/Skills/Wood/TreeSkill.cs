using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using Games.MainModule.Scripts.Utility;

public class TreeSkill : BattleSpell
{
    private protected override void Prepare(SpellCast cast)
    {
        int count = cast.Effects.Count;
        for (int i = 0; i < count; i++)
        {
            int angle = Random.Range(0, 360);
            var tree = cast.Load<Tree>().Position2D(cast.Origin);
            tree.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            cast.StartWith(tree.StartEffects);
        }
        cast.StartWith(() => cast.Tower.Module.LoadController<AudioController>().PlaySpellSound(AduioConst.生长));
    }
}
