using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;

public class RollStoneExplosion : Explosion
{
    protected override void PlayFX()
    {
        Module.LoadController<AudioController>().PlaySpellSound(AduioConst.石头爆炸, 0.09f);
    }
}
