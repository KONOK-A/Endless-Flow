using System.Collections.Generic;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.Overlap;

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
    private readonly Dictionary<MagicObject, float> _slowMoveFactors = new();
    
    public SpriteRenderer sprite;
    public Color dissolveColor;
    [SerializeField] private GameObject deathEffectPrefab;
    private int _deathFrame;
    private bool _isHurting;
    private Color _originalColor;
    private readonly Timer _hitFlashTimer = new();
    
    private float _holdTime;
    
    public bool IsDead { get;protected set; }
    internal bool IsAlive => isActiveAndEnabled && !IsDead && Health > 0f;
    internal int SpawnVersion { get; private set; }
    protected bool IsBattleActive => Module?.LoadController<GameController>().IsBattleActive == true;
    private TowerController TowerController => Module.LoadController<TowerController>();
    protected int PlayerLevel => TowerController.TowerGrade;
    
    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _originalColor = sprite.color;
        IsMoving = true;
        IsDead = false;
        SpawnVersion++;
        _timer = 0f;
        _holdTime = 0f;
        _slowMoveFactors.Clear();
        _slowMoveFactor = 1f;
        _isHurting = false;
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
        _slowMoveFactors.Clear();
        _slowMoveFactor = 1f;
        _holdTime = 0f;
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
        if (IsDead)
        {
            // Keep the object until contact callbacks from the killing frame have finished.
            if (Time.frameCount != _deathFrame)
                Close();
            return;
        }
        if (!IsAlive || !IsBattleActive) return;
        _holdTime = Mathf.Max(0f, _holdTime - Time.deltaTime);
        _timer += Time.deltaTime;
        if (_timer < attackCooldown) return;
        _timer = 0f;
        Attack();
    }

    protected abstract void Attack();

    protected void AttackInRange(OverlapCircle2D overlapCircle)
    {
        if (!IsBattleActive || !overlapCircle || !overlapCircle.isActiveAndEnabled) return;

        Physics2D.SyncTransforms();
        overlapCircle.CheckOverlap();
        foreach (var hit in overlapCircle.Results)
        {
            if (!IsAlive || !IsBattleActive) break;
            var collider = hit.collider;
            if (!collider || !collider.isActiveAndEnabled) continue;

            if (collider.CompareTag("Player") && collider.TryGetComponent<MagicTower>(out var tower) &&
                tower.isActiveAndEnabled)
            {
                TowerController.ReduceTowerHp(AttackPower);
            }
            else if (collider.CompareTag("Magic") && collider.TryGetComponent<MagicObject>(out var magic) &&
                     magic.IsCastActive)
            {
                magic.TakeDamage(AttackPower);
            }
        }
    }

    internal static bool TryGetLivingEnemy(Collider2D collider, out EnemyBase enemy)
    {
        enemy = null;
        return collider && collider.isActiveAndEnabled && collider.TryGetComponent(out enemy) && enemy.IsAlive;
    }

    private void FixedUpdate()
    {
        _direction = (MagicTower.GlobalPos - transform.Position2D()).normalized;
        sprite.flipX = !(_direction.x > 0);
        if (IsMoving && _holdTime <= 0f && !IsDead && !_isHurting)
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
        if (!(holdTime > 0f) || !IsAlive || !IsBattleActive) return;
        _holdTime = Mathf.Max(_holdTime, holdTime);
    }

    internal void AddSlowMoveFactor(MagicObject source, float factor)
    {
        if (factor > 0f && factor < 1f && _slowMoveFactors.TryAdd(source, factor))
            UpdateSlowMoveFactor();
    }

    internal void RemoveSlowMoveFactor(MagicObject source)
    {
        if (_slowMoveFactors.Remove(source))
            UpdateSlowMoveFactor();
    }

    private void UpdateSlowMoveFactor()
    {
        _slowMoveFactor = 1f;
        foreach (var factor in _slowMoveFactors.Values)
            _slowMoveFactor *= 1f - factor;
    }
    
    public void TakeDamage(float damage)
    {
        if (!IsAlive || !IsBattleActive || rigidBody == null) return;
        
        rigidBody.linearVelocity = Vector2.zero;
        //TODO FloatingTextController.Play(transform.position + Vector3.up,value.ToString("0"),critical);
        sprite.color = Color.red;
        //TODO  AudioKit.PlaySound("hit");
        
        //结算伤害
        Health -= damage;
        if (Health <= 0)
        {
            Death();
            return;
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
        if (Health > 0 || !IsBattleActive) return;
        Health = 0;
        IsDead = true;
        _deathFrame = Time.frameCount;
        sprite.color = _originalColor;
        Module.LoadController<GameController>().AddKillEnemyCount();
        TowerController.AddTowerExp(ConfigConst.OneEnemyExp);
        var dissolve = deathEffectPrefab ? Module.LoadView<Dissolve>(deathEffectPrefab) : Module.LoadView<Dissolve>("EnemyDieFx");
        dissolve.Position2D(this.Position2D());
        dissolve.CopyAppearance(sprite, transform.localScale);
        EnemyGenerator.AllEnemiesOnScene.Remove(this);

    }

    protected abstract void InitializeLevel();

}
