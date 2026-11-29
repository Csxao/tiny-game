using UnityEngine;

[RequireComponent(typeof(Camera))]
public class GradientBackground : MonoBehaviour
{
    [SerializeField] Color topColor = new Color(0.16f, 0.24f, 0.42f, 1f);
    [SerializeField] Color bottomColor = new Color(0.04f, 0.05f, 0.10f, 1f);
    [SerializeField] float distance = 10f;

    Transform quad;

    void Awake()
    {
        Build();
    }

    void OnValidate()
    {
        if (quad != null) Apply();
    }

    void Build()
    {
        var shader = Shader.Find("TinyFly/Gradient");
        if (shader == null)
        {
            Debug.LogWarning("[GradientBackground] 找不到 TinyFly/Gradient，先保留相机底色");
            return;
        }

        var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
        go.name = "BG_Gradient";
        Destroy(go.GetComponent<Collider>());

        var mr = go.GetComponent<MeshRenderer>();
        mr.sharedMaterial = new Material(shader) { renderQueue = 900 };
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = false;

        quad = go.transform;
        quad.SetParent(transform, false);
        quad.localPosition = new Vector3(0f, 0f, distance);
        quad.localRotation = Quaternion.identity;

        Apply();
        Fit();
    }

    void Apply()
    {
        var mr = quad.GetComponent<MeshRenderer>();
        if (mr == null || mr.sharedMaterial == null) return;
        mr.sharedMaterial.SetColor("_TopColor", topColor);
        mr.sharedMaterial.SetColor("_BottomColor", bottomColor);
    }

    void Fit()
    {
        var cam = GetComponent<Camera>();
        float h = cam.orthographic ? cam.orthographicSize * 2f : 20f;
        float w = h * cam.aspect;
        quad.localScale = new Vector3(w, h, 1f);
    }

    void LateUpdate()
    {
        var cam = GetComponent<Camera>();
        if (quad == null || cam == null) return;
        float h = cam.orthographic ? cam.orthographicSize * 2f : 20f;
        float w = h * cam.aspect;
        if (Mathf.Abs(quad.localScale.x - w) > 0.01f || Mathf.Abs(quad.localScale.y - h) > 0.01f)
            quad.localScale = new Vector3(w, h, 1f);
    }
}
