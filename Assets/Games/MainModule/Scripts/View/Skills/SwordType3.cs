using System;
using Games.MainModule.Scripts.Utility;
using XFGameFramework;

public class SwordType3 : MagicObject
{
    internal void StartStrike(Action playImpact)
    {
        var castVersion = CastVersion;
        TimerManager.DelayInvoke(gameObject, () =>
        {
            if (!IsCastActive || !IsBattleActive || CastVersion != castVersion) return;
            var blade = SpellViewLoader.TryLoad<SwordMight>(Module, effects: Effects);
            if (!blade)
            {
                Close();
                return;
            }
            blade.Position2D(this.Position2D()).SetScale(transform.localScale.x);
            blade.BeginStrike(() =>
            {
                if (IsCastActive && CastVersion == castVersion)
                    Close();
            }, playImpact);
        }, 0.2f, ignoreTimeScale: false);
    }
}
