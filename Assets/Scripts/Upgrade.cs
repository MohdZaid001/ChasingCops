using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Upgrade : MonoBehaviour
{
    public GameManager gameManager;

    [Header("Upgradable items")]
    [Space]
    [Header("Gun")]
    public float[] gunDuration;
    public int[] type;
    public int[] priceG;
    [Space]
    [Header("Shield")]
    public float[] shieldDuration;
    public bool[] blast;
    public int[] priceS;
    [Space]
    [Header("Magnet")]
    public float[] magnetDuration;
    public int[] canCollect;
    public int[] priceM;


    [Space]

    [Header("Current Upgradable items GB")]
    [Space]
    [Header("Gun")]
    public TMP_Text gunDurationText;
    public TMP_Text gunDurationText1;
    public TMP_Text typeText;
    public TMP_Text typeText1;
    [Space]
    [Header("Shield")]
    public TMP_Text shieldDurationText;
    public TMP_Text shieldDurationText1;
    public TMP_Text blastText;
    public TMP_Text blastText1;
    [Space]
    [Header("Magnet")]
    public TMP_Text magnetDurationText;
    public TMP_Text magnetDurationText1;
    public TMP_Text canCollectText1;
    public TMP_Text canCollectText;


    [Space]

    [Header("Next Level Upgradable items GB")]
    [Space]
    [Header("Gun")]
    public TMP_Text ngunDurationText;
    public TMP_Text ntypeText;
    [Space]
    [Header("Shield")]
    public TMP_Text nshieldDurationText;
    public TMP_Text nblastText;
    [Space]
    [Header("Magnet")]
    public TMP_Text nmagnetDurationText;
    public TMP_Text ncanCollectText;

    [Space]

    [Header("Price Upgradable items")]
    [Space]
    [Header("Gun")]
    public TMP_Text priceGText;
    [Space]
    [Header("Shield")]
    public TMP_Text priceSText;
    [Space]
    [Header("Magnet")]
    public TMP_Text priceMText;


    private void Update()
    {
        if (!gameManager.play)
        {
            //For Current Level
            gunDurationText.text = gunDuration[PlayerPrefs.GetInt("gunLevel") - 1].ToString() + "s";
            typeText.text = type[PlayerPrefs.GetInt("gunLevel") - 1].ToString();
            gunDurationText1.text = gunDuration[PlayerPrefs.GetInt("gunLevel") - 1].ToString() + "s";
            typeText1.text = type[PlayerPrefs.GetInt("gunLevel") - 1].ToString();

            shieldDurationText.text = shieldDuration[PlayerPrefs.GetInt("shieldLevel") - 1].ToString() + "s";
            shieldDurationText1.text = shieldDuration[PlayerPrefs.GetInt("shieldLevel") - 1].ToString() + "s";
            if (blast[PlayerPrefs.GetInt("shieldLevel") - 1])
            {
                blastText.text = "Yes";
                blastText1.text = "Yes";
            }
            else
            {
                blastText.text = "No";
                blastText1.text = "No";
            }

            magnetDurationText.text = magnetDuration[PlayerPrefs.GetInt("magnetLevel") - 1].ToString() + "s";
            canCollectText.text = canCollect[PlayerPrefs.GetInt("magnetLevel") - 1].ToString();
            magnetDurationText1.text = magnetDuration[PlayerPrefs.GetInt("magnetLevel") - 1].ToString() + "s";
            canCollectText1.text = canCollect[PlayerPrefs.GetInt("magnetLevel") - 1].ToString();


            //For Next Level
            if (gunDuration.Length != PlayerPrefs.GetInt("gunLevel"))
            {
                ngunDurationText.text = gunDuration[PlayerPrefs.GetInt("gunLevel")].ToString() + "s";
                ntypeText.text = type[PlayerPrefs.GetInt("gunLevel")].ToString();

                priceGText.text = priceG[PlayerPrefs.GetInt("gunLevel")].ToString();
            }

            if (shieldDuration.Length != PlayerPrefs.GetInt("shieldLevel"))
            {
                nshieldDurationText.text = shieldDuration[PlayerPrefs.GetInt("shieldLevel")].ToString() + "s";
                if (blast[PlayerPrefs.GetInt("shieldLevel")])
                {
                    nblastText.text = "Yes";
                }
                else
                {
                    nblastText.text = "No";
                }

                priceSText.text = priceS[PlayerPrefs.GetInt("shieldLevel")].ToString();
            }

            if (magnetDuration.Length != PlayerPrefs.GetInt("magnetLevel"))
            {
                nmagnetDurationText.text = magnetDuration[PlayerPrefs.GetInt("magnetLevel")].ToString() + "s";
                ncanCollectText.text = canCollect[PlayerPrefs.GetInt("magnetLevel")].ToString();

                priceMText.text = priceM[PlayerPrefs.GetInt("magnetLevel")].ToString();
            }


        }
    }
        
}
