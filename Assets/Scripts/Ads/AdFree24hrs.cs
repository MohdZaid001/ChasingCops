using UnityEngine;

public class AdFree24hrs : MonoBehaviour
{
    public static AdFree24hrs instance;

    [SerializeField] private AdsManager adsManager;

    private bool wasAdFree;
    private float nextCheck;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        wasAdFree = AdFreeService.IsAdFree;

        if (!wasAdFree &&
            PlayerPrefs.GetInt("AD_Free_24", 0) == 1)
        {
            AdFreeService.Clear();
        }

        adsManager?.RefreshAdFreeStatus();
    }

    private void Update()
    {
        if (Time.unscaledTime < nextCheck)
            return;

        nextCheck = Time.unscaledTime + 1f;

        CheckStatus();
    }

    private void CheckStatus()
    {
        bool isAdFree = AdFreeService.IsAdFree;

        if (wasAdFree == isAdFree)
            return;

        wasAdFree = isAdFree;

        if (!isAdFree)
        {
            AdFreeService.Clear();
            Debug.Log("[Ads] Ad-free period expired");
        }

        adsManager?.RefreshAdFreeStatus();
    }

    public void Activate()
    {
        AdFreeService.Activate24Hours();

        wasAdFree = true;

        adsManager?.RefreshAdFreeStatus();
    }

    public string TimeRemaining()
    {
        return AdFreeService.TimeRemaining();
    }

    private void OnApplicationPause(bool paused)
    {
        if (!paused)
            CheckStatus();
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }
}