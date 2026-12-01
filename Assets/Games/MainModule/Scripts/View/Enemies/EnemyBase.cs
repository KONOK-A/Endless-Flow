using System.Collections.Generic;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework;

public abstract class EnemyBase : View
{
    public List<Sprite> sprites = new();
    protected float Health;
    public Rigidbody2D rigidBody;
    [Tooltip("攻击的冷却时间")]
    public float attackCooldown = 1f;
    private float _timer;
    protected int AttackPower;
    protected bool IsMoving = false;
    protected abstract float BaseMoveSpeed { get; }
    private Vector2 _direction;
    private float _slowMoveFactor = 1f;
    private bool _isHolding;
    
    public SpriteRenderer sprite;
    public Color dissolveColor;
    private bool _isHurting;
    private Color _originalColor;
    private readonly Timer _hitFlashTimer = new();
    
    private float _holdTime;
    
    public bool IsDead { get;protected set; }
    private TowerController TowerController => Module.LoadController<TowerController>();
    protected int PlayerLevel => TowerController.TowerGrade;
    
    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _originalColor = sprite.color;
        IsMoving = true;
        IsDead = false;
        _timer = 0f;
        _holdTime = 0f;
        InitializeLevel();
        EnemyGenerator.AllEnemiesOnScene.Add(this);
        sprite.sprite = PlayerLevel switch
        {
            <= 5 => sprites[0],
            <= 10 => sprites[1],
            <= 15 => sprites[2],
            _ => sprite.sprite
        };
    }

    public override void Close()
    {
        _isHurting = false;
        IsMoving = false;
        _slowMoveFactor = 1f;
        _isHolding = false;
        IsDead = true;
        sprite.color = _originalColor;
        this.Position2D(MagicTower.GlobalPos);
        base.Close();

    }

    public override void OnRemove()
    {
        EnemyGenerator.AllEnemiesOnScene.Remove(this);
        base.OnRemove();
    }

    protected virtual void Update()
    {
        if (_holdTime > 0)
        {
            _isHolding = true;
            _holdTime -= Time.deltaTime;
            if (_holdTime <= 0)
            {
                _holdTime = 0f;
                _isHolding = false;
            }
        }
        else if(_timer == 0)
        {
            _isHolding = false;
        }
            
        _timer += Time.deltaTime;
        if (!(_timer >= attackCooldown)) return;
        if(IsDead) return;
        Attack();
        _timer = 0f;
    }

    protected abstract void Attack();

    private void FixedUpdate()
    {
        _direction = (MagicTower.GlobalPos - transform.Position2D()).normalized;
        sprite.flipX = !(_direction.x > 0);
        if (IsMoving && !_isHolding && !IsDead && !_isHurting)
        {
            //考虑减速效果
            rigidBody.linearVelocity = _direction * (BaseMoveSpeed * _slowMoveFactor);
        }
        else
        {
            rigidBody.linearVelocity = Vector2.zero;
        }
    }
    public void SetHold(float holdTime)
    {
        _isHolding = true;
        _holdTime = holdTime;
    }
    public void AddSlowMoveFactor(float factor)
    {
        if (1 - factor > 0)
        {
            _slowMoveFactor = _slowMoveFactor * (1 - factor);
            _slowMoveFactor = Mathf.Clamp01(_slowMoveFactor);
        }
    }
    public void RemoveSlowMoveFactor(float factor)
    {
        if (1 - factor <= 0)
        {
            return;
        }
        _slowMoveFactor = _slowMoveFactor / (1 - factor);
        _slowMoveFactor = Mathf.Clamp01(_slowMoveFactor);
    }
    
    public void TakeDamage(float damage)
    {
        if(IsDead) return;
        if (rigidBody == null) return;
        
        rigidBody.linearVelocity = Vector2.zero;
        //TODO FloatingTextController.Play(transform.position + Vector3.up,value.ToString("0"),critical);
        sprite.color = Color.red;
        //TODO  AudioKit.PlaySound("hit");
        
        //结算伤害
        Health -= damage;
        if (Health <= 0)
        {
            Death();
        }
        //0.2s的简单受击效果
        if (_isHurting) return;
        TimerManager.DelayInvokeNonAlloc(_hitFlashTimer, gameObject, () =>
        {
            if (IsDead) return;
            if (!sprite) return;
            if(Health <= 0) return;
            sprite.color = _originalColor;
            _isHurting = false;
        }, 0.2f, ignoreTimeScale: false);
        _isHurting = true;
    }

    private void Death()
    {
        if (Health > 0) return;
        Health = 0;
        IsDead = true;
        sprite.color = _originalColor;
        Module.LoadController<GameController>().AddKillEnemyCount();
        TowerController.AddTowerExp(ConfigConst.OneEnemyExp);
        var dissolve = Module.LoadView<Dissolve>("EnemyDieFx").Position2D(this.Position2D());
        dissolve.transform.localScale = transform.localScale;
        var dissolveSprite = dissolve.GetComponent<SpriteRenderer>();
        dissolveSprite.flipX = sprite.flipX;
        dissolveSprite.sprite = sprite.sprite;
        EnemyGenerator.AllEnemiesOnScene.Remove(this);
        TimerManager.DelayFrame(gameObject, Close);

    }

    protected abstract void InitializeLevel();

}
