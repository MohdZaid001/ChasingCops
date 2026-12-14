using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    public FingureRotate[] fingureRotate;

    [Header("In Special Tab")]
    public GameObject[] dailyGroupItem;
    public Sprite[] specialSprite;
    public GameObject[] specialSpriteGameObj;
    public int[] itemsDailyPrice;

    [Header("In Cars Tab")]
    public GameObject[] carsGroupItem;
    public int[] itemsCarsPrice;

    [Header("In Coins Tab")]
    public GameObject[] coinsGroupItem;
    public Sprite[] coinsSprite;
    public int[] itemsCoinsPrice;
    public int[] itemsCoinsAmount;

    [Header("In Diamonds Tab")]
    public GameObject[] diamondsGroupItem;
    public Sprite[] diamongsSprite;
    public int[] itemsDiamondsPrice;
    public int[] itemsDiamondsAmount;

    [Header("Item Big View")]
    public TMP_Text itemNameText;
    public TMP_Text itemValueAmount;
    public Image itemImage;
    public Button itemsPriceBtn;
    public Button itemsSelectBtn;

    [Header("Another GameObjects")]
    public GameObject shopBack;
    public GameObject[] players;
    public GameObject[] gamePlayers;
    public GameObject spinPanel;

    public Image buyBtnCoinIcon;

    public Sprite coinS;
    public Sprite diamondS;
    public Sprite rupeeS;
    public Sprite adS;

    public Image iconCoin;

    [Header("Managers")]
    public GameManager gameManager;
    public AdFree24hrs adFree24hrs;
    public AdsManager adManager;

    // Shop tabs
    private const int SpecialTab = 0;
    private const int CarsTab = 1;
    private const int CoinsTab = 2;
    private const int DiamondsTab = 3;

    // PlayerPrefs keys
    private const string CoinsKey = "Coins";
    private const string DiamondsKey = "Diamonds";
    private const string SpinKey = "Spin_AD";
    private const string CurrentPlayerKey = "CurrentPlayer";

    private int tab = SpecialTab;
    private int itemIndex = 1;
    private int price;

    private enum TransactionMode
    {
        Coins,
        Diamonds,
        Rupees,
        Advertisement
    }

    private TransactionMode transectionMode;

    private TMP_Text priceText;
    private TMP_Text selectText;

    private float nextUIRefresh;
    private const float UIRefreshInterval = 0.25f;

    private int Coins =>
        PlayerPrefs.GetInt(CoinsKey, 0);

    private int Diamonds =>
        PlayerPrefs.GetInt(DiamondsKey, 0);

    private int CurrentPlayer =>
        PlayerPrefs.GetInt(CurrentPlayerKey, 0);

    private bool IsOnline =>
        gameManager != null && gameManager.online;

    #region Unity Lifecycle

    private void Awake()
    {
        priceText =
            itemsPriceBtn.GetComponentInChildren<TMP_Text>();

        selectText =
            itemsSelectBtn.GetComponentInChildren<TMP_Text>();

        // Default car should always be unlocked.
        if (!PlayerPrefs.HasKey("Cars0"))
        {
            PlayerPrefs.SetInt("Cars0", 0);
            PlayerPrefs.Save();
        }

        int selectedCar = CurrentPlayer;

        if (!IsValidIndex(gamePlayers, selectedCar) ||
            !IsCarPurchased(selectedCar))
        {
            selectedCar = 0;

            PlayerPrefs.SetInt(
                CurrentPlayerKey,
                selectedCar
            );

            PlayerPrefs.Save();
        }

        ActivateSelectedObject(
            gamePlayers,
            selectedCar
        );
    }

    private void Start()
    {
        ShopReset();
        OnOpenMenu();
    }

    private void Update()
    {
        if (Time.unscaledTime < nextUIRefresh)
            return;

        nextUIRefresh =
            Time.unscaledTime + UIRefreshInterval;

        RefreshPurchaseUI();
    }

    #endregion

    #region Special Items

    public void ClickItemSpecial(int id)
    {
        if (!IsValidIndex(dailyGroupItem, id) ||
            !IsValidIndex(specialSprite, id) ||
            !IsValidIndex(itemsDailyPrice, id))
        {
            Debug.LogWarning(
                "[Shop] Invalid special item index: " + id
            );

            return;
        }

        tab = SpecialTab;
        itemIndex = id;
        price = itemsDailyPrice[id];

        itemValueAmount.transform.parent
            .gameObject.SetActive(false);

        HideSpecialObjects();

        if (id == 1 &&
            IsValidIndex(specialSpriteGameObj, 0))
        {
            itemImage.gameObject.SetActive(false);
            specialSpriteGameObj[0].SetActive(true);
        }
        else if (id == 3 &&
                 IsValidIndex(specialSpriteGameObj, 1))
        {
            itemImage.gameObject.SetActive(false);
            specialSpriteGameObj[1].SetActive(true);
        }
        else
        {
            itemImage.gameObject.SetActive(true);
        }

        itemImage.sprite = specialSprite[id];

        itemNameText.text =
            GetItemName(dailyGroupItem[id]);

        ShowPurchaseButton();

        UpdateShopLayout();
        RefreshPurchaseUI();
    }

    #endregion

    #region Cars

    public void ClickItemCars(int id)
    {
        if (!IsValidIndex(carsGroupItem, id) ||
            !IsValidIndex(itemsCarsPrice, id) ||
            !IsValidIndex(players, id) ||
            !IsValidIndex(gamePlayers, id))
        {
            Debug.LogWarning(
                "[Shop] Invalid car index: " + id
            );

            return;
        }

        tab = CarsTab;
        itemIndex = id;
        price = itemsCarsPrice[id];

        HideSpecialObjects();

        if (IsValidIndex(fingureRotate, id) &&
            fingureRotate[id] != null)
        {
            fingureRotate[id].notTouch = false;
        }

        ActivateSelectedObject(players, id);

        itemValueAmount.transform.parent
            .gameObject.SetActive(false);

        itemImage.gameObject.SetActive(false);

        itemNameText.text =
            GetItemName(carsGroupItem[id]);

        UpdateShopLayout();
        RefreshPurchaseUI();
    }

    private bool IsCarPurchased(int id)
    {
        return id == 0 ||
               PlayerPrefs.HasKey("Cars" + id);
    }

    private void PurchaseCar()
    {
        if (!IsValidIndex(gamePlayers, itemIndex))
            return;

        // Prevent duplicate purchases.
        if (IsCarPurchased(itemIndex))
        {
            itemSelectedBtn();
            return;
        }

        if (!TrySpendCoins(price))
        {
            Debug.LogWarning(
                "[Shop] Insufficient coins."
            );

            return;
        }

        PlayerPrefs.SetInt(
            "Cars" + itemIndex,
            0
        );

        itemSelectedBtn();

        Debug.Log(
            "[Shop] Car purchased: " + itemIndex
        );
    }

    public void itemSelectedBtn()
    {
        if (tab != CarsTab)
            return;

        if (!IsCarPurchased(itemIndex))
            return;

        if (!IsValidIndex(gamePlayers, itemIndex))
            return;

        PlayerPrefs.SetInt(
            CurrentPlayerKey,
            itemIndex
        );

        ActivateSelectedObject(
            gamePlayers,
            itemIndex
        );

        PlayerPrefs.Save();

        RefreshPurchaseUI();
    }

    private void RefreshCarSelectionUI()
    {
        bool purchased =
            IsCarPurchased(itemIndex);

        if (!purchased)
        {
            ShowPurchaseButton();

            priceText.text = price.ToString();

            itemsPriceBtn.interactable =
                price >= 0 && Coins >= price;

            return;
        }

        itemsPriceBtn.gameObject.SetActive(false);
        itemsSelectBtn.gameObject.SetActive(true);

        bool selected =
            CurrentPlayer == itemIndex;

        itemsSelectBtn.interactable = !selected;

        selectText.text =
            selected ? "Selected" : "Select";
    }

    #endregion

    #region Coins

    public void ClickItemCoins(int id)
    {
        if (!IsValidIndex(coinsGroupItem, id) ||
            !IsValidIndex(coinsSprite, id) ||
            !IsValidIndex(itemsCoinsAmount, id) ||
            !IsValidIndex(itemsCoinsPrice, id))
        {
            Debug.LogWarning(
                "[Shop] Invalid coins item index: " + id
            );

            return;
        }

        tab = CoinsTab;
        itemIndex = id;
        price = itemsCoinsPrice[id];

        HideSpecialObjects();

        itemImage.gameObject.SetActive(true);

        itemValueAmount.transform.parent
            .gameObject.SetActive(true);

        itemValueAmount.text =
            itemsCoinsAmount[id].ToString();

        itemImage.sprite = coinsSprite[id];

        itemNameText.text =
            GetItemName(coinsGroupItem[id]);

        iconCoin.sprite = coinS;

        ShowPurchaseButton();

        UpdateShopLayout();
        RefreshPurchaseUI();
    }

    private void PurchaseCoins()
    {
        if (!IsValidIndex(itemsCoinsAmount, itemIndex))
            return;

        int amount = itemsCoinsAmount[itemIndex];

        if (amount <= 0)
            return;

        // Coins are purchased using diamonds.
        if (!TrySpendDiamonds(price))
        {
            Debug.LogWarning(
                "[Shop] Insufficient diamonds."
            );

            return;
        }

        AddCoins(amount);

        Debug.Log(
            "[Shop] Purchased " + amount + " coins."
        );
    }

    public void AddCoins(int coins)
    {
        if (coins <= 0)
            return;

        PlayerPrefs.SetInt(
            CoinsKey,
            Coins + coins
        );

        PlayerPrefs.Save();

        RefreshPurchaseUI();
    }

    #endregion

    #region Diamonds

    public void ClickItemDiamonds(int id)
    {
        if (!IsValidIndex(diamondsGroupItem, id) ||
            !IsValidIndex(diamongsSprite, id) ||
            !IsValidIndex(itemsDiamondsAmount, id))
        {
            Debug.LogWarning(
                "[Shop] Invalid diamond item index: " + id
            );

            return;
        }

        tab = DiamondsTab;
        itemIndex = id;

        price = IsValidIndex(itemsDiamondsPrice, id)
            ? itemsDiamondsPrice[id]
            : 0;

        HideSpecialObjects();

        itemImage.gameObject.SetActive(true);

        itemValueAmount.transform.parent
            .gameObject.SetActive(true);

        itemValueAmount.text =
            itemsDiamondsAmount[id].ToString();

        itemImage.sprite = diamongsSprite[id];

        itemNameText.text =
            GetItemName(diamondsGroupItem[id]);

        iconCoin.sprite = diamondS;

        ShowPurchaseButton();

        UpdateShopLayout();
        RefreshPurchaseUI();
    }

    private void RequestDiamondReward()
    {
        // Only the first diamond item is rewarded.
        if (itemIndex != 0)
            return;

        if (!IsOnline)
        {
            Debug.LogWarning(
                "[Shop] No internet connection."
            );

            return;
        }

        if (adManager == null)
        {
            Debug.LogWarning(
                "[Shop] AdsManager reference missing."
            );

            return;
        }

        // Reward is granted by AdsManager
        // after a successful reward callback.
        adManager.ShowRewarded(3);
    }

    #endregion

    #region Purchase System

    public void ClickOnBuyBtn()
    {
        switch (tab)
        {
            case SpecialTab:

                PurchaseSpecialItem();
                break;

            case CarsTab:

                PurchaseCar();
                break;

            case CoinsTab:

                PurchaseCoins();
                break;

            case DiamondsTab:

                RequestDiamondReward();
                break;
        }

        RefreshPurchaseUI();
    }

    private void PurchaseSpecialItem()
    {
        switch (itemIndex)
        {
            case 0:

                // Real-money purchase not implemented.
                Debug.Log(
                    "[Shop] IAP is not available yet."
                );

                break;

            case 1:

                PurchaseSpin();
                break;

            case 3:

                PurchaseAdFree();
                break;

            default:

                Debug.LogWarning(
                    "[Shop] Special item not implemented."
                );

                break;
        }
    }

    private void PurchaseSpin()
    {
        if (spinPanel == null)
        {
            Debug.LogWarning(
                "[Shop] Spin panel reference missing."
            );

            return;
        }

        if (!TrySpendDiamonds(price))
            return;

        int currentCredits =
            PlayerPrefs.GetInt(SpinKey, 0);

        // Two credits equal one complete spin.
        PlayerPrefs.SetInt(
            SpinKey,
            currentCredits + 2
        );

        PlayerPrefs.Save();

        spinPanel.SetActive(true);

        Debug.Log(
            "[Shop] Spin purchased successfully."
        );
    }

    private void PurchaseAdFree()
    {
        if (AdFreeService.IsAdFree)
        {
            Debug.Log(
                "[Shop] Ad-free is already active."
            );

            return;
        }

        if (adFree24hrs == null)
        {
            Debug.LogWarning(
                "[Shop] AdFree24hrs reference missing."
            );

            return;
        }

        if (!TrySpendDiamonds(price))
            return;

        // Activate timestamp-based ad-free system.
        adFree24hrs.Activate();

        PlayerPrefs.Save();

        Debug.Log(
            "[Shop] 24-hour ad-free activated."
        );
    }

    private bool TrySpendCoins(int amount)
    {
        if (amount < 0 || Coins < amount)
            return false;

        PlayerPrefs.SetInt(
            CoinsKey,
            Coins - amount
        );

        return true;
    }

    private bool TrySpendDiamonds(int amount)
    {
        if (amount < 0 || Diamonds < amount)
            return false;

        PlayerPrefs.SetInt(
            DiamondsKey,
            Diamonds - amount
        );

        return true;
    }

    #endregion

    #region Transaction Mode

    private void modeOfTransection()
    {
        switch (tab)
        {
            case SpecialTab:

                transectionMode = itemIndex == 0
                    ? TransactionMode.Rupees
                    : TransactionMode.Diamonds;

                break;

            case CarsTab:

                transectionMode =
                    TransactionMode.Coins;

                break;

            case CoinsTab:

                transectionMode =
                    TransactionMode.Diamonds;

                break;

            case DiamondsTab:

                transectionMode = itemIndex == 0
                    ? TransactionMode.Advertisement
                    : TransactionMode.Rupees;

                break;
        }

        switch (transectionMode)
        {
            case TransactionMode.Coins:

                buyBtnCoinIcon.sprite = coinS;
                break;

            case TransactionMode.Diamonds:

                buyBtnCoinIcon.sprite = diamondS;
                break;

            case TransactionMode.Rupees:

                buyBtnCoinIcon.sprite = rupeeS;
                break;

            case TransactionMode.Advertisement:

                buyBtnCoinIcon.sprite = adS;
                break;
        }
    }

    #endregion

    #region Shop UI

    private void RefreshPurchaseUI()
    {
        modeOfTransection();

        if (tab == CarsTab)
        {
            buyBtnCoinIcon.gameObject.SetActive(true);

            RefreshCarSelectionUI();
            return;
        }

        buyBtnCoinIcon.gameObject.SetActive(true);

        // Handle active ad-free subscription.
        if (tab == SpecialTab && itemIndex == 3)
        {
            if (AdFreeService.IsAdFree)
            {
                buyBtnCoinIcon.gameObject
                    .SetActive(false);

                priceText.text =
                    "<size=40><color=#808080>" +
                    "ADs Free:</color></size> <b>" +
                    AdFreeService.TimeRemaining() +
                    "</b>";

                itemsPriceBtn.interactable = false;

                return;
            }
        }

        // Disable special items without implementation.
        if (tab == SpecialTab &&
            itemIndex != 0 &&
            itemIndex != 1 &&
            itemIndex != 3)
        {
            priceText.text = "Coming Soon";

            itemsPriceBtn.interactable = false;

            return;
        }

        switch (transectionMode)
        {
            case TransactionMode.Coins:

                priceText.text = price.ToString();

                itemsPriceBtn.interactable =
                    price >= 0 && Coins >= price;

                break;

            case TransactionMode.Diamonds:

                priceText.text = price.ToString();

                itemsPriceBtn.interactable =
                    price >= 0 && Diamonds >= price;

                break;

            case TransactionMode.Advertisement:

                priceText.text = IsOnline
                    ? "Watch Ad"
                    : "No Internet";

                itemsPriceBtn.interactable =
                    IsOnline && adManager != null;

                break;

            case TransactionMode.Rupees:

                // Enable after Unity IAP integration.
                priceText.text = "Coming Soon";

                itemsPriceBtn.interactable = false;

                break;
        }
    }

    private void ShowPurchaseButton()
    {
        itemsSelectBtn.gameObject.SetActive(false);
        itemsPriceBtn.gameObject.SetActive(true);
    }

    private void UpdateShopLayout()
    {
        if (shopBack != null)
        {
            shopBack.SetActive(tab != CarsTab);
        }

        if (tab != SpecialTab)
        {
            HideSpecialObjects();
        }
    }

    private void HideSpecialObjects()
    {
        if (specialSpriteGameObj == null)
            return;

        foreach (GameObject specialObject
                 in specialSpriteGameObj)
        {
            if (specialObject != null)
            {
                specialObject.SetActive(false);
            }
        }
    }

    public void ShopReset()
    {
        // Reset shop to the spin wheel item.
        ClickItemSpecial(1);

        OnOpenMenu();
    }

    public void OnOpenMenu()
    {
        ActivateSelectedObject(
            players,
            CurrentPlayer
        );

        RefreshPurchaseUI();
    }

    #endregion

    #region Utility Functions

    private string GetItemName(GameObject item)
    {
        if (item == null)
            return string.Empty;

        TMP_Text text =
            item.GetComponentInChildren<TMP_Text>();

        return text != null
            ? text.text
            : item.name;
    }

    private bool IsValidIndex<T>(T[] array, int index)
    {
        return array != null &&
               index >= 0 &&
               index < array.Length;
    }

    private void ActivateSelectedObject(
        GameObject[] objects,
        int selectedIndex)
    {
        if (!IsValidIndex(objects, selectedIndex))
            return;

        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i] != null)
            {
                objects[i].SetActive(
                    i == selectedIndex
                );
            }
        }
    }

    #endregion
}