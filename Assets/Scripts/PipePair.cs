using UnityEngine;

public class PipePair : MonoBehaviour
{
    [SerializeField] Transform top;
    [SerializeField] Transform bottom;

    const float Ceiling = 9f;
    const float Floor = -9f;
    const float Width = 1.2f;

    SpriteRenderer topSr;
    SpriteRenderer bottomSr;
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
    }

    public void Setup(float gapCenterY, float gapSize, float moveSpeed)
    {
        float half = gapSize * 0.5f;

        float topEdge = gapCenterY + half;
        float topHeight = Ceiling - topEdge;
        top.localScale = new Vector3(Width, topHeight, 1f);
        top.localPosition = new Vector3(0f, topEdge + topHeight * 0.5f, 0f);

        float bottomEdge = gapCenterY - half;
        float bottomHeight = bottomEdge - Floor;
        bottom.localScale = new Vector3(Width, bottomHeight, 1f);
        bottom.localPosition = new Vector3(0f, bottomEdge - bottomHeight * 0.5f, 0f);

        speed = moveSpeed;
        transform.localPosition = new Vector3(12f, 0f, 0f);
    }

    public void Recycle()
    {
        if (owner != null) owner.Release(gameObject);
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

        topSr.color = new Color(1f, 0.72f, 0.2f);
        bottomSr.color = new Color(1f, 0.72f, 0.2f);
        yield return new WaitForSeconds(0.06f);

        if (topSr != null) topSr.color = topBase;
        if (bottomSr != null) bottomSr.color = bottomBase;
    }

    void OnDisable()
    {
        StopAllCoroutines();
        if (topSr != null)    topSr.color = topBase;
        if (bottomSr != null) bottomSr.color = bottomBase;
    }
}
