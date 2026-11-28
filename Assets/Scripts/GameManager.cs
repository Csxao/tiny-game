using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum State { Ready, Playing, Dead }

    public const string BestKey = "BestScore";

    [SerializeField] Transform player;
    [SerializeField] float topBound = 5f;
    [SerializeField] float bottomBound = -5f;
    [SerializeField] float restartLock = 0.4f;   // 死亡后锁定这么久才接受重开，防误触
    public ParticleSystem deathFx;

    float deadAt;

    public State Current { get; private set; } = State.Ready;
    public bool IsPlaying => Current == State.Playing;
    public int Score { get; private set; }

    Rigidbody2D playerRb;
    SpriteRenderer playerSprite;
    UIHud ui;

    void Start()
    {
        playerRb = player.GetComponent<Rigidbody2D>();
        playerRb.simulated = false;

        playerSprite = player.GetComponent<SpriteRenderer>();
        if (playerSprite != null) playerSprite.enabled = false;   // 开始页不该看到方块

        Time.timeScale = 1f;
        ui = FindObjectOfType<UIHud>();
    }

    void Update()
    {
        if (Current == State.Playing)
        {
            if (player.position.y > topBound || player.position.y < bottomBound)
                Die();

            ui?.SetScore(Score);
        }
        else if (Current == State.Dead &&
                 Time.unscaledTime - deadAt > restartLock &&
                 Input.GetKeyDown(KeyCode.R))
        {
            Restart();
        }
    }

    /// <summary>由开始页按钮调用。</summary>
    public void StartGame()
    {
        if (Current != State.Ready) return;

        Current = State.Playing;
        playerRb.simulated = true;
        if (playerSprite != null) playerSprite.enabled = true;
        playerRb.velocity = Vector2.up * 5.5f;
        ui?.ShowHud();
    }

    /// <summary>由结算页按钮或 R 键调用。</summary>
    public void Restart()
    {
        if (Current != State.Dead) return;
        if (Time.unscaledTime - deadAt < restartLock) return;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Die()
    {
        if (Current != State.Playing) return;
        Current = State.Dead;
        deadAt = Time.unscaledTime;

        AudioManager.I?.Hit();
        CameraShake.I?.Shake();

        if (deathFx != null)
        {
            deathFx.transform.position = player.position;   // 炸在玩家身上，而不是屏幕中心
            deathFx.Play();
        }

        int best = PlayerPrefs.GetInt(BestKey, 0);
        if (Score > best)
        {
            best = Score;
            PlayerPrefs.SetInt(BestKey, best);
            PlayerPrefs.Save();
        }

        ui?.ShowDead(Score, best);
    }

    public void AddScore(int value)
    {
        if (IsPlaying) Score += value;
    }
}
