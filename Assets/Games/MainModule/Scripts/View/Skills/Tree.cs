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

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        if (!polygonCollider)
            polygonCollider = GetComponent<PolygonCollider2D>();
        ResetCollider();
        _isAnim = true;
        //根据熟练度设置血量
        _hp = MagicSkillData.skillValue2[ProficiencyIndex];
        _holdTimer = TimerManager.RepeatInvoke(gameObject, TieEnemies, 1f, ignoreTimeScale: false);
        //根据熟练度设置存在时间
        TimerManager.DelayInvoke(gameObject, Close, MagicSkillData.durations[ProficiencyIndex], ignoreTimeScale: false);
        //播放动画
        animator.Play(Random.Range(0, 2) == 0 ? "Show_Left" : "Show_Right", 0, 0f);
        animator.Update(0f);
        SetCollider();
        //播放音效
        Module.LoadController<AudioController>().PlaySound(AduioConst.生长);
    }

    
    
    private void TieEnemies()
    {
        foreach (var contact in _enemies)
        {
            var enemy = contact.Key;
            if (enemy && enemy.IsAlive && enemy.SpawnVersion == contact.Value)
                enemy.SetHold(MagicSkillData.skillValue1[ProficiencyIndex]);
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

    private void FixedUpdate()
    {
        if(_isAnim)
        {
            SetCollider();
        }
    }

    private void SetCollider()
    {
        var sprite = spriteRenderer.sprite;
        var pathCount = sprite ? sprite.GetPhysicsShapeCount() : 0;
        polygonCollider.pathCount = pathCount;
        for (var path = 0; path < pathCount; path++)
        {
            sprite.GetPhysicsShape(path, _points);
            polygonCollider.SetPath(path, _points);
        }
        polygonCollider.enabled = pathCount > 0;
    }

    private void ResetCollider()
    {
        if (!polygonCollider) return;
        polygonCollider.enabled = false;
        polygonCollider.pathCount = 0;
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

