using System.Collections.Generic;
using Games.MainModule.Scripts.Const;
using UnityEngine;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

// One pooled animation for all blast centers created by the same FireCloud tick.
public class FireCloudExplosion : Explosion
{
    internal const string AssetNameInBundle = "CloundExplotion";
    private const int VisibleCenterLimit = 12;
    [SerializeField] private SpriteRenderer visual;
    [SerializeField] private LayerMask damageLayers;
    private readonly List<SpriteRenderer> _visuals = new();
    private readonly List<Vector2> _centers = new();
    private readonly Dictionary<Collider2D, EnemyBase> _targetsAtImpact = new();
    private int _visible;
    private Sprite _frame;
    internal int CenterCount => _centers.Count;

    internal void AddCenter(Vector2 position)
    {
        _centers.Add(position);
        if (_visible >= VisibleCenterLimit) return;
        var spacing = selfCircleCollider2D.radius * 0.88f * Mathf.Abs(transform.lossyScale.x);
        for (var i = 0; i < _visible; i++)
            if (((Vector2)_visuals[i].transform.position - position).sqrMagnitude < spacing * spacing)
                return;

        if (_visible == _visuals.Count)
            _visuals.Add(_visible == 0 ? visual : Instantiate(visual, transform));
        var renderer = _visuals[_visible++];
        renderer.transform.position = position;
        renderer.sprite = _frame;
        renderer.sortingLayerName = "MagicBack";
        renderer.sortingOrder = 2;
        renderer.color = new Color(0.84f, 0.77f, 0.68f, _visible == 1 ? 0.76f : 0.43f);
        renderer.enabled = true;
    }

    protected override void PlayFX() =>
        Module.LoadController<AudioController>().PlaySpellSound(AduioConst.岩浆爆炸, gain: 0.76f);

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        if (!visual) throw new System.InvalidOperationException("火云爆炸缺少绘制组件。");
        visual.enabled = false;
    }

    protected override void ShowFrame(Sprite frame)
    {
        _frame = frame;
        for (var i = 0; i < _visible; i++)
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
        try
        {
            for (int i = 0; i < _centers.Count; i++)
            {
                var center = _centers[i] + offset;
                ApplyHits(Physics2D.OverlapCircle(center, radius, filter, Overlaps), _targetsAtImpact);
                if (EnemyGenerator.AllEnemiesOnScene.Count == 0) break;
            }
        }
        finally
        {
            _targetsAtImpact.Clear();
        }
    }

    protected override void OnDisable()
    {
        for (var i = 0; i < _visible; i++)
            _visuals[i].enabled = false;
        _visible = 0;
        _centers.Clear();
        base.OnDisable();
    }
}
