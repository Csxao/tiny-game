using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class RoundedSprite : MonoBehaviour
{
    [SerializeField] int size = 128;
    [SerializeField, Range(0, 64)] int radius = 26;
    [SerializeField, Range(0, 16)] int outline = 5;
    [SerializeField] Color outlineColor = new Color(0.07f, 0.08f, 0.14f, 1f);

    void Awake()
    {
        var sr = GetComponent<SpriteRenderer>();
        Color fill = sr.color;
        sr.sprite = Build(size, radius, outline, fill, outlineColor);
        sr.color = Color.white;
    }

    public static Sprite Build(int size, int radius, int outline, Color fill, Color line)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            name = "RoundedRect"
        };

        var px = new Color32[size * size];
        float half = size * 0.5f;
        float r = Mathf.Clamp(radius, 0, size / 2);
        float rIn = Mathf.Max(0f, r - outline);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(0f, Mathf.Abs(x + 0.5f - half) - (half - r));
                float dy = Mathf.Max(0f, Mathf.Abs(y + 0.5f - half) - (half - r));
                float d = Mathf.Sqrt(dx * dx + dy * dy);

                float aOuter = Mathf.Clamp01(r - d + 0.5f);
                float aInner = Mathf.Clamp01(rIn - d + 0.5f);

                Color c;
                if (aOuter <= 0f) c = Color.clear;
                else if (aInner >= 1f) c = fill;
                else
                {
                    Color edge = Color.Lerp(line, fill, Mathf.Clamp01((r - d) / Mathf.Max(0.001f, outline)));
                    edge.a = 1f;
                    c = edge;
                }

                c.a *= aOuter;
                px[y * size + x] = c;
            }
        }

        tex.SetPixels32(px);
        tex.Apply(false, false);

        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f),
                             size, 0, SpriteMeshType.FullRect);
    }
}
