using System;
using UnityEngine;
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
using GoogleMobileAds.Api;
#endif

public class AdManager : MonoBehaviour
{
    public static AdManager I { get; private set; }

#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
    const bool CanServeAds = true;
#if UNITY_ANDROID
    const string RewardedUnitId = "ca-app-pub-3940256099942544/5224354917";
#else
    const string RewardedUnitId = "ca-app-pub-3940256099942544/1712485313";
#endif
#else
    const bool CanServeAds = false;
    const string RewardedUnitId = "";
#endif

    Action pendingReward;
    bool earned;

    [Tooltip("没有广告环境时用来验证流程：勾上后 2 秒直接发奖。上线前必须关掉。")]
    [SerializeField] bool debugFakeAd = false;

#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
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
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        if (debugFakeAd || string.IsNullOrEmpty(RewardedUnitId)) return;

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
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            if (debugFakeAd) return true;
            return rewardedAd != null && rewardedAd.CanShowAd();
#else
            return true;
#endif
        }
    }

    public void ShowRewarded(Action onReward, Action onUnavailable = null)
    {
        if (onReward == null) return;

        if (!CanServeAds || debugFakeAd)
        {
            Debug.Log("[AdManager] 当前平台没有真实广告，2 秒后模拟发奖");
            StartCoroutine(FakeReward(onReward));
            return;
        }

#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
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
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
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
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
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
