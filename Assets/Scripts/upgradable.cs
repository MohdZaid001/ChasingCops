using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class upgradable : MonoBehaviour
{
    [Header("Levels")]
    public int gunLevel = 1;
    public int shieldLevel = 1;
    public int magnetLevel = 1;

    [Header("Level Text")]
    public TMP_Text[] gunLevText;
    public TMP_Text[] shieldLevText;
    public TMP_Text[] magnetLevText;

    [Header("Next Level Text")]
    public TMP_Text nextGunLevText;
    public TMP_Text nextShieldLevText;
    public TMP_Text nextMagnetLevText;

    [Header("Buttons For Upgrade")]
    public Button gunBtU;
    public Button shieldBtU;
    public Button magnetBtU;

    [Header("Panels Upgrade")]
    public GameObject gunPanel;
    public GameObject gunCompletePanel;
    public GameObject shieldPanel;
    public GameObject shieldCompletePanel;
    public GameObject magnetPanel;
    public GameObject magnetCompletePanel;

    public Upgrade upgrade;


    void Start()
    {
        if (!PlayerPrefs.HasKey("gunLevel"))
        {
            PlayerPrefs.SetInt("gunLevel", 1);
        }     
        if (!PlayerPrefs.HasKey("shieldLevel"))
        {
            PlayerPrefs.SetInt("shieldLevel", 1);
        }
        if (!PlayerPrefs.HasKey("magnetLevel"))
        {
            PlayerPrefs.SetInt("magnetLevel", 1);
        }

        gunLevel=PlayerPrefs.GetInt("gunLevel");
        shieldLevel=PlayerPrefs.GetInt("shieldLevel");
        magnetLevel=PlayerPrefs.GetInt("magnetLevel");
    }
    private void Update()
    {
        if (gunPanel.activeSelf)
        {
            if(PlayerPrefs.GetInt("gunLevel") == upgrade.gunDuration.Length)
            {
                gunPanel.SetActive(false);
                gunCompletePanel.SetActive(true);
            }
        }
        if (shieldPanel.activeSelf)
        {
            if (PlayerPrefs.GetInt("shieldLevel") == upgrade.shieldDuration.Length)
            {
                shieldPanel.SetActive(false);
                shieldCompletePanel.SetActive(true);
            }
        }
        if (magnetPanel.activeSelf)
        {
            if (PlayerPrefs.GetInt("magnetLevel") == upgrade.magnetDuration.Length)
            {
                magnetPanel.SetActive(false);
                magnetCompletePanel.SetActive(true);
            }
        }
        foreach (var gun in gunLevText)
        {
            gun.text = "lvl. " + PlayerPrefs.GetInt("gunLevel").ToString();
        }
        foreach (var sh in shieldLevText)
        {
            sh.text = "lvl. " + PlayerPrefs.GetInt("shieldLevel").ToString();
        }
        foreach ( var magnet in magnetLevText)
        {
            magnet.text = "lvl. " + PlayerPrefs.GetInt("magnetLevel").ToString();
        }
        nextGunLevText.text = "lvl. " + (PlayerPrefs.GetInt("gunLevel")+1).ToString();
        nextShieldLevText.text = "lvl. " + (PlayerPrefs.GetInt("shieldLevel")+1).ToString();
        nextMagnetLevText.text = "lvl. " + (PlayerPrefs.GetInt("magnetLevel")+1).ToString();

        SetIntractable();
    }

    public void increaseGunLevel()
    {
        PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - upgrade.priceG[gunLevel]);
        PlayerPrefs.SetInt("gunLevel", PlayerPrefs.GetInt("gunLevel")+1);
        gunLevel = PlayerPrefs.GetInt("gunLevel");
    }

    public void increaseShieldLevel()
    {
        PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - upgrade.priceS[shieldLevel]);
        PlayerPrefs.SetInt("shieldLevel", PlayerPrefs.GetInt("shieldLevel") + 1);
        shieldLevel = PlayerPrefs.GetInt("shieldLevel");
    }

    public void increaseMagnetLevel()
    {
        PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - upgrade.priceM[magnetLevel]);
        PlayerPrefs.SetInt("magnetLevel", PlayerPrefs.GetInt("magnetLevel") + 1);
        magnetLevel = PlayerPrefs.GetInt("magnetLevel");
    }

    void SetIntractable()
    {
        if (PlayerPrefs.GetInt("Coins") > 0)
        {
            if (gunLevel == upgrade.priceG.Length || PlayerPrefs.GetInt("Coins") < upgrade.priceG[gunLevel])
            {
                gunBtU.interactable = false;
            }
            else
            {
                gunBtU.interactable = true;

            }
            if (shieldLevel == upgrade.priceS.Length || PlayerPrefs.GetInt("Coins") < upgrade.priceS[shieldLevel])
            {
                shieldBtU.interactable = false;

            }
            else
            {
                shieldBtU.interactable = true;

            }
            if (magnetLevel == upgrade.priceM.Length || PlayerPrefs.GetInt("Coins") < upgrade.priceM[magnetLevel])
            {
                magnetBtU.interactable = false;

            }
            else
            {
                magnetBtU.interactable = true;

            }
        }
        else
        {
            gunBtU.interactable = false;
            shieldBtU.interactable = false;
            magnetBtU.interactable = false;
        }
    }
}
