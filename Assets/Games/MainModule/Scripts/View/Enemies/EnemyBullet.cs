using System.Collections.Generic;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class EnemyBullet : View
{
    public Rigidbody2D rigidBody;
    /// <summary>
    /// 当前运动方向
    /// </summary>
    private Vector2 _direction;
    private int _damage;
    private bool _isMoving;
    private float _speed;
    private Vector2 _stepStart;
    private Collider2D _firstContact;
    private List<Collider2D> _otherContacts;
    private static readonly List<RaycastHit2D> ContactDistances = new();
    private SpriteRenderer _bodyArt;
    private SpriteRenderer _impactInk;
    private BoxCollider2D _collider;
    private double _impactAt;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _isMoving = false;
        _firstContact = null;
        _otherContacts?.Clear();
        if (rigidBody) rigidBody.linearVelocity = Vector2.zero;
        _bodyArt ??= GetComponent<SpriteRenderer>();
        _collider ??= GetComponent<BoxCollider2D>();
        if (_bodyArt) _bodyArt.enabled = true;
        if (_collider) _collider.enabled = true;
        if (_impactInk) _impactInk.enabled = false;
    }

    private void FixedUpdate()
    {
        SettleContact();
        if (_isMoving)
        {
            _stepStart = rigidBody.position;
            rigidBody.linearVelocity = _direction * _speed;
        }
    }

    private void LateUpdate() => SettleContact();

    private void Update()
    {
        if (!_impactInk || !_impactInk.enabled) return;
        float progress = (float)(Time.timeAsDouble - _impactAt) / 0.17f;
        if (progress >= 1f)
        {
            Close();
            return;
        }
        _impactInk.transform.localScale = Vector3.one * Mathf.Lerp(0.33f, 0.68f, progress);
        _impactInk.color = new Color(0.64f, 0.44f, 0.22f, 1f - progress);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!_isMoving || !isActiveAndEnabled || !other || !other.isActiveAndEnabled ||
            Module?.LoadController<GameController>().IsBattleActive != true)
            return;

        bool defense = other.TryGetComponent<MagicObject>(out var magic) &&
                       magic.IsCastActive && magic.BlocksEnemyProjectiles;
        if (!defense && (!other.TryGetComponent<MagicTower>(out var tower) || !tower.isActiveAndEnabled))
            return;

        if (!_firstContact)
            _firstContact = other;
        else if (other != _firstContact)
            (_otherContacts ??= new List<Collider2D>()).Add(other);
    }

    private Collider2D ResolveContact()
    {
        if (_otherContacts == null || _otherContacts.Count == 0 || !_collider)
            return _firstContact;

        // Only ambiguous steps need a query. Cast the projectile's actual footprint from
        // its previous position, including its offset, instead of ranking nearby vertices.
        var delta = rigidBody.position - _stepStart;
        float distance = delta.magnitude;
        var scale = transform.lossyScale;
        var size = _collider.size * new Vector2(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
        var center = _stepStart + (Vector2)transform.TransformVector(_collider.offset);
        var filter = new ContactFilter2D { useTriggers = true };
        filter.SetLayerMask(Physics2D.GetLayerCollisionMask(gameObject.layer));
        Physics2D.BoxCast(center, size, rigidBody.rotation, distance > 0f ? delta / distance : _direction,
            filter, ContactDistances, Mathf.Max(distance, 0.0001f));

        var first = _firstContact;
        float nearest = float.PositiveInfinity;
        foreach (var hit in ContactDistances)
        {
            if (hit.collider != _firstContact && !_otherContacts.Contains(hit.collider))
                continue;
            if (hit.distance < nearest - 0.0001f ||
                (Mathf.Abs(hit.distance - nearest) <= 0.0001f && hit.collider.TryGetComponent<MagicObject>(out _)))
            {
                first = hit.collider;
                nearest = hit.distance;
            }
        }
        ContactDistances.Clear();
        return first;
    }

    private void SettleContact()
    {
        if (!_firstContact) return;
        var contact = ResolveContact();
        _firstContact = null;
        _otherContacts?.Clear();
        if (!_isMoving || Module?.LoadController<GameController>().IsBattleActive != true)
            return;

        _isMoving = false;
        if (contact.TryGetComponent<MagicObject>(out var defense))
        {
            // The surface intercepted this shot in the physics step, even if another shot
            // has since retired the same wall before this contact is settled.
            if (contact.isActiveAndEnabled && defense.IsCastActive)
                defense.TakeDamage(_damage);
            Module.LoadController<AudioController>().PlaySpellSound(AduioConst.岩层拦截, 0.13f, 0.58f);
            ShowIntercept();
        }
        else
        {
            if (contact.isActiveAndEnabled) Module.LoadController<TowerController>().ReduceTowerHp(_damage);
            Close();
        }
    }

    private void ShowIntercept()
    {
        rigidBody.linearVelocity = Vector2.zero;
        if (_collider) _collider.enabled = false;
        if (!_bodyArt)
        {
            Close();
            return;
        }
        _bodyArt.enabled = false;
        if (!_impactInk)
        {
            _impactInk = SpellInk.CreateRenderer(transform, _bodyArt.sharedMaterial, "Interception ink");
            _impactInk.sortingLayerName = "Magic";
            _impactInk.sortingOrder = 4;
        }
        _impactAt = Time.timeAsDouble;
        _impactInk.transform.localScale = Vector3.one * 0.33f;
        _impactInk.color = new Color(0.64f, 0.44f, 0.22f, 1f);
        _impactInk.enabled = true;
    }

    public override void Close()
    {
        _isMoving = false;
        _firstContact = null;
        _otherContacts?.Clear();
        if (_impactInk) _impactInk.enabled = false;
        base.Close();
    }

    public EnemyBullet InitBullet(Vector2 dir, float speed, int damage)
    {
        _direction = dir.normalized;
        _speed = speed;
        _damage = damage;
        transform.right = _direction;
        _isMoving = true;
        _stepStart = transform.position;
        return this;
    }
}
