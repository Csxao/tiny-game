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
    [SerializeField] int maxRevives = 1;         // 一局最多看几次广告复活
    public ParticleSystem deathFx;

    float deadAt;
    int revivesUsed;

    public State Current { get; private set; } = State.Ready;
    public bool IsPlaying => Current == State.Playing;
    public int Score { get; private set; }
    public bool CanRevive => Current == State.Dead && revivesUsed < maxRevives;

    Rigidbody2D playerRb;
    SpriteRenderer playerSprite;
    UIHud ui;
    PipeSpawner spawner;

    void Start()
    {
        playerRb = player.GetComponent<Rigidbody2D>();
        playerRb.simulated = false;

        playerSprite = player.GetComponent<SpriteRenderer>();
        if (playerSprite != null) playerSprite.enabled = false;

        Time.timeScale = 1f;
        ui = FindObjectOfType<UIHud>();
        spawner = FindObjectOfType<PipeSpawner>();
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

    public void StartGame()
    {
        if (Current != State.Ready) return;

        Current = State.Playing;
        playerRb.simulated = true;
        if (playerSprite != null) playerSprite.enabled = true;
        playerRb.velocity = Vector2.up * 5.5f;
        ui?.ShowHud();
    }

    public void Restart()
    {
        if (Current != State.Dead) return;
        if (Time.unscaledTime - deadAt < restartLock) return;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Revive()
    {
        if (!CanRevive) return;
        revivesUsed++;

        Current = State.Playing;
        deadAt = 0f;

        player.position = Vector3.zero;
        playerRb.simulated = true;
        playerRb.velocity = Vector2.up * 5.5f;
        if (playerSprite != null) playerSprite.enabled = true;

        if (spawner != null) spawner.ClearAll();

        ui?.ShowHud();
        ui?.SetScore(Score);
        AudioManager.I?.Click();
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
            deathFx.transform.position = player.position;
            deathFx.Play();
        }

        int best = PlayerPrefs.GetInt(BestKey, 0);
        if (Score > best)
        {
            best = Score;
            PlayerPrefs.SetInt(BestKey, best);
            PlayerPrefs.Save();
        }

        ui?.ShowDead(Score, best, CanRevive);
    }

    public void AddScore(int value)
    {
        if (IsPlaying) Score += value;
    }
}
