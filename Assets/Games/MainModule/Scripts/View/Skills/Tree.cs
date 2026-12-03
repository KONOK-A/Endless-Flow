using System.Collections.Generic;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class Tree : MagicObject
{
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public PolygonCollider2D polygonCollider;
    private readonly List<Vector2> _points = new();
    public override bool BlocksEnemyProjectiles => true;
    private bool _isAnim;
    private float _hp;
    private Timer _holdTimer;
    private readonly Dictionary<EnemyBase, int> _enemies = new();
    private Sprite _colliderSprite;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        if (!polygonCollider)
            polygonCollider = GetComponent<PolygonCollider2D>();
        if (!polygonCollider || !animator || !spriteRenderer)
            throw new System.InvalidOperationException("树根缺少轮廓或动画组件。");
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
        var pathCount = sprite ? sprite.GetPhysicsShapeCount() : 0;
        // Outline edits are applied before the next physics step. Keep the
        // original mesh mode for the complete polygon, not each intermediate path.
        polygonCollider.enabled = false;
        bool delaunay = polygonCollider.useDelaunayMesh;
        polygonCollider.useDelaunayMesh = false;
        try
        {
            polygonCollider.pathCount = pathCount;
            for (var path = 0; path < pathCount; path++)
            {
                sprite.GetPhysicsShape(path, _points);
                polygonCollider.SetPath(path, _points);
            }
        }
        finally
        {
            polygonCollider.useDelaunayMesh = delaunay;
        }
        polygonCollider.enabled = pathCount > 0;
    }

    private void ResetCollider()
    {
        if (!polygonCollider) return;
        polygonCollider.enabled = false;
        polygonCollider.pathCount = 0;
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
}

