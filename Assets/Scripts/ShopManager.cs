using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Diagnostics.Tracing;

public class ShopManager : MonoBehaviour
{
    public FingureRotate[] fingureRotate;
    [Header("In Special Tab")]
    public GameObject[] dailyGroupItem;
    public Sprite[] specialSprite;
    public GameObject[] specialSpriteGameObj;
    public int[] itemsDailyPrice;

    [Space]
    [Header("In Cars Tab")]
    public GameObject[] carsGroupItem;
    public int[] itemsCarsPrice;

    [Space]
    [Header("In Coins Tab")]
    public GameObject[] coinsGroupItem;
    public Sprite[] coinsSprite;
    public int[] itemsCoinsPrice;
    public int[] itemsCoinsAmount;

    [Space]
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

    [Header("Selected Item On Button")]
    int tab = 0; // 0,1,2,3,.... it is not current tab it is current sellected item tab
    int itemIndex = 0 ; //0,1,2,3,4,.....
    int transectionMode = 0; //0=Coins,1=Diamonds,2=Rupees,3=Ad
    int price;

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

    public GameManager gameManager;
    public AdFree24hrs adFree24hrs;
    public AdsManager adManager;

    public void ClickItemCoins(int id)//id = 0,1,2,3,...
    {
        tab = 2;
        itemIndex = id;
        itemImage.gameObject.SetActive(true);
        itemValueAmount.transform.parent.gameObject.SetActive(true);
        itemValueAmount.text = itemsCoinsAmount[id].ToString();
        itemImage.sprite = coinsSprite[id];
        price = itemsCoinsPrice[id];
        itemsSelectBtn.gameObject.SetActive(false);
        itemsPriceBtn.gameObject.SetActive(true);
        TMP_Text priceText = itemsPriceBtn.GetComponentInChildren<TMP_Text>();
        priceText.text = itemsCoinsPrice[id].ToString();
        TMP_Text nameText = coinsGroupItem[id].GetComponentInChildren<TMP_Text>();
        itemNameText.text = nameText.text;
        iconCoin.sprite = coinS;

    }
    public void ClickItemDiamonds(int id)//id = 0,1,2,3,...
    {
        tab = 3;
        itemIndex = id;
        itemImage.gameObject.SetActive(true);
        itemValueAmount.transform.parent.gameObject.SetActive(true);
        itemValueAmount.text = itemsDiamondsAmount[id].ToString();
        itemImage.sprite = diamongsSprite[id];
        itemsSelectBtn.gameObject.SetActive(false);
        itemsPriceBtn.gameObject.SetActive(true);
        // TMP_Text priceText = itemsPriceBtn.GetComponentInChildren<TMP_Text>();
        // priceText.text = itemsDiamondsPrice[id].ToString();
        TMP_Text nameText = diamondsGroupItem[id].GetComponentInChildren<TMP_Text>();
        itemNameText.text = nameText.text;
        iconCoin.sprite = diamondS;
      
        /*if (PlayerPrefs.GetInt("Coins") < itemsDiamondsPrice[id])
        {
            itemsPriceBtn.interactable = false;
        }
        else
        {
            itemsPriceBtn.interactable = true;
        }*/
    }
    public void ClickItemSpecial(int id)//id = 0,1,2,3,...
    {
        tab = 0;
        itemIndex = id;
        itemValueAmount.transform.parent.gameObject.SetActive(false);
        if (id == 1)
        {
            itemImage.gameObject.SetActive(false);
            specialSpriteGameObj[0].SetActive(true);
            specialSpriteGameObj[1].SetActive(false);
        }
        else if (id == 3)
        {
            itemImage.gameObject.SetActive(false);
            specialSpriteGameObj[1].SetActive(true);
            specialSpriteGameObj[0].SetActive(false);
        }
        else
        {
            itemImage.gameObject.SetActive(true);
            specialSpriteGameObj[0].SetActive(false);
            specialSpriteGameObj[1].SetActive(false);
        }
        itemImage.sprite = specialSprite[id];
        price = itemsDailyPrice[id];
        itemsSelectBtn.gameObject.SetActive(false);
        itemsPriceBtn.gameObject.SetActive(true);
        TMP_Text priceText = itemsPriceBtn.GetComponentInChildren<TMP_Text>();
        priceText.text = itemsDailyPrice[id].ToString();
        TMP_Text nameText = dailyGroupItem[id].GetComponentInChildren<TMP_Text>();
        itemNameText.text = nameText.text;
/*        if (PlayerPrefs.GetInt("Coins") < itemsDailyPrice[id])
        {
            itemsPriceBtn.interactable = false;
        }
        else
        {
            itemsPriceBtn.interactable = true;
        }*/
    }
    public void ClickItemCars(int id)//id = 0,1,2,3,...
    {
        tab = 1;
        itemIndex = id;
        fingureRotate[id].notTouch = false;

        foreach (var players in players)
        {
            players.SetActive(false);
        }
        players[id].SetActive(true);

        price = itemsCarsPrice[id];
        itemValueAmount.transform.parent.gameObject.SetActive(false);
        itemImage.gameObject.SetActive(false);
        itemsSelectBtn.gameObject.SetActive(false);
        itemsPriceBtn.gameObject.SetActive(true);
        TMP_Text priceText = itemsPriceBtn.GetComponentInChildren<TMP_Text>();
        priceText.text = itemsCarsPrice[id].ToString();
        TMP_Text nameText = carsGroupItem[id].GetComponentInChildren<TMP_Text>();
        itemNameText.text = nameText.text;
        string itemBuyed = "Cars" + id;
        if (!PlayerPrefs.HasKey(itemBuyed))
        {
            if (PlayerPrefs.GetInt("Coins") < itemsCarsPrice[id])
            {
                itemsPriceBtn.interactable = false;
            }
            else
            {
                itemsPriceBtn.interactable = true;
            }
        }
        else
        {
            itemsSelectBtn.gameObject.SetActive(true);
            itemsPriceBtn.gameObject.SetActive(false);
            if (PlayerPrefs.GetInt("CurrentPlayer") == id)
            {
                itemsSelectBtn.interactable = false;
                itemsSelectBtn.GetComponentInChildren<TMP_Text>().text = "Selected";
            }
            else
            {
                itemsSelectBtn.interactable = true;
                itemsSelectBtn.GetComponentInChildren<TMP_Text>().text = "Select";
            }
        }
    }

    public void itemSelectedBtn()
    {
        itemsSelectBtn.gameObject.SetActive(true);
        itemsSelectBtn.interactable = false;
        itemsSelectBtn.GetComponentInChildren<TMP_Text>().text = "Selected";
        itemsPriceBtn.gameObject.SetActive(false);
        PlayerPrefs.SetInt("CurrentPlayer", itemIndex);
        foreach (var player in gamePlayers)
        {
            player.SetActive(false);
        }
        gamePlayers[PlayerPrefs.GetInt("CurrentPlayer")].SetActive(true);
    }

    public void AddCoins(int coins)
    {
        PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + coins);
    }
    public void ClickOnBuyBtn()
    {
        if (tab == 0)
        {
            if (itemIndex == 0)
            {

            }
            else if (itemIndex == 1)
            {
                //it's Spinner
                PlayerPrefs.SetInt("Spin_AD", PlayerPrefs.GetInt("Spin_AD") + 2);
                PlayerPrefs.SetInt("Diamonds", PlayerPrefs.GetInt("Diamonds") - price);
                spinPanel.SetActive(true);
            }
            else if (itemIndex == 3)
            {
                PlayerPrefs.SetInt("Diamonds", PlayerPrefs.GetInt("Diamonds") - price);
                PlayerPrefs.SetInt("AD_Free_24", 1);
                adManager.DestroyBanner();
            }
        }
        if (tab == 1)
        {
            string itemBuyed = "Cars" + itemIndex;
            PlayerPrefs.SetInt(itemBuyed, 0);
            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - price);
            itemsSelectBtn.gameObject.SetActive(true);
            itemsSelectBtn.interactable = false;
            itemsSelectBtn.GetComponentInChildren<TMP_Text>().text = "Selected";
            itemsPriceBtn.gameObject.SetActive(false);
            PlayerPrefs.SetInt("CurrentPlayer", itemIndex);
            foreach (var player in gamePlayers)
            {
                player.SetActive(false);
            }
            gamePlayers[PlayerPrefs.GetInt("CurrentPlayer")].SetActive(true);

        }
        if (tab == 2)
        {
            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + itemsCoinsAmount[itemIndex]);
            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - price);
        }
        if (tab == 3)
        {
            adManager.ShowRewarded(3);
            // PlayerPrefs.SetInt("Diamonds", PlayerPrefs.GetInt("Diamonds") + itemsDiamondsAmount[itemIndex]);
            // PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - price);
        }
    }
    private void Update()
    {

        modeOfTransection();
        if (tab != 0)
        {
            specialSpriteGameObj[0].SetActive(false);
            specialSpriteGameObj[1].SetActive(false);
        }
        if(tab == 1)
        {
            shopBack.SetActive(false);
        }
        else
        {
            shopBack.SetActive(true);
        }

        if (transectionMode == 0)
        {
            if (PlayerPrefs.GetInt("Coins") < price)
            {
                itemsPriceBtn.interactable = false;
            }
            else
            {
                itemsPriceBtn.interactable = true;
            }
        }
        else if (transectionMode == 1)
        {
            if (PlayerPrefs.GetInt("Diamonds") < price)
            {
                itemsPriceBtn.interactable = false;
            }
            else
            {
                itemsPriceBtn.interactable = true;
            }
        }
        else if (transectionMode == 2)
        {
            //TODO: Rupees Buying System
        }
        else if (transectionMode == 3)
        {
            if (gameManager.online == true)
            {

                TMP_Text priceText = itemsPriceBtn.GetComponentInChildren<TMP_Text>();
                priceText.text = "Watch Ad";
                itemsPriceBtn.interactable = true;
            }
            else
            {
                TMP_Text priceText = itemsPriceBtn.GetComponentInChildren<TMP_Text>();
                priceText.text = "No Internet"; 
                itemsPriceBtn.interactable = false;
                //Check Your Internet Connection (No Internet)
            }
        }

        if (tab == 0)
        {
            if(itemIndex == 3)
            {
                if (PlayerPrefs.GetInt("AD_Free_24", 0) == 1)
                {
                    buyBtnCoinIcon.gameObject.SetActive(false);
                    itemsPriceBtn.GetComponentInChildren<TMP_Text>().text = "<size=40><color=#808080>ADs Free:</color></size> <b>" + adFree24hrs.TimeRemaining() + "</b>";
                  //  itemsPriceBtn.interactable = false;
                }
                else
                {
                    buyBtnCoinIcon.gameObject.SetActive(true);
                    itemsPriceBtn.GetComponentInChildren<TMP_Text>().text = price.ToString();
                   // itemsPriceBtn.interactable = true;
                }
            }
        }
       
    }
    private void Start()
    {

        if (!PlayerPrefs.HasKey("FirstPlay"))
        {
            string itemBuyed = "Cars" + itemIndex;
            PlayerPrefs.SetInt(itemBuyed, 0);
            itemsSelectBtn.gameObject.SetActive(true);
            itemsSelectBtn.interactable = false;
            itemsSelectBtn.GetComponentInChildren<TMP_Text>().text = "Selected";
            itemsPriceBtn.gameObject.SetActive(false);
            PlayerPrefs.SetInt("CurrentPlayer", itemIndex);
            foreach (var player in gamePlayers)
            {
                player.SetActive(false);
            }
            gamePlayers[PlayerPrefs.GetInt("CurrentPlayer")].SetActive(true);
        }

        fingureRotate[itemIndex].notTouch = false;
        itemImage.sprite = specialSprite[1];
        itemValueAmount.transform.parent.gameObject.SetActive(false);
        price = itemsDailyPrice[1];
        TMP_Text nameText = dailyGroupItem[0].GetComponentInChildren<TMP_Text>();
        itemNameText.text = nameText.text;
        TMP_Text priceText = itemsPriceBtn.GetComponentInChildren<TMP_Text>();
        priceText.text = itemsDailyPrice[1].ToString();
        OnOpenMenu();

    }
    public void ShopReset()
    {
        fingureRotate[itemIndex].notTouch = false;
        itemImage.sprite = specialSprite[0];

        itemValueAmount.transform.parent.gameObject.SetActive(false);
        tab = 0;
        itemIndex = 1;
        price = itemsDailyPrice[1];
        TMP_Text nameText = dailyGroupItem[0].GetComponentInChildren<TMP_Text>();
        itemNameText.text = nameText.text;
        TMP_Text priceText = itemsPriceBtn.GetComponentInChildren<TMP_Text>();
        priceText.text = itemsDailyPrice[1].ToString();

    }

    public void OnOpenMenu()
    {
        foreach (var players in players)
        {
            players.SetActive(false);
        }
        players[PlayerPrefs.GetInt("CurrentPlayer")].SetActive(true);
    }

    private void Awake()
    {
        foreach (var player in gamePlayers)
        {
            player.SetActive(false);
        }
        gamePlayers[PlayerPrefs.GetInt("CurrentPlayer")].SetActive(true);
    }

    void modeOfTransection()
    {
        if (tab == 0)
        {
            if (itemIndex == 0)
            {
                transectionMode = 2;
                buyBtnCoinIcon.sprite = rupeeS;
                buyBtnCoinIcon.gameObject.SetActive(true);

            }
            else if (itemIndex == 1)
            {
                transectionMode = 1;
                buyBtnCoinIcon.sprite = diamondS;
                buyBtnCoinIcon.gameObject.SetActive(true);

            }
            else if (itemIndex == 3)
            {
                transectionMode = 1;
                buyBtnCoinIcon.sprite = diamondS;

            }
            else
            {
                transectionMode = 1;
                buyBtnCoinIcon.sprite = diamondS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
        }
        else if (tab == 1)
        {
            if (itemIndex == 0)
            {
                transectionMode = 0;
                buyBtnCoinIcon.sprite = coinS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
            else if (itemIndex == 1)
            {
                transectionMode = 0;
                buyBtnCoinIcon.sprite = coinS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
            else if (itemIndex == 2)
            {
                transectionMode = 0;
                buyBtnCoinIcon.sprite = coinS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
            else if (itemIndex == 3)
            {
                transectionMode = 0;
                buyBtnCoinIcon.sprite = coinS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
            else if (itemIndex == 4)
            {
                transectionMode = 0;
                buyBtnCoinIcon.sprite = coinS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
            else
            {
                transectionMode = 0;
                buyBtnCoinIcon.sprite = coinS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
        }
        else if (tab == 2)
        {
            if (itemIndex == 0)
            {
                transectionMode = 1;
                buyBtnCoinIcon.sprite = diamondS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
            else if (itemIndex == 1)
            {
                transectionMode = 1;
                buyBtnCoinIcon.sprite = diamondS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
            else if (itemIndex == 2)
            {
                transectionMode = 1;
                buyBtnCoinIcon.sprite = diamondS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
            else if (itemIndex == 3)
            {
                transectionMode = 1;
                buyBtnCoinIcon.sprite = diamondS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
            else if (itemIndex == 4)
            {
                transectionMode = 1;
                buyBtnCoinIcon.sprite = diamondS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
            else
            {
                transectionMode = 1;
                buyBtnCoinIcon.sprite = diamondS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
        }
        else if (tab == 3)
        {
            if (itemIndex == 0)
            {
                transectionMode = 3;
                buyBtnCoinIcon.sprite = adS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
            else if (itemIndex == 1)
            {
                transectionMode = 2;
                buyBtnCoinIcon.sprite = rupeeS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
            else if (itemIndex == 2)
            {
                transectionMode = 2;
                buyBtnCoinIcon.sprite = rupeeS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
            else if (itemIndex == 3)
            {
                transectionMode = 2;
                buyBtnCoinIcon.sprite = rupeeS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
            else if (itemIndex == 4)
            {
                transectionMode = 2;
                buyBtnCoinIcon.sprite = rupeeS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
            else
            {
                transectionMode = 2;
                buyBtnCoinIcon.sprite = rupeeS;
                buyBtnCoinIcon.gameObject.SetActive(true);


            }
        }

    }
}
