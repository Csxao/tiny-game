using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIHud : MonoBehaviour
{
    [SerializeField] GameObject menuPanel;
    [SerializeField] GameObject hudPanel;
    [SerializeField] GameObject deadPanel;

    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text deadScoreText;
    [SerializeField] TMP_Text deadBestText;
    [SerializeField] TMP_Text menuBestText;

    [SerializeField] Button startButton;
    [SerializeField] Button restartButton;

    GameManager gm;

    public void Bind(GameObject menu, GameObject hud, GameObject dead,
                     TMP_Text score, TMP_Text deadScore, TMP_Text deadBest, TMP_Text menuBest,
                     Button start, Button restart)
    {
        menuPanel = menu;
        hudPanel = hud;
        deadPanel = dead;
        scoreText = score;
        deadScoreText = deadScore;
        deadBestText = deadBest;
        menuBestText = menuBest;
        startButton = start;
        restartButton = restart;
    }

    void Awake()
    {
        gm = FindObjectOfType<GameManager>();

        if (startButton != null) startButton.onClick.AddListener(OnStartClicked);
        if (restartButton != null) restartButton.onClick.AddListener(OnRestartClicked);
    }

    void Start()
    {
        ShowMenu();
        Debug.Log("UIHud 就绪", this);
    }

    void OnStartClicked()
    {
        AudioManager.I?.Click();
        if (gm != null) gm.StartGame();
    }

    void OnRestartClicked()
    {
        AudioManager.I?.Click();
        if (gm != null) gm.Restart();
    }

    // ---------- 对外接口 ----------

    public void ShowMenu()
    {
        SetPanels(menu: true, hud: false, dead: false);
        if (menuBestText != null)
            menuBestText.text = $"BEST {PlayerPrefs.GetInt(GameManager.BestKey, 0)}";
    }

    public void ShowHud()
    {
        SetPanels(menu: false, hud: true, dead: false);
        SetScore(0);
    }

    public void ShowDead(int score, int best)
    {
        SetPanels(menu: false, hud: false, dead: true);
        if (deadScoreText != null) deadScoreText.text = $"SCORE {score}";
        if (deadBestText != null) deadBestText.text = score >= best ? "NEW BEST!" : $"BEST {best}";
    }

    public void SetScore(int score)
    {
        if (scoreText != null) scoreText.text = score.ToString();
    }

    void SetPanels(bool menu, bool hud, bool dead)
    {
        if (menuPanel != null) menuPanel.SetActive(menu);
        if (hudPanel != null) hudPanel.SetActive(hud);
        if (deadPanel != null) deadPanel.SetActive(dead);
    }
}
