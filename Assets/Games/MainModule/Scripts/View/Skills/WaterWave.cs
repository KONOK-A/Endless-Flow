using System.Collections.Generic;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;

public class WaterWave : MagicObject
{
    private const float ActiveSeconds = 0.75f;
    private const float FadeSeconds = 0.12f;
    // Match the old animated bounds, with a continuous visible edge sampled at the same time.
    private static readonly AnimationCurve Radius = new(
        new Keyframe(0f, 1.0989052f), new Keyframe(0.125f, 1.2506624f, 2.4281158f, 2.4281158f),
        new Keyframe(0.25f, 1.7519188f, 3.1708274f, 3.1708274f),
        new Keyframe(0.375f, 2.0433693f, 4.0359898f, 4.0359898f),
        new Keyframe(0.5f, 2.7609162f, 8.738775f, 8.738775f), new Keyframe(0.625f, 4.228063f));
    private static readonly AnimationCurve OffsetX = new(
        new Keyframe(0f, 0f), new Keyframe(0.25f, 0.01267195f, 0.13516743f, 0.13516743f),
        new Keyframe(0.375f, 0.12671709f, 0.56300354f, 0.56300354f),
        new Keyframe(0.5f, 0.16190481f), new Keyframe(0.625f, -0.18704128f));
    private static readonly AnimationCurve OffsetY = new(
        new Keyframe(0f, 0.06767190f), new Keyframe(0.125f, 0.04916489f),
        new Keyframe(0.25f, 0.2046237f), new Keyframe(0.375f, 0.2046237f),
        new Keyframe(0.5f, 0.22343326f), new Keyframe(0.625f, 0.01543808f));

    private readonly HashSet<(EnemyBase, int)> _hit = new();
    private readonly List<Collider2D> _targets = new();
    private CircleCollider2D _oldCollider;
    private Animator _animator;
    private bool _running;
    private double _started;
    private ContactFilter2D _filter;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _hit.Clear();
        _targets.Clear();
        _running = false;
        _animator ??= GetComponent<Animator>();
        _oldCollider ??= GetComponent<CircleCollider2D>();
        _filter = new ContactFilter2D { useTriggers = false };
        _filter.SetLayerMask(LayerMask.GetMask("Enemy"));
        if (_oldCollider)
        {
            _oldCollider.enabled = false;
            _oldCollider.radius = Radius.Evaluate(0);
            _oldCollider.offset = new Vector2(0, OffsetY.Evaluate(0));
        }
    }

    internal void StartEffects()
    {
        _started = Time.timeAsDouble;
        _running = true;
        if (_animator && _animator.enabled) _animator.Play("Show", 0, 0f);
        Module.LoadController<AudioController>().PlaySpellSound(AduioConst.水浪掀);
        Physics2D.SyncTransforms();
        ApplyWave(0f);
        Update();
    }

    protected override void FixedUpdate()
    {
        if (!_running || !IsCastActive || !IsBattleActive) return;
        var elapsed = (float)(Time.fixedTimeAsDouble - _started);
        if (elapsed < ActiveSeconds)
            ApplyWave(Mathf.Max(0f, elapsed));
    }

    private void Update()
    {
        if (!_running || !IsCastActive || !IsBattleActive) return;
        var elapsed = (float)(Time.timeAsDouble - _started);
        if (elapsed >= ActiveSeconds)
        {
            _running = false;
            FadeField(FadeSeconds);
            return;
        }
        ShowFieldEdge(Radius.Evaluate(elapsed), WaterInk);
        PositionFieldEdge(new Vector2(OffsetX.Evaluate(elapsed), OffsetY.Evaluate(elapsed)));
    }

    private void ApplyWave(float elapsed)
    {
        var local = new Vector2(OffsetX.Evaluate(elapsed), OffsetY.Evaluate(elapsed));
        var radius = Radius.Evaluate(elapsed) * Mathf.Abs(transform.lossyScale.x);
        var origin = (Vector2)transform.position;
        var center = (Vector2)transform.TransformPoint(local);
        Physics2D.OverlapCircle(center, radius, _filter, _targets);
        foreach (var other in _targets)
        {
            if (!EnemyBase.TryGetLivingEnemy(other, out var enemy) || !_hit.Add((enemy, enemy.SpawnVersion)))
                continue;
            var outward = enemy.rigidBody.position - origin;
            var push = Mathf.Lerp(4f, 1.8f, Mathf.Clamp01(outward.magnitude / 4.23f));
            enemy.TakeDamage(Effects.Value1);
            enemy.PushOutward(outward, push);
        }
        _targets.Clear();
    }

    protected override void OnDisable()
    {
        _running = false;
        _hit.Clear();
        base.OnDisable();
    }
    
}
