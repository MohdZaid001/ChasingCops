using UnityEngine;
using Unity.Services.LevelPlay;

public class AdsManager : MonoBehaviour
{
    public static AdsManager instance;

    [Header("LevelPlay Configuration")]
    [SerializeField] private string androidAppKey = "1d3002f55";
    [SerializeField] private string bannerAdUnitId;
    [SerializeField] private string interstitialAdUnitId;
    [SerializeField] private string rewardedAdUnitId;

    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [Header("Ad Settings")]
    [SerializeField] private int diamondReward = 3;
    [SerializeField] private float interstitialCooldown = 90f;
    [SerializeField] private float retryDelay = 15f;

    private LevelPlayBannerAd bannerAd;
    private LevelPlayInterstitialAd interstitialAd;
    private LevelPlayRewardedAd rewardedAd;

    private bool sdkInitialized;
    private bool bannerRequested = true;
    private bool bannerLoading;
    private bool bannerLoaded;
    private bool interstitialLoading;
    private bool rewardedLoading;
    private bool fullscreenShowing;

    private bool rewardPending;
    private bool rewardGranted;
    private int rewardType;
    private int rewardAmount;

    private float lastInterstitialTime = -999f;

    public bool IsInitialized => sdkInitialized;

    public bool IsRewardedReady =>
        sdkInitialized &&
        !fullscreenShowing &&
        !rewardPending &&
        rewardedAd != null &&
        rewardedAd.IsAdReady();

    public bool IsInterstitialReady =>
        sdkInitialized &&
        !fullscreenShowing &&
        interstitialAd != null &&
        interstitialAd.IsAdReady();

    private void Awake()
    {
        instance = this;

        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();
    }

    private void Start()
    {
        LevelPlay.OnInitSuccess += OnInitSuccess;
        LevelPlay.OnInitFailed += OnInitFailed;

        LevelPlay.Init(androidAppKey);
    }

    #region Initialization

    private void OnInitSuccess(LevelPlayConfiguration config)
    {
        if (sdkInitialized)
            return;

        sdkInitialized = true;

        Debug.Log("[Ads] LevelPlay initialized.");

        CreateBanner();
        CreateInterstitial();
        CreateRewarded();

        RefreshAdFreeStatus();
        LoadRewarded();
    }

    private void OnInitFailed(LevelPlayInitError error)
    {
        sdkInitialized = false;

        Debug.LogWarning("[Ads] Init failed: " + error);
    }

    #endregion

    #region Banner

    private void CreateBanner()
    {
        if (string.IsNullOrWhiteSpace(bannerAdUnitId))
            return;

        var bannerConfig = new LevelPlayBannerAd.Config.Builder()
            .SetSize(LevelPlayAdSize.BANNER)
            .SetPosition(LevelPlayBannerPosition.BottomCenter)
            .SetDisplayOnLoad(false)
            .SetRespectSafeArea(true)
            .Build();

        bannerAd = new LevelPlayBannerAd(
            bannerAdUnitId,
            bannerConfig
        );

        bannerAd.OnAdLoaded += OnBannerLoaded;
        bannerAd.OnAdLoadFailed += OnBannerLoadFailed;
    }

    public void LoadBanner()
    {
        bannerRequested = true;

        if (!sdkInitialized ||
            bannerAd == null ||
            AdFreeService.IsAdFree ||
            (gameManager != null && gameManager.play))
        {
            return;
        }

        if (bannerLoaded)
        {
            bannerAd.ShowAd();
            return;
        }

        if (bannerLoading)
            return;

        bannerLoading = true;
        bannerAd.LoadAd();
    }

    private void OnBannerLoaded(LevelPlayAdInfo info)
    {
        bannerLoading = false;
        bannerLoaded = true;

        if (bannerRequested &&
            !AdFreeService.IsAdFree &&
            (gameManager == null || !gameManager.play))
        {
            bannerAd.ShowAd();
        }
        else
        {
            bannerAd.HideAd();
        }

        Debug.Log("[Ads] Banner loaded.");
    }

    private void OnBannerLoadFailed(LevelPlayAdError error)
    {
        bannerLoading = false;
        bannerLoaded = false;

        Debug.LogWarning("[Ads] Banner load failed: " + error);

        CancelInvoke(nameof(RetryBanner));
        Invoke(nameof(RetryBanner), retryDelay);
    }

    private void RetryBanner()
    {
        if (bannerRequested)
            LoadBanner();
    }

    public void DestroyBanner()
    {
        bannerRequested = false;

        CancelInvoke(nameof(RetryBanner));

        // Hide instead of destroying so it can be reused.
        bannerAd?.HideAd();
    }

    #endregion

    #region Interstitial

    private void CreateInterstitial()
    {
        if (string.IsNullOrWhiteSpace(interstitialAdUnitId))
            return;

        interstitialAd =
            new LevelPlayInterstitialAd(interstitialAdUnitId);

        interstitialAd.OnAdLoaded += OnInterstitialLoaded;
        interstitialAd.OnAdLoadFailed += OnInterstitialLoadFailed;
        interstitialAd.OnAdClosed += OnInterstitialClosed;
        interstitialAd.OnAdDisplayFailed += OnInterstitialDisplayFailed;
    }

    public void LoadInterstitial()
    {
        if (!sdkInitialized ||
            interstitialAd == null ||
            AdFreeService.IsAdFree ||
            interstitialLoading ||
            interstitialAd.IsAdReady())
        {
            return;
        }

        interstitialLoading = true;
        interstitialAd.LoadAd();
    }

    public void InterstitialADWatch()
    {
        if (AdFreeService.IsAdFree)
            return;

        if (gameManager != null && gameManager.play)
            return;

        if (fullscreenShowing || rewardPending)
            return;

        if (Time.realtimeSinceStartup - lastInterstitialTime
            < interstitialCooldown)
        {
            return;
        }

        if (!IsInterstitialReady)
        {
            LoadInterstitial();
            return;
        }

        fullscreenShowing = true;
        interstitialAd.ShowAd();
    }

    private void OnInterstitialLoaded(LevelPlayAdInfo info)
    {
        interstitialLoading = false;

        Debug.Log("[Ads] Interstitial loaded.");
    }

    private void OnInterstitialLoadFailed(LevelPlayAdError error)
    {
        interstitialLoading = false;

        Debug.LogWarning(
            "[Ads] Interstitial load failed: " + error
        );

        CancelInvoke(nameof(LoadInterstitial));
        Invoke(nameof(LoadInterstitial), retryDelay);
    }

    private void OnInterstitialClosed(LevelPlayAdInfo info)
    {
        fullscreenShowing = false;
        lastInterstitialTime = Time.realtimeSinceStartup;

        LoadInterstitial();
    }

    private void OnInterstitialDisplayFailed(
        LevelPlayAdInfo info,
        LevelPlayAdError error)
    {
        fullscreenShowing = false;

        Debug.LogWarning(
            "[Ads] Interstitial display failed: " + error
        );

        CancelInvoke(nameof(LoadInterstitial));
        Invoke(nameof(LoadInterstitial), retryDelay);
    }

    #endregion

    #region Rewarded Ads

    private void CreateRewarded()
    {
        if (string.IsNullOrWhiteSpace(rewardedAdUnitId))
            return;

        rewardedAd =
            new LevelPlayRewardedAd(rewardedAdUnitId);

        rewardedAd.OnAdLoaded += OnRewardedLoaded;
        rewardedAd.OnAdLoadFailed += OnRewardedLoadFailed;
        rewardedAd.OnAdRewarded += OnRewardReceived;
        rewardedAd.OnAdClosed += OnRewardedClosed;
        rewardedAd.OnAdDisplayFailed += OnRewardedDisplayFailed;
    }

    public void LoadRewarded()
    {
        if (!sdkInitialized ||
            rewardedAd == null ||
            rewardedLoading ||
            rewardedAd.IsAdReady())
        {
            return;
        }

        rewardedLoading = true;
        rewardedAd.LoadAd();
    }

    public void ShowRewarded(
        int index,
        int doublerewardAmount = 0)
    {
        if (index < 1 || index > 4)
            return;

        if (fullscreenShowing || rewardPending)
            return;

        if (!IsRewardedReady)
        {
            Debug.Log("[Ads] Rewarded ad not ready.");

            LoadRewarded();
            return;
        }

        if (index == 2 &&
            (gameManager == null || !gameManager.IsDead()))
        {
            return;
        }

        if (index == 4)
        {
            if (PlayerPrefs.GetInt("DoubleRewardClaimed", 0) == 1)
                return;

            doublerewardAmount =
                PlayerPrefs.GetInt("CoinCollects", 0);

            if (doublerewardAmount <= 0)
                return;
        }

        rewardType = index;
        rewardAmount = doublerewardAmount;

        rewardGranted = false;
        rewardPending = true;
        fullscreenShowing = true;

        rewardedAd.ShowAd();
    }

    private void OnRewardedLoaded(LevelPlayAdInfo info)
    {
        rewardedLoading = false;

        Debug.Log("[Ads] Rewarded ad ready.");
    }

    private void OnRewardedLoadFailed(LevelPlayAdError error)
    {
        rewardedLoading = false;

        Debug.LogWarning(
            "[Ads] Rewarded load failed: " + error
        );

        CancelInvoke(nameof(LoadRewarded));
        Invoke(nameof(LoadRewarded), retryDelay);
    }

    private void OnRewardReceived(
        LevelPlayAdInfo info,
        LevelPlayReward reward)
    {
        if (!rewardPending || rewardGranted)
            return;

        rewardGranted = true;

        switch (rewardType)
        {
            case 1:

                // Spin credit
                PlayerPrefs.SetInt(
                    "Spin_AD",
                    PlayerPrefs.GetInt("Spin_AD", 0) + 1
                );

                break;

            case 2:

                // Second chance
                if (gameManager != null &&
                    gameManager.IsDead())
                {
                    gameManager.ReLife();
                }

                break;

            case 3:

                // Free diamonds
                PlayerPrefs.SetInt(
                    "Diamonds",
                    PlayerPrefs.GetInt("Diamonds", 0)
                    + diamondReward
                );

                break;

            case 4:

                // Double collected coins
                if (PlayerPrefs.GetInt(
                    "DoubleRewardClaimed", 0) == 0)
                {
                    PlayerPrefs.SetInt(
                        "Coins",
                        PlayerPrefs.GetInt("Coins", 0)
                        + rewardAmount
                    );

                    PlayerPrefs.SetInt(
                        "DoubleRewardClaimed", 1
                    );

                    if (gameManager != null)
                    {
                        gameManager.doubleRewardScreen
                            .SetActive(false);
                    }
                }

                break;
        }

        PlayerPrefs.Save();

        Debug.Log("[Ads] Reward granted: " + rewardType);

        if (!fullscreenShowing)
            ClearRewardRequest();
    }

    private void OnRewardedClosed(LevelPlayAdInfo info)
    {
        fullscreenShowing = false;

        if (rewardGranted)
        {
            ClearRewardRequest();
        }
        else
        {
            // Reward callback may arrive after ad closed.
            CancelInvoke(nameof(ClearRewardRequest));
            Invoke(nameof(ClearRewardRequest), 5f);
        }

        LoadRewarded();
    }

    private void OnRewardedDisplayFailed(
        LevelPlayAdInfo info,
        LevelPlayAdError error)
    {
        fullscreenShowing = false;

        ClearRewardRequest();

        Debug.LogWarning(
            "[Ads] Rewarded display failed: " + error
        );

        CancelInvoke(nameof(LoadRewarded));
        Invoke(nameof(LoadRewarded), retryDelay);
    }

    private void ClearRewardRequest()
    {
        CancelInvoke(nameof(ClearRewardRequest));

        rewardPending = false;
        rewardGranted = false;
        rewardType = 0;
        rewardAmount = 0;
    }

    #endregion

    #region Ad-Free System

    public void RefreshAdFreeStatus()
    {
        if (AdFreeService.IsAdFree)
        {
            bannerAd?.HideAd();

            CancelInvoke(nameof(RetryBanner));
            CancelInvoke(nameof(LoadInterstitial));

            Debug.Log("[Ads] Ad-free active.");
        }
        else
        {
            if (gameManager == null || !gameManager.play)
            {
                LoadBanner();
            }

            LoadInterstitial();
        }

        // Optional rewarded ads remain available.
        LoadRewarded();
    }

    #endregion

    private void OnDestroy()
    {
        CancelInvoke();

        LevelPlay.OnInitSuccess -= OnInitSuccess;
        LevelPlay.OnInitFailed -= OnInitFailed;

        if (bannerAd != null)
        {
            bannerAd.OnAdLoaded -= OnBannerLoaded;
            bannerAd.OnAdLoadFailed -= OnBannerLoadFailed;

            bannerAd.DestroyAd();
        }

        if (interstitialAd != null)
        {
            interstitialAd.OnAdLoaded -= OnInterstitialLoaded;
            interstitialAd.OnAdLoadFailed -= OnInterstitialLoadFailed;
            interstitialAd.OnAdClosed -= OnInterstitialClosed;
            interstitialAd.OnAdDisplayFailed -= OnInterstitialDisplayFailed;
        }

        if (rewardedAd != null)
        {
            rewardedAd.OnAdLoaded -= OnRewardedLoaded;
            rewardedAd.OnAdLoadFailed -= OnRewardedLoadFailed;
            rewardedAd.OnAdRewarded -= OnRewardReceived;
            rewardedAd.OnAdClosed -= OnRewardedClosed;
            rewardedAd.OnAdDisplayFailed -= OnRewardedDisplayFailed;
        }

        if (instance == this)
            instance = null;
    }
}