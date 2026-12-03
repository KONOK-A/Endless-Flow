using System;
using System.Collections.Generic;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.Overlap;

public abstract class EnemyBase : View
{
    // Match the XF attack check's raw capacity before discarding triggers.
    private static readonly Collider2D[] AttackTargets = new Collider2D[100];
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
    private GameController _game;
    private List<Collider2D> _attackTargets;
    private float _slowMoveFactor = 1f;
    private readonly Dictionary<MagicObject, float> _slowMoveFactors = new();
    private readonly HashSet<River> _riverHolds = new();
    private Vector2 _pushVelocity;
    private double _hitStunUntil;
    private double _flashUntil;
    private byte _tintState;
    
    public SpriteRenderer sprite;
    public Color dissolveColor;
    [SerializeField] private GameObject deathEffectPrefab;
    private int _deathFrame;
    private bool _isHurting;
    private Color _originalColor;
    
    private float _holdTime;
    
    public bool IsDead { get;protected set; }
    internal bool IsAlive => !IsDead && Health > 0f && isActiveAndEnabled;
    internal int SpawnVersion { get; private set; }
    internal bool IsHeld => _holdTime > 0f || _riverHolds.Count > 0;
    protected bool IsBattleActive => _game?.IsBattleActive == true;
    private TowerController TowerController => Module.LoadController<TowerController>();
    protected int PlayerLevel => TowerController.TowerGrade;
    
    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _game = Module.LoadController<GameController>();
        _originalColor = sprite.color;
        IsMoving = true;
        IsDead = false;
        SpawnVersion++;
        _timer = 0f;
        _holdTime = 0f;
        _slowMoveFactors.Clear();
        _riverHolds.Clear();
        _slowMoveFactor = 1f;
        _pushVelocity = Vector2.zero;
        _hitStunUntil = 0;
        _flashUntil = 0;
        _isHurting = false;
        _tintState = 0;
        rigidBody.simulated = true;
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
        _riverHolds.Clear();
        _slowMoveFactor = 1f;
        _holdTime = 0f;
        _pushVelocity = Vector2.zero;
        IsDead = true;
        sprite.color = _originalColor;
        this.Position2D(MagicTower.GlobalPos);
        base.Close();

    }

    public override void OnRemove()
    {
        EnemyGenerator.AllEnemiesOnScene.Remove(this);
        _game = null;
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
        if (_isHurting && Time.timeAsDouble >= _flashUntil)
            _isHurting = false;
        RefreshTint();
        _timer += Time.deltaTime;
        if (_timer < attackCooldown) return;
        _timer = 0f;
        Attack();
    }

    protected abstract void Attack();

    protected void AttackInRange(OverlapCircle2D overlapCircle)
    {
        if (!IsBattleActive || !overlapCircle || !overlapCircle.isActiveAndEnabled) return;

        // Melee only needs colliders; the generic XF scan also constructs hit
        // records and finds a closest point for each of them.
        var shape = overlapCircle.transform;
        var scale = shape.lossyScale;
        var radius = overlapCircle.Radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
        var filter = new ContactFilter2D { useTriggers = Physics2D.queriesHitTriggers };
        filter.SetLayerMask(overlapCircle.LayerMask);
        Physics2D.SyncTransforms();
        int count = Physics2D.defaultPhysicsScene.OverlapCircle(shape.position, radius, filter, AttackTargets);
        if (count == 0) return;

        var targets = _attackTargets ??= new List<Collider2D>();
        for (int i = 0; i < count; i++)
        {
            var collider = AttackTargets[i];
            if (collider && !collider.isTrigger)
                targets.Add(collider);
        }
        // Damage can switch the battle state. Keep the active attack's results
        // separate from the shared query buffer used by other enemies.
        Array.Clear(AttackTargets, 0, count);
        try
        {
            foreach (var collider in targets)
            {
                if (!IsAlive || !IsBattleActive) break;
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
        finally
        {
            targets.Clear();
        }
    }

    internal static bool TryGetLivingEnemy(Collider2D collider, out EnemyBase enemy)
    {
        enemy = null;
        return collider && collider.isActiveAndEnabled && collider.TryGetComponent(out enemy) && enemy.IsAlive;
    }

    private void FixedUpdate()
    {
        if (IsDead) return;
        _direction = (MagicTower.GlobalPos - transform.Position2D()).normalized;
        sprite.flipX = !(_direction.x > 0);
        var walking = IsMoving && !IsHeld && Time.timeAsDouble >= _hitStunUntil
            ? _direction * (BaseMoveSpeed * _slowMoveFactor)
            : Vector2.zero;
        rigidBody.linearVelocity = walking + _pushVelocity;
        _pushVelocity = Vector2.MoveTowards(_pushVelocity, Vector2.zero, 9.5f * Time.fixedDeltaTime);
    }
    public void SetHold(float holdTime)
    {
        if (!(holdTime > 0f) || !IsAlive || !IsBattleActive) return;
        _holdTime = Mathf.Max(_holdTime, holdTime);
    }

    internal void SetRiverHold(River source, bool hold)
    {
        if (hold)
        {
            if (IsAlive && IsBattleActive) _riverHolds.Add(source);
        }
        else
        {
            _riverHolds.Remove(source);
        }
    }

    internal void PushOutward(Vector2 direction, float speed)
    {
        if (!IsAlive || !IsBattleActive) return;
        if (direction.sqrMagnitude < 0.000001f) direction = Vector2.up;
        var push = direction.normalized * speed;
        if (push.sqrMagnitude >= _pushVelocity.sqrMagnitude) _pushVelocity = push;
    }

    private void RefreshTint()
    {
        byte state = _isHurting ? (byte)3 : IsHeld ? (byte)2 : _slowMoveFactor < 1f ? (byte)1 : (byte)0;
        if (_tintState == state) return;
        _tintState = state;
        sprite.color = state switch
        {
            3 => new Color(1f, 0.51f, 0.43f, _originalColor.a),
            2 => new Color(0.66f, 0.87f, 0.64f, _originalColor.a),
            1 => new Color(0.65f, 0.82f, 0.95f, _originalColor.a),
            _ => _originalColor
        };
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
        Span<float> strongest = stackalloc float[16];
        strongest.Clear();
        foreach (var entry in _slowMoveFactors)
        {
            int index = entry.Key.SpellId - 1000;
            if ((uint)index < (uint)strongest.Length)
                strongest[index] = Mathf.Max(strongest[index], entry.Value);
        }
        _slowMoveFactor = 1f;
        foreach (var factor in strongest)
            _slowMoveFactor *= 1f - factor;
    }
    
    public void TakeDamage(float damage)
    {
        if (!IsAlive || !IsBattleActive || rigidBody == null) return;
        ApplyDamage(damage, Time.timeAsDouble);
    }

    internal void TakeExplosionDamage(float minimum, float maximum, double impactTime)
    {
        if (!IsAlive) return;

        float damage = UnityEngine.Random.Range(minimum, maximum);
        if (IsBattleActive && rigidBody)
            ApplyDamage(damage, impactTime);
    }

    private void ApplyDamage(float damage, double now)
    {
        Health -= damage;
        if (Health <= 0)
        {
            Death();
            return;
        }
        if (now >= _hitStunUntil)
        {
            _hitStunUntil = now + 0.2;
            rigidBody.linearVelocity = _pushVelocity;
        }
        if (!_isHurting)
        {
            _flashUntil = now + 0.085;
            _isHurting = true;
            RefreshTint();
        }
    }

    private void Death()
    {
        if (Health > 0 || !IsBattleActive) return;
        Health = 0;
        IsDead = true;
        _deathFrame = Time.frameCount;
        // A burst can query hundreds of independent centers before the next Update recycles the enemy.
        // Retire its hitbox now so those damage queries don't repeatedly enumerate the same body.
        rigidBody.simulated = false;
        sprite.color = _originalColor;
        EnemyGenerator.AllEnemiesOnScene.Remove(this);
        _game.AddKillEnemyCount();
        TowerController.AddTowerExp(ConfigConst.OneEnemyExp);
        if (!IsBattleActive) return;
        try
        {
            var dissolve = deathEffectPrefab
                ? Module.LoadView<Dissolve>(deathEffectPrefab)
                : Module.LoadView<Dissolve>("EnemyDieFx");
            if (dissolve)
            {
                dissolve.Position2D(this.Position2D());
                dissolve.CopyAppearance(sprite, transform.localScale);
            }
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"敌人消散效果未能播放：{exception.Message}");
        }
    }

    protected abstract void InitializeLevel();

}
