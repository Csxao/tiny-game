using UnityEngine;

public class PipePair : MonoBehaviour
{
    [SerializeField] Transform top;
    [SerializeField] Transform bottom;

    const float Ceiling = 9f;
    const float Floor = -9f;
    const float Width = 1.2f;
    const float CapR = Width * 0.5f;

    static Sprite circleSprite;

    SpriteRenderer topSr;
    SpriteRenderer bottomSr;
    SpriteRenderer capTopSr;
    SpriteRenderer capBottomSr;

    Color topBase, bottomBase;

    ObjectPool owner;
    GameManager gm;
    Transform player;
    float speed;
    bool scored;

    public void Init(ObjectPool pool, GameManager gameManager, Transform playerTf)
    {
        owner = pool;
        gm = gameManager;
        player = playerTf;
        scored = false;

        topSr = top.GetComponent<SpriteRenderer>();
        bottomSr = bottom.GetComponent<SpriteRenderer>();
        if (topSr != null) topBase = topSr.color;
        if (bottomSr != null) bottomBase = bottomSr.color;

        if (capTopSr == null) capTopSr = CreateCap("CapTop", topSr, topBase);
        if (capBottomSr == null) capBottomSr = CreateCap("CapBottom", bottomSr, bottomBase);

        capTopSr.color = topBase;
        capBottomSr.color = bottomBase;
    }

    public void Setup(float gapCenterY, float gapSize, float moveSpeed)
    {
        float half = gapSize * 0.5f;

        float topEdge = gapCenterY + half;
        float topHeight = Mathf.Max(0.01f, Ceiling - topEdge - CapR);
        top.localScale = new Vector3(Width, topHeight, 1f);
        top.localPosition = new Vector3(0f, topEdge + CapR + topHeight * 0.5f, 0f);
        FitCollider(top, topHeight, -1f);

        float bottomEdge = gapCenterY - half;
        float bottomHeight = Mathf.Max(0.01f, bottomEdge - Floor - CapR);
        bottom.localScale = new Vector3(Width, bottomHeight, 1f);
        bottom.localPosition = new Vector3(0f, bottomEdge - CapR - bottomHeight * 0.5f, 0f);
        FitCollider(bottom, bottomHeight, 1f);

        if (capTopSr != null)
            capTopSr.transform.localPosition = new Vector3(0f, topEdge + CapR, 0f);
        if (capBottomSr != null)
            capBottomSr.transform.localPosition = new Vector3(0f, bottomEdge - CapR, 0f);

        speed = moveSpeed;
        transform.localPosition = new Vector3(12f, 0f, 0f);
    }

    public void Recycle()
    {
        if (owner != null) owner.Release(gameObject);
    }

    void FitCollider(Transform t, float bodyHeight, float dir)
    {
        var bc = t.GetComponent<BoxCollider2D>();
        if (bc == null) return;

        bc.size = new Vector2(1f, (bodyHeight + CapR) / bodyHeight);
        bc.offset = new Vector2(0f, dir * CapR * 0.5f / bodyHeight);
    }

    SpriteRenderer CreateCap(string capName, SpriteRenderer body, Color color)
    {
        var go = new GameObject(capName);
        go.transform.SetParent(transform, false);
        go.transform.localScale = new Vector3(Width, Width, 1f);
        go.transform.localPosition = Vector3.zero;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetCircle();
        sr.color = color;

        if (body != null)
        {
            sr.sortingLayerID = body.sortingLayerID;
            sr.sortingOrder = body.sortingOrder;
        }

        return sr;
    }

    static Sprite GetCircle()
    {
        if (circleSprite == null)
            circleSprite = RoundedSprite.Build(128, 64, 0, Color.white, Color.white);
        return circleSprite;
    }

    void Update()
    {
        if (gm == null || !gm.IsPlaying) return;

        transform.position += Vector3.left * (speed * Time.deltaTime);

        if (!scored && transform.position.x < player.position.x)
        {
            scored = true;
            gm.AddScore(1);
            AudioManager.I?.Score();
            StartCoroutine(Flash());
        }

        if (transform.position.x < -14f && owner != null)
            owner.Release(gameObject);
    }

    System.Collections.IEnumerator Flash()
    {
        if (topSr == null || bottomSr == null) yield break;

        var hot = new Color(1f, 0.72f, 0.2f);
        topSr.color = hot;
        bottomSr.color = hot;
        if (capTopSr != null) capTopSr.color = hot;
        if (capBottomSr != null) capBottomSr.color = hot;

        yield return new WaitForSeconds(0.06f);

        if (topSr != null) topSr.color = topBase;
        if (bottomSr != null) bottomSr.color = bottomBase;
        if (capTopSr != null) capTopSr.color = topBase;
        if (capBottomSr != null) capBottomSr.color = bottomBase;
    }

    void OnDisable()
    {
        StopAllCoroutines();
        if (topSr != null) topSr.color = topBase;
        if (bottomSr != null) bottomSr.color = bottomBase;
        if (capTopSr != null) capTopSr.color = topBase;
        if (capBottomSr != null) capBottomSr.color = bottomBase;
    }
}
