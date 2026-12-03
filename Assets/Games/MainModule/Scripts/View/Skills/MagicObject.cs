using System.Collections;
using System.Collections.Generic;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using XFGameFramework;
using XFGameFramework.Overlap;
using Games.MainModule.Scripts.Utility;

public abstract class MagicObject : View
{
        public Rigidbody2D rigidBody;
        /// <summary>
        /// 当前运动方向
        /// </summary>
        protected Vector2 Direction;
        protected bool IsMoving;
        protected float Speed;
        private EnemyBase _target;
        private int _targetSpawnVersion;
        private EnemyBase _recentTarget;
        private int _recentTargetSpawn;
        private double _ignoreTargetUntil;
        private double _searchAfter;
        private float _bestTargetDistance;
        private float _withoutProgress;
        private List<Collider2D> _overlapBuffer;
        private List<Collider2D> _areaBuffer;
        private HashSet<Collider2D> _areaHits;
        private SpriteRenderer _bodyArt;
        private Color _bodyColor;
        private SpriteRenderer _fieldEdge;
        private Color _edgeColor;
        private double _pulseAt;

        protected static readonly Color WaterInk = new(0.17f, 0.38f, 0.45f, 0.45f);
        protected static readonly Color FireInk = new(0.60f, 0.25f, 0.13f, 0.42f);
        protected static readonly Color WoodInk = new(0.27f, 0.40f, 0.30f, 0.35f);

        internal bool IsCastActive { get; private set; }
        public virtual bool BlocksEnemyProjectiles => false;
        protected bool IsBattleActive => Module?.LoadController<GameController>().IsBattleActive == true;
        protected int CastVersion { get; private set; }
        private protected SpellEffectValues Effects { get; private set; }
        protected List<Collider2D> OverlapColliders => _overlapBuffer ??= new List<Collider2D>();
        internal int SpellId => Effects?.Id ?? -1;
        protected Vector2 FlightPosition => rigidBody ? rigidBody.position : this.Position2D();

        public override void OnLoaded(params object[] param)
        {
            SpellViewLoader.Track(this, param);
            base.OnLoaded(param);
            IsMoving = false;
            Speed = 0f;
            Direction = Vector2.right;
            _target = null;
            _recentTarget = null;
            _searchAfter = 0;
            _ignoreTargetUntil = 0;
            IsCastActive = true;
            CastVersion++;
            if (!_bodyArt && TryGetComponent(out _bodyArt))
                _bodyColor = _bodyArt.color;
            if (_bodyArt) _bodyArt.color = _bodyColor;
            HideFieldEdge();
            ResetVelocity();
            Effects = SpellEffectValues.FromViewArgs(Module, param);
        }

        protected void SetTrackingTarget(EnemyBase target)
        {
            _target = target;
            _targetSpawnVersion = target ? target.SpawnVersion : 0;
            _bestTargetDistance = float.PositiveInfinity;
            _withoutProgress = 0f;
        }

        protected EnemyBase GetTrackingTarget() => FindTrackingTarget(float.PositiveInfinity, preferForward: false);

        protected bool IsTracking(EnemyBase enemy) => _target == enemy && _targetSpawnVersion == enemy.SpawnVersion;

        protected EnemyBase FindTrackingTarget(float reach, bool preferForward, float turnRate = 0f)
        {
            if (_target && _target.IsAlive && _target.SpawnVersion == _targetSpawnVersion &&
                (_target.Position2D() - FlightPosition).sqrMagnitude <= reach * reach)
                return _target;

            if (Time.timeAsDouble < _searchAfter)
                return null;

            var origin = FlightPosition;
            float best = float.PositiveInfinity;
            EnemyBase nearest = null;
            bool skipRecent = Time.timeAsDouble < _ignoreTargetUntil;
            foreach (var enemy in EnemyGenerator.AllEnemiesOnScene)
            {
                if (!enemy || !enemy.IsAlive || (skipRecent && enemy == _recentTarget &&
                    enemy.SpawnVersion == _recentTargetSpawn))
                    continue;
                Vector2 offset = (enemy.rigidBody ? enemy.rigidBody.position : enemy.Position2D()) - origin;
                float distance = offset.magnitude;
                if (distance > reach) continue;
                float cost = distance;
                if (preferForward && distance > 0.001f)
                {
                    float alignment = Mathf.Clamp(Vector2.Dot(Direction, offset / distance), -1f, 1f);
                    float turnDistance = Speed * Mathf.Acos(alignment) / (turnRate * Mathf.Deg2Rad);
                    if (turnDistance > reach) continue;
                    cost += turnDistance;
                    if (alignment < 0f)
                        cost += distance * 2f + 4f;
                }
                if (cost >= best) continue;
                nearest = enemy;
                best = cost;
            }
            _searchAfter = Time.timeAsDouble + 0.10;
            SetTrackingTarget(nearest);
            return nearest;
        }

        protected void DropTrackingTarget(float coastTime)
        {
            _recentTarget = _target;
            _recentTargetSpawn = _targetSpawnVersion;
            _searchAfter = Time.timeAsDouble + coastTime;
            _ignoreTargetUntil = _searchAfter + 0.42;
            SetTrackingTarget(null);
        }

        protected bool TurnTowards(EnemyBase target, float degreesPerSecond, float lead = 0f, bool escapeOrbit = false)
        {
            var current = target.rigidBody ? target.rigidBody.position : target.Position2D();
            var offset = current - FlightPosition;
            float distance = offset.magnitude;
            if (distance < 0.001f) return false;

            if (escapeOrbit)
            {
                if (distance + 0.025f < _bestTargetDistance)
                {
                    _bestTargetDistance = distance;
                    _withoutProgress = 0f;
                }
                else
                {
                    _withoutProgress += Time.fixedDeltaTime;
                    if (_withoutProgress > 0.38f)
                    {
                        DropTrackingTarget(0.18f);
                        return false;
                    }
                }
            }

            if (target.rigidBody)
                offset += target.rigidBody.linearVelocity * Mathf.Min(lead, distance / Mathf.Max(Speed, 0.01f));

            var maxTurn = degreesPerSecond * Time.fixedDeltaTime;
            var turn = Mathf.Clamp(Vector2.SignedAngle(Direction, offset), -maxTurn, maxTurn);
            Direction = (Direction.ToAngle() + turn).AngleToDirection2D();
            return true;
        }

        protected bool RefreshOverlap(OverlapBase2D overlap)
        {
            if (!overlap || !overlap.isActiveAndEnabled)
                return false;

            // Field effects only use membership. Keep the prefab's XF shape and
            // mask without allocating hit records or calculating contact points.
            var results = OverlapColliders;
            results.Clear();
            Physics2D.SyncTransforms();
            if (overlap is not (OverlapCircle2D or OverlapBox2D or OverlapArea2D))
            {
                overlap.CheckOverlap();
                foreach (var hit in overlap.Results)
                    results.Add(hit.collider);
                return true;
            }

            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(overlap.LayerMask);
            var physics = Physics2D.defaultPhysicsScene;
            var shape = overlap.transform;
            var scale = shape.lossyScale;
            if (overlap is OverlapCircle2D circle)
            {
                var radius = circle.Radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
                physics.OverlapCircle(shape.position, radius, filter, results);
            }
            else if (overlap is OverlapBox2D box)
            {
                var center = shape.TransformPoint(box.Offset);
                var size = new Vector2(Mathf.Abs(box.Size.x * scale.x), Mathf.Abs(box.Size.y * scale.y));
                var angle = shape.eulerAngles.z;
                if (box is OverlapCapsule2D capsule)
                    physics.OverlapCapsule(center, size, capsule.Direction, angle, filter, results);
                else
                    physics.OverlapBox(center, size, angle, filter, results);
            }
            else if (overlap is OverlapArea2D area)
            {
                _areaHits ??= new HashSet<Collider2D>();
                _areaBuffer ??= new List<Collider2D>();
                var usesTransforms = area.Mode == OverlapAreaMode.Transform;
                var pointCount = usesTransforms ? area.Transforms?.Count ?? 0 : area.Positions?.Count ?? 0;
                for (var i = 1; i < pointCount; i++)
                {
                    if (usesTransforms && (!area.Transforms[i - 1] || !area.Transforms[i]))
                        continue;

                    var first = usesTransforms ? area.Transforms[i - 1].position : shape.TransformPoint(area.Positions[i - 1]);
                    var second = usesTransforms ? area.Transforms[i].position : shape.TransformPoint(area.Positions[i]);
                    int count = physics.OverlapArea(first, second, filter, _areaBuffer);
                    for (int j = 0; j < count; j++)
                    {
                        var collider = _areaBuffer[j];
                        if (collider && _areaHits.Add(collider))
                            results.Add(collider);
                    }
                }
                _areaHits.Clear();
                _areaBuffer.Clear();
            }
            return true;
        }

        public MagicObject SetScale(float scale)
        {
            transform.localScale = Vector3.one * scale;
            return this;
        }

        public override void Close()
        {
            IsCastActive = false;
            IsMoving = false;
            _target = null;
            ResetVelocity();
            base.Close();
        }

        protected override void OnDisable()
        {
            IsCastActive = false;
            _overlapBuffer?.Clear();
            HideFieldEdge();
            base.OnDisable();
        }

        protected virtual void FixedUpdate()
        {
            if (!rigidBody || rigidBody.bodyType == RigidbodyType2D.Static) return;
            if (IsMoving && IsCastActive)
            {
                Steer();
                rigidBody.linearVelocity = Direction * Speed;
            }
            else
            {
                rigidBody.linearVelocity = Vector2.zero;
            }
        }

        protected virtual void Steer() { }

        private void ResetVelocity()
        {
            if (!rigidBody || rigidBody.bodyType == RigidbodyType2D.Static) return;
            rigidBody.linearVelocity = Vector2.zero;
            rigidBody.angularVelocity = 0f;
        }

        protected void SetFlightAngle(float angle, bool initial = false)
        {
            if (initial)
            {
                if (rigidBody) rigidBody.rotation = angle;
                transform.rotation = Quaternion.Euler(0f, 0f, angle);
            }
            else if (rigidBody)
            {
                rigidBody.MoveRotation(angle);
            }
        }

        public virtual void TakeDamage(float damage) { }
        

        public virtual MagicObject SetMove(Vector2 dir, float speed)
        {
            IsMoving = true;
            Direction = dir.sqrMagnitude > 0.000001f ? dir.normalized : Vector2.right;
            Speed = speed;
            return this;
        }

        public virtual MagicObject DisableMove()
        {
            IsMoving = false;
            ResetVelocity();
            return this;
        }

        protected void ShowFieldEdge(float radius, Color color, Sprite outline = null)
        {
            if (!_bodyArt) return;
            if (!_fieldEdge)
                _fieldEdge = SpellInk.CreateRenderer(transform, _bodyArt.sharedMaterial, "Effect boundary", outline);
            _edgeColor = color;
            _fieldEdge.color = color;
            _fieldEdge.transform.localScale = outline ? Vector3.one : Vector3.one * (radius * 2f);
            _fieldEdge.enabled = true;
        }

        protected void PositionFieldEdge(Vector2 offset)
        {
            if (_fieldEdge) _fieldEdge.transform.localPosition = offset;
        }

        protected void PulseFieldEdge() => _pulseAt = Time.timeAsDouble;

        protected void HideFieldEdge()
        {
            if (_fieldEdge) _fieldEdge.enabled = false;
            _pulseAt = double.NegativeInfinity;
        }

        protected void UpdateFieldEdge()
        {
            if (!_fieldEdge || !_fieldEdge.enabled) return;
            float pulse = 1f - Mathf.Clamp01((float)(Time.timeAsDouble - _pulseAt) / 0.22f);
            var color = _edgeColor;
            color.a *= 0.55f + 0.45f * pulse;
            _fieldEdge.color = color;
        }

        protected void FadeField(float seconds) => StartCoroutine(FadeAndClose(seconds));

        private IEnumerator FadeAndClose(float seconds)
        {
            double start = Time.timeAsDouble;
            for (float t = 0f; t < 1f; t = (float)(Time.timeAsDouble - start) / seconds)
            {
                if (_bodyArt)
                {
                    var color = _bodyColor;
                    color.a *= 1f - t;
                    _bodyArt.color = color;
                }
                if (_fieldEdge)
                {
                    var color = _edgeColor;
                    color.a *= 1f - t;
                    _fieldEdge.color = color;
                }
                yield return null;
            }
            Close();
        }
}

public abstract class SlowingMagicObject : MagicObject
{
    protected abstract OverlapBase2D SlowOverlap { get; }
    private HashSet<EnemyBase> _slowedEnemies = new();
    private HashSet<EnemyBase> _detectedEnemies = new();
    private Timer _slowTimer;
    private float _slowFactor;
    private bool _slowing;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        if (!SlowOverlap || SlowOverlap.DetectionNumber <= 0f)
            throw new System.InvalidOperationException("法术缺少有效的减速范围。");
        SlowOverlap.Running = false;
    }

    protected bool StartSlowing(float factor, bool scanPeriodically = true)
    {
        _slowing = true;
        _slowFactor = factor;
        if (scanPeriodically)
            _slowTimer = TimerManager.RepeatInvoke(gameObject, () => RefreshSlows(), 1f / SlowOverlap.DetectionNumber,
                ignoreTimeScale: false);
        return RefreshSlows();
    }

    protected bool RefreshSlows()
    {
        if (!_slowing || !IsCastActive || !IsBattleActive) return false;

        var refreshed = RefreshOverlap(SlowOverlap);
        if (refreshed)
        {
            foreach (var collider in OverlapColliders)
            {
                if (EnemyBase.TryGetLivingEnemy(collider, out var enemy) && _detectedEnemies.Add(enemy))
                    enemy.AddSlowMoveFactor(this, _slowFactor);
            }
        }

        foreach (var enemy in _slowedEnemies)
        {
            if (enemy && !_detectedEnemies.Contains(enemy))
                enemy.RemoveSlowMoveFactor(this);
        }
        _slowedEnemies.Clear();
        (_slowedEnemies, _detectedEnemies) = (_detectedEnemies, _slowedEnemies);
        return refreshed;
    }

    protected void StopSlowing()
    {
        _slowing = false;
        _slowTimer?.Abort();
        _slowTimer = null;
        foreach (var enemy in _slowedEnemies)
        {
            if (enemy)
                enemy.RemoveSlowMoveFactor(this);
        }
        _slowedEnemies.Clear();
    }

    public override void Close()
    {
        StopSlowing();
        base.Close();
    }

    protected override void OnDisable()
    {
        StopSlowing();
        base.OnDisable();
    }
}
