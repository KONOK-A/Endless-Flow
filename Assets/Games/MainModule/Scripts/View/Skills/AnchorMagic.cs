using UnityEngine;
using XFGameFramework;

public class AnchorMagic : View
{
    private SpriteRenderer _seal;
    private double _started;
    private bool _saved;

    public override void OnLoaded(params object[] param)
    {
        SpellViewLoader.Track(this, param);
        base.OnLoaded(param);
        _seal ??= GetComponent<SpriteRenderer>();
        _saved = false;
        transform.localScale = Vector3.one;
        if (_seal) _seal.color = Color.white;
    }

    internal void ShowSaved()
    {
        _saved = true;
        _started = Time.unscaledTimeAsDouble;
        if (_seal) _seal.sortingOrder = 3;
    }

    private void Update()
    {
        if (!_saved || !_seal) return;
        float elapsed = (float)(Time.unscaledTimeAsDouble - _started);
        float open = Mathf.Clamp01(elapsed / 0.23f);
        float settle = Mathf.Clamp01((elapsed - 0.48f) / 0.95f);
        float size = Mathf.Lerp(0.88f, 1.11f, open) * Mathf.Lerp(1f, 0.72f, settle);
        transform.localScale = Vector3.one * size;
        _seal.color = new Color(1f, 1f, 1f, 1f - settle * 0.58f);
    }
}
