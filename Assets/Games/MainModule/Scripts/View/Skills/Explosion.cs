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
        PlayFX();
        StartCoroutine(PlayFrames());
    }

    private IEnumerator PlayFrames()
    {
        var spriteRenderer = GetComponent<SpriteRenderer>();
        var frameDuration = new WaitForSeconds(0.05f);
        for (var frame = 0; frame < frames.Count; frame++)
        {
            spriteRenderer.sprite = frames[frame];
            if (frame == 2)
                DamageEnemies();
            yield return frameDuration;
        }

        Close();
    }

    private void DamageEnemies()
    {
        if (hurtTag != "Enemy")
            return;

        var colliders = new Collider2D[100];
        selfCircleCollider2D.enabled = true;
        var count = selfCircleCollider2D.Overlap(new ContactFilter2D(), colliders);
        for (var index = 0; index < count; index++)
        {
            var body = colliders[index].attachedRigidbody;
            if (body != null && body.CompareTag(hurtTag) && body.TryGetComponent<EnemyBase>(out var enemy))
                enemy.TakeDamage(Random.Range(_minDamage, _maxDamage));
        }
    }
}
