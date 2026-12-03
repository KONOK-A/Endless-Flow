using System.Collections.Generic;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class Explosion : View
{
    public CircleCollider2D selfCircleCollider2D;
    public List<Sprite> frames = new();
    public string hurtTag;
    private float _minDamage;
    private float _maxDamage;
    protected readonly List<Collider2D> Overlaps = new();
    private const double FrameSeconds = 0.05;
    private SpriteRenderer _spriteRenderer;
    private double _started;
    private int _shownFrame;
    private bool _impacted;
    
    public Explosion WithDamage(float minDamage, float maxDamage)
    {
        _minDamage = minDamage;
        _maxDamage = maxDamage;
        return this;
    }

    protected virtual void PlayFX()
    {
        Module.LoadController<AudioController>().PlaySpellSound(AduioConst.火焰爆炸, 0.095f, 0.75f);
    }

    public void SetScale(float scale)
    {
        transform.localScale = Vector3.one * scale;
    }

    public override void OnLoaded(params object[] param)
    {
        SpellViewLoader.Track(this, param);
        base.OnLoaded(param);
        if (!selfCircleCollider2D || frames.Count == 0)
            throw new System.InvalidOperationException("爆炸缺少范围或画面。");
        selfCircleCollider2D.enabled = false;
        _minDamage = 0f;
        _maxDamage = 0f;
        _started = Time.timeAsDouble;
        _shownFrame = 0;
        _impacted = false;
        ShowFrame(frames[0]);
    }

    private void Update()
    {
        var elapsed = Time.timeAsDouble - _started;
        int frame = Mathf.Min(frames.Count - 1, (int)((elapsed + 0.000001) / FrameSeconds));
        if (frame != _shownFrame)
        {
            _shownFrame = frame;
            ShowFrame(frames[frame]);
        }

        if (!_impacted && frame >= Mathf.Min(2, frames.Count - 1))
        {
            _impacted = true;
            if (Module?.LoadController<GameController>().IsBattleActive == true)
            {
                DamageEnemies();
                if (isActiveAndEnabled && Module.LoadController<GameController>().IsBattleActive)
                    PlayFX();
            }
        }
        if (!isActiveAndEnabled || elapsed + 0.000001 < frames.Count * FrameSeconds) return;
        OnAnimationFinished();
        Close();
    }

    protected virtual void OnAnimationFinished() { }

    protected virtual void ShowFrame(Sprite frame)
    {
        _spriteRenderer ??= GetComponent<SpriteRenderer>();
        _spriteRenderer.sprite = frame;
    }

    protected virtual void DamageEnemies()
    {
        if (hurtTag != "Enemy")
            return;

        selfCircleCollider2D.enabled = true;
        try
        {
            var count = selfCircleCollider2D.Overlap(new ContactFilter2D { useTriggers = false }, Overlaps);
            ApplyHits(count);
        }
        finally
        {
            selfCircleCollider2D.enabled = false;
        }
    }

    protected void ApplyHits(int count, Dictionary<Collider2D, EnemyBase> targetCache = null)
    {
        for (var index = 0; index < count; index++)
        {
            var collider = Overlaps[index];
            if (!collider || !collider.isActiveAndEnabled) continue;
            EnemyBase enemy;
            if (targetCache == null || !targetCache.TryGetValue(collider, out enemy))
            {
                var body = collider.attachedRigidbody;
                enemy = body && body.CompareTag(hurtTag) && body.TryGetComponent<EnemyBase>(out var found)
                    ? found
                    : null;
                if (targetCache != null)
                    targetCache.Add(collider, enemy);
            }
            if (enemy && enemy.IsAlive)
                enemy.TakeDamage(Random.Range(_minDamage, _maxDamage));
        }
        Overlaps.Clear();
    }
}
