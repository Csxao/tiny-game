using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerTrail : MonoBehaviour
{
    [SerializeField] float lifeTime = 0.28f;
    [SerializeField] float startWidth = 0.45f;
    [SerializeField] Color tint = new Color(1f, 0.85f, 0.35f, 0.55f);

    void Awake()
    {
        var sr = GetComponent<SpriteRenderer>();

        var trail = gameObject.GetComponent<TrailRenderer>();
        if (trail == null) trail = gameObject.AddComponent<TrailRenderer>();

        trail.time = lifeTime;
        trail.startWidth = startWidth;
        trail.endWidth = 0f;
        trail.numCapVertices = 4;
        trail.numCornerVertices = 4;
        trail.alignment = LineAlignment.View;
        trail.textureMode = LineTextureMode.Stretch;

        var mat = new Material(Shader.Find("Sprites/Default"));
        trail.material = mat;

        var g = new Gradient();
        g.SetKeys(
            new[]
            {
                new GradientColorKey(tint, 0f),
                new GradientColorKey(tint, 1f)
            },
            new[]
            {
                new GradientAlphaKey(tint.a, 0f),
                new GradientAlphaKey(0f, 1f)
            });
        trail.colorGradient = g;

        trail.sortingLayerID = sr.sortingLayerID;
        trail.sortingOrder = sr.sortingOrder - 1;
        trail.emitting = true;
    }
}
