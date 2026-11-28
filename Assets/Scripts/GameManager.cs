using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum State { Ready, Playing, Dead }

    [SerializeField] Transform player;
    [SerializeField] float topBound = 5f;
    [SerializeField] float bottomBound = -5f;

    public State Current { get; private set; } = State.Ready;
    public bool IsPlaying => Current == State.Playing;
    public float Score { get; private set; }

    Rigidbody2D playerRb;

    void Start()
    {
        playerRb = player.GetComponent<Rigidbody2D>();
        playerRb.simulated = false;
        Time.timeScale = 1f;
    }

    void Update()
    {
        bool pressed = Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space);

        if (Current == State.Ready && pressed)
        {
            Current = State.Playing;
            playerRb.simulated = true;
            playerRb.velocity = Vector2.up * 3f;
        }
        else if (Current == State.Playing)
        {
            Score += Time.deltaTime;

            if (player.position.y > topBound || player.position.y < bottomBound)
                Die();
        }
        else if (Current == State.Dead &&
                 (pressed || Input.GetKeyDown(KeyCode.R)))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void Die()
    {
        Current = State.Dead;
        playerRb.simulated = false;
    }

    void OnGUI()
    {
        var style = new GUIStyle(GUI.skin.label) { fontSize = 34 };
        style.normal.textColor = Color.white;

        GUI.Label(new Rect(20, 15, 400, 50), $"分数 {Score:F1}", style);

        if (Current == State.Ready)
            GUI.Label(new Rect(Screen.width / 2f - 120, Screen.height / 2f, 400, 50),
                      "点击 / 空格 起飞", style);

        if (Current == State.Dead)
            GUI.Label(new Rect(Screen.width / 2f - 160, Screen.height / 2f, 500, 50),
                      $"撞了！得分 {Score:F1}　点击 / R 重开", style);
    }
}