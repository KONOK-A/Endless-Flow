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

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        //60s后自动销毁
        _lifetime = TimerManager.DelayInvoke(gameObject, Close, MagicSkillData.durations[ProficiencyIndex], ignoreTimeScale: false);
        //根据熟练度设置血量
        _hp = MagicSkillData.skillValue1[ProficiencyIndex];
        _hpMax = _hp;
        GetComponent<Animator>().enabled = true;
        Module.LoadController<AudioController>().PlaySound(AduioConst.地震);
    }

    public void StopAnimator()
    {
        GetComponent<Animator>().enabled = false;
    }

    public override void TakeDamage(float damage)
    {
        if (!IsCastActive || !IsBattleActive) return;
        _hp -= damage;
        if (_hp >= _hpMax * 0.7)
        {
            spriteRenderer.sprite = sprites[0];
        }
        else if(_hp >= _hpMax * 0.3)
        {
            spriteRenderer.sprite = sprites[1];
        }
        else if (_hp > 0)
        {
            spriteRenderer.sprite = sprites[2];
        }
        if (_hp <= 0)
        {
            //血量为0，直接消失
            this.Close();
            _hp = 0;
        }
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
