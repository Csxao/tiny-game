using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] float jumpSpeed = 5.5f;
    [SerializeField] float maxFallSpeed = 9f;

    Rigidbody2D rb;
    GameManager gm;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        gm = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        if (gm == null || !gm.IsPlaying) return;

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            AudioManager.I?.Flap();
            rb.velocity = Vector2.up * jumpSpeed;
        }

        if (rb.velocity.y < -maxFallSpeed)
            rb.velocity = new Vector2(0f, -maxFallSpeed);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (gm == null || !gm.IsPlaying) return;
        if (other.GetComponentInParent<PipePair>() != null)
            gm.Die();
    }
}