using System;
using UnityEngine;
#if !UNITY_EDITOR
using GoogleMobileAds.Api;
#endif

/// <summary>
/// 激励视频封装：只负责加载和展示，发什么奖励由调用方决定。
/// 编辑器里不加载广告，点按钮直接模拟发奖，方便测流程。
/// </summary>
public class AdManager : MonoBehaviour
{
    public static AdManager I { get; private set; }

#if UNITY_EDITOR
    const string RewardedUnitId = "";
#elif UNITY_ANDROID
    const string RewardedUnitId = "ca-app-pub-3940256099942544/5224354917";
#elif UNITY_IOS
    const string RewardedUnitId = "ca-app-pub-3940256099942544/1712485313";
#else
    const string RewardedUnitId = "";
#endif

    Action pendingReward;
    bool earned;

    [Tooltip("导出的 APK 连不上 Google 时用来验证流程：勾上后 2 秒直接发奖。上线前必须关掉。")]
    [SerializeField] bool debugFakeAd = false;

#if !UNITY_EDITOR
    RewardedAd rewardedAd;
    bool initialized;
    bool loading;
#endif

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
#if !UNITY_EDITOR
        if (string.IsNullOrEmpty(RewardedUnitId)) return;

        MobileAds.Initialize(status =>
        {
            initialized = true;
            LoadRewarded();
        });
#endif
    }

    public bool IsReady
    {
        get
        {
#if UNITY_EDITOR
            return true;
#else
            if (debugFakeAd) return true;
            return rewardedAd != null && rewardedAd.CanShowAd();
#endif
        }
    }

    public void ShowRewarded(Action onReward, Action onUnavailable = null)
    {
        if (onReward == null) return;

        if (debugFakeAd)
        {
            Debug.Log("[AdManager] debugFakeAd 已开启，2 秒后直接发奖");
            StartCoroutine(FakeReward(onReward));
            return;
        }

#if UNITY_EDITOR
        Debug.Log("[AdManager] 编辑器模拟：直接发奖");
        onReward.Invoke();
#else
        if (!IsReady)
        {
            onUnavailable?.Invoke();
            LoadRewarded();
            return;
        }

        pendingReward = onReward;
        earned = false;
        try
        {
            rewardedAd.Show(reward => earned = true);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[AdManager] 展示异常: {e.Message}");
            pendingReward = null;
            onUnavailable?.Invoke();
            LoadRewarded();
        }
#endif
    }

    System.Collections.IEnumerator FakeReward(Action cb)
    {
        yield return new WaitForSecondsRealtime(2f);
        cb?.Invoke();
    }

    public void LoadRewarded()
    {
#if !UNITY_EDITOR
        if (debugFakeAd) return;
        if (string.IsNullOrEmpty(RewardedUnitId) || loading || !initialized) return;
        loading = true;

        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        RewardedAd.Load(RewardedUnitId, new AdRequest(), (ad, error) =>
        {
            loading = false;

            if (error != null || ad == null)
            {
                Debug.LogWarning($"[AdManager] 加载失败: {error}");
                Invoke(nameof(LoadRewarded), 5f);
                return;
            }

            rewardedAd = ad;
            rewardedAd.OnAdFullScreenContentClosed += HandleClosed;
            rewardedAd.OnAdFullScreenContentFailed += err =>
            {
                Debug.LogWarning($"[AdManager] 展示失败: {err}");
                HandleClosed();
            };
        });
#endif
    }

    void HandleClosed()
    {
#if !UNITY_EDITOR
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        Action cb = pendingReward;
        bool didEarn = earned;
        pendingReward = null;
        earned = false;

        LoadRewarded();
        if (didEarn && cb != null) cb();
#endif
    }
}
