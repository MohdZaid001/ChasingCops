using EasyUI.PickerWheelUI;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Spinner : MonoBehaviour
{
    [Header("References")]
    public AdsManager adsManager;

    [Header("Spin Wheel")]
    [SerializeField] private Button uiSpinButton;
    [SerializeField] private TMP_Text uiSpinButtonText;
    [SerializeField] private Image uiSpinButtonADImage;
    [SerializeField] private PickerWheel pickerWheel;

    [Header("Reward UI")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject winPricePanel;
    [SerializeField] private TMP_Text[] texts;
    [SerializeField] private Image[] iconImages;

    [Header("Reward Icons")]
    [SerializeField] private Sprite iconGoodLuck;
    [SerializeField] private Sprite iconSpin;
    [SerializeField] private Sprite iconBadLuck;
    [SerializeField] private Sprite icon24hrs;
    [SerializeField] private Sprite iconCoin;
    [SerializeField] private Sprite iconDiamond;

    private const string SpinKey = "Spin_AD";
    private const int CreditsPerSpin = 2;

    private bool spin = false;
    private int lastCredits = -1;

    private Coroutine winPanelCoroutine;
    private Coroutine winPanelAnimation;

    private int SpinCredits =>
        Mathf.Max(0, PlayerPrefs.GetInt(SpinKey, 0));

    private void Start()
    {
        if (!PlayerPrefs.HasKey(SpinKey))
        {
            PlayerPrefs.SetInt(SpinKey, 0);
            PlayerPrefs.Save();
        }

        RefreshSpinUI();
    }

    private void Update()
    {
        if (spin)
            return;

        // Refresh UI only when spin credits change.
        if (lastCredits != SpinCredits)
        {
            RefreshSpinUI();
        }
    }

    #region Spin UI

    private void RefreshSpinUI()
    {
        int credits = SpinCredits;
        int availableSpins = credits / CreditsPerSpin;

        lastCredits = credits;

        uiSpinButton.interactable = !spin;

        if (availableSpins > 1)
        {
            uiSpinButtonText.text =
                $"You Have {availableSpins} Spins";

            uiSpinButtonADImage.gameObject.SetActive(false);
        }
        else if (availableSpins == 1)
        {
            uiSpinButtonText.text = "Spin";

            uiSpinButtonADImage.gameObject.SetActive(false);
        }
        else
        {
            uiSpinButtonText.text =
                $"{credits}/{CreditsPerSpin}";

            uiSpinButtonADImage.gameObject.SetActive(true);
        }
    }

    #endregion

    #region Spin Button

    public void OnClickSpinBtn()
    {
        // Prevent multiple simultaneous spins.
        if (spin)
            return;

        if (SpinCredits < CreditsPerSpin)
        {
            // AdsManager handles ad availability,
            // loading, showing and reward callbacks.

            if (adsManager != null)
            {
                adsManager.ShowRewarded(1);
            }
            else
            {
                Debug.LogWarning(
                    "[Spinner] AdsManager reference missing."
                );
            }

            return;
        }

        StartSpin();
    }

    private void StartSpin()
    {
        if (pickerWheel == null)
        {
            Debug.LogWarning(
                "[Spinner] PickerWheel reference missing."
            );

            return;
        }

        spin = true;

        // Deduct two credits for one spin.
        PlayerPrefs.SetInt(
            SpinKey,
            SpinCredits - CreditsPerSpin
        );

        PlayerPrefs.Save();

        uiSpinButton.interactable = false;
        uiSpinButtonText.text = "Spinning...";
        uiSpinButtonADImage.gameObject.SetActive(false);

        pickerWheel.OnSpinEnd(wheelPiece =>
        {
            // Prevent duplicate reward callbacks.
            if (!spin)
                return;

            spin = false;

            GrantReward(
                wheelPiece.Label,
                wheelPiece.Amount
            );

            Debug.Log(
                "[Spinner] Reward received" +
                "\nIndex: " + wheelPiece.Index +
                "\nLabel: " + wheelPiece.Label +
                "\nAmount: " + wheelPiece.Amount +
                "\nChance: " + wheelPiece.Chance + "%"
            );

            PlayerPrefs.Save();

            RefreshSpinUI();
        });

        pickerWheel.Spin();
    }

    #endregion

    #region Rewards

    private void GrantReward(string rewardLabel, int amount)
    {
        switch (rewardLabel)
        {
            case "Coins":

                PlayerPrefs.SetInt(
                    "Coins",
                    PlayerPrefs.GetInt("Coins", 0) + amount
                );

                OnWin(
                    $"+{amount} Coins",
                    iconCoin
                );

                break;

            case "Diamonds":

                PlayerPrefs.SetInt(
                    "Diamonds",
                    PlayerPrefs.GetInt("Diamonds", 0) + amount
                );

                OnWin(
                    $"+{amount} Diamonds",
                    iconDiamond
                );

                break;

            case "Good Luck":

                OnWin(
                    "Good Luck",
                    iconGoodLuck
                );

                break;

            case "Gift":

                // Gift system is not implemented yet.
                OnWin(
                    "Bad Luck",
                    iconBadLuck
                );

                break;

            case "Spin Wheel":

                AddSpinCredits(CreditsPerSpin);

                OnWin(
                    "Spin Wheel",
                    iconSpin
                );

                break;

            case "24hrs Ads Free":

                // Activate the new timestamp-based
                // 24-hour ad-free system.
                AdFreeService.Activate24Hours();

                // Immediately remove banner ads
                // and disable interstitial ads.
                if (adsManager != null)
                {
                    adsManager.RefreshAdFreeStatus();
                }

                OnWin(
                    "24hrs Ads Free",
                    icon24hrs
                );

                break;

            default:

                // Preserve original fallback reward.
                AddSpinCredits(CreditsPerSpin);

                OnWin(
                    "Spin Wheel",
                    iconSpin
                );

                Debug.LogWarning(
                    "[Spinner] Unknown reward: " +
                    rewardLabel
                );

                break;
        }
    }

    private void AddSpinCredits(int amount)
    {
        PlayerPrefs.SetInt(
            SpinKey,
            SpinCredits + amount
        );

        PlayerPrefs.Save();
    }

    #endregion

    #region Reward Panel

    public IEnumerator ActiveWinPanel()
    {
        winPricePanel.SetActive(true);

        yield return new WaitForSecondsRealtime(5f);

        winPricePanel.SetActive(false);

        winPanelCoroutine = null;
    }

    public void OnWin(string text, Sprite sprite)
    {
        foreach (var rewardText in texts)
        {
            if (rewardText != null)
            {
                rewardText.text = text;
            }
        }

        foreach (var rewardImage in iconImages)
        {
            if (rewardImage != null)
            {
                rewardImage.sprite = sprite;
            }
        }

        // Stop previous reward panel timer.
        if (winPanelCoroutine != null)
        {
            StopCoroutine(winPanelCoroutine);
        }

        winPanelCoroutine =
            StartCoroutine(ActiveWinPanel());

        RectTransform winPanelRectTransform =
            winPanel.GetComponent<RectTransform>();

        // Stop previous animation.
        if (winPanelAnimation != null)
            StopCoroutine(winPanelAnimation);

        winPanelRectTransform.anchoredPosition =
            new Vector2(
                winPanelRectTransform.anchoredPosition.x,
                -1200f
            );

        winPanelAnimation = StartCoroutine(
            AnimateWinPanel(winPanelRectTransform, 600f, 5f)
        );
    }

    private IEnumerator AnimateWinPanel(
        RectTransform panel, float targetY, float duration)
    {
        float startY = panel.anchoredPosition.y;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed = Mathf.Min(
                elapsed + Time.unscaledDeltaTime, duration
            );
            float t = elapsed / duration;

            float eased = 1f - (1f - t) * (1f - t);

            panel.anchoredPosition = new Vector2(
                panel.anchoredPosition.x,
                Mathf.Lerp(startY, targetY, eased)
            );

            if (elapsed < duration)
                yield return null;
        }

        winPanelAnimation = null;
    }

    #endregion
}