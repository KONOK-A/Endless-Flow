using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.Overlap;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class FireCloud : SlowingMagicObject
{
    public OverlapCapsule2D overlapCapsule;
    private SpellWindow _window;
    private float _floatSpeed;
    protected override OverlapBase2D SlowOverlap => overlapCapsule;

    public FireCloud SetTarget(EnemyBase target)
    {
        SetTrackingTarget(target);
        return this;
    }

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _window.Stop();
        _floatSpeed = 1f;
    }

    internal void StartEffects()
    {
        _window.Start(Effects.Duration);
        Module.LoadController<AudioController>().PlaySpellSound(AduioConst.岩浆流动);
        if (_window.TakeTick() && StartSlowing(Effects.Value2))
            DamageDetectedEnemies();
    }

    private void HurtEnemies()
    {
        if (!IsCastActive || !IsBattleActive || !RefreshOverlap(overlapCapsule)) return;
        DamageDetectedEnemies();
    }

    private void DamageDetectedEnemies()
    {
        FireCloudExplosion burst = null;
        foreach (var collider in OverlapColliders)
        {
            if (!EnemyBase.TryGetLivingEnemy(collider, out var enemy)) continue;
            if (burst == null)
            {
                burst = SpellViewLoader.TryLoad<FireCloudExplosion>(Module, FireCloudExplosion.AssetNameInBundle);
                if (!burst) return;
                var damage = Effects.Value1;
                burst.WithDamage(damage, damage).SetScale(transform.localScale.x);
            }
            burst.AddCenter(enemy.Position2D());
        }
    }

    private void Update()
    {
        if (!_window.Running || !IsCastActive || !IsBattleActive) return;
        while (_window.TakeTick())
            HurtEnemies();
        if (_window.IsOver)
        {
            _window.Stop();
            StopSlowing();
            DisableMove();
            FadeField(0.28f);
        }
    }

    protected override void Steer()
    {
        var target = GetTrackingTarget();
        if (target && (target.Position2D() - FlightPosition).sqrMagnitude > 0.025f)
        {
            TurnTowards(target, 220f);
            Speed = Mathf.MoveTowards(Speed, _floatSpeed, 5f * Time.fixedDeltaTime);
        }
        else
        {
            Speed = Mathf.MoveTowards(Speed, 0f, 5f * Time.fixedDeltaTime);
        }
    }

    public override void Close()
    {
        _window.Stop();
        base.Close();
    }
}
