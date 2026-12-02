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
        protected MagicSkillData MagicSkillData;
        protected bool IsMoving;
        protected float Speed;
        private EnemyBase _target;
        private int _targetSpawnVersion;
        private List<Collider2D> _overlapBuffer;
        private HashSet<Collider2D> _areaHits;

        internal bool IsCastActive { get; private set; }
        public virtual bool BlocksEnemyProjectiles => false;
        protected bool IsBattleActive => Module?.LoadController<GameController>().IsBattleActive == true;
        protected int CastVersion { get; private set; }
        protected int ProficiencyIndex { get; private set; }

        public override void OnLoaded(params object[] param)
        {
            base.OnLoaded(param);
            IsMoving = false;
            _target = null;
            IsCastActive = true;
            CastVersion++;
            // 延迟生成的子效果通过 param[1] 继承施法时的熟练度下标。
            MagicSkillData = param.Length > 0 ? param[0] as MagicSkillData : null;
            ProficiencyIndex = param.Length > 1 && param[1] is int index
                ? index
                : MagicSkillData == null
                    ? 0
                    : Module?.LoadController<MagicController>().GetCurMagicItem(MagicSkillData.id)?.proficiency ?? 0;
        }

        protected void SetTrackingTarget(EnemyBase target)
        {
            _target = target;
            _targetSpawnVersion = target ? target.SpawnVersion : 0;
        }

        protected EnemyBase GetTrackingTarget()
        {
            if (!_target || !_target.IsAlive || _target.SpawnVersion != _targetSpawnVersion)
                SetTrackingTarget(EnemyGenerator.GetClosestEnemy());

            return _target && _target.IsAlive ? _target : null;
        }

        protected bool TurnTowards(EnemyBase target, float degreesPerSecond)
        {
            var targetDirection = this.DirectionTo(target);
            if (targetDirection == Vector2.zero)
                return false;

            var maxTurn = Mathf.Max(0f, degreesPerSecond) * Time.deltaTime;
            var turn = Mathf.Clamp(Vector2.SignedAngle(Direction, targetDirection), -maxTurn, maxTurn);
            Direction = Direction == Vector2.zero
                ? targetDirection.normalized
                : (Direction.ToAngle() + turn).AngleToDirection2D();
            return true;
        }

        protected bool RefreshOverlap(OverlapBase2D overlap)
        {
            if (!overlap || !overlap.isActiveAndEnabled)
                return false;

            // Use the prefab's XF shape and mask without the package's fixed 100-hit buffer.
            Physics2D.SyncTransforms();
            if (overlap is not (OverlapCircle2D or OverlapBox2D or OverlapArea2D))
            {
                overlap.CheckOverlap();
                return true;
            }

            _overlapBuffer ??= new List<Collider2D>();
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(overlap.LayerMask);
            var physics = Physics2D.defaultPhysicsScene;
            var shape = overlap.transform;
            var scale = shape.lossyScale;
            var results = overlap.Results;
            results.Clear();

            if (overlap is OverlapCircle2D circle)
            {
                var radius = circle.Radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
                var count = physics.OverlapCircle(shape.position, radius, filter, _overlapBuffer);
                AppendHits(results, count, shape.position);
            }
            else if (overlap is OverlapBox2D box)
            {
                var center = shape.TransformPoint(box.Offset);
                var size = new Vector2(Mathf.Abs(box.Size.x * scale.x), Mathf.Abs(box.Size.y * scale.y));
                var angle = shape.eulerAngles.z;
                var count = box is OverlapCapsule2D capsule
                    ? physics.OverlapCapsule(center, size, capsule.Direction, angle, filter, _overlapBuffer)
                    : physics.OverlapBox(center, size, angle, filter, _overlapBuffer);
                AppendHits(results, count, center);
            }
            else if (overlap is OverlapArea2D area)
            {
                _areaHits ??= new HashSet<Collider2D>();
                var usesTransforms = area.Mode == OverlapAreaMode.Transform;
                var pointCount = usesTransforms ? area.Transforms?.Count ?? 0 : area.Positions?.Count ?? 0;
                for (var i = 1; i < pointCount; i++)
                {
                    if (usesTransforms && (!area.Transforms[i - 1] || !area.Transforms[i]))
                        continue;

                    var first = usesTransforms ? area.Transforms[i - 1].position : shape.TransformPoint(area.Positions[i - 1]);
                    var second = usesTransforms ? area.Transforms[i].position : shape.TransformPoint(area.Positions[i]);
                    var count = physics.OverlapArea(first, second, filter, _overlapBuffer);
                    AppendHits(results, count, (first + second) * 0.5f, _areaHits);
                }
                _areaHits.Clear();
            }
            _overlapBuffer.Clear();
            return true;
        }

        private void AppendHits(List<OverlapHit<Collider2D>> results, int count, Vector2 origin, HashSet<Collider2D> seen = null)
        {
            for (var i = 0; i < count; i++)
            {
                var collider = _overlapBuffer[i];
                if (collider && (seen == null || seen.Add(collider)))
                    results.Add(new OverlapHit<Collider2D> { collider = collider, point = collider.ClosestPoint(origin) });
            }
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
            this.Position2D(MagicTower.GlobalPos);
            base.Close();
        }

        protected override void OnDisable()
        {
            IsCastActive = false;
            base.OnDisable();
        }

        private void FixedUpdate()
        {
            if (IsMoving)
            {
                rigidBody.linearVelocity = Direction * Speed;
            }
            else
            {
                if (rigidBody != null)
                {
                    if(rigidBody.bodyType == RigidbodyType2D.Static) return;
                    rigidBody.linearVelocity = Vector2.zero;
                }
            }
        }

        public virtual void TakeDamage(float damage) { }
        

        public virtual MagicObject SetMove(Vector2 dir, float speed)
        {
            IsMoving = true;
            Direction = dir.normalized;
            Speed = speed;
            return this;
        }

        public virtual MagicObject DisableMove()
        {
            IsMoving = false;
            return this;
        }
        
        
}

public abstract class SlowingMagicObject : MagicObject
{
    protected abstract OverlapBase2D SlowOverlap { get; }
    private HashSet<EnemyBase> _slowedEnemies = new();
    private HashSet<EnemyBase> _detectedEnemies = new();
    private Timer _slowTimer;
    private float _slowFactor;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        SlowOverlap.Running = false;
    }

    protected bool StartSlowing(float factor)
    {
        _slowFactor = factor;
        _slowTimer = TimerManager.RepeatInvoke(gameObject, () => RefreshSlows(), 1f / SlowOverlap.DetectionNumber,
            ignoreTimeScale: SlowOverlap.UpdateMode == OverlapUpdateMode.UnscaledTime);
        return RefreshSlows();
    }

    private bool RefreshSlows()
    {
        if (!IsCastActive || !IsBattleActive) return false;

        var refreshed = RefreshOverlap(SlowOverlap);
        if (refreshed)
        {
            foreach (var hit in SlowOverlap.Results)
            {
                if (EnemyBase.TryGetLivingEnemy(hit.collider, out var enemy) && _detectedEnemies.Add(enemy))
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
        _slowTimer?.Abort();
        _slowTimer = null;
        foreach (var enemy in _slowedEnemies)
        {
            if (enemy)
                enemy.RemoveSlowMoveFactor(this);
        }
        _slowedEnemies.Clear();
        if (SlowOverlap)
            SlowOverlap.Results.Clear();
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
