using System.Collections;
using System.Collections.Generic;
using Games.MainModule.Scripts.Const;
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
    private static readonly WaitForSeconds FrameDuration = new(0.05f);
    private SpriteRenderer _spriteRenderer;
    
    public Explosion WithDamage(float minDamage, float maxDamage)
    {
        _minDamage = minDamage;
        _maxDamage = maxDamage;
        return this;
    }

    protected virtual void PlayFX()
    {
        Module.LoadController<AudioController>().PlaySound(AduioConst.火焰爆炸);
    }

    public void SetScale(float scale)
    {
        transform.localScale = Vector3.one * scale;
    }

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _minDamage = 0f;
        _maxDamage = 0f;
        PlayFX();
        StartCoroutine(PlayFrames());
    }

    private IEnumerator PlayFrames()
    {
        for (var frame = 0; frame < frames.Count; frame++)
        {
            ShowFrame(frames[frame]);
            if (frame == 2)
                DamageEnemies();
            yield return FrameDuration;
        }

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
        var count = selfCircleCollider2D.Overlap(new ContactFilter2D(), Overlaps);
        ApplyHits(count);
    }

    protected void ApplyHits(int count)
    {
        for (var index = 0; index < count; index++)
        {
            var collider = Overlaps[index];
            if (!collider || !collider.isActiveAndEnabled) continue;
            var body = collider.attachedRigidbody;
            if (body && body.CompareTag(hurtTag) && body.TryGetComponent<EnemyBase>(out var enemy) && enemy.IsAlive)
                enemy.TakeDamage(Random.Range(_minDamage, _maxDamage));
        }
        Overlaps.Clear();
    }
}
