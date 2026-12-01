using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using Games.MainModule.Scripts.Utility;

public class SmokeExplosion : Explosion
{
    private MagicSkillData _magicSkillData;
    private int _proficiency;

    protected override void PlayFX()
    {
        Module.LoadController<AudioController>().PlaySound(AduioConst.火焰爆炸);
    }

    public SmokeExplosion SetMagicData(MagicSkillData magicData,int proficiency)
    {
        _magicSkillData = magicData;
        _proficiency = proficiency - 1;
        Debug.Log(_proficiency + "SmokeExplosion");
        return this;
    }
    public override void Close()
    {
        //生成一片烟雾
        Module.LoadView<Smoke>(null, _magicSkillData).DisableMove().Position2D(transform.position)
            .SetScale(_magicSkillData.range[_proficiency]);
        base.Close();
    }
}
