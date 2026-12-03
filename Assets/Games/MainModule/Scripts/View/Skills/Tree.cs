using System.Collections.Generic;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using Unity.Collections;
using UnityEngine;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class Tree : MagicObject
{
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public PolygonCollider2D polygonCollider;
    [SerializeField] private CustomCollider2D growthCollider;
    [Tooltip("修改成长精灵的物理轮廓或三角化设置后，请在预制体中重新烘焙。")]
    [SerializeField] private GrowthCollision[] growthCollisions;
    private readonly List<Vector2> _points = new();
    public override bool BlocksEnemyProjectiles => true;
    private bool _isAnim;
    private float _hp;
    private Timer _holdTimer;
    private readonly Dictionary<EnemyBase, int> _enemies = new();
    private Sprite _colliderSprite;
    private bool _hasBakedCollision;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        if (!polygonCollider)
            polygonCollider = GetComponent<PolygonCollider2D>();
        if (!polygonCollider || !animator || !spriteRenderer)
            throw new System.InvalidOperationException("树根缺少轮廓或动画组件。");
        var body = growthCollider ? growthCollider.attachedRigidbody : null;
        _hasBakedCollision = body && body.gameObject == gameObject && body.bodyType == RigidbodyType2D.Static &&
            growthCollisions != null;
        ResetCollider();
        _isAnim = true;
        //根据熟练度设置血量
        _hp = Effects.Value2;
        //播放动画
        animator.Play(Random.Range(0, 2) == 0 ? "Show_Left" : "Show_Right", 0, 0f);
        animator.Update(0f);
        SetCollider();
    }

    internal void StartEffects()
    {
        _holdTimer = TimerManager.RepeatInvoke(gameObject, TieEnemies, 1f, ignoreTimeScale: false);
        TimerManager.DelayInvoke(gameObject, Close, Effects.Duration, ignoreTimeScale: false);
    }
    
    
    private void TieEnemies()
    {
        foreach (var contact in _enemies)
        {
            var enemy = contact.Key;
            if (enemy && enemy.IsAlive && enemy.SpawnVersion == contact.Value)
                enemy.SetHold(Effects.Value1);
        }
    }
    public override void TakeDamage(float damage)
    {
        if (!IsCastActive || !IsBattleActive) return;
        _hp -= damage;
        if (_hp <= 0)
        {
            //血量为0，直接消失
            this.Close();
            _hp = 0;
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (IsCastActive && EnemyBase.TryGetLivingEnemy(other.collider, out var enemy))
            _enemies[enemy] = enemy.SpawnVersion;
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.collider && other.collider.TryGetComponent<EnemyBase>(out var enemy))
            _enemies.Remove(enemy);
    }

    protected override void FixedUpdate()
    {
        if(_isAnim)
        {
            SetCollider();
        }
    }

    private void SetCollider()
    {
        var sprite = spriteRenderer.sprite;
        if (sprite == _colliderSprite) return;
        _colliderSprite = sprite;
        if (_hasBakedCollision && sprite)
        {
            foreach (var frame in growthCollisions)
            {
                if (frame.Sprite != sprite) continue;
                if (polygonCollider.enabled) polygonCollider.enabled = false;
                frame.ApplyTo(growthCollider);
                if (!growthCollider.enabled)
                    growthCollider.enabled = true;
                return;
            }
        }

        // A newly authored sprite can still use its physics outline before it is baked.
        if (growthCollider) growthCollider.enabled = false;
        polygonCollider.enabled = false;
        SetPolygonPaths(polygonCollider, sprite, _points);
        polygonCollider.enabled = polygonCollider.pathCount > 0;
    }

    private static void SetPolygonPaths(PolygonCollider2D collider, Sprite sprite, List<Vector2> points)
    {
        int pathCount = sprite ? sprite.GetPhysicsShapeCount() : 0;
        bool delaunay = collider.useDelaunayMesh;
        collider.useDelaunayMesh = false;
        try
        {
            collider.pathCount = pathCount;
            for (int path = 0; path < pathCount; path++)
            {
                sprite.GetPhysicsShape(path, points);
                collider.SetPath(path, points);
            }
        }
        finally
        {
            collider.useDelaunayMesh = delaunay;
        }
    }

    private void ResetCollider()
    {
        if (growthCollider) growthCollider.enabled = false;
        if (polygonCollider)
        {
            polygonCollider.enabled = false;
            if (polygonCollider.pathCount != 0) polygonCollider.pathCount = 0;
        }
        _colliderSprite = null;
    }

    public void AnimEnd()
    {
        if (!_isAnim) return;
        SetCollider();
        _isAnim = false;
    }

    public override void Close()
    {
        _holdTimer?.Abort();
        _holdTimer = null;
        _isAnim = false;
        _enemies.Clear();
        ResetCollider();
        base.Close();
    }

    [System.Serializable]
    private sealed class GrowthCollision
    {
        [SerializeField] private Sprite sprite;
        [SerializeField] private Vector2[] vertices;
        [SerializeField] private byte[] polygonSizes;
        [SerializeField] private float[] polygonRadii;

        internal Sprite Sprite => sprite;

        internal void ApplyTo(CustomCollider2D collider)
        {
            // These are Unity's original convex shapes, installed in one native call
            // instead of triangulating every intermediate Sprite path in combat.
            var polygons = new NativeArray<PhysicsShape2D>(polygonSizes.Length, Allocator.Temp);
            try
            {
                int vertex = 0;
                for (int i = 0; i < polygons.Length; i++)
                {
                    int count = polygonSizes[i];
                    polygons[i] = new PhysicsShape2D
                    {
                        shapeType = PhysicsShapeType2D.Polygon,
                        vertexStartIndex = vertex,
                        vertexCount = count,
                        radius = polygonRadii[i]
                    };
                    vertex += count;
                }
                using var points = new NativeArray<Vector2>(vertices, Allocator.Temp);
                collider.SetCustomShapes(polygons, points);
            }
            finally
            {
                polygons.Dispose();
            }
        }

#if UNITY_EDITOR
        internal GrowthCollision(Sprite source, PhysicsShapeGroup2D group)
        {
            sprite = source;
            var shapes = new List<PhysicsShape2D>();
            var points = new List<Vector2>();
            group.GetShapeData(shapes, points);
            vertices = points.ToArray();
            polygonSizes = new byte[shapes.Count];
            polygonRadii = new float[shapes.Count];
            for (int i = 0; i < shapes.Count; i++)
            {
                if (shapes[i].shapeType != PhysicsShapeType2D.Polygon)
                    throw new System.InvalidOperationException($"树根精灵 {source.name} 包含非多边形轮廓。");
                polygonSizes[i] = checked((byte)shapes[i].vertexCount);
                polygonRadii[i] = shapes[i].radius;
            }
        }
#endif
    }

#if UNITY_EDITOR
    [ContextMenu("Bake Growth Collisions")]
    private void BakeGrowthCollisions()
    {
        if (!animator || !animator.runtimeAnimatorController || !spriteRenderer || !polygonCollider)
            throw new System.InvalidOperationException("在树根预制体中配置渲染、动画和原始多边形后再烘焙。");
        var body = GetComponent<Rigidbody2D>();
        if (body && body.bodyType != RigidbodyType2D.Static)
            throw new System.InvalidOperationException("树根的轮廓烘焙需要静态刚体。");

        var sprites = new HashSet<Sprite>();
        var frames = new List<GrowthCollision>();
        var rendererPath = AnimationUtility.CalculateTransformPath(spriteRenderer.transform, transform);
        var temporary = new GameObject("Tree growth bake") { hideFlags = HideFlags.HideAndDontSave };
        try
        {
            var original = temporary.AddComponent<PolygonCollider2D>();
            original.useDelaunayMesh = polygonCollider.useDelaunayMesh;
            var shapes = new PhysicsShapeGroup2D();
            foreach (var clip in animator.runtimeAnimatorController.animationClips)
            foreach (var binding in AnimationUtility.GetObjectReferenceCurveBindings(clip))
            {
                if (binding.path != rendererPath || binding.type != typeof(SpriteRenderer) || binding.propertyName != "m_Sprite")
                    continue;
                foreach (var key in AnimationUtility.GetObjectReferenceCurve(clip, binding))
                {
                    if (key.value is not Sprite sprite || !sprites.Add(sprite)) continue;
                    SetPolygonPaths(original, sprite, _points);
                    if (original.GetShapes(shapes) == 0)
                        throw new System.InvalidOperationException($"树根精灵 {sprite.name} 缺少有效轮廓。");
                    frames.Add(new GrowthCollision(sprite, shapes));
                }
            }
        }
        finally
        {
            DestroyImmediate(temporary);
        }

        if (frames.Count == 0)
            throw new System.InvalidOperationException("未找到树根的成长精灵帧。");
        Undo.RecordObject(this, "Bake tree growth collisions");
        // A collider with no attached body interprets custom vertices relative
        // to the implicit world body. Give the baked local geometry a body that
        // follows the tree's cast position and rotation.
        if (!body)
        {
            body = Undo.AddComponent<Rigidbody2D>(gameObject);
            body.bodyType = RigidbodyType2D.Static;
        }
        rigidBody = body;
        if (!growthCollider)
            growthCollider = Undo.AddComponent<CustomCollider2D>(gameObject);
        Undo.RecordObject(growthCollider, "Bake tree growth collisions");
        growthCollider.sharedMaterial = polygonCollider.sharedMaterial;
        growthCollider.offset = polygonCollider.offset;
        growthCollider.isTrigger = polygonCollider.isTrigger;
        growthCollider.includeLayers = polygonCollider.includeLayers;
        growthCollider.excludeLayers = polygonCollider.excludeLayers;
        growthCollider.layerOverridePriority = polygonCollider.layerOverridePriority;
        growthCollider.forceSendLayers = polygonCollider.forceSendLayers;
        growthCollider.forceReceiveLayers = polygonCollider.forceReceiveLayers;
        growthCollider.contactCaptureLayers = polygonCollider.contactCaptureLayers;
        growthCollider.callbackLayers = polygonCollider.callbackLayers;
        growthCollider.enabled = false;
        Undo.RecordObject(polygonCollider, "Bake tree growth collisions");
        polygonCollider.enabled = false;
        growthCollisions = frames.ToArray();
        EditorUtility.SetDirty(this);
    }
#endif
}
