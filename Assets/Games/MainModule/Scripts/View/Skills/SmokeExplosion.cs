using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework;

public class SmokeExplosion : Explosion
{
    private SpellEffectValues _effects;

    public override void OnLoaded(params object[] param)
    {
        _effects = SpellEffectValues.FromViewArgs(Module, param);
        base.OnLoaded(param);
    }

    protected override void OnAnimationFinished()
    {
        if (_effects == null || Module?.LoadController<GameController>().IsBattleActive != true) return;

        LeaveSmoke(Module, this.Position2D(), _effects);
    }

    internal static void LeaveSmoke(Module module, Vector2 position, SpellEffectValues effects)
    {
        var smoke = SpellViewLoader.TryLoad<Smoke>(module, effects: effects);
        if (!smoke) return;
        smoke.Position2D(position).SetScale(effects.Range);
        smoke.StartEffects();
    }
}
