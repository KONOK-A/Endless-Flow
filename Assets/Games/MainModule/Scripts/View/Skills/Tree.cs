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
    protected override int MagicID => 1011;
    private bool _isAnim;
    private float _hp;
    private Timer _holdTimer;
    private readonly List<EnemyBase> _enemies = new();

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        polygonCollider = GetComponent<PolygonCollider2D>();
        _isAnim = true;
        //根据熟练度设置血量
        _hp = MagicSkillData.skillValue2[Proficiency - 1];
        _holdTimer = TimerManager.RepeatInvoke(gameObject, TieEnemies, 1f, ignoreTimeScale: false);
        //根据熟练度设置存在时间
        TimerManager.DelayInvoke(gameObject, Close, MagicSkillData.durations[Proficiency - 1], ignoreTimeScale: false);
        //生成时就造成束缚一次
        TieEnemies();
        //播放动画
        animator.Play(Random.Range(0, 2) == 0 ? "Show_Left" : "Show_Right");
        //播放音效
        Module.LoadController<AudioController>().PlaySound(AduioConst.生长);
    }

    
    
    private void TieEnemies()
    {
        //造成束缚
        foreach (var enemy in _enemies)
        {
            enemy?.SetHold(MagicSkillData.skillValue1[Proficiency - 1]);
        }
    }
    public override void TakeDamage(float damage)
    {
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
        if (other.collider.CompareTag("Enemy") && other.collider.TryGetComponent<EnemyBase>(out var enemy))
        {
            if (!_enemies.Contains(enemy))
            {
                _enemies.Add(enemy);
            }
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.collider.CompareTag("Enemy") && other.collider.TryGetComponent<EnemyBase>(out var enemy))
        {
            if (_enemies.Contains(enemy))
            {
                _enemies.Remove(enemy);
            }
        }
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
        spriteRenderer.sprite.GetPhysicsShape(0, _points);
        polygonCollider?.SetPath(0, _points);
    }

    public void AnimEnd()
    {
        _isAnim = false;
        Destroy(polygonCollider);
        polygonCollider = null;
        gameObject.AddComponent<PolygonCollider2D>().useDelaunayMesh = true;
    }

    public override void Close()
    {
        _holdTimer?.Abort();
        _enemies.Clear();
        base.Close();
    }
}

