using Games.MainModule.Scripts.Const;
using UnityEngine;
using XFGameFramework.Overlap;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;


public class FireField : MagicObject
{
    public OverlapCircle2D overlapCircle;
    private SpellWindow _window;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _window.Stop();
        if (!overlapCircle) throw new System.InvalidOperationException("林火缺少范围。");
        overlapCircle.Running = false;
    }

    internal void StartEffects()
    {
        _window.Start(Effects.Duration);
        Module.LoadController<AudioController>().PlaySpellSound(AduioConst.火焰);
        ShowFieldEdge(overlapCircle.Radius, FireInk);
        Update();
    }

    private void Update()
    {
        if (!_window.Running || !IsCastActive || !IsBattleActive) return;
        UpdateFieldEdge();
        while (_window.TakeTick())
            HurtEnemies();
        if (_window.IsOver)
        {
            _window.Stop();
            FadeField(0.22f);
        }
    }
    
    private void HurtEnemies()
    {
        if (!IsCastActive || !IsBattleActive || !RefreshOverlap(overlapCircle)) return;
        PulseFieldEdge();

        var colliders = OverlapColliders;
        for (int i = 0; i < colliders.Count; i++)
        {
            if (EnemyBase.TryGetLivingEnemy(colliders[i], out var enemy))
                enemy.TakeDamage(Effects.Value1);
        }
    }

    public override void Close()
    {
        _window.Stop();
        base.Close();
    }
    
}
