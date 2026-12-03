using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class SilverSword : MagicObject
{
    private const float ContactSeconds = 0.11f;
    public TrailRenderer trailRenderer;
    private SpriteRenderer _contact;
    private Vector2 _contactPoint;
    private double _contactAt;
    private double _expiresAt;

    public SilverSword SetExistTime(float time)
    {
        _expiresAt = Time.timeAsDouble + time;
        TimerManager.DelayInvoke(gameObject, FinishFlight, time, ignoreTimeScale: false);
        Module.LoadController<AudioController>().PlaySpellSound(AduioConst.剑声, 0.075f);
        return this;
    }

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        if (!rigidBody || !trailRenderer) throw new System.InvalidOperationException("运剑缺少移动或剑迹组件。");
        trailRenderer.Clear();
        _expiresAt = 0;
        if (_contact) _contact.enabled = false;
    }

    protected override void FixedUpdate()
    {
        if (IsMoving && Time.fixedTimeAsDouble >= _expiresAt)
            FinishFlight();
        base.FixedUpdate();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsCastActive && IsMoving && IsBattleActive && Time.fixedTimeAsDouble < _expiresAt &&
            EnemyBase.TryGetLivingEnemy(other, out var enemy))
        {
            //造成一次伤害
            enemy.TakeDamage(Effects.Value1);
            ShowContact(other.ClosestPoint(FlightPosition));
            Module.LoadController<AudioController>().PlaySpellSound(AduioConst.剑击, 0.13f, 0.24f);
        }
    }

    public override MagicObject SetMove(Vector2 dir, float speed)
    {
        base.SetMove(dir, speed);
        SetFlightAngle(Direction.ToAngle() + 90f, initial: true);
        trailRenderer.Clear();
        return this;
    }

    private void ShowContact(Vector2 point)
    {
        if (!_contact)
        {
            var art = GetComponent<SpriteRenderer>();
            if (!art) return;
            _contact = SpellInk.CreateRenderer(transform, art.sharedMaterial, "Piercing contact");
            _contact.transform.localScale = new Vector3(0.32f, 0.23f, 1f);
        }
        _contactPoint = point;
        _contactAt = Time.timeAsDouble;
        _contact.enabled = true;
        Update();
    }

    private void Update()
    {
        if (!_contact || !_contact.enabled) return;
        float progress = (float)(Time.timeAsDouble - _contactAt) / ContactSeconds;
        _contact.enabled = progress < 1f;
        _contact.transform.position = _contactPoint;
        _contact.color = new Color(0.68f, 0.55f, 0.35f, (1f - Mathf.Clamp01(progress)) * 0.76f);
    }

    private void FinishFlight()
    {
        if (!IsMoving) return;
        DisableMove();
        FadeField(0.12f);
    }
}
