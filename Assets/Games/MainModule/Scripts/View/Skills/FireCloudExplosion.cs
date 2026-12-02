using System.Collections.Generic;
using UnityEngine;

// One pooled animation for all blast centers created by the same FireCloud tick.
public class FireCloudExplosion : Explosion
{
    internal const string AssetNameInBundle = "CloundExplotion";
    [SerializeField] private SpriteRenderer visual;
    [SerializeField] private LayerMask damageLayers;
    private readonly List<SpriteRenderer> _visuals = new();
    private int _count;
    private Sprite _frame;

    internal void AddCenter(Vector2 position)
    {
        if (_count == _visuals.Count)
            _visuals.Add(_count == 0 ? visual : Instantiate(visual, transform));

        var renderer = _visuals[_count++];
        renderer.transform.position = position;
        renderer.sprite = _frame;
        renderer.enabled = true;
    }

    protected override void ShowFrame(Sprite frame)
    {
        _frame = frame;
        for (var i = 0; i < _count; i++)
            _visuals[i].sprite = frame;
    }

    protected override void DamageEnemies()
    {
        // The disabled circle on the prefab defines the footprint only. Query at impact
        // so enemies can enter or leave between the first visual frame and damage.
        var footprint = selfCircleCollider2D;
        var scale = footprint.transform.lossyScale;
        var radius = footprint.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
        var offset = (Vector2)footprint.transform.TransformVector(footprint.offset);
        var filter = new ContactFilter2D { useTriggers = false };
        filter.SetLayerMask(damageLayers);
        for (var i = 0; i < _count; i++)
        {
            var center = (Vector2)_visuals[i].transform.position + offset;
            ApplyHits(Physics2D.OverlapCircle(center, radius, filter, Overlaps));
        }
    }

    protected override void OnDisable()
    {
        for (var i = 0; i < _count; i++)
            _visuals[i].enabled = false;
        _count = 0;
        base.OnDisable();
    }
}
