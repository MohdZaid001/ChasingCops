using EasyUI.PickerWheelUI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class Spinner : MonoBehaviour
{
    public AdsManager adsManager;
    [SerializeField] private Button uiSpinButton;
    [SerializeField] private TMP_Text uiSpinButtonText;
    [SerializeField] private Image uiSpinButtonADImage;
    [SerializeField] private PickerWheel pickerWheel;
    bool spin = false;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TMP_Text[] texts;
    [SerializeField] private Image[] iconImages;
    [SerializeField] private Sprite iconGoodLuck;
    [SerializeField] private Sprite iconSpin;
    [SerializeField] private Sprite iconBadLuck;
    [SerializeField] private Sprite icon24hrs;
    [SerializeField] private Sprite iconCoin;
    [SerializeField] private Sprite iconDiamond;

    [SerializeField] private GameObject winPricePanel;


    private void Start()
    {
        if (!PlayerPrefs.HasKey("Spin_AD"))
        {
            PlayerPrefs.SetInt("Spin_AD", 0);
            uiSpinButton.interactable = true;
            uiSpinButtonText.text = PlayerPrefs.GetInt("Spin_AD") + "/2";
            uiSpinButtonADImage.gameObject.SetActive(true);
        }
    }
    private void Update()
    {
  
        if (!spin)
        {
            if (PlayerPrefs.GetInt("Spin_AD") >= 8)
            {
                uiSpinButton.interactable = true;
                uiSpinButtonText.text = "You Have " + PlayerPrefs.GetInt("Spin_AD") / 2 + " Spins";
                uiSpinButtonADImage.gameObject.SetActive(false);
            }
            else if (PlayerPrefs.GetInt("Spin_AD") >= 6)
            {
                uiSpinButton.interactable = true;
                uiSpinButtonText.text = "You Have 3 Spins";
                uiSpinButtonADImage.gameObject.SetActive(false);
            }
            else if (PlayerPrefs.GetInt("Spin_AD") >= 4)
            {
                uiSpinButton.interactable = true;
                uiSpinButtonText.text = "You Have 2 Spins";
                uiSpinButtonADImage.gameObject.SetActive(false);
            }
            else if (PlayerPrefs.GetInt("Spin_AD") >= 2)
            {
                uiSpinButton.interactable = true;
                uiSpinButtonText.text = "Spin";
                uiSpinButtonADImage.gameObject.SetActive(false);
            }
            
            else
            {
                uiSpinButton.interactable = true;
                uiSpinButtonText.text = PlayerPrefs.GetInt("Spin_AD") + "/2";
                uiSpinButtonADImage.gameObject.SetActive(true);
            }
        }    
    }
    public void OnClickSpinBtn()
    {
        if (PlayerPrefs.GetInt("Spin_AD") < 2)
        {
            if (IronSource.Agent.isRewardedVideoAvailable())
            {
                //Play Ad
                adsManager.ShowRewarded(1);

            }
            else
            {
                adsManager.LoadRewarded();
            }
        }
        else
        {
            spin = true;
            PlayerPrefs.SetInt("Spin_AD", PlayerPrefs.GetInt("Spin_AD") - 2);

            uiSpinButton.interactable = false;
            uiSpinButtonText.text = "Spinning";
            uiSpinButtonADImage.gameObject.SetActive(false);

            pickerWheel.OnSpinEnd(wheelPiece => {
                if(wheelPiece.Label == "Coins")
                {
                    PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + wheelPiece.Amount);
                    OnWin("+"+wheelPiece.Amount.ToString() + " Coins", iconCoin);
                }
                else if (wheelPiece.Label == "Diamonds")
                {
                    PlayerPrefs.SetInt("Diamonds", PlayerPrefs.GetInt("Diamonds") + wheelPiece.Amount);
                    OnWin("+" + wheelPiece.Amount.ToString() + " Diamonds", iconDiamond);
                }
                else if (wheelPiece.Label == "Good Luck")
                {
                    OnWin("Good Luck", iconGoodLuck);
                }
                else if (wheelPiece.Label == "Gift")
                {
                    //TODO: Giving Gift
                    OnWin("Bad Luck", iconBadLuck);
                }
                else if (wheelPiece.Label == "Spin Wheel")
                {
                    PlayerPrefs.SetInt("Spin_AD", PlayerPrefs.GetInt("Spin_AD") + 2);
                    OnWin("Spin Wheel", iconSpin);
                }
                else if (wheelPiece.Label == "24hrs Ads Free")
                {
                    //TODO: Giving 24 hrs Ads Free
                    PlayerPrefs.SetInt("AD_Free_24", 1);
                    OnWin("24hrs Ads Free", icon24hrs);
                }
                else
                {
                    PlayerPrefs.SetInt("Spin_AD", PlayerPrefs.GetInt("Spin_AD") + 2);
                    OnWin("Spin Wheel", iconSpin);
                }

                Debug.Log(
                   @" <b>Index:</b> " + wheelPiece.Index + "           <b>Label:</b> " + wheelPiece.Label
                   + "\n <b>Amount:</b> " + wheelPiece.Amount + "      <b>Chance:</b> " + wheelPiece.Chance + "%"
                );

                spin = false;
                uiSpinButton.interactable = true;
                uiSpinButtonText.text = "Spin";
                uiSpinButtonADImage.gameObject.SetActive(false);

            });

            pickerWheel.Spin();
        }
    }

    public IEnumerator ActiveWinPanel()
    {
        // Activate the object
        winPricePanel.SetActive(true);
        // Wait for the specified duration
        yield return new WaitForSeconds(5f);

        // Deactivate the object after the duration
        winPricePanel.SetActive(false);
    }

    public void OnWin(string text,Sprite sprite)
    {
        foreach (var texte in texts)
        {
            texte.text = text;
        }
        foreach (var image in iconImages)
        {
            image.sprite = sprite;
        }
        StartCoroutine(ActiveWinPanel());
        winPanel.GetComponent<RectTransform>().position = new Vector2(winPanel.transform.position.x, -1200);
        RectTransform winPanelRectTransform = winPanel.GetComponent<RectTransform>();
        winPanelRectTransform.DOAnchorPosY(600, 5f);
    }


}

 
