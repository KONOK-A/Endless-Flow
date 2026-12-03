using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class CobWall : MagicObject
{
    public SpriteRenderer spriteRenderer;
    public Sprite[] sprites;
    private float _hp;
    private float _hpMax;
    public override bool BlocksEnemyProjectiles => true;
    private Timer _lifetime;
    private Animator _growth;
    private Collider2D _collider;
    private bool _breaking;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _growth ??= GetComponent<Animator>();
        _collider ??= GetComponent<Collider2D>();
        if (!_growth || !_collider || !spriteRenderer || sprites == null || sprites.Length < 3)
            throw new System.InvalidOperationException("土墙缺少动画、裂纹或碰撞组件。");
        _hp = Effects.Value1;
        _hpMax = _hp;
        _breaking = false;
        _collider.enabled = true;
        _growth.enabled = true;
        _growth.Play("Idle", 0, 0f);
        _growth.Update(0f);
    }

    internal void StartEffects()
    {
        _lifetime = TimerManager.DelayInvoke(gameObject, () => Retire(false),
            Effects.Duration, ignoreTimeScale: false);
        Module.LoadController<AudioController>().PlaySpellSound(AduioConst.地震);
    }

    public void StopAnimator()
    {
        _growth.enabled = false;
        ShowHealth();
    }

    public override void TakeDamage(float damage)
    {
        if (!IsCastActive || !IsBattleActive || _breaking) return;
        _hp -= damage;
        if (_hp <= 0)
            Retire(true);
        else if (_hp < _hpMax * 0.7f || !_growth.enabled)
            StopAnimator();
    }

    private void ShowHealth() =>
        spriteRenderer.sprite = sprites[_hp >= _hpMax * 0.7f ? 0 : _hp >= _hpMax * 0.3f ? 1 : 2];

    private void Retire(bool broken)
    {
        if (_breaking) return;
        _breaking = true;
        _collider.enabled = false;
        _growth.enabled = false;
        ShowHealth();
        if (broken)
            Module.LoadController<AudioController>().PlaySpellSound(AduioConst.石头爆炸, 0.18f, 0.36f);
        FadeField(broken ? 0.17f : 0.28f);
    }

    public override void Close()
    {
        _lifetime?.Abort();
        _lifetime = null;
        _hpMax = 0;
        _hp = 0;
        base.Close();
    }
    
}
