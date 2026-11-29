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
    [SerializeField] Button reviveButton;

    GameManager gm;
    int lastScore;

    public void Bind(GameObject menu, GameObject hud, GameObject dead,
                     TMP_Text score, TMP_Text deadScore, TMP_Text deadBest, TMP_Text menuBest,
                     Button start, Button restart, Button revive)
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
        reviveButton = revive;
    }

    void Awake()
    {
        gm = FindObjectOfType<GameManager>();

        if (startButton != null) startButton.onClick.AddListener(OnStartClicked);
        if (restartButton != null) restartButton.onClick.AddListener(OnRestartClicked);
        if (reviveButton != null) reviveButton.onClick.AddListener(OnReviveClicked);
    }

    void Start()
    {
        ShowMenu();
        Debug.Log("UIHud 就绪", this);
    }

    void OnStartClicked()
    {
        AudioManager.I?.Click();
        UIPunch.Play(startButton != null ? startButton.transform : transform, 0.12f);
        if (gm != null) gm.StartGame();
    }

    void OnRestartClicked()
    {
        AudioManager.I?.Click();
        UIPunch.Play(restartButton != null ? restartButton.transform : transform, 0.12f);
        if (gm != null) gm.Restart();
    }

    void OnReviveClicked()
    {
        if (gm == null || AdManager.I == null) return;

        AudioManager.I?.Click();
        if (reviveButton != null) reviveButton.interactable = false;

        AdManager.I.ShowRewarded(
            onReward: () => gm.Revive(),
            onUnavailable: () =>
            {
                if (reviveButton != null) reviveButton.interactable = true;
                Debug.LogWarning("激励视频还没准备好，稍后再点");
            });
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
        lastScore = 0;
        SetScore(0);
    }

    public void ShowDead(int score, int best, bool canRevive)
    {
        SetPanels(menu: false, hud: false, dead: true);
        if (deadScoreText != null) deadScoreText.text = $"SCORE {score}";
        if (deadBestText != null) deadBestText.text = score >= best ? "NEW BEST!" : $"BEST {best}";

        if (reviveButton != null)
        {
            reviveButton.gameObject.SetActive(canRevive);
            reviveButton.interactable = true;
        }
    }

    public void SetScore(int score)
    {
        if (scoreText == null) return;

        bool gained = score > lastScore;
        scoreText.text = score.ToString();
        if (gained) UIPunch.Play(scoreText.transform, 0.25f, 0.12f);
        lastScore = score;
    }

    void SetPanels(bool menu, bool hud, bool dead)
    {
        if (menuPanel != null) menuPanel.SetActive(menu);
        if (hudPanel != null) hudPanel.SetActive(hud);
        if (deadPanel != null) deadPanel.SetActive(dead);
    }
}
