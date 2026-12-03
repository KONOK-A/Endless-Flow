using UnityEngine;

// A quiet, uneven ink edge for fields and short contact cues, at one world unit per sprite.
internal static class SpellInk
{
    private static Sprite _ring;

    internal static SpriteRenderer CreateRenderer(Transform parent, Material material, string objectName, Sprite outline = null)
    {
        var art = new GameObject(objectName);
        art.transform.SetParent(parent, false);
        var renderer = art.AddComponent<SpriteRenderer>();
        renderer.sharedMaterial = material;
        renderer.sprite = outline ? outline : _ring ? _ring : _ring = MakeBrushRing();
        renderer.sortingLayerName = "MagicBack";
        return renderer;
    }

    private static Sprite MakeBrushRing()
    {
        const int size = 128;
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            var point = new Vector2(x + 0.5f, y + 0.5f) / (size * 0.5f) - Vector2.one;
            float angle = Mathf.Atan2(point.y, point.x);
            float innerInk = Mathf.Sin(7f * angle) * 0.008f + Mathf.Sin(13f * angle) * 0.006f;
            float distance = Mathf.Abs(point.magnitude - (0.956f + innerInk));
            float opacity = Mathf.Clamp01(1f - distance / 0.026f);
            opacity *= 0.61f + 0.39f * Mathf.Pow(Mathf.Cos(angle * 4.5f), 2f);
            pixels[y * size + x] = new Color32(255, 255, 255, (byte)(opacity * 255));
        }
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "Spell ink boundary",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        var sprite = Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * 0.5f, size,
            0, SpriteMeshType.FullRect, Vector4.zero, false);
        sprite.name = texture.name;
        return sprite;
    }
}
