using System.Collections;
using UnityEngine;
using XFGameFramework;

public class Dissolve : View
{
    public Material Material;
    private static readonly int Color = Shader.PropertyToID("_Color");
    private static readonly int Fade = Shader.PropertyToID("_Fade");
    public Color DissolveColor;
    private SpriteRenderer _renderer;
    private MaterialPropertyBlock _properties;

    public override void OnLoaded(params object[] param)
    {
        base.OnLoaded(param);
        _renderer ??= GetComponent<SpriteRenderer>();
        _properties ??= new MaterialPropertyBlock();
        _renderer.sharedMaterial = Material;
        _properties.SetColor(Color, DissolveColor);
        StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        const float duration = 0.5f;
        var elapsed = 0f;
        while (elapsed < duration)
        {
            var progress = elapsed / duration;
            _properties.SetFloat(Fade, 1f - progress);
            _renderer.SetPropertyBlock(_properties);
            transform.localScale = Vector3.one * (1f + progress * 0.5f);
            yield return null;
            elapsed += Time.deltaTime;
        }

        Close();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        StopAllCoroutines();
        if (_renderer != null)
            _renderer.SetPropertyBlock(null);
    }
}
