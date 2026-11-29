using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class SetupUI
{
    const int RefW = 1920;
    const int RefH = 1080;

    static readonly Color PanelColor = new Color(0.05f, 0.06f, 0.09f, 0.72f);
    static readonly Color ButtonColor = new Color(0.98f, 0.76f, 0.22f, 1f);
    static readonly Color ReviveColor = new Color(0.36f, 0.78f, 1f, 1f);
    static readonly Color InkColor = new Color(0.06f, 0.07f, 0.10f, 1f);

    [MenuItem("Tools/搭建 UI（D4）")]
    public static void Build()
    {
        if (TMP_Settings.defaultFontAsset == null)
        {
            EditorUtility.DisplayDialog("缺少 TMP 资源",
                "先导入中文字体资源：\n\nWindow → TextMeshPro → Import TMP Essential Resources\n\n导入完成后再点一次本菜单。", "好");
            return;
        }

        if (Object.FindObjectOfType<GameManager>() == null)
        {
            EditorUtility.DisplayDialog("没找到 GameManager",
                "请先打开 Assets/Scenes/SampleScene.unity 再执行。", "好");
            return;
        }

        EnsureEventSystem();
        EnsureAdManager();

        var old = GameObject.Find("Canvas (UI)");
        if (old != null) Object.DestroyImmediate(old);

        var canvasGo = new GameObject("Canvas (UI)", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;   // 关键：不设成 Overlay 且没有 camera 的话，UI 一个像素都不会画
        canvas.sortingOrder = 10;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(RefW, RefH);
        scaler.matchWidthOrHeight = 0.5f;

        var hud = canvasGo.AddComponent<UIHud>();

        // ---------- 开始页 ----------
        var menu = Panel(canvasGo.transform, "MenuPanel", PanelColor);
        Label(menu.transform, "Title", "TINY FLY", 150, new Vector2(0, 250), new Vector2(1400, 200), FontStyles.Bold);
        Label(menu.transform, "Subtitle", "TAP TO FLY · MIND THE GAP", 46, new Vector2(0, 120), new Vector2(1400, 80));
        var menuBest = Label(menu.transform, "MenuBest", "BEST 0", 44, new Vector2(0, 30), new Vector2(600, 70),
                             TextAlignmentOptions.Center, FontStyles.Normal, new Color(1f, 0.78f, 0.3f));
        var startBtn = Button(menu.transform, "StartButton", "START", new Vector2(0, -150), new Vector2(440, 130));

        // ---------- 计分 HUD ----------
        var hudPanel = Panel(canvasGo.transform, "HUDPanel", Color.clear);
        hudPanel.GetComponent<Image>().raycastTarget = false;
        var scoreText = Label(hudPanel.transform, "Score", "0", 120, new Vector2(0, 380), new Vector2(600, 160));

        // ---------- 死亡结算页 ----------
        var dead = Panel(canvasGo.transform, "DeadPanel", PanelColor);
        Label(dead.transform, "DeadTitle", "GAME OVER", 120, new Vector2(0, 250), new Vector2(1200, 160), FontStyles.Bold);
        var deadScore = Label(dead.transform, "DeadScore", "SCORE 0", 64, new Vector2(0, 110), new Vector2(900, 90));
        var deadBest = Label(dead.transform, "DeadBest", "BEST 0", 46, new Vector2(0, 30), new Vector2(900, 70),
                             TextAlignmentOptions.Center, FontStyles.Normal, new Color(1f, 0.78f, 0.3f));
        var reviveBtn = Button(dead.transform, "ReviveButton", "WATCH AD  +1 LIFE",
                               new Vector2(0, -90), new Vector2(620, 120), ReviveColor);
        var restartBtn = Button(dead.transform, "RestartButton", "RETRY", new Vector2(0, -240), new Vector2(440, 120));

        hud.Bind(menu, hudPanel, dead, scoreText, deadScore, deadBest, menuBest, startBtn, restartBtn, reviveBtn);

        menu.SetActive(true);
        hudPanel.SetActive(false);
        dead.SetActive(false);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Selection.activeGameObject = canvasGo;

        Debug.Log("UI 搭建完成（含复活按钮），场景已保存。");
    }

    // ---------------- helpers ----------------

    static void EnsureEventSystem()
    {
        if (Object.FindObjectOfType<EventSystem>() != null) return;
        var go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        go.transform.SetParent(null);
    }

    static void EnsureAdManager()
    {
        if (Object.FindObjectOfType<AdManager>() != null) return;
        var go = new GameObject("AdManager");
        go.AddComponent<AdManager>();
        Debug.Log("已创建 AdManager 节点");
    }

    static GameObject Panel(Transform parent, string name, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        var img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = color.a > 0.01f;
        return go;
    }

    static TMP_Text Label(Transform parent, string name, string text, float size,
                          Vector2 pos, Vector2 sizeDelta,
                          FontStyles style = FontStyles.Normal,
                          Color? color = null)
    {
        return Label(parent, name, text, size, pos, sizeDelta, TextAlignmentOptions.Center, style, color);
    }

    static TMP_Text Label(Transform parent, string name, string text, float size,
                          Vector2 pos, Vector2 sizeDelta,
                          TextAlignmentOptions align, FontStyles style = FontStyles.Normal, Color? color = null)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = sizeDelta;

        var t = go.GetComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.alignment = align;
        t.fontStyle = style;
        t.color = color ?? Color.white;
        t.raycastTarget = false;
        return t;
    }

    static Button Button(Transform parent, string name, string label, Vector2 pos, Vector2 size, Color? color = null)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        var img = go.GetComponent<Image>();
        img.color = color ?? ButtonColor;

        var btn = go.GetComponent<Button>();
        btn.targetGraphic = img;

        Label(rt, "Label", label, 52, Vector2.zero, size, TextAlignmentOptions.Center, FontStyles.Bold, InkColor);
        return btn;
    }
}
