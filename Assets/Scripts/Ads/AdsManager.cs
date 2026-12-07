using System.Collections;
using UnityEngine;

public class AdsManager : MonoBehaviour
{
    [Header("References")]
    public GameObject no_Internet_Panel;
    public GameManager gameManager;

    [Header("Ad Configuration")]
    [SerializeField] private string androidAppKey = "1d3002f55";
    [SerializeField] private string iosAppKey = "";

    private Toast toast;

    private bool sdkInitialized;
    private bool interstitialLoading;
    private bool interstitialShowing;
    private bool rewardedShowing;
    private bool rewardGranted;
    private bool bannerRequested;

    private int indexForRewardedAD;
    private int rewardAmount;

    private Coroutine rewardCloseCoroutine;

    private bool IsAdFree =>
        PlayerPrefs.GetInt("AD_Free_24", 0) == 1;

    private bool IsSupportedPlatform =>
        !Application.isEditor &&
        (Application.platform == RuntimePlatform.Android ||
         Application.platform == RuntimePlatform.IPhonePlayer);

    private void Awake()
    {
        toast = GetComponent<Toast>();
    }

    private void Start()
    {
        if (!IsSupportedPlatform)
            return;

        string appKey =
            Application.platform == RuntimePlatform.Android
                ? androidAppKey
                : iosAppKey;

        if (string.IsNullOrWhiteSpace(appKey))
        {
            Debug.LogWarning("[Ads] App key is missing.");
            return;
        }

#if DEVELOPMENT_BUILD
        IronSource.Agent.validateIntegration();
#endif

        IronSource.Agent.init(appKey);
    }

    #region SDK Events

    private void OnEnable()
    {
        IronSourceEvents.onSdkInitializationCompletedEvent
            += SdkInitialized;

        // Banner events
        IronSourceBannerEvents.onAdLoadFailedEvent
            += BannerOnAdLoadFailedEvent;

        // Interstitial events
        IronSourceInterstitialEvents.onAdReadyEvent
            += InterstitialOnAdReadyEvent;

        IronSourceInterstitialEvents.onAdLoadFailedEvent
            += InterstitialOnAdLoadFailed;

        IronSourceInterstitialEvents.onAdShowFailedEvent
            += InterstitialOnAdShowFailedEvent;

        IronSourceInterstitialEvents.onAdClosedEvent
            += InterstitialOnAdClosedEvent;

        // Rewarded events
        IronSourceRewardedVideoEvents.onAdRewardedEvent
            += RewardedVideoOnAdRewardedEvent;

        IronSourceRewardedVideoEvents.onAdClosedEvent
            += RewardedVideoOnAdClosedEvent;

        IronSourceRewardedVideoEvents.onAdShowFailedEvent
            += RewardedVideoOnAdShowFailedEvent;
    }

    private void OnDisable()
    {
        IronSourceEvents.onSdkInitializationCompletedEvent
            -= SdkInitialized;

        IronSourceBannerEvents.onAdLoadFailedEvent
            -= BannerOnAdLoadFailedEvent;

        IronSourceInterstitialEvents.onAdReadyEvent
            -= InterstitialOnAdReadyEvent;

        IronSourceInterstitialEvents.onAdLoadFailedEvent
            -= InterstitialOnAdLoadFailed;

        IronSourceInterstitialEvents.onAdShowFailedEvent
            -= InterstitialOnAdShowFailedEvent;

        IronSourceInterstitialEvents.onAdClosedEvent
            -= InterstitialOnAdClosedEvent;

        IronSourceRewardedVideoEvents.onAdRewardedEvent
            -= RewardedVideoOnAdRewardedEvent;

        IronSourceRewardedVideoEvents.onAdClosedEvent
            -= RewardedVideoOnAdClosedEvent;

        IronSourceRewardedVideoEvents.onAdShowFailedEvent
            -= RewardedVideoOnAdShowFailedEvent;

        StopAllCoroutines();
        rewardCloseCoroutine = null;

        ResetRewardState();

        interstitialLoading = false;
        interstitialShowing = false;
    }

    private void SdkInitialized()
    {
        sdkInitialized = true;

        Debug.Log("[Ads] SDK initialized successfully.");

        LoadAd();
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (sdkInitialized && IsSupportedPlatform)
        {
            IronSource.Agent.onApplicationPause(isPaused);
        }
    }

    #endregion

    #region Ad Management

    public void LoadAd()
    {
        if (!sdkInitialized || IsAdFree)
            return;

        LoadInterstitial();
        LoadBanner();
    }

    public void RefreshAdFreeStatus()
    {
        if (IsAdFree)
        {
            DestroyBanner();
        }
        else
        {
            LoadAd();
        }
    }

    private void ShowAdError(string message)
    {
        Debug.LogWarning("[Ads] " + message);

        if (no_Internet_Panel != null)
            no_Internet_Panel.SetActive(true);

        if (toast != null)
            toast.ShowToast(message);
    }

    private void HideAdError()
    {
        if (no_Internet_Panel != null)
            no_Internet_Panel.SetActive(false);
    }

    #endregion

    #region Banner Ads

    public void LoadBanner()
    {
        if (!sdkInitialized ||
            IsAdFree ||
            bannerRequested)
        {
            return;
        }

        bannerRequested = true;

        IronSource.Agent.loadBanner(
            IronSourceBannerSize.BANNER,
            IronSourceBannerPosition.BOTTOM
        );
    }

    public void DestroyBanner()
    {
        if (!sdkInitialized || !bannerRequested)
            return;

        IronSource.Agent.destroyBanner();

        bannerRequested = false;
    }

    private void BannerOnAdLoadFailedEvent(
        IronSourceError error)
    {
        bannerRequested = false;

        Debug.LogWarning("[Ads] Banner load failed: " + error);
    }

    #endregion

    #region Interstitial Ads

    public void LoadInterstitial()
    {
        if (!sdkInitialized ||
            IsAdFree ||
            interstitialLoading ||
            interstitialShowing)
        {
            return;
        }

        if (IronSource.Agent.isInterstitialReady())
            return;

        interstitialLoading = true;

        IronSource.Agent.loadInterstitial();
    }

    public void InterstitialADWatch()
    {
        ShowInterstitial();
    }

    public void ShowInterstitial()
    {
        if (!sdkInitialized ||
            IsAdFree ||
            interstitialShowing ||
            rewardedShowing)
        {
            return;
        }

        if (IronSource.Agent.isInterstitialReady())
        {
            interstitialShowing = true;

            IronSource.Agent.showInterstitial();
        }
        else
        {
            Debug.Log("[Ads] Interstitial not ready.");

            LoadInterstitial();
        }
    }

    private void InterstitialOnAdReadyEvent(
        IronSourceAdInfo adInfo)
    {
        interstitialLoading = false;

        Debug.Log("[Ads] Interstitial ready.");
    }

    private void InterstitialOnAdLoadFailed(
        IronSourceError error)
    {
        interstitialLoading = false;

        Debug.LogWarning(
            "[Ads] Interstitial load failed: " + error
        );
    }

    private void InterstitialOnAdShowFailedEvent(
        IronSourceError error,
        IronSourceAdInfo adInfo)
    {
        interstitialShowing = false;

        Debug.LogWarning(
            "[Ads] Interstitial show failed: " + error
        );

        LoadInterstitial();
    }

    private void InterstitialOnAdClosedEvent(
        IronSourceAdInfo adInfo)
    {
        interstitialShowing = false;

        LoadInterstitial();
    }

    #endregion

    #region Rewarded Ads

    public void LoadRewarded()
    {
        if (!sdkInitialized)
            return;

        // Legacy IronSource automatically loads rewarded ads.
        Debug.Log(
            "[Ads] Rewarded availability: " +
            IronSource.Agent.isRewardedVideoAvailable()
        );
    }

    public void ShowRewarded(
        int index,
        int doublerewardAmount = 0)
    {
        // 0 = No reward
        // 1 = Free spin
        // 2 = Second chance
        // 3 = Three diamonds
        // 4 = Double collected coins

        if (index < 0 || index > 4)
        {
            Debug.LogWarning("[Ads] Invalid reward index.");
            return;
        }

        if (rewardedShowing || interstitialShowing)
            return;

        if (!sdkInitialized)
        {
            ShowAdError("Ads are not ready. Try again.");
            return;
        }

        if (!IronSource.Agent.isRewardedVideoAvailable())
        {
            ShowAdError("Video unavailable. Try again later.");
            return;
        }

        HideAdError();

        indexForRewardedAD = index;

        rewardAmount = doublerewardAmount > 0
            ? doublerewardAmount
            : Mathf.Max(0, PlayerPrefs.GetInt("CoinCollects", 0));

        rewardGranted = false;
        rewardedShowing = true;

        IronSource.Agent.showRewardedVideo();
    }

    private void RewardedVideoOnAdRewardedEvent(
        IronSourcePlacement placement,
        IronSourceAdInfo adInfo)
    {
        // Prevent unexpected or duplicate rewards.
        if (!rewardedShowing || rewardGranted)
            return;

        rewardGranted = true;

        switch (indexForRewardedAD)
        {
            case 1:
                PlayerPrefs.SetInt(
                    "Spin_AD",
                    PlayerPrefs.GetInt("Spin_AD", 0) + 1
                );
                break;

            case 2:
                if (gameManager != null)
                    gameManager.ReLife();
                break;

            case 3:
                PlayerPrefs.SetInt(
                    "Diamonds",
                    PlayerPrefs.GetInt("Diamonds", 0) + 3
                );
                break;

            case 4:
                PlayerPrefs.SetInt(
                    "Coins",
                    PlayerPrefs.GetInt("Coins", 0) + rewardAmount
                );

                if (gameManager != null &&
                    gameManager.doubleRewardCoinText != null)
                {
                    gameManager.doubleRewardCoinText.text =
                        (rewardAmount * 2).ToString();
                }

                break;
        }

        PlayerPrefs.Save();

        if (indexForRewardedAD != 0 && toast != null)
        {
            toast.ShowToast("Reward received!");
        }
    }

    private void RewardedVideoOnAdClosedEvent(
        IronSourceAdInfo adInfo)
    {
        if (rewardCloseCoroutine != null)
            StopCoroutine(rewardCloseCoroutine);

        rewardCloseCoroutine =
            StartCoroutine(FinishRewardSession());
    }

    private IEnumerator FinishRewardSession()
    {
        // Reward callback may arrive after the close callback.
        yield return new WaitForSecondsRealtime(3f);

        ResetRewardState();

        rewardCloseCoroutine = null;
    }

    private void RewardedVideoOnAdShowFailedEvent(
        IronSourceError error,
        IronSourceAdInfo adInfo)
    {
        if (rewardCloseCoroutine != null)
        {
            StopCoroutine(rewardCloseCoroutine);
            rewardCloseCoroutine = null;
        }

        ResetRewardState();

        Debug.LogWarning(
            "[Ads] Rewarded show failed: " + error 
        );

        ShowAdError("Unable to show video. Try again.");
    }

    private void ResetRewardState()
    {
        rewardedShowing = false;
        rewardGranted = false;
        indexForRewardedAD = 0;
        rewardAmount = 0;
    }

    #endregion
}