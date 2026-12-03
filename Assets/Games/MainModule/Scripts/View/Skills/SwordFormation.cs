using System;
using System.Collections;
using Games.MainModule.Scripts.Const;
using UnityEngine;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

public class SwordFormation : View
{
    private SpriteRenderer _ring;

    public override void OnLoaded(params object[] param)
    {
        SpellViewLoader.Track(this, param);
        base.OnLoaded(param);
        _ring ??= GetComponent<SpriteRenderer>();
        if (!_ring || !_ring.sprite)
            throw new InvalidOperationException("剑阵缺少阵纹。");
        _ring.color = new Color(1f, 0.96f, 0.78f);
    }

    public SwordFormation SetExistTime(float time)
    {
        StartCoroutine(FadeOut(time));
        Module.LoadController<AudioController>().PlaySpellSound(AduioConst.剑阵);
        return this;
    }

    private IEnumerator FadeOut(float time)
    {
        double start = Time.timeAsDouble;
        while (Time.timeAsDouble - start < time)
        {
            float remaining = time - (float)(Time.timeAsDouble - start);
            _ring.color = new Color(1f, 0.96f, 0.78f, Mathf.Clamp01(remaining / 0.38f));
            yield return null;
        }
        Close();
    }
}
